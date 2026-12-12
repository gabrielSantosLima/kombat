using System;
using System.IO;
using Terraria;

namespace kombat.Common
{
	public static class KombatLog
	{
		public static void Write(string message)
		{
			try
			{
				string logPath = Path.Combine(Main.SavePath, "kombat.log");
				Directory.CreateDirectory(Main.SavePath);
				File.AppendAllText(
					logPath,
					$"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}{Environment.NewLine}");
			}
			catch
			{
				// Logging must never break gameplay.
			}
		}
	}
}
