using System.Text.Json;

namespace CSharpScript.Launcher.BaseConfig;

public class ICdnScoreStep
{
	public string Let = string.Empty;

	public string Op = string.Empty;

	public JsonElement A;

	public JsonElement? B;

	public string? Note;
}
