namespace CSharpScript.Core.Config;

public class CommonDbData
{
	public const int UNVALID_INCREMENT_ID = 0;

	public string DbName;

	public string Command;

	public int IncrementId;

	public string Culture;

	public CommonDbData(int incrementId, string dbName, string command, string culture)
	{
		IncrementId = incrementId;
		DbName = dbName;
		Command = command;
		Culture = culture;
	}
}
