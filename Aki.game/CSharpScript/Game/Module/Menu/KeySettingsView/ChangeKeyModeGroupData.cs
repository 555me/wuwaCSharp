using System.Collections.Generic;

namespace CSharpScript.Game.Module.Menu.KeySettingsView;

public class ChangeKeyModeGroupData
{
	public readonly string? GroupName;

	public readonly int DefaultKeyModeRowIndex;

	private readonly List<ChangeKeyModeRowData> ChangeKeyModeRowDataList = new List<ChangeKeyModeRowData>();

	public ChangeKeyModeGroupData(IChangeKeyModeGroup changeKeyModeGroup)
	{
		GroupName = changeKeyModeGroup.GroupName;
		DefaultKeyModeRowIndex = changeKeyModeGroup.DefaultKeyModeRowIndex;
		int num = 0;
		IChangeKeyModeRow[] changeKeyModeRowList = changeKeyModeGroup.ChangeKeyModeRowList;
		foreach (IChangeKeyModeRow changeKeyModeRow in changeKeyModeRowList)
		{
			ChangeKeyModeRowData item = new ChangeKeyModeRowData(num, changeKeyModeRow);
			ChangeKeyModeRowDataList.Add(item);
			num++;
		}
	}

	public IReadOnlyList<ChangeKeyModeRowData> GetChangeKeyModeRowDataList()
	{
		return ChangeKeyModeRowDataList;
	}
}
