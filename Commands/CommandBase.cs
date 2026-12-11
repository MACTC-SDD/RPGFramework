namespace RPGFramework
{
    /// <summary>
    /// Base class for all commands. Provides a default ShowHelp that displays
    /// the command's Help text. Override ShowHelp for custom help output.
    /// </summary>
    internal abstract class CommandBase : ICommand
    {
        public abstract string Name { get; }
        public abstract IEnumerable<string> Aliases { get; }
        public abstract string Help { get; }

        public abstract bool Execute(Character character, List<string> parameters);

        /// <summary>
        /// Shows this command's help to the player.
        /// Returns false so callers can write: return ShowHelp(player);
        /// </summary>
        protected virtual bool ShowHelp(Player player)
        {
            player.WriteLine(Help);
            return false;
        }
    }
}