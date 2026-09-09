using FluentValidation.TestHelper;
using PresetShare.Api.Application.Devices.DTO;
using PresetShare.Api.Application.Devices.Validation.SaveRequestValidation;
using PresetShare.Api.Tests.TestData.Devices;

namespace PresetShare.Api.Tests.Application.Devices.Validation
{
    public class DeviceSaveRequestValidatorTests
    {
        private readonly DeviceSaveRequestValidator _validator;

        public DeviceSaveRequestValidatorTests()
        {
            _validator = new DeviceSaveRequestValidator();
        }

        [Fact]
        public void Validate_WhenDeviceTypeIsInvalid_ShouldHaveValidationError()
        {
            var deviceInvalidType = DeviceSaveRequestTestData.CreateDeviceSaveRequestEmptyParameters(type: "UnknowType");

            var validatonResult = _validator.TestValidate(deviceInvalidType);

            validatonResult.ShouldHaveValidationErrorFor(d => d.Type);
        }

        [Fact]
        public void Validate_WhenParameterKeysAreDuplicated_ShouldHaveValidationError()
        {
            var deviceDuplicatedKeys = DeviceSaveRequestTestData.CreateDeviceSaveRequestEmptyParameters() with
            {
                Parameters = [
                    new NumberParameterSaveRequest(
                        Key: "level",
                        Name: "Level",
                        MinValue: 0,
                        MaxValue: 10,
                        DefaultValue: 5,
                        Step: 0.1,
                        Unit: "None"
                        ),

                    new NumberParameterSaveRequest(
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
            var validDevice = DeviceSaveRequestTestData.CreateValidDeviceSaveRequest();

            var testValidateResult = _validator.TestValidate(validDevice);

            testValidateResult.ShouldNotHaveAnyValidationErrors();

        }

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("     ")]
        [InlineData(null)]
        public void Validate_IfBrandEmpty_BrandValidationError(string brand)
        {
            var deviceWithInvalidBrand = DeviceSaveRequestTestData.CreateValidDeviceSaveRequest() with
            {
                Brand = brand
            };

            var validationResult = _validator.TestValidate(deviceWithInvalidBrand);

            validationResult.ShouldHaveValidationErrorFor(device => device.Brand);

        }

        [Fact]
        public void Validate_IfParametersContainsNullElement_ParametersValidationError()
        {
            var deviceWithInvalidParameters = DeviceSaveRequestTestData.CreateDeviceSaveRequestEmptyParameters() with
            {
                Parameters =
                [
                    new NumberParameterSaveRequest(
                    Key: "level",
                    Name: "Level",
                    MinValue: 0,
                    MaxValue: 10,
                    DefaultValue: 5,
                    Step: 0.1,
                    Unit: "None"),

                    null,

                    new NumberParameterSaveRequest(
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
            var deviceWithInvalidParameters = DeviceSaveRequestTestData.CreateDeviceSaveRequestEmptyParameters() with
            {
                Parameters =
                [
                    new NumberParameterSaveRequest(
                    Key: "level",
                    Name: "Level",
                    MinValue: 0,
                    MaxValue: 10,
                    DefaultValue: 5,
                    Step: 0.1,
                    Unit: "None"),

                    null,

                    new NumberParameterSaveRequest(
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
            var deviceWithInvalidParameters = DeviceSaveRequestTestData.CreateDeviceSaveRequestEmptyParameters() with
            {
                Parameters =
                [
                    new NumberParameterSaveRequest(
                    Key: "level",
                    Name: "Level",
                    MinValue: 0,
                    MaxValue: 10,
                    DefaultValue: 5,
                    Step: 0.1,
                    Unit: "Invalid"),

                    new NumberParameterSaveRequest(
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
            var deviceWithInvalidFormFactor = DeviceSaveRequestTestData.CreateDeviceSaveRequestEmptyParameters(formFactor: invalidFormFactor);

            var testResult = _validator.TestValidate(deviceWithInvalidFormFactor);

            testResult.ShouldHaveValidationErrorFor(d => d.FormFactor);
        }
    }
}
