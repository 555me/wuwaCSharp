using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolPrizeDrawingCenter : Singleton
{
	private enum EDrawFilter
	{
		All,
		NonS,
		OnlyS
	}

	public const int CostItemCount = 1;

	private static SolarSchoolPrizeDrawingCenter? _instance;

	private static SolarSchoolGamePlayModel Model => SolarSchoolGamePlayModel.Instance;

	private static SolarSchoolPrizeDrawingData Data => Model.PrizeDrawingData;

	public int CurrentActivityId { get; private set; }

	public static SolarSchoolPrizeDrawingCenter Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new SolarSchoolPrizeDrawingCenter();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public void SetCurrentActivityId(int activityId)
	{
		CurrentActivityId = activityId;
	}

	private Nullable GetActivityConfig()
	{
		return SolarSchoolConfig.Instance.GetPrizeActivityById(CurrentActivityId);
	}

	public int GetCostItemId()
	{
		return GetCostA().Id;
	}

	public SolarSchoolCostCurrency GetCostA()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		Nullable activityConfig = GetActivityConfig();
		if (!activityConfig.HasValue)
		{
			return new SolarSchoolCostCurrency(ESolarSchoolCostSource.Item, 0, 0);
		}
		PrizeActivity value = activityConfig.Value;
		int costItem1Type = value.CostItem1Type;
		value = activityConfig.Value;
		return new SolarSchoolCostCurrency((ESolarSchoolCostSource)costItem1Type, value.CostItem1Id, 1);
	}

	public SolarSchoolCostCurrency GetCostB()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		Nullable activityConfig = GetActivityConfig();
		if (!activityConfig.HasValue)
		{
			return new SolarSchoolCostCurrency(ESolarSchoolCostSource.Item, 0, 0);
		}
		PrizeActivity value = activityConfig.Value;
		int costItem2Type = value.CostItem2Type;
		value = activityConfig.Value;
		int costItem2Id = value.CostItem2Id;
		value = activityConfig.Value;
		return new SolarSchoolCostCurrency((ESolarSchoolCostSource)costItem2Type, costItem2Id, value.CostItem2Num);
	}

	public int GetCostConfirmId()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		Nullable activityConfig = GetActivityConfig();
		if (!activityConfig.HasValue)
		{
			return 0;
		}
		PrizeActivity valueOrDefault = activityConfig.GetValueOrDefault();
		return valueOrDefault.CostItem2ConfirmId;
	}

	public int GetNotEnoughConfirmId()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		Nullable activityConfig = GetActivityConfig();
		if (!activityConfig.HasValue)
		{
			return 0;
		}
		PrizeActivity valueOrDefault = activityConfig.GetValueOrDefault();
		return valueOrDefault.CostItem1ConfirmId;
	}

	public IReadOnlyList<PrizeAwardsGroup> GetAllAwardGroup(int kujiId)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		List<PrizeAwardsGroup> list = new List<PrizeAwardsGroup>();
		Nullable activityConfig = GetActivityConfig();
		int num;
		if (!activityConfig.HasValue)
		{
			num = 0;
		}
		else
		{
			PrizeActivity valueOrDefault = activityConfig.GetValueOrDefault();
			num = valueOrDefault.AwardsAmount;
		}
		int num2 = num;
		for (int i = 1; i <= num2; i++)
		{
			Nullable prizeAwardsGroupById = SolarSchoolConfig.Instance.GetPrizeAwardsGroupById(i);
			if (prizeAwardsGroupById.HasValue)
			{
				list.Add(prizeAwardsGroupById.Value);
			}
		}
		return list;
	}

	public List<ISolarSchoolPrizeAwardData> GetAllAwardItem(int kujiId)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		List<ISolarSchoolPrizeAwardData> list = new List<ISolarSchoolPrizeAwardData>();
		foreach (PrizeAwardsGroup item in GetAllAwardGroup(kujiId))
		{
			PrizeAwardsGroup current = item;
			list.Add(new SolarSchoolPrizeAwardData
			{
				ItemId = current.RewardId,
				Count = 1,
				Times = current.Amount,
				Rare = current.Rank
			});
		}
		return list;
	}

	public int GetDrawnCount(int groupId)
	{
		return Data.GetDrawnCount(groupId);
	}

	public int GetGroupMaxAmount(int groupId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable prizeAwardsGroupById = SolarSchoolConfig.Instance.GetPrizeAwardsGroupById(groupId);
		if (!prizeAwardsGroupById.HasValue)
		{
			return 0;
		}
		PrizeAwardsGroup valueOrDefault = prizeAwardsGroupById.GetValueOrDefault();
		return valueOrDefault.Amount;
	}

	public bool IsGroupDrawnOut(int groupId)
	{
		return GetDrawnCount(groupId) >= GetGroupMaxAmount(groupId);
	}

	public int GetCurrentProgress(int kujiId)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		foreach (PrizeAwardsGroup item in GetAllAwardGroup(kujiId))
		{
			PrizeAwardsGroup current = item;
			num += GetDrawnCount(current.Id);
		}
		return num;
	}

	public int GetTotalProgress(int kujiId)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		foreach (PrizeAwardsGroup item in GetAllAwardGroup(kujiId))
		{
			PrizeAwardsGroup current = item;
			num += current.Amount;
		}
		return num;
	}

	public bool IsAllFinished(int kujiId)
	{
		return GetCurrentProgress(kujiId) >= GetTotalProgress(kujiId);
	}

	public int GetCoinCount()
	{
		return GetCurrencyCount(GetCostA());
	}

	public int GetCurrencyCount(SolarSchoolCostCurrency currency)
	{
		if (!currency.Valid)
		{
			return 0;
		}
		return currency.Source switch
		{
			ESolarSchoolCostSource.Item => Model.InventoryData.GetItemCount(currency.Id), 
			ESolarSchoolCostSource.Attr => Model.PlayerData.GetAttr((ESolarSchoolSecondAttr)currency.Id), 
			_ => 0, 
		};
	}

	public string GetCurrencyIcon(SolarSchoolCostCurrency currency)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		if (!currency.Valid)
		{
			return string.Empty;
		}
		switch (currency.Source)
		{
		case ESolarSchoolCostSource.Item:
		{
			Nullable item = SolarSchoolConfig.Instance.GetItem(currency.Id);
			object obj2;
			if (!item.HasValue)
			{
				obj2 = null;
			}
			else
			{
				SolarSchoolItem valueOrDefault2 = item.GetValueOrDefault();
				obj2 = valueOrDefault2.Icon;
			}
			if (obj2 == null)
			{
				obj2 = string.Empty;
			}
			return (string)obj2;
		}
		case ESolarSchoolCostSource.Attr:
		{
			Nullable val = SolarSchoolConfig.Instance.TryGetAttrByType(Model.ActivityId, currency.Id);
			object obj;
			if (!val.HasValue)
			{
				obj = null;
			}
			else
			{
				SolarSchoolAttr valueOrDefault = val.GetValueOrDefault();
				obj = valueOrDefault.YellowIconSmall;
			}
			if (obj == null)
			{
				obj = string.Empty;
			}
			return (string)obj;
		}
		default:
			return string.Empty;
		}
	}

	public bool HasEnough(SolarSchoolCostCurrency currency)
	{
		if (currency.Valid)
		{
			return GetCurrencyCount(currency) >= currency.Num;
		}
		return false;
	}

	public void ConsumeCurrency(SolarSchoolCostCurrency currency)
	{
		if (currency.Valid)
		{
			switch (currency.Source)
			{
			case ESolarSchoolCostSource.Item:
				Model.AddItem(currency.Id, -currency.Num);
				break;
			case ESolarSchoolCostSource.Attr:
				Model.PlayerData.AddAttr((ESolarSchoolSecondAttr)currency.Id, -currency.Num);
				break;
			}
		}
	}

	public bool HaveEnoughCoinToRoll()
	{
		if (!HasEnough(GetCostA()))
		{
			return HasEnough(GetCostB());
		}
		return true;
	}

	public ESolarSchoolDrawCostCheck ResolveDrawCost()
	{
		if (HasEnough(GetCostA()))
		{
			return ESolarSchoolDrawCostCheck.UseA;
		}
		if (HasEnough(GetCostB()))
		{
			return ESolarSchoolDrawCostCheck.NeedConfirmB;
		}
		return ESolarSchoolDrawCostCheck.NotEnough;
	}

	public ISolarSchoolPrizeAwardData? Draw(int kujiId, SolarSchoolCostCurrency cost)
	{
		if (!Model.IsInGamePlay)
		{
			return null;
		}
		if (IsAllFinished(kujiId))
		{
			Log.Instance.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 一番赏已抽空，无法继续", new ReadOnlySpan<(string, object)>(("kujiId", (object)kujiId)));
			return null;
		}
		if (!HasEnough(cost))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("kujiId", kujiId);
			buffer[1] = ("costId", cost.Id);
			buffer[2] = ("need", cost.Num);
			buffer[3] = ("have", GetCurrencyCount(cost));
			instance.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 一番赏货币不足", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		EDrawFilter eDrawFilter = ResolveDrawFilter(kujiId);
		if (!TryPickGroup(kujiId, eDrawFilter, out var picked) && eDrawFilter != EDrawFilter.All && !TryPickGroup(kujiId, EDrawFilter.All, out picked))
		{
			return null;
		}
		int rewardId = picked.RewardId;
		ConsumeCurrency(cost);
		Model.AddItem(rewardId, 1);
		Data.AddDrawn(picked.Id, 1);
		EventSystem.Instance.Emit(EEventName.OnPrizeDrawingRewardStatusChanged);
		if (picked.Rank == 0)
		{
			Data.ResetNoSCount();
		}
		else
		{
			Data.IncNoSCount();
		}
		return new SolarSchoolPrizeAwardData
		{
			ItemId = rewardId,
			Count = 1,
			Times = 1,
			Rare = picked.Rank
		};
	}

	private EDrawFilter ResolveDrawFilter(int kujiId)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		Nullable activityConfig = GetActivityConfig();
		if (!activityConfig.HasValue)
		{
			return EDrawFilter.All;
		}
		PrizeActivity value = activityConfig.Value;
		int notSGroup = value.NotSGroup;
		value = activityConfig.Value;
		int mustSGroup = value.MustSGroup;
		if (GetCurrentProgress(kujiId) < notSGroup)
		{
			return EDrawFilter.NonS;
		}
		if (mustSGroup > 0 && Data.GetNoSCount() >= mustSGroup)
		{
			return EDrawFilter.OnlyS;
		}
		return EDrawFilter.All;
	}

	private static bool MatchFilter(EDrawFilter filter, int rank)
	{
		return filter switch
		{
			EDrawFilter.NonS => rank != 0, 
			EDrawFilter.OnlyS => rank == 0, 
			_ => true, 
		};
	}

	private bool TryPickGroup(int kujiId, EDrawFilter filter, out PrizeAwardsGroup picked)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		picked = default;
		long num = 0L;
		foreach (PrizeAwardsGroup item in GetAllAwardGroup(kujiId))
		{
			num += GetPickWeight(item, filter);
		}
		if (num <= 0)
		{
			return false;
		}
		long num2 = RandomSystem.GetRandomInteger() % num;
		foreach (PrizeAwardsGroup item2 in GetAllAwardGroup(kujiId))
		{
			int pickWeight = GetPickWeight(item2, filter);
			if (pickWeight > 0)
			{
				if (num2 < pickWeight)
				{
					picked = item2;
					return true;
				}
				num2 -= pickWeight;
			}
		}
		return false;
	}

	private int GetPickWeight(PrizeAwardsGroup group, EDrawFilter filter)
	{
		if (!MatchFilter(filter, group.Rank))
		{
			return 0;
		}
		if (group.Amount - GetDrawnCount(group.Id) <= 0)
		{
			return 0;
		}
		if (group.Weight <= 0)
		{
			return 0;
		}
		return group.Weight;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		SolarSchoolPrizeDrawingCenter? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static SolarSchoolPrizeDrawingCenter()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
