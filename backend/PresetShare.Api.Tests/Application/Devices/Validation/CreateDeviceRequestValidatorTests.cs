using FluentValidation.TestHelper;
using PresetShare.Api.Application.Devices.DTO;
using PresetShare.Api.Application.Devices.Validation.CreateRequestValidation;
using PresetShare.Api.Tests.TestData.Devices;

namespace PresetShare.Api.Tests.Application.Devices.Validation
{
    public class CreateDeviceRequestValidatorTests
    {
        private readonly DeviceCreateRequestValidator _validator;

        public CreateDeviceRequestValidatorTests()
        {
            _validator = new DeviceCreateRequestValidator();
        }

        [Fact]
        public void Validate_WhenDeviceTypeIsInvalid_ShouldHaveValidationError()
        {
            var deviceInvalidType = DeviceRequestTestData.CreateDeviceRequestEmptyParameters(type: "UnknowType");

            var validatonResult = _validator.TestValidate(deviceInvalidType);

            validatonResult.ShouldHaveValidationErrorFor(d => d.Type);
        }

        [Fact]
        public void Validate_WhenParameterKeysAreDuplicated_ShouldHaveValidationError()
        {
            var deviceDuplicatedKeys = DeviceRequestTestData.CreateDeviceRequestEmptyParameters() with
            {
                Parameters = [
                    new NumberParameterCreateRequest(
                        Key: "level",
                        Name: "Level",
                        MinValue: 0,
                        MaxValue: 10,
                        DefaultValue: 5,
                        Step: 0.1,
                        Unit: "None"
                        ),

                    new NumberParameterCreateRequest(
                        Key: "level",
                        Name: "Level",
                        MinValue: 0,
                        MaxValue: 20,
                        DefaultValue: 5,
                        Step: 0.1,
                        Unit: "None"
                        )
                ]
            };

            var validationResult = _validator.TestValidate(deviceDuplicatedKeys);

            validationResult
                .ShouldHaveValidationErrorFor(d => d.Parameters)
                .WithErrorMessage("'Parameters' must contain distinct 'Keys'.");
        }

        [Fact]
        public void Validate_IfValidDevice_NoValidationErrors()
        {
            // Arrange
            var validDevice = DeviceRequestTestData.CreateValidDeviceCreateRequest();

            // Act
            var testValidateResult = _validator.TestValidate(validDevice);

            // Assert
            testValidateResult.ShouldNotHaveAnyValidationErrors();

        }

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("     ")]
        [InlineData(null)]
        public void Validate_IfBrandEmpty_BrandValidationError(string brand)
        {
            // Arrange
            var deviceWithInvalidBrand = DeviceRequestTestData.CreateValidDeviceCreateRequest() with
            {
                Brand = brand
            };

            // Act
            var validationResult = _validator.TestValidate(deviceWithInvalidBrand);

            // Assert
            validationResult.ShouldHaveValidationErrorFor(device => device.Brand);

        }

        [Fact]
        public void Validate_IfParametersContainsNullElement_ParametersValidationError()
        {
            var deviceWithInvalidParameters = DeviceRequestTestData.CreateDeviceRequestEmptyParameters() with
            {
                Parameters =
                [
                    new NumberParameterCreateRequest(
                    Key: "level",
                    Name: "Level",
                    MinValue: 0,
                    MaxValue: 10,
                    DefaultValue: 5,
                    Step: 0.1,
                    Unit: "None"),

                    null,

                    new NumberParameterCreateRequest(
                        Key: "tone",
                        Name: "Tone",
                        MinValue: 0,
                        MaxValue: 10,
                        DefaultValue: 5,
                        Step: 0.1,
                        Unit: "None"),

                ]
            };

            var validationResult = _validator.TestValidate(deviceWithInvalidParameters);

            validationResult.ShouldHaveValidationErrorFor(device => device.Parameters);
        }

        [Fact]
        public void Validate_IfParametersContainsNullElement_ParametersValidationErrorContainsCorrectPath()
        {
            var deviceWithInvalidParameters = DeviceRequestTestData.CreateDeviceRequestEmptyParameters() with
            {
                Parameters =
                [
                    new NumberParameterCreateRequest(
                    Key: "level",
                    Name: "Level",
                    MinValue: 0,
                    MaxValue: 10,
                    DefaultValue: 5,
                    Step: 0.1,
                    Unit: "None"),

                    null,

                    new NumberParameterCreateRequest(
                        Key: "tone",
                        Name: "Tone",
                        MinValue: 0,
                        MaxValue: 10,
                        DefaultValue: 5,
                        Step: 0.1,
                        Unit: "None"),

                ]
            };

            var validationResult = _validator.TestValidate(deviceWithInvalidParameters);

            validationResult.ShouldHaveValidationErrorFor("Parameters[1]");
        }

        [Fact]
        public void Validate_IfParametersContainsInvalidNumberParameterUnit_ParametersValidationErrorContainsCorrectPath()
        {
            var deviceWithInvalidParameters = DeviceRequestTestData.CreateDeviceRequestEmptyParameters() with
            {
                Parameters =
                [
                    new NumberParameterCreateRequest(
                    Key: "level",
                    Name: "Level",
                    MinValue: 0,
                    MaxValue: 10,
                    DefaultValue: 5,
                    Step: 0.1,
                    Unit: "Invalid"),

                    new NumberParameterCreateRequest(
                        Key: "tone",
                        Name: "Tone",
                        MinValue: 0,
                        MaxValue: 10,
                        DefaultValue: 5,
                        Step: 0.1,
                        Unit: "None"),

                ]
            };

            var validationResult = _validator.TestValidate(deviceWithInvalidParameters);

            validationResult.ShouldHaveValidationErrorFor("Parameters[0].Unit");
        }

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("     ")]
        [InlineData("InvalidFormFactor")]
        [InlineData(null)]
        public void Validate_IfFormFactorIsInvalid_FormFactorEnumValidationError(string invalidFormFactor)
        {
            var deviceWithInvalidFormFactor = DeviceRequestTestData.CreateDeviceRequestEmptyParameters(formFactor: invalidFormFactor);

            var testResult = _validator.TestValidate(deviceWithInvalidFormFactor);

            testResult.ShouldHaveValidationErrorFor(d => d.FormFactor);
        }
    }
}
