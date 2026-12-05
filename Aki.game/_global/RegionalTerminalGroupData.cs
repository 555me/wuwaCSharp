using System.Collections.Generic;
using CSharpScript.Game.Module.WorldMap.RegionalTerminal.Data;

public class RegionalTerminalGroupData
{
	public int GroupId { get; set; }

	public int SortId { get; set; }

	public List<RegionalTerminalGameplayData> GameplayDataList { get; set; } = new List<RegionalTerminalGameplayData>();

	public bool IsAvailableShow()
	{
		foreach (RegionalTerminalGameplayData gameplayData in GameplayDataList)
		{
			if (gameplayData.GetShowState())
			{
				return true;
			}
		}
		return false;
	}
}
