using Xunit;
using Moq;
using RoomieApp.API.Controllers;
using RoomieApp.Model.Entities;
using RoomieApp.Model.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;

// Unit tests for TenantController, in the same style as ChoreControllerTests (Lecture 9).
// The repository is mocked with Moq, so the tests never touch the database.
public class TenantControllerTests
{
    private readonly Mock<TenantRepository> _repoMock;
    private readonly TenantController _controller;

    public TenantControllerTests()
    {
        // Fake connection string: BaseRepository needs one, but every method is mocked
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["ConnectionStrings:RoomieDb"] = "Host=fake" })
            .Build();
        _repoMock = new Mock<TenantRepository>(config);
        _controller = new TenantController(_repoMock.Object);
    }

    // A valid roommate that passes all the if-checks in the controller
    private static Tenant ValidTenant() =>
        new Tenant { TenantId = "T006", Name = "Emma", Email = "emma@mail.dk", HouseholdId = "H001" };

    [Fact]
    public void GetTenant_ReturnsOk_WhenTenantExists()
    {
        _repoMock.Setup(r => r.GetTenantById("T001")).Returns(new Tenant { TenantId = "T001" });
        var result = _controller.GetTenant("T001");
        Assert.IsType<OkObjectResult>(result.Result);
    }

    [Fact]
    public void GetTenant_ReturnsNotFound_WhenTenantDoesNotExist()
    {
        _repoMock.Setup(r => r.GetTenantById("T001")).Returns((Tenant?)null);
        var result = _controller.GetTenant("T001");
        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public void GetTenants_ReturnsOk_WithListOfTenants()
    {
        _repoMock.Setup(r => r.GetTenants()).Returns(new List<Tenant> { new Tenant { TenantId = "T001" } });
        var result = _controller.GetTenants();
        Assert.IsType<OkObjectResult>(result.Result);
    }

    [Fact]
    public void CreateTenant_ReturnsBadRequest_WhenTenantIsNull()
    {
        var result = _controller.CreateTenant(null!);
        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public void CreateTenant_ReturnsBadRequest_WhenNameIsTooShort()
    {
        var tenant = ValidTenant();
        tenant.Name = "E";
        var result = _controller.CreateTenant(tenant);
        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public void CreateTenant_ReturnsBadRequest_WhenEmailHasNoAt()
    {
        var tenant = ValidTenant();
        tenant.Email = "emma.mail.dk";
        var result = _controller.CreateTenant(tenant);
        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public void CreateTenant_ReturnsBadRequest_WhenHouseholdIsMissing()
    {
        var tenant = ValidTenant();
        tenant.HouseholdId = "";
        var result = _controller.CreateTenant(tenant);
        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public void CreateTenant_ReturnsOk_WhenInsertSucceeds()
    {
        var tenant = ValidTenant();
        _repoMock.Setup(r => r.InsertTenant(tenant)).Returns("T006");
        var result = _controller.CreateTenant(tenant);
        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal("T006", ((Tenant)ok.Value!).TenantId);
    }

    [Fact]
    public void UpdateTenant_ReturnsNotFound_WhenTenantDoesNotExist()
    {
        _repoMock.Setup(r => r.GetTenantById("T006")).Returns((Tenant?)null);
        var result = _controller.UpdateTenant(ValidTenant());
        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public void UpdateTenant_ReturnsBadRequest_WhenNameIsTooShort()
    {
        var tenant = ValidTenant();
        tenant.Name = "A";
        var result = _controller.UpdateTenant(tenant);
        Assert.IsType<BadRequestObjectResult>(result);
        _repoMock.Verify(r => r.UpdateTenant(It.IsAny<Tenant>()), Times.Never);
    }

    [Fact]
    public void UpdateTenant_ReturnsBadRequest_WhenHouseholdIsChanged()
    {
        // Emma lives in H001 in the database, but the request tries to move her to H002
        _repoMock.Setup(r => r.GetTenantById("T006")).Returns(ValidTenant());
        var moved = ValidTenant();
        moved.HouseholdId = "H002";
        var result = _controller.UpdateTenant(moved);
        Assert.IsType<BadRequestObjectResult>(result);
        _repoMock.Verify(r => r.UpdateTenant(It.IsAny<Tenant>()), Times.Never);
    }

    [Fact]
    public void UpdateTenant_ReturnsOk_WhenUpdateSucceeds()
    {
        var tenant = ValidTenant();
        _repoMock.Setup(r => r.GetTenantById("T006")).Returns(tenant);
        _repoMock.Setup(r => r.UpdateTenant(tenant)).Returns(true);
        var result = _controller.UpdateTenant(tenant);
        Assert.IsType<OkResult>(result);
    }

    [Fact]
    public void DeleteTenant_ReturnsNoContent_WhenDeleteSucceeds()
    {
        _repoMock.Setup(r => r.GetTenantById("T001")).Returns(new Tenant { TenantId = "T001" });
        _repoMock.Setup(r => r.DeleteTenant("T001")).Returns(true);
        var result = _controller.DeleteTenant("T001");
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public void DeleteTenant_ReturnsNotFound_WhenTenantDoesNotExist()
    {
        _repoMock.Setup(r => r.GetTenantById("T001")).Returns((Tenant?)null);
        var result = _controller.DeleteTenant("T001");
        Assert.IsType<NotFoundObjectResult>(result);
    }
}
