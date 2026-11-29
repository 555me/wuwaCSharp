using System.Text.RegularExpressions;

namespace CSharpScript.Launcher.DiffPatch.Data;

public class ChunkTool
{
	public const string Pak18NameMarker = "pakchunk18";

	[StaticVariableRuleIgnore]
	private static Regex? pakchunkRegex;

	private static string ExtractChunkNumber(string input)
	{
		if (pakchunkRegex == null)
		{
			pakchunkRegex = new Regex("pakchunk(\\d+)");
		}
		MatchCollection matchCollection = pakchunkRegex.Matches(input);
		if (matchCollection.Count <= 0)
		{
			return "";
		}
		return matchCollection[0].Groups[1].Value;
	}

	public static bool IsChunk0or1(string file)
	{
		string text = ExtractChunkNumber(file);
		if (!(text == "0"))
		{
			return text == "1";
		}
		return true;
	}

	public static bool IsRestartRequiredAfterHotPatchChunk(string file)
	{
		string text = ExtractChunkNumber(file);
		if (!(text == "0"))
		{
			return text == "1";
		}
		return true;
	}
}
