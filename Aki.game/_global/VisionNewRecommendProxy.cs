using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;

public class VisionNewRecommendProxy
{
	public bool IsFromRoleDev;

	public int CurrentSelectRoleId;

	public VisionFetterRecommendInfo? CurrentSelectFetterRecommendInfo;

	public bool IsSimpleMode = true;

	public int CurrentSelectFirstVisionMonsterId;

	public Func<int, int>? GetSelectedPlanIdCallBack;

	public Func<int, int>? GetSelectedFirstVisionMonsterIdCallBack;

	public Action<Action?>? RefreshSelectedRecommendDetail;

	public bool IsFromRoleDevFirstSelect;

	public UiBehaviorLevelSequence? MainViewSequence;

	public VisionFetterRecommendInfo? GetCurrentSelectRecommendInfo()
	{
		return CurrentSelectFetterRecommendInfo;
	}

	public List<VisionFetterRecommendInfo>? GetSystemRecommendInfoList()
	{
		return VisionRecommendModel.Instance.GetRoleSystemFetterRecommendList(CurrentSelectRoleId);
	}

	public List<VisionFetterRecommendInfo>? GetUsageRecommendInfoList()
	{
		return VisionRecommendModel.Instance.GetRoleUsageFetterRecommendList(CurrentSelectRoleId);
	}
}
