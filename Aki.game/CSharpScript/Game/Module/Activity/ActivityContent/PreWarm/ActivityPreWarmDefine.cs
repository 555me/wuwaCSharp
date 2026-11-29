using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.PreWarm;

public class ActivityPreWarmDefine
{
	[StaticVariableRuleIgnore]
	public static readonly Dictionary<int, string> titleNumIcons = new Dictionary<int, string>
	{
		{ 1, "SP_TitleNum01" },
		{ 2, "SP_TitleNum02" },
		{ 3, "SP_TitleNum03" },
		{ 4, "SP_TitleNum04" },
		{ 5, "SP_TitleNum05" },
		{ 6, "SP_TitleNum06" },
		{ 7, "SP_TitleNum07" }
	};

	public const int PREWARMTASKNUM = 7;

	[StaticVariableRuleIgnore]
	public static readonly List<int> leftCollectItems = new List<int> { 1, 2, 3 };

	[StaticVariableRuleIgnore]
	public static readonly List<int> rightCollectItems = new List<int> { 4, 5, 6, 7 };

	public const int SKIPTIMESPEED = 5;
}
