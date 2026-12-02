using Xunit;
using Moq;
using RoomieApp.API.Controllers;
using RoomieApp.Model.Entities;
using RoomieApp.Model.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;

// Unit tests for ChoreController, in the same style as StudentControllerTests (Lecture 9, slides 28-37).
// The repository is mocked with Moq, so the tests never touch the database.
public class ChoreControllerTests
{
    private readonly Mock<ChoreRepository> _repoMock;
    private readonly ChoreController _controller;

    public ChoreControllerTests()
    {
        // The course uses new Mock<StudentRepository>(null). Our BaseRepository needs a connection
        // string in its constructor, so we give it a fake one. It is never used: every method is mocked.
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["ConnectionStrings:RoomieDb"] = "Host=fake" })
            .Build();
        _repoMock = new Mock<ChoreRepository>(config);
        _controller = new ChoreController(_repoMock.Object);
    }

    [Fact]
    public void GetChore_ReturnsOk_WhenChoreExists()
    {
        var chore = new Chore { ChoreId = "C001", Description = "Wash dishes" };
        _repoMock.Setup(r => r.GetChoreById("C001")).Returns(chore);
        var result = _controller.GetChore("C001");
        Assert.IsType<OkObjectResult>(result.Result);
    }

    [Fact]
    public void GetChore_ReturnsNotFound_WhenChoreDoesNotExist()
    {
        _repoMock.Setup(r => r.GetChoreById("C001")).Returns((Chore?)null);
        var result = _controller.GetChore("C001");
        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public void GetChores_ReturnsOk_WithListOfChores()
    {
        var chores = new List<Chore> { new Chore { ChoreId = "C001" }, new Chore { ChoreId = "C002" } };
        _repoMock.Setup(r => r.GetChores()).Returns(chores);
        var result = _controller.GetChores();
        Assert.IsType<OkObjectResult>(result.Result);
    }

    [Fact]
    public void CreateChore_ReturnsBadRequest_WhenChoreIsNull()
    {
        var result = _controller.CreateChore(null!);
        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public void CreateChore_ReturnsBadRequest_WhenPointsAreOutOfRange()
    {
        var chore = new Chore { ChoreId = "C007", Frequency = "Weekly", Points = 6 };
        var result = _controller.CreateChore(chore);
        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public void CreateChore_ReturnsOk_WhenInsertSucceeds()
    {
        var chore = new Chore { ChoreId = "C007", Frequency = "Weekly", Points = 3, HouseholdId = "H001" };
        _repoMock.Setup(r => r.InsertChore(chore)).Returns("C011");
        var result = _controller.CreateChore(chore);
        // The new id from the database is sent back to the caller
        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal("C011", ((Chore)ok.Value!).ChoreId);
    }

    [Fact]
    public void UpdateChore_ReturnsNotFound_WhenChoreDoesNotExist()
    {
        var chore = new Chore { ChoreId = "C001", Frequency = "Daily", Points = 2, HouseholdId = "H001" };
        _repoMock.Setup(r => r.GetChoreById("C001")).Returns((Chore?)null);
        var result = _controller.UpdateChore(chore);
        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public void UpdateChore_ReturnsBadRequest_WhenFrequencyIsNotAllowed()
    {
        var chore = new Chore { ChoreId = "C001", Frequency = "Sometimes", Points = 2, HouseholdId = "H001" };
        var result = _controller.UpdateChore(chore);
        Assert.IsType<BadRequestObjectResult>(result);
        _repoMock.Verify(r => r.UpdateChore(It.IsAny<Chore>()), Times.Never);
    }

    [Fact]
    public void DeleteChore_ReturnsNoContent_WhenDeleteSucceeds()
    {
        var chore = new Chore { ChoreId = "C001" };
        _repoMock.Setup(r => r.GetChoreById("C001")).Returns(chore);
        _repoMock.Setup(r => r.DeleteChore("C001")).Returns(true);
        var result = _controller.DeleteChore("C001");
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public void DeleteChore_ReturnsNotFound_WhenChoreDoesNotExist()
    {
        _repoMock.Setup(r => r.GetChoreById("C001")).Returns((Chore?)null);
        var result = _controller.DeleteChore("C001");
        Assert.IsType<NotFoundObjectResult>(result);
    }
}
