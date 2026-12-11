using System.Diagnostics.CodeAnalysis;

namespace RPGFramework
{
    /// <summary>
    /// Generally helpful methods
    /// </summary>
    internal class Utility
    {
        /// <summary>
        /// Check if player has permission to execute a command.
        /// For now, this means you have to have a role equal to or higher than the required role.
        /// This does not send a message to the player. If you want that, see RequireRole.
        /// </summary>
        /// <param name="player"></param>
        /// <param name="role"></param>
        /// <returns></returns>
        public static bool CheckPermission(Player player, PlayerRole role)
        {
            return player.PlayerRole >= role;
        }

        /// <summary>
        /// Creates a deep copy of the specified object by serializing and deserializing it using JSON.
        /// </summary>
        /// <remarks>NOTE: If you are cloning something with a unique id, the id of the cloned object
        /// will need up be updated.</remarks>
        /// <typeparam name="T">The type of the object to clone. Must be serializable by System.Text.Json.</typeparam>
        /// <param name="obj">The object to clone.</param>
        /// <returns>A deep copy of the specified object, or null if <paramref name="obj"/> is null.</returns>
        public static T? Clone<T>(T obj)
        {
            var serialized = System.Text.Json.JsonSerializer.Serialize(obj);
            return System.Text.Json.JsonSerializer.Deserialize<T>(serialized);
        }

        /// <summary>
        /// This calls check permission but sends and error message to the player if they
        /// have insufficient privileges.
        /// </summary>
        /// <param name="player"></param>
        /// <param name="role"></param>
        /// <returns></returns>
        public static bool RequireRole(Player player, PlayerRole role)
        {
            if (CheckPermission(player, role))
                return true;

            player.WriteLine("You do not have permission to use this command.");
            return false;
        }

        /// <summary>
        /// Returns true if the character is a player with the specific role. 
        /// If character is a player with insufficient privilege a message is sent.
        /// The character cast as player is return via out.
        /// </summary>
        /// <param name="character"></param>
        /// <param name="role"></param>
        /// <param name="player"></param>
        /// <returns></returns>
        public static bool TryGetPlayerWithRole(Character character, PlayerRole role,
            [NotNullWhen(true)] out Player? player)
        {
            player = character as Player;
            return player != null && RequireRole(player, role);
        }



    }
}
