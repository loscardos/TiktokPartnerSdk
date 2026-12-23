using System.Net;
using Loscardos.TikTokPartnerSdk.Abstractions.Errors;

namespace Loscardos.TikTokPartnerSdk.Core.Http;

public static class TikTokErrorClassifier
{
    public static TikTokErrorCategory Classify(long code, string? message)
    {
        var text = message ?? string.Empty;
        if (text.Contains("token", StringComparison.OrdinalIgnoreCase))
        {
            return TikTokErrorCategory.Authentication;
        }

        if (text.Contains("permission", StringComparison.OrdinalIgnoreCase)
            || text.Contains("scope", StringComparison.OrdinalIgnoreCase)
            || text.Contains("forbidden", StringComparison.OrdinalIgnoreCase)
            || text.Contains("unauthorized", StringComparison.OrdinalIgnoreCase))
        {
            return TikTokErrorCategory.Authorization;
        }

        if (text.Contains("sign", StringComparison.OrdinalIgnoreCase))
        {
            return TikTokErrorCategory.Signature;
        }

        if (text.Contains("rate", StringComparison.OrdinalIgnoreCase) || code == 429)
        {
            return TikTokErrorCategory.RateLimit;
        }

        if (code >= 500000
            || text.Contains("internal", StringComparison.OrdinalIgnoreCase)
            || text.Contains("system error", StringComparison.OrdinalIgnoreCase)
            || text.Contains("timeout", StringComparison.OrdinalIgnoreCase)
            || text.Contains("unavailable", StringComparison.OrdinalIgnoreCase)
            || text.Contains("busy", StringComparison.OrdinalIgnoreCase)
            || text.Contains("try again", StringComparison.OrdinalIgnoreCase))
        {
            return TikTokErrorCategory.Transient;
        }

        if (code != 0)
        {
            return TikTokErrorCategory.Validation;
        }

        return TikTokErrorCategory.Unknown;
    }

    public static TikTokErrorCategory Classify(HttpStatusCode statusCode)
    {
        return statusCode switch
        {
            HttpStatusCode.Unauthorized => TikTokErrorCategory.Authentication,
            HttpStatusCode.Forbidden => TikTokErrorCategory.Authorization,
            HttpStatusCode.RequestTimeout => TikTokErrorCategory.Transient,
            HttpStatusCode.TooManyRequests => TikTokErrorCategory.RateLimit,
            >= HttpStatusCode.InternalServerError => TikTokErrorCategory.Transient,
            >= HttpStatusCode.BadRequest => TikTokErrorCategory.Validation,
            _ => TikTokErrorCategory.Unknown
        };
    }
}
