using Xunit;
using Moq;
using RoomieApp.API.Controllers;
using RoomieApp.Model.Entities;
using RoomieApp.Model.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;

// Unit tests for the two read-only controllers: HouseholdController and OverviewController.
public class HouseholdAndOverviewControllerTests
{
    private readonly IConfiguration _config = new ConfigurationBuilder()
        .AddInMemoryCollection(new Dictionary<string, string?> { ["ConnectionStrings:RoomieDb"] = "Host=fake" })
        .Build();

    [Fact]
    public void GetHousehold_ReturnsOk_WhenHouseholdExists()
    {
        var repoMock = new Mock<HouseholdRepository>(_config);
        repoMock.Setup(r => r.GetHouseholdById("H001")).Returns(new Household { HouseholdId = "H001" });
        var result = new HouseholdController(repoMock.Object).GetHousehold("H001");
        Assert.IsType<OkObjectResult>(result.Result);
    }

    [Fact]
    public void GetHousehold_ReturnsNotFound_WhenHouseholdDoesNotExist()
    {
        var repoMock = new Mock<HouseholdRepository>(_config);
        repoMock.Setup(r => r.GetHouseholdById("H999")).Returns((Household?)null);
        var result = new HouseholdController(repoMock.Object).GetHousehold("H999");
        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public void GetHouseholds_ReturnsOk_WithListOfHouseholds()
    {
        var repoMock = new Mock<HouseholdRepository>(_config);
        repoMock.Setup(r => r.GetHouseholds()).Returns(new List<Household> { new Household { HouseholdId = "H001" } });
        var result = new HouseholdController(repoMock.Object).GetHouseholds();
        Assert.IsType<OkObjectResult>(result.Result);
    }

    [Fact]
    public void GetAssignments_PassesTheStatusFilterOnToTheRepository()
    {
        var repoMock = new Mock<OverviewRepository>(_config);
        repoMock.Setup(r => r.GetAssignments("Pending")).Returns(new List<ChoreAssignment>());
        var result = new OverviewController(repoMock.Object).GetAssignments("Pending");
        Assert.IsType<OkObjectResult>(result.Result);
        repoMock.Verify(r => r.GetAssignments("Pending"), Times.Once);
    }

    [Fact]
    public void GetSummary_ReturnsOk()
    {
        var repoMock = new Mock<OverviewRepository>(_config);
        repoMock.Setup(r => r.GetSummary()).Returns(new List<TenantSummary>());
        var result = new OverviewController(repoMock.Object).GetSummary();
        Assert.IsType<OkObjectResult>(result.Result);
    }
}
