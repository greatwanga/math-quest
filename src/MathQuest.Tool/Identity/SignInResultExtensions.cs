using MathQuest.Domain.Enums;
using Microsoft.AspNetCore.Identity;

namespace MathQuest.Tool.Identity;

internal static class SignInResultExtensions
{
    public static LoginFailureReason ToFailureReason(this SignInResult r)
    {
        if (r.Succeeded) return LoginFailureReason.Success;
        if (r.IsLockedOut) return LoginFailureReason.UserLockedOut;
        if (r.IsNotAllowed) return LoginFailureReason.EmailNotConfirmed;
        if (r.RequiresTwoFactor) return LoginFailureReason.TwoFactorRequired;
        return LoginFailureReason.InvalidPassword;
    }
}