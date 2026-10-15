namespace BYDChargingGateway.Clients.OTP.Models;

// Matches OTPService.Application.DTOs.SendOtpRequest
public sealed record OtpSendRequest(string Identifier);

// Matches OTPService.Application.DTOs.VerifyOtpRequest
public sealed record OtpVerifyRequest(string Identifier, string Otp);

// Matches OTPService OtpMessageResponse
public sealed record OtpMessageResponse(string Message);
