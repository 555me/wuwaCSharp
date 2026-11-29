namespace CSharpScript.Launcher.Define;

public class DbInfo
{
	public string ConfigDbPath { get; }

	public string TextDb { get; }

	public DbInfo(string configDbPath, string textDb)
	{
		ConfigDbPath = configDbPath;
		TextDb = textDb;
	}
}
