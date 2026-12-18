using System.Net;

namespace FileShare.Application.Abstractions;

public interface IIpHasher
{
    string Hash(IPAddress ipAddress);
}
