using System;
using System.Collections.Generic;

public class NewPlayerSupportTrialRoleViewModel
{
	private ETrialRoleType TrialRoleTypeIntl;

	private string CaptionIconIntl = "";

	private string CaptionTextIntl = "";

	private int? SelectedGroupIdIntl;

	private int HelpIdIntl;

	private Dictionary<int, string> TrialGroupUnlockDescMap = new Dictionary<int, string>();

	private Action<int>? RequestTrialRoleLvUpFunc;

	private Action<int, Action<int>>? RequestSetCurUseTrialRoleFunc;

	public ETrialRoleType TrialRoleType => TrialRoleTypeIntl;

	public string CaptionIcon => CaptionIconIntl;

	public string CaptionText => CaptionTextIntl;

	public int? SelectedGroupId => SelectedGroupIdIntl;

	public int HelpId => HelpIdIntl;

	public NewPlayerSupportTrialRoleViewModel(ETrialRoleType trialRoleType, string captionIcon, string captionText, int helpId, int? selectedGroupId = null)
	{
		TrialRoleTypeIntl = trialRoleType;
		CaptionIconIntl = captionIcon;
		CaptionTextIntl = captionText;
		HelpIdIntl = helpId;
		SelectedGroupIdIntl = selectedGroupId;
	}

	public int? GetCurUseTrialRoleId()
	{
		return TrialRoleModel.Instance.GetCurUseTrialRole(TrialRoleType)?.TrialRoleId;
	}

	public TrialRoleGroupData? CurUseTrialRoleGroupData()
	{
		return TrialRoleModel.Instance.GetCurUseTrialRole(TrialRoleType);
	}

	public TrialRoleGroupData? GetTrialRoleByGroupId(int groupId)
	{
		return TrialRoleModel.Instance.GetDataByGroupId(groupId);
	}

	public List<TrialRoleGroupData> GetTrialRoleList()
	{
		return TrialRoleModel.Instance.GetDataListByType(TrialRoleType);
	}

	public void SetRequestTrialRoleLvUpFunc(Action<int> func)
	{
		RequestTrialRoleLvUpFunc = func;
	}

	public Action<int>? GetRequestTrialRoleLvUpFunc()
	{
		return RequestTrialRoleLvUpFunc;
	}

	public void SetRequestSetCurUseTrialRoleFunc(Action<int, Action<int>> func)
	{
		RequestSetCurUseTrialRoleFunc = func;
	}

	public Action<int, Action<int>>? GetRequestSetCurUseTrialRoleFunc()
	{
		return RequestSetCurUseTrialRoleFunc;
	}

	public void SetTrialRoleGroupUnlockDesc(Dictionary<int, string> descMap)
	{
		TrialGroupUnlockDescMap = descMap;
	}

	public string? GetTrialRoleGroupUnlockDesc(int groupId)
	{
		if (!TrialGroupUnlockDescMap.TryGetValue(groupId, out string value))
		{
			return null;
		}
		return value;
	}
}
