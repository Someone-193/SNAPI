namespace SNAPI.EventHandlers
{
    using Exiled.API.Features;

    /// <summary>
    /// An EventHandler.
    /// </summary>
    public class WaitingForPlayers
    {
        /// <summary>
        /// Called when WaitingForPlayers.
        /// </summary>
        public static void OnWaitingForPlayers()
        {
            if (!Server.Host.GameObject.GetComponent<TimeHandler>())
                Server.Host.GameObject.AddComponent<TimeHandler>();
        }
    }
}