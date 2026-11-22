using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Moq;
using RoomieApp.API.Controllers;
using RoomieApp.Model.Entities;
using RoomieApp.Model.Repositories;

// Unit tests for ChoreController (Lecture 9, slides 28-37).
// The repository is mocked (faked) with Moq, so the tests never touch the database.
// Each test follows Arrange (set up) -> Act (call the method) -> Assert (check the result).
public class ChoreControllerTests
{
    private readonly Mock<ChoreRepository> _repoMock;
    private readonly ChoreController _controller;

    public ChoreControllerTests()
    {
        // ChoreRepository needs a connection string in its constructor (BaseRepository),
        // so we give it a fake one. It is never used, because every method is mocked.
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:RoomieDb"] = "Host=fake"
            })
            .Build();

        _repoMock = new Mock<ChoreRepository>(config);
        _controller = new ChoreController(_repoMock.Object);
    }

    // ---------- GET ----------

    [Fact]
    public void GetChore_ReturnsOk_WhenChoreExists()
    {
        // Arrange
        var chore = new Chore { ChoreId = "C001", Description = "Wash dishes", RoomName = "Kitchen", Frequency = "Daily", Points = 2 };
        _repoMock.Setup(r => r.GetChoreById("C001")).Returns(chore);

        // Act
        var result = _controller.GetChore("C001");

        // Assert
        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(chore, ok.Value);
    }

    [Fact]
    public void GetChore_ReturnsNotFound_WhenChoreDoesNotExist()
    {
        _repoMock.Setup(r => r.GetChoreById("C999")).Returns((Chore?)null);

        var result = _controller.GetChore("C999");

        Assert.IsType<NotFoundObjectResult>(result.Result);
    }

    [Fact]
    public void GetChores_ReturnsOk_WithListOfChores()
    {
        var chores = new List<Chore> { new Chore { ChoreId = "C001" }, new Chore { ChoreId = "C002" } };
        _repoMock.Setup(r => r.GetChores()).Returns(chores);

        var result = _controller.GetChores();

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(2, ((IEnumerable<Chore>)ok.Value!).Count());
    }

    // ---------- POST / PUT ----------

    [Fact]
    public void Post_ReturnsOk_WhenInsertSucceeds()
    {
        var chore = new Chore { ChoreId = "C007", Description = "Water plants", RoomName = "Living Room", Frequency = "Weekly", Points = 1 };
        _repoMock.Setup(r => r.InsertChore(chore)).Returns(true);

        var result = _controller.Post(chore);

        Assert.IsType<OkResult>(result);
        _repoMock.Verify(r => r.InsertChore(chore), Times.Once);   // the repository was really called
    }

    [Fact]
    public void Put_ReturnsNotFound_WhenChoreDoesNotExist()
    {
        var chore = new Chore { ChoreId = "C999" };
        _repoMock.Setup(r => r.UpdateChore(chore)).Returns(false);

        var result = _controller.Put(chore);

        Assert.IsType<NotFoundObjectResult>(result);
    }

    // ---------- DELETE ----------

    [Fact]
    public void Delete_ReturnsOk_WhenDeleteSucceeds()
    {
        _repoMock.Setup(r => r.DeleteChore("C001")).Returns(true);

        var result = _controller.Delete("C001");

        Assert.IsType<OkResult>(result);
    }

    [Fact]
    public void Delete_ReturnsNotFound_WhenChoreDoesNotExist()
    {
        _repoMock.Setup(r => r.DeleteChore("C999")).Returns(false);

        var result = _controller.Delete("C999");

        Assert.IsType<NotFoundObjectResult>(result);
    }

    // ---------- Validation (the data annotations on Chore) ----------

    // [Theory] runs the same test once for each [InlineData] line
    [Theory]
    [InlineData(0, false)]
    [InlineData(1, true)]
    [InlineData(10, true)]
    [InlineData(11, false)]
    public void Chore_Points_MustBeBetween1And10(int points, bool expectedValid)
    {
        var chore = new Chore { ChoreId = "C001", Description = "Wash dishes", RoomName = "Kitchen", Frequency = "Daily", Points = points };

        bool isValid = Validator.TryValidateObject(chore, new ValidationContext(chore), new List<ValidationResult>(), validateAllProperties: true);

        Assert.Equal(expectedValid, isValid);
    }
}
