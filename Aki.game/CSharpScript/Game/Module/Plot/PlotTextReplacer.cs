using System.Text.RegularExpressions;

namespace CSharpScript.Game.Module.Plot;

public class PlotTextReplacer
{
	private const string TA = "{TA}";

	private const string PLAYER_NAME = "{PlayerName}";

	private bool IsInit;

	private bool IsMale;

	private string PlayerName = "";

	private string ThirdPerson = "";

	private readonly Regex Pattern = new Regex("\\{(?:Male=(.*?);Female=(.*?)|TA|PlayerName)\\}");

	public void Init()
	{
		if (!IsInit)
		{
			IsMale = PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Male;
			PlayerName = FunctionModel.Instance.GetPlayerName();
			ThirdPerson = (IsMale ? TextConfig.Instance.GetTextById("He") : TextConfig.Instance.GetTextById("She"));
			IsInit = true;
		}
	}

	public void Clear()
	{
		IsInit = false;
	}

	public string? Replace(string? text, bool needClear = false)
	{
		if (text == null)
		{
			return null;
		}
		if (needClear)
		{
			Clear();
		}
		Init();
		return Pattern.Replace(text, Replacer);
	}

	private string Replacer(Match match)
	{
		string value = match.Value;
		GroupCollection groups = match.Groups;
		if (groups.Count >= 3 && !string.IsNullOrEmpty(groups[1].Value) && !string.IsNullOrEmpty(groups[2].Value))
		{
			if (!IsMale)
			{
				return groups[2].Value;
			}
			return groups[1].Value;
		}
		if (value == "{TA}")
		{
			return ThirdPerson;
		}
		if (value == "{PlayerName}")
		{
			return PlayerName;
		}
		return value;
	}
}
