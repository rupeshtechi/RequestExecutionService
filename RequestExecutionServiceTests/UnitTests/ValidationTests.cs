using RequestExecutionService.Models;
using RequestExecutionService.Validators;

namespace RequestExecutionService.Tests.UnitTests
{
    public class ValidationTests
    {
        private readonly ExecutionRequestValidator _validator = new();

        [Fact]
        public void InvalidExecutorType_ShouldFailValidation()
        {
            // Arrange 
            var req = new ExecutionRequest { ExecutorType = (ExecutorType)999, Method = "GET", Path = "/foo" };

            // Act
            var result = _validator.Validate(req);

            // Assert
            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, e => e.ErrorCode == "ERR_UNSUPPORTED_EXECUTOR");
        }

        [Fact]
        public void MissingMethod_ShouldFailValidation()
        {   
            // Arrange 
            var req = new ExecutionRequest { ExecutorType = ExecutorType.Http, Path = "/foo" };

            // Act
            var result = _validator.Validate(req);

            // Assert
            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, e => e.ErrorCode == "ERR_MISSING_METHOD");
        }

        [Fact]
        public void ValidRequest_ShouldPassValidation()
        {
            // Arrange
            var req = new ExecutionRequest { ExecutorType = ExecutorType.Http, Method = "GET", Path = "/foo" };

            // Act
            var result = _validator.Validate(req);

            // Assert
            Assert.True(result.IsValid);
        }
    }
}
