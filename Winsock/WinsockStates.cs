
namespace Winsock
{
    /// <summary>
/// Enumeration containing the various Winsock states.
/// </summary>
    public enum WinsockStates
    {
        /// <summary>
    /// The Winsock is closed.
    /// </summary>
        Closed = 0,
        /// <summary>
    /// The Winsock is listening (TCP for connections, UDP for data).
    /// </summary>
        Listening = 1,
        /// <summary>
    /// The Winsock is attempting the resolve the remote host.
    /// </summary>
        ResolvingHost = 2,
        /// <summary>
    /// The remote host has been resolved to IP address.
    /// </summary>
        HostResolved = 3,
        /// <summary>
    /// The Winsock is attempting to connect to the remote host.
    /// </summary>
        Connecting = 4,
        /// <summary>
    /// The Winsock is connected to a remote source (client or server).
    /// </summary>
        Connected = 5,
        /// <summary>
    /// The Winsock is attempting to close the connection.
    /// </summary>
        Closing = 6
    }
}