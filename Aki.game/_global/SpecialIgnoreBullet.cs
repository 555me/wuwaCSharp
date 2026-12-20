using System;

public static class SpecialIgnoreBullet
{
	[StaticVariableRuleIgnore]
	public static readonly string[] Values = new string[13]
	{
		"4000000003", "210000004", "80004012001", "80012901001", "80012901003", "80012901004", "80012901005", "80012901006", "80012901008", "80012901009",
		"200300046", "94900710105", "200100013"
	};

	public static bool CheckBulletInSpecialList(string checkBulletId)
	{
		return Array.IndexOf(Values, checkBulletId) >= 0;
	}
}
