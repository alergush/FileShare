using System.Net;
using System.Security.Cryptography;
using System.Text;

using FileShare.Application.Abstractions;

using Microsoft.Extensions.Options;

namespace FileShare.Infrastructure.Security;

public sealed class IpHasher(IOptions<IpHasherOptions> options) : IIpHasher
{
    private readonly byte[] _key = Encoding.UTF8.GetBytes(options.Value.Key);

    public string Hash(IPAddress ipAddress)
    {
        var normalized = ipAddress.IsIPv4MappedToIPv6 ? ipAddress.MapToIPv4() : ipAddress;

        var hash = HMACSHA256.HashData(_key, Encoding.UTF8.GetBytes(normalized.ToString()));

        return Convert.ToHexStringLower(hash);
    }
}
