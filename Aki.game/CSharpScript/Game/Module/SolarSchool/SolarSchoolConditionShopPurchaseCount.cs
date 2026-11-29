using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.ActivityCondition;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolConditionShopPurchaseCount : ActivityConditionProgressBase, ISolarSchoolProgressCondition
{
	private int ShopId;

	private int[]? GoodsIds;

	private int TargetCount;

	private bool UseLocalProgress;

	private int ProgressBaseline;

	protected override bool CanListenInternal => true;

	protected override bool OnInitialize(ConditionParams p)
	{
		ShopId = p.GetInt("ShopId");
		GoodsIds = (p.Has("GoodsId") ? p.GetIntList("GoodsId").ToArray() : null);
		TargetCount = p.GetInt("Count");
		return true;
	}

	public override int GetCurrent()
	{
		int rawCurrent = GetRawCurrent();
		if (!UseLocalProgress)
		{
			return rawCurrent;
		}
		return Math.Max(rawCurrent - ProgressBaseline, 0);
	}

	public override int GetTarget()
	{
		return TargetCount;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.SolarSchoolShopPurchaseChanged, (Action)OnShopPurchaseChanged);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.SolarSchoolShopPurchaseChanged, (Action)OnShopPurchaseChanged);
	}

	protected override void OnClear()
	{
		ShopId = 0;
		GoodsIds = null;
		TargetCount = 0;
		UseLocalProgress = false;
		ProgressBaseline = 0;
	}

	public void RestoreProgress(int progress)
	{
		UseLocalProgress = true;
		ProgressBaseline = Math.Max(GetRawCurrent() - progress, 0);
	}

	public int GetSaveProgress()
	{
		return Math.Clamp(GetCurrent(), 0, GetTarget());
	}

	private int GetRawCurrent()
	{
		return SolarSchoolGamePlayModel.Instance.ShopData.GetBoughtCount(ShopId, GoodsIds);
	}

	private void OnShopPurchaseChanged()
	{
		FinishExecute();
	}
}
