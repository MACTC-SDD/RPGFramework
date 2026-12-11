namespace RPGFramework
{
    internal class CombatCommands
    {
        public static List<ICommand> GetAllCommands()
        {
            return
            [
                new TestCombatCommand(),
                // Add more test commands here as needed
            ];
        }
    }

    // To add a command, create a new ICommand class for it like the example below,
    // then add it to the list in GetAllCommands
    //   MAKE SURE you are adding your command and editing GetAllCommands in the correct file!

    #region TestCombatCommand Class
    /// <summary>
    /// You can use this as a template for creating new commands.
    /// Feel free to copy/paste and modify class name, Name, Aliases, and Execute as needed.
    /// </summary>
    internal class TestCombatCommand : CommandBase
    {
        // This is the command a player would type to execute this command
        public override string Name => "example";

        // These are the aliases that can also be used to execute this command. This can be empty.
        public override IEnumerable<string> Aliases => [];
        public override string Help => "Usage: example\n" +
            "This is an example command that does nothing significant.";

        // What will happen when the command is executed
        public override bool Execute(Character character, List<string> parameters)
        {
            if (character is not Player player)
                return false;


            player.WriteLine("This is an example command.");

            // If the command failed to run for some reason, return false
            return true;
        }
    }
    #endregion
}
