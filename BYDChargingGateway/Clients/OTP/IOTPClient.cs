using BYDChargingGateway.Clients.OTP.Models;
using Refit;

namespace BYDChargingGateway.Clients.OTP;


public interface IOTPClient
{
    [Post("/api/otp/send")]
    Task<OtpMessageResponse> SendAsync(
        [Body] OtpSendRequest request,
        CancellationToken cancellationToken = default);

    [Post("/api/otp/verify")]
    Task<OtpMessageResponse> VerifyAsync(
        [Body] OtpVerifyRequest request,
        CancellationToken cancellationToken = default);
}
