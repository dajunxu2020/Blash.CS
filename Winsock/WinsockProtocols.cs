
namespace Winsock
{
    /// <summary>
/// Enumeration containing the various supported network protocols.
/// </summary>
    public enum WinsockProtocols
    {
        /// <summary>
    /// The Winsock should use the connection-based TCP protocol.
    /// </summary>
        Tcp = 0,
        /// <summary>
    /// The Winsock should use the connectionless-based UDP protocol.
    /// </summary>
        Udp = 1
    }
}