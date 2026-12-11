
namespace RPGFramework
{
    internal class CommunicationCommands
    {
        public static List<ICommand> GetAllCommands()
        {
            return
            [
                new SocialCommand(),
                // Add other communication commands here as they are implemented
            ];
        }


    }

    #region SocialCommand Class
    internal class SocialCommand : CommandBase
    {
        public override string Name => "soc";
        public override IEnumerable<string> Aliases => [];
        public override string Help => "Usage: <social> [[<target>]]\n" +
            "Do something silly..";
        public override bool Execute(Character character, List<string> parameters)
        {
            if (character is Player player)
            {
                player.WriteLine($"Not Yet Implemented!");
                return true;
            }
            return false;
        }
    }
    #endregion
}
