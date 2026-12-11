
namespace RPGFramework
{
    internal class NavigationCommands
    {
        public static List<ICommand> GetAllCommands()
        {
            return
            [
                new MapCommand(),
                new MoveCommand(),
                // Add more navigation commands here as needed
            ];
        }
    }

    #region MapCommand Class
    /// <summary>
    /// Represents a command that displays the local map to a player character.
    /// </summary>
    /// <remarks>The <see cref="MapCommand"/> is typically invoked by player characters to view their
    /// immediate surroundings. This command is not applicable to non-player characters.</remarks>
    internal class MapCommand : CommandBase
    {
        public override string Name => "map";

        public override IEnumerable<string> Aliases => [];
        public override string Help => "Usage: map\n" +
            "Displays the local map of your surroundings.";

        public override bool Execute(Character character, List<string> parameters)
        {
            if (character is Player p)
            {
                MapRenderer.RenderLocalMap(p, p.MapRadius);
                return true;
            }

            return false;
        }
    }
    #endregion

    #region MoveCommand Class
    /// <summary>
    /// Move a character (player or NPC) in a direction if possible.
    /// </summary>
    internal class MoveCommand : CommandBase
    {
        public override string Name => "move";
        public override IEnumerable<string> Aliases =>
        [
            "n", "north",
            "e", "east",
            "s", "south",
            "w", "west",
            "u", "up",
            "d", "down"      
        ];
        public override string Help => "Usage: move <direction>\n" +
            "Move in the specified direction (north, east, south, west, up, down).\n" +
            "You can also just use the direction or abbreviation (north, n, south, s, etc.)";
        public override bool Execute(Character character, List<string> parameters)
        {
            if (parameters == null || parameters.Count == 0)
            {
                if (character is Player player)
                {
                    player.WriteLine("Usage: move <direction>");
                }
                return false;
            }

            // Get direction from last parameter (in case they used 'move north' or just 'north')
            string directionStr = parameters[^1].ToLower();
            Direction? direction = directionStr switch
            {
                "n" or "north" => Direction.North,
                "e" or "east" => Direction.East,
                "s" or "south" => Direction.South,
                "w" or "west" => Direction.West,
                "u" or "up" => Direction.Up,
                "d" or "down" => Direction.Down,
                _ => null
            };
            if (direction.HasValue)
            {
                Navigation.Move(character, direction.Value);
                return true;
            }
            else if (character is Player player)
            {
                player.WriteLine("Invalid direction. Valid directions are: north, east, south, west, up, down.");
            }
            return false;
        }
    }
    #endregion
}
