using System;
using System.Collections.Generic;

public class MultiTeamRoleSelectData
{
	public EFilterSortGroupId? UseWay;

	public Action? BackCallBack;

	public Func<int[], bool>? CanConfirmFunc;

	public Action<int[], int[]>? ConfirmCallBack;

	public Func<int, bool>? IsNeedRevive;

	public Func<int, int[], bool>? IfCanSelectCheck;

	public int TeamLength;

	public List<int> InitSelectRoleList = new List<int>();

	private readonly List<MultiTeamRoleData> MultiTeamRoleDataList = new List<MultiTeamRoleData>();

	public List<int> UnRecommendRole = new List<int>();

	public bool ShowUnRecommendBtn = true;

	public MultiTeamTagDataItem? MultiTeamTagData;

	public bool NeedShowTag;

	public string Tips = "";

	public string ConfirmBtnText = "";

	public ERoleViewSource RoleViewSource;

	public bool ShowDetailButton = true;

	public bool IsSingleSelect;

	public bool ShowInitSelectRoleInfo;

	public List<RoleDataBase> GetSourceRoleList()
	{
		List<RoleDataBase> list = new List<RoleDataBase>();
		foreach (MultiTeamRoleData multiTeamRoleData in MultiTeamRoleDataList)
		{
			list.AddRange(multiTeamRoleData.GetSourceRoleList());
		}
		return list;
	}

	public List<MultiTeamRoleData> GetMultiTeamRoleDataList()
	{
		return MultiTeamRoleDataList;
	}

	public static MultiTeamRoleSelectData Phrase(EFilterSortGroupId? useWay, int teamLength, int[] initSelectRoleList, Action? backCallBack, Func<int[], bool>? canConfirmFunc, Action<int[], int[]>? confirmCallBack, Func<int, bool>? isNeedRevive, List<MultiTeamRoleData> multiTeamRoleDataList, int[]? unRecommendRole = null, string tips = "", string confirmBtnText = "")
	{
		MultiTeamRoleSelectData multiTeamRoleSelectData = new MultiTeamRoleSelectData();
		multiTeamRoleSelectData.UseWay = useWay;
		multiTeamRoleSelectData.TeamLength = teamLength;
		multiTeamRoleSelectData.InitSelectRoleList.AddRange(initSelectRoleList);
		multiTeamRoleSelectData.BackCallBack = backCallBack;
		multiTeamRoleSelectData.CanConfirmFunc = canConfirmFunc;
		multiTeamRoleSelectData.ConfirmCallBack = confirmCallBack;
		multiTeamRoleSelectData.IsNeedRevive = isNeedRevive;
		multiTeamRoleSelectData.MultiTeamRoleDataList.AddRange(multiTeamRoleDataList);
		if (unRecommendRole != null)
		{
			multiTeamRoleSelectData.UnRecommendRole.AddRange(unRecommendRole);
		}
		multiTeamRoleSelectData.Tips = tips;
		multiTeamRoleSelectData.ConfirmBtnText = confirmBtnText;
		return multiTeamRoleSelectData;
	}

	public void SetMultiTeamTagData(MultiTeamTagDataItem data)
	{
		MultiTeamTagData = data;
		NeedShowTag = true;
	}
}
