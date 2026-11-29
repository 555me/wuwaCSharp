using System.Collections.Generic;

namespace CSharpScript.Game.LevelGamePlay.ElementalCasket;

public class PlayerFieldConfig
{
	public readonly List<long> UnopenedFieldGameplayCueList;

	public readonly List<long> OpenedFieldGameplayCueList;

	public PlayerFieldConfig(List<long> UnopenedFieldGameplayCueList, List<long> OpenedFieldGameplayCueList)
	{
		this.UnopenedFieldGameplayCueList = UnopenedFieldGameplayCueList;
		this.OpenedFieldGameplayCueList = OpenedFieldGameplayCueList;
	}
}
