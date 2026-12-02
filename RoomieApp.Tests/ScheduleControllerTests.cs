using Xunit;
using Moq;
using RoomieApp.API.Controllers;
using RoomieApp.Model.Entities;
using RoomieApp.Model.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;

// Unit tests for ScheduleController, in the same style as ChoreControllerTests (Lecture 9).
// The repository is mocked with Moq, so the tests never touch the database.
public class ScheduleControllerTests
{
    private readonly Mock<ScheduleRepository> _repoMock;
    private readonly Mock<TenantRepository> _tenantRepoMock;
    private readonly Mock<ChoreRepository> _choreRepoMock;
    private readonly ScheduleController _controller;

    public ScheduleControllerTests()
    {
        // Fake connection string: BaseRepository needs one, but every method is mocked
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["ConnectionStrings:RoomieDb"] = "Host=fake" })
            .Build();
        _repoMock = new Mock<ScheduleRepository>(config);
        _tenantRepoMock = new Mock<TenantRepository>(config);
        _choreRepoMock = new Mock<ChoreRepository>(config);
        // Alice (T001) and chore C001 live in H001, chore C007 lives in H002
        _tenantRepoMock.Setup(r => r.GetTenantById("T001")).Returns(new Tenant { TenantId = "T001", HouseholdId = "H001" });
        _choreRepoMock.Setup(r => r.GetChoreById("C001")).Returns(new Chore { ChoreId = "C001", HouseholdId = "H001" });
        _choreRepoMock.Setup(r => r.GetChoreById("C007")).Returns(new Chore { ChoreId = "C007", HouseholdId = "H002" });
        _controller = new ScheduleController(_repoMock.Object, _tenantRepoMock.Object, _choreRepoMock.Object);
    }

    [Fact]
    public void GetSchedule_ReturnsOk_WhenScheduleExists()
    {
        _repoMock.Setup(r => r.GetScheduleById("S001")).Returns(new Schedule { ScheduleId = "S001" });
        var result = _controller.GetSchedule("S001");
        Assert.IsType<OkObjectResult>(result.Result);
    }

    [Fact]
    public void GetSchedule_ReturnsNotFound_WhenScheduleDoesNotExist()
    {
        _repoMock.Setup(r => r.GetScheduleById("S001")).Returns((Schedule?)null);
        var result = _controller.GetSchedule("S001");
        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public void GetSchedules_ReturnsOk_WithListOfSchedules()
    {
        _repoMock.Setup(r => r.GetSchedules()).Returns(new List<Schedule> { new Schedule { ScheduleId = "S001" } });
        var result = _controller.GetSchedules();
        Assert.IsType<OkObjectResult>(result.Result);
    }

    [Fact]
    public void GetSchedulesForTenant_ReturnsOk_WithTheTenantsChores()
    {
        _repoMock.Setup(r => r.GetSchedulesByTenant("T001")).Returns(new List<Schedule> { new Schedule { ScheduleId = "S001", TenantId = "T001" } });
        var result = _controller.GetSchedulesForTenant("T001");
        Assert.IsType<OkObjectResult>(result.Result);
    }

    [Fact]
    public void CreateSchedule_ReturnsBadRequest_WhenScheduleIsNull()
    {
        var result = _controller.CreateSchedule(null!);
        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public void CreateSchedule_ReturnsBadRequest_WhenStatusIsNotAllowed()
    {
        var schedule = new Schedule { ScheduleId = "S011", TenantId = "T001", ChoreId = "C001", Status = "Done" };
        var result = _controller.CreateSchedule(schedule);
        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public void CreateSchedule_ReturnsOk_WhenInsertSucceeds()
    {
        var schedule = new Schedule { ScheduleId = "S011", TenantId = "T001", ChoreId = "C001", Status = "Pending" };
        _repoMock.Setup(r => r.InsertSchedule(schedule)).Returns("S039");
        var result = _controller.CreateSchedule(schedule);
        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal("S039", ((Schedule)ok.Value!).ScheduleId);
    }

    [Fact]
    public void CreateSchedule_ReturnsBadRequest_WhenRoommateAndChoreAreInDifferentHouseholds()
    {
        var schedule = new Schedule { ScheduleId = "S011", TenantId = "T001", ChoreId = "C007", Status = "Pending" };
        var result = _controller.CreateSchedule(schedule);
        Assert.IsType<BadRequestObjectResult>(result);
        // Nothing may be saved
        _repoMock.Verify(r => r.InsertSchedule(It.IsAny<Schedule>()), Times.Never);
    }

    [Fact]
    public void UpdateSchedule_ReturnsBadRequest_WhenRoommateAndChoreAreInDifferentHouseholds()
    {
        _repoMock.Setup(r => r.GetScheduleById("S001")).Returns(new Schedule { ScheduleId = "S001" });
        var schedule = new Schedule { ScheduleId = "S001", TenantId = "T001", ChoreId = "C007", Status = "Pending" };
        var result = _controller.UpdateSchedule(schedule);
        Assert.IsType<BadRequestObjectResult>(result);
        _repoMock.Verify(r => r.UpdateSchedule(It.IsAny<Schedule>()), Times.Never);
    }

    [Fact]
    public void UpdateSchedule_ReturnsBadRequest_WhenStatusIsNotAllowed()
    {
        _repoMock.Setup(r => r.GetScheduleById("S001")).Returns(new Schedule { ScheduleId = "S001" });
        var schedule = new Schedule { ScheduleId = "S001", TenantId = "T001", ChoreId = "C001", Status = "Done" };
        var result = _controller.UpdateSchedule(schedule);
        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public void UpdateSchedule_ReturnsNotFound_WhenScheduleDoesNotExist()
    {
        _repoMock.Setup(r => r.GetScheduleById("S001")).Returns((Schedule?)null);
        var result = _controller.UpdateSchedule(new Schedule { ScheduleId = "S001" });
        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public void MarkAsCompleted_ReturnsOk_WhenScheduleExists()
    {
        _repoMock.Setup(r => r.GetScheduleById("S001")).Returns(new Schedule { ScheduleId = "S001" });
        _repoMock.Setup(r => r.SetStatus("S001", "Completed")).Returns(true);
        var result = _controller.MarkAsCompleted("S001");
        Assert.IsType<OkResult>(result);
        // The controller must set exactly the status "Completed"
        _repoMock.Verify(r => r.SetStatus("S001", "Completed"), Times.Once);
    }

    [Fact]
    public void MarkAsCompleted_ReturnsNotFound_WhenScheduleDoesNotExist()
    {
        _repoMock.Setup(r => r.GetScheduleById("S001")).Returns((Schedule?)null);
        var result = _controller.MarkAsCompleted("S001");
        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public void DeleteSchedule_ReturnsNoContent_WhenDeleteSucceeds()
    {
        _repoMock.Setup(r => r.GetScheduleById("S001")).Returns(new Schedule { ScheduleId = "S001" });
        _repoMock.Setup(r => r.DeleteSchedule("S001")).Returns(true);
        var result = _controller.DeleteSchedule("S001");
        Assert.IsType<NoContentResult>(result);
    }
}
