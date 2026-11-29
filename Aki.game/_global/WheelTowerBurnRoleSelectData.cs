using System;
using System.Collections.Generic;

public class WheelTowerBurnRoleSelectData
{
	public EFilterSortGroupId? UseWay;

	public Action? BackCallBack;

	public Func<int[], bool>? CanConfirmFunc;

	public Action<int[], int[]>? ConfirmCallBack;

	public Func<int, bool>? IsNeedRevive;

	public Func<int, int[], bool>? IfCanSelectCheck;

	public int TeamLength;

	public List<int> InitSelectRoleList = new List<int>();

	private readonly List<WheelTowerBurnRoleGroupData> _wheelTowerBurnRoleGroupDataList = new List<WheelTowerBurnRoleGroupData>();

	public List<int> UnRecommendRole = new List<int>();

	public WheelTowerBurnRoleTagDataItem? WheelTowerBurnRoleTagData;

	public bool NeedShowTag;

	public string Tips = "";

	public string ConfirmBtnText = "";

	public ERoleViewSource RoleViewSource;

	public List<RoleDataBase> GetSourceRoleList()
	{
		List<RoleDataBase> list = new List<RoleDataBase>();
		foreach (WheelTowerBurnRoleGroupData wheelTowerBurnRoleGroupData in _wheelTowerBurnRoleGroupDataList)
		{
			list.AddRange(wheelTowerBurnRoleGroupData.GetSourceRoleList());
		}
		return list;
	}

	public List<WheelTowerBurnRoleGroupData> GetWheelTowerBurnRoleGroupDataList()
	{
		return _wheelTowerBurnRoleGroupDataList;
	}

	public static WheelTowerBurnRoleSelectData Phrase(EFilterSortGroupId? useWay, int teamLength, int[] initSelectRoleList, Action? backCallBack, Func<int[], bool>? canConfirmFunc, Action<int[], int[]>? confirmCallBack, Func<int, bool>? isNeedRevive, List<WheelTowerBurnRoleGroupData> multiTeamRoleDataList, int[]? unRecommendRole = null, string tips = "", string confirmBtnText = "")
	{
		WheelTowerBurnRoleSelectData wheelTowerBurnRoleSelectData = new WheelTowerBurnRoleSelectData();
		wheelTowerBurnRoleSelectData.UseWay = useWay;
		wheelTowerBurnRoleSelectData.TeamLength = teamLength;
		wheelTowerBurnRoleSelectData.InitSelectRoleList.AddRange(initSelectRoleList);
		wheelTowerBurnRoleSelectData.BackCallBack = backCallBack;
		wheelTowerBurnRoleSelectData.CanConfirmFunc = canConfirmFunc;
		wheelTowerBurnRoleSelectData.ConfirmCallBack = confirmCallBack;
		wheelTowerBurnRoleSelectData.IsNeedRevive = isNeedRevive;
		wheelTowerBurnRoleSelectData._wheelTowerBurnRoleGroupDataList.AddRange(multiTeamRoleDataList);
		if (unRecommendRole != null)
		{
			wheelTowerBurnRoleSelectData.UnRecommendRole.AddRange(unRecommendRole);
		}
		wheelTowerBurnRoleSelectData.Tips = tips;
		wheelTowerBurnRoleSelectData.ConfirmBtnText = confirmBtnText;
		return wheelTowerBurnRoleSelectData;
	}

	public void SetWheelTowerBurnRoleTagData(WheelTowerBurnRoleTagDataItem data)
	{
		WheelTowerBurnRoleTagData = data;
		NeedShowTag = true;
	}
}
