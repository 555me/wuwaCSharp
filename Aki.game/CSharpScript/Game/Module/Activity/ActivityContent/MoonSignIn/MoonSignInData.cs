using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MoonSignIn;

public class MoonSignInData : ActivityBaseData
{
	private const int MAX_MOON_COUNT = 10;

	public List<MoonPhaseSelect> HaveSelectMoonPhaseSelectList = new List<MoonPhaseSelect>();

	public bool MoonGrandReward;

	private int AllMoonPhaseCount;

	public List<int> SelectMoonPhaseList = new List<int>();

	public int UseItemId;

	public int CurrentMoonId;

	protected override void PhraseEx(ActivityData data)
	{
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		HaveSelectMoonPhaseSelectList = ((data.MoonPhaseActivityData != null) ? new List<MoonPhaseSelect>((IEnumerable<MoonPhaseSelect>)data.MoonPhaseActivityData.MoonPhaseSelects) : new List<MoonPhaseSelect>());
		MoonPhaseActivityData moonPhaseActivityData = data.MoonPhaseActivityData;
		MoonGrandReward = moonPhaseActivityData != null && moonPhaseActivityData.MoonPhaseSpReward;
		SelectMoonPhaseList.Clear();
		foreach (MoonPhaseSelect haveSelectMoonPhaseSelect in HaveSelectMoonPhaseSelectList)
		{
			SelectMoonPhaseList.Add(haveSelectMoonPhaseSelect.MoonPhaseId);
		}
		AllMoonPhaseCount = MoonSignInConfig.Instance.GetPhaseOfMoonList()?.Count ?? 0;
		Nullable moonSignReward = MoonSignInConfig.Instance.GetMoonSignReward(Id);
		int useItemId;
		if (!moonSignReward.HasValue)
		{
			useItemId = 0;
		}
		else
		{
			MoonPhaseReward valueOrDefault = moonSignReward.GetValueOrDefault();
			useItemId = valueOrDefault.ItemId;
		}
		UseItemId = useItemId;
		MoonPhaseActivityData moonPhaseActivityData2 = data.MoonPhaseActivityData;
		CurrentMoonId = ((moonPhaseActivityData2 != null) ? moonPhaseActivityData2.NowMoonParse : 0);
	}

	public string GetMoonPhaseProgress()
	{
		return HaveSelectMoonPhaseSelectList.Count + "/" + AllMoonPhaseCount;
	}

	public override bool GetExDataRedPointShowState()
	{
		return GetAnyRedDot();
	}

	public bool GetAnyRedDot()
	{
		if (GetCurrentItemCount() <= 0)
		{
			return GetCanGetMoonGrandReward();
		}
		return true;
	}

	public int GetCurrentItemCount()
	{
		if (UseItemId == 0)
		{
			return 0;
		}
		return InventoryModel.Instance.GetItemCountByConfigId(UseItemId);
	}

	public bool CheckPhaseLock(int id)
	{
		foreach (MoonPhaseSelect haveSelectMoonPhaseSelect in HaveSelectMoonPhaseSelectList)
		{
			if (haveSelectMoonPhaseSelect.MoonPhaseId == id)
			{
				return false;
			}
		}
		return true;
	}

	public bool GetCanGetMoonGrandReward()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		if (MoonGrandReward)
		{
			return false;
		}
		Nullable moonSignReward = MoonSignInConfig.Instance.GetMoonSignReward(Id);
		if (!moonSignReward.HasValue)
		{
			return false;
		}
		int count = HaveSelectMoonPhaseSelectList.Count;
		MoonPhaseReward value = moonSignReward.Value;
		if (count < value.NeedMoonNum)
		{
			return false;
		}
		return true;
	}

	public List<int> GetMoonNormalRewardData()
	{
		List<int> list = new List<int>();
		for (int i = 1; i <= 10; i++)
		{
			list.Add(i);
		}
		return list;
	}

	public MoonPhaseSelect? GetMoonPhaseSelect(int moonId)
	{
		foreach (MoonPhaseSelect haveSelectMoonPhaseSelect in HaveSelectMoonPhaseSelectList)
		{
			if (haveSelectMoonPhaseSelect.MoonPhaseId == moonId)
			{
				return haveSelectMoonPhaseSelect;
			}
		}
		return null;
	}

	protected override bool GetExDataFinishShowState()
	{
		if (HaveSelectMoonPhaseSelectList.Count >= 10)
		{
			return MoonGrandReward;
		}
		return false;
	}
}
