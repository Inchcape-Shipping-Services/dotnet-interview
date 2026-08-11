using Microsoft.AspNetCore.Mvc;
using Moq;
using TodoApi.Controllers;
using TodoApi.DTOs;
using TodoApi.Interfaces;
using Xunit;

namespace TodoApi.Tests
{
    public class UnitTest1
    {
        private readonly Mock<ITodoService> _serviceMock;
        private readonly TodoController _controller;

        public UnitTest1()
        {
            // Arrange - create mock service
            _serviceMock = new Mock<ITodoService>();

            // Inject mocked service into controller
            _controller = new TodoController(_serviceMock.Object);
        }

        // ============================================================
        // TEST 1: GET ALL
        // ============================================================

        [Fact]
        public async Task GetAll_ShouldReturnOk()
        {
            // Arrange
            var todos = new List<TodoResponse>
            {
                new TodoResponse
                {
                    Id = 1,
                    Title = "Todo 1",
                    IsCompleted = false
                },
                new TodoResponse
                {
                    Id = 2,
                    Title = "Todo 2",
                    IsCompleted = true
                }
            };

            _serviceMock
                .Setup(x => x.GetAllAsync())
                .ReturnsAsync(todos);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);

            var returnedTodos =
                Assert.IsAssignableFrom<IEnumerable<TodoResponse>>(
                    okResult.Value);

            Assert.Equal(2, returnedTodos.Count());

            Assert.Equal(1, returnedTodos.ElementAt(0).Id);
            Assert.Equal("Todo 1", returnedTodos.ElementAt(0).Title);
            Assert.False(returnedTodos.ElementAt(0).IsCompleted);

            Assert.Equal(2, returnedTodos.ElementAt(1).Id);
            Assert.Equal("Todo 2", returnedTodos.ElementAt(1).Title);
            Assert.True(returnedTodos.ElementAt(1).IsCompleted);

            // Verify service was called exactly once
            _serviceMock.Verify(
                x => x.GetAllAsync(),
                Times.Once);
        }


        // ============================================================
        // TEST 2: GET BY ID
        // ============================================================

        [Fact]
        public async Task GetById_ShouldReturnOk()
        {
            // Arrange
            var todo = new TodoResponse
            {
                Id = 1,
                Title = "Test Todo",
                IsCompleted = false
            };

            _serviceMock
                .Setup(x => x.GetByIdAsync(1))
                .ReturnsAsync(todo);

            // Act
            var result = await _controller.GetById(1);

            // Assert
            var okResult =
                Assert.IsType<OkObjectResult>(result.Result);

            var returnedTodo =
                Assert.IsType<TodoResponse>(okResult.Value);

            Assert.Equal(1, returnedTodo.Id);
            Assert.Equal("Test Todo", returnedTodo.Title);
            Assert.False(returnedTodo.IsCompleted);

            // Verify service was called
            _serviceMock.Verify(
                x => x.GetByIdAsync(1),
                Times.Once);
        }


        // ============================================================
        // TEST 3: CREATE
        // ============================================================

        [Fact]
        public async Task Create_ShouldReturnCreatedAtAction()
        {
            // Arrange
            var request = new CreateTodoRequest
            {
                Title = "New Todo",
                //IsCompleted = false
            };

            var response = new TodoResponse
            {
                Id = 1,
                Title = "New Todo",
                IsCompleted = false
            };

            _serviceMock
                .Setup(x => x.CreateAsync(request))
                .ReturnsAsync(response);

            // Act
            var result = await _controller.Create(request);

            // Assert
            var createdResult =
                Assert.IsType<CreatedAtActionResult>(
                    result.Result);

            Assert.Equal(
                nameof(TodoController.GetById),
                createdResult.ActionName);

            var returnedTodo =
                Assert.IsType<TodoResponse>(
                    createdResult.Value);

            Assert.Equal(1, returnedTodo.Id);
            Assert.Equal("New Todo", returnedTodo.Title);
            Assert.False(returnedTodo.IsCompleted);

            // Verify service was called
            _serviceMock.Verify(
                x => x.CreateAsync(request),
                Times.Once);
        }


        // ============================================================
        // TEST 4: UPDATE
        // ============================================================

        [Fact]
        public async Task Update_ShouldReturnOk()
        {
            // Arrange
            var request = new UpdateTodoRequest
            {
                Title = "Updated Todo",
                IsCompleted = true
            };

            var response = new TodoResponse
            {
                Id = 1,
                Title = "Updated Todo",
                IsCompleted = true
            };

            _serviceMock
                .Setup(x => x.UpdateAsync(1, request))
                .ReturnsAsync(response);

            // Act
            var result =
                await _controller.Update(1, request);

            // Assert
            var okResult =
                Assert.IsType<OkObjectResult>(
                    result.Result);

            var returnedTodo =
                Assert.IsType<TodoResponse>(
                    okResult.Value);

            Assert.Equal(1, returnedTodo.Id);
            Assert.Equal("Updated Todo", returnedTodo.Title);
            Assert.True(returnedTodo.IsCompleted);

            // Verify service was called
            _serviceMock.Verify(
                x => x.UpdateAsync(1, request),
                Times.Once);
        }


        // ============================================================
        // TEST 5: DELETE
        // ============================================================

        [Fact]
        public async Task Delete_ShouldReturnNoContent()
        {
            // Arrange
            _serviceMock
                .Setup(x => x.DeleteAsync(1))
                .Returns(Task.CompletedTask);

            // Act
            var result =
                await _controller.Delete(1);

            // Assert
            Assert.IsType<NoContentResult>(result);

            // Verify service was called
            _serviceMock.Verify(
                x => x.DeleteAsync(1),
                Times.Once);
        }
    }
}