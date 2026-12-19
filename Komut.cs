using System;
using System.Text.RegularExpressions;
using CommandSystem;
using Exiled.API.Features;

namespace OtomatEklentisi
{
    [CommandHandler(typeof(ClientCommandHandler))]
    public class OtomatKomutu : ICommand
    {
        public string Command => "otomat";
        public string[] Aliases => new[] { "al" };
        public string Description => "Otomattan esya alir.";

        public bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
        {
            Player p = Player.Get(sender);
            bool ok = OtomatSistemi.Kullan(p, out string html);
            response = Regex.Replace(html, "<.*?>", string.Empty);
            return ok;
        }
    }
}
