using System.Collections.Generic;

namespace CSharpScript.Game.Module.Menu.KeySettingsView;

public class ChangeKeyModeData
{
	public readonly string? TitleName;

	public int DefaultGroupIndex;

	private readonly List<ChangeKeyModeGroupData> ChangeKeyModeGroupDataList = new List<ChangeKeyModeGroupData>();

	public ChangeKeyModeData(IChangeKeyMode changeKeyMode)
	{
		TitleName = changeKeyMode.TitleName;
		DefaultGroupIndex = changeKeyMode.DefaultGroupIndex;
		IChangeKeyModeGroup[] changeKeyModeGroupList = changeKeyMode.ChangeKeyModeGroupList;
		for (int i = 0; i < changeKeyModeGroupList.Length; i++)
		{
			ChangeKeyModeGroupData item = new ChangeKeyModeGroupData(changeKeyModeGroupList[i]);
			ChangeKeyModeGroupDataList.Add(item);
		}
	}

	public IReadOnlyList<ChangeKeyModeGroupData> GetChangeKeyModeGroupDataList()
	{
		return ChangeKeyModeGroupDataList;
	}

	public int GetMaxGroupIndex()
	{
		return GetChangeKeyModeGroupDataList().Count - 1;
	}
}
