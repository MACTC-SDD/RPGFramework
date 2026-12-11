
namespace RPGFramework
{
    internal class AdminCommands
    {
        public static List<ICommand> GetAllCommands()
        {
            return
            [
                new AnnounceCommand(),
                new ReloadSeedDataCommand(),
                new ShutdownCommand(),
                // Add more builder commands here as needed
            ];
        }
    }

    #region AnnounceCommand Class
    internal class AnnounceCommand : CommandBase
    {
        public override string Name => "/announce";
        public override IEnumerable<string> Aliases => [ "/ann" ];
        public override string Help => "Usage: /announce <message>\n" +
            "Broadcasts an announcement to all players.";
        public override bool Execute(Character character, List<string> parameters)
        {
            if (!Utility.TryGetPlayerWithRole(character, PlayerRole.Admin, out Player? player))
                return false;

            Comm.Broadcast($"{DisplaySettings.AnnouncementColor}[[Announcement]]: [/][white]" + 
                $"{string.Join(' ', parameters.Skip(1))}[/]");
            return true;
        }
    }
    #endregion

    #region ReloadSeedDataCommand Class
    internal class ReloadSeedDataCommand : CommandBase
    {
        public override string Name => "/reloadseeddata";
        public override IEnumerable<string> Aliases => [];
        public override string Help => "Usage: /reloadseeddata\n" +
            "Reloads the default seed data, overwriting current data. DANGER!";
        public override bool Execute(Character character, List<string> parameters)
        {
            if (!Utility.TryGetPlayerWithRole(character, PlayerRole.Admin, out Player? player))
                return false;

            player.CurrentWorkflow = new WorkflowReloadSeedData();
            player.WriteLine("Watch out, you're about to overwrite your data with the default seed files. If that's what you want, type YES!");
            return true;
        }
    }
    #endregion

    #region ShutdownCommand Class
    internal class ShutdownCommand : CommandBase
    {
        public override string Name => "shutdown";
        public override IEnumerable<string> Aliases => [];
        public override string Help => "Usage: shutdown\n" +
            "Shuts down the server safely, saving all data.";
        public override bool Execute(Character character, List<string> parameters)
        {
            if (!Utility.TryGetPlayerWithRole(character, PlayerRole.Admin, out Player? player))
                return false;

            Comm.Broadcast($"{DisplaySettings.AnnouncementColor}[[WARNING]]: [/][white]" +
                $"Server is shutting down. All data will be saved.[/]");

            GameState.Instance.Stop();
            return true;
        }
    }
    #endregion
}
