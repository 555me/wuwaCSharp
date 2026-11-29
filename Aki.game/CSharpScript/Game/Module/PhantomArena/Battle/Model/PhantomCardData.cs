using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.PhantomArena.Battle.Model;

public class PhantomCardData
{
	private EPhantomArenaCardType CardType;

	public bool IsNpcCard;

	public int Index = -1;

	public int CardId;

	public int FightId = -1;

	public int ConfigId;

	public bool CanUse;

	public bool IsCopy;

	public int EvolveNum;

	public int ConfigCost;

	public int UseCost;

	public List<int> ExtraFactors = new List<int>();

	public List<int> UnActiveFactors = new List<int>();

	public Dictionary<PhantomBattleCardAttr, int> AttrMap = new Dictionary<PhantomBattleCardAttr, int>();

	public int ActiveSkillId;

	public int ClickActiveSkillId;

	public int CountSkillId;

	public bool IsUnLimitEvolve;

	public PhantomCardSkillData SkillData = new PhantomCardSkillData();

	public int LastEffectCount;

	public bool HasActiveSkill => ActiveSkillId > 0;

	public bool HasClickActiveSkill => ClickActiveSkillId > 0;

	public bool HasCountSkill => CountSkillId > 0;

	public bool HasDurability => Durable > 0;

	public bool InSkillCd => SkillCd > 0;

	public int SkillCd
	{
		get
		{
			if (AttrMap.TryGetValue((PhantomBattleCardAttr)9, out var value))
			{
				return value;
			}
			return 0;
		}
	}

	public int SkillCdMax
	{
		get
		{
			if (AttrMap.TryGetValue((PhantomBattleCardAttr)10, out var value))
			{
				return value;
			}
			return 0;
		}
	}

	public int Durable
	{
		get
		{
			if (AttrMap.TryGetValue((PhantomBattleCardAttr)11, out var value))
			{
				return value;
			}
			return 0;
		}
	}

	public int DurableMax
	{
		get
		{
			if (AttrMap.TryGetValue((PhantomBattleCardAttr)12, out var value))
			{
				return value;
			}
			return 0;
		}
	}

	public int CurEffectCount
	{
		get
		{
			if (AttrMap.TryGetValue((PhantomBattleCardAttr)13, out var value))
			{
				return value;
			}
			return 0;
		}
	}

	public int MaxEffectCount
	{
		get
		{
			if (AttrMap.TryGetValue((PhantomBattleCardAttr)14, out var value))
			{
				return value;
			}
			return 0;
		}
	}

	public bool IsFourCost
	{
		get
		{
			int phantomArenaCardCoreCost = PhantomArenaConfig.Instance.GetPhantomArenaCardCoreCost();
			return ConfigCost == phantomArenaCardCoreCost;
		}
	}

	public bool IsField => CardType == EPhantomArenaCardType.Field;

	public bool IsTool => CardType == EPhantomArenaCardType.Tool;

	public bool IsNormal => CardType == EPhantomArenaCardType.Normal;

	public bool IsNoAllowDiscard
	{
		get
		{
			if (!IsField)
			{
				return IsFourCost;
			}
			return true;
		}
	}

	public bool IsInFight => Index != -1;

	public EPhantomArenaCardType GetCardType()
	{
		return CardType;
	}

	public PhantomCardData(bool isNpcCard = false)
	{
		IsNpcCard = isNpcCard;
	}

	public void InitData(PhantomBattleHandCardInfo dataInfo)
	{
		CardId = dataInfo.CardUid;
		ConfigId = dataInfo.CardConfId;
		CanUse = dataInfo.CanUse;
		EvolveNum = 0;
		Index = -1;
		FightId = -1;
		IsUnLimitEvolve = false;
		IsCopy = false;
		InitFactorsByList();
		RefreshHasActiveSkill();
		InitAttrMap();
		RefreshCost();
		RefreshCardType();
	}

	public void InitDataByNpc(int cardId, int configId)
	{
		CardId = cardId;
		ConfigId = configId;
		CanUse = true;
		EvolveNum = 0;
		Index = -1;
		FightId = cardId;
		IsCopy = false;
		InitFactorsByList();
		RefreshHasActiveSkill();
		InitAttrMap();
		RefreshCost();
		RefreshCardType();
	}

	private void RefreshHasActiveSkill()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		PhantomBattleCard phantomBattleCardConfig = PhantomArenaConfig.Instance.GetPhantomBattleCardConfig(ConfigId);
		ActiveSkillId = phantomBattleCardConfig.ActiveSkillId;
		ClickActiveSkillId = phantomBattleCardConfig.DurableSkillId;
		CountSkillId = phantomBattleCardConfig.CountSkill;
	}

	private void InitAttrMap()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		AttrMap.Clear();
		PhantomBattleCard phantomBattleCardConfig = PhantomArenaConfig.Instance.GetPhantomBattleCardConfig(ConfigId);
		if (phantomBattleCardConfig.InitAttack().TryGetValue(0, out var value))
		{
			AttrMap[(PhantomBattleCardAttr)0] = value;
		}
		if (phantomBattleCardConfig.InitAttack().TryGetValue(1, out var value2))
		{
			AttrMap[(PhantomBattleCardAttr)1] = value2;
		}
		AttrMap[(PhantomBattleCardAttr)2] = phantomBattleCardConfig.Cost;
		if (phantomBattleCardConfig.InitAttack().TryGetValue(3, out var value3))
		{
			AttrMap[(PhantomBattleCardAttr)3] = value3;
		}
		if (phantomBattleCardConfig.InitAttack().TryGetValue(4, out var value4))
		{
			AttrMap[(PhantomBattleCardAttr)4] = value4;
		}
		if (phantomBattleCardConfig.InitAttack().TryGetValue(9, out var value5))
		{
			AttrMap[(PhantomBattleCardAttr)9] = value5;
		}
		if (phantomBattleCardConfig.InitAttack().TryGetValue(10, out var value6))
		{
			AttrMap[(PhantomBattleCardAttr)10] = value6;
		}
		if (phantomBattleCardConfig.InitAttack().TryGetValue(11, out var value7))
		{
			AttrMap[(PhantomBattleCardAttr)11] = value7;
		}
		if (phantomBattleCardConfig.InitAttack().TryGetValue(12, out var value8))
		{
			AttrMap[(PhantomBattleCardAttr)12] = value8;
		}
		if (phantomBattleCardConfig.InitAttack().TryGetValue(13, out var value9))
		{
			AttrMap[(PhantomBattleCardAttr)13] = value9;
		}
		if (phantomBattleCardConfig.InitAttack().TryGetValue(14, out var value10))
		{
			AttrMap[(PhantomBattleCardAttr)14] = value10;
		}
	}

	private void RefreshCost()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		PhantomBattleCard phantomBattleCardConfig = PhantomArenaConfig.Instance.GetPhantomBattleCardConfig(ConfigId);
		ConfigCost = phantomBattleCardConfig.Cost;
		UseCost = ((!IsFourCost) ? ConfigCost : 0);
	}

	private void RefreshCardType()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		PhantomBattleCard phantomBattleCardConfig = PhantomArenaConfig.Instance.GetPhantomBattleCardConfig(ConfigId);
		CardType = (EPhantomArenaCardType)phantomBattleCardConfig.Type;
	}

	public void RefreshFightData(PhantomBattleFighterInfo data)
	{
		PhantomBattleCardFighterInfoCtx phantomBattleCardFighterInfoCtx = data.PhantomBattleCardFighterInfoCtx;
		RefreshFightAttr(new Dictionary<int, int>((IDictionary<int, int>)phantomBattleCardFighterInfoCtx.Attrs));
		CardId = phantomBattleCardFighterInfoCtx.CardUid;
		ConfigId = phantomBattleCardFighterInfoCtx.CardConfId;
		Index = phantomBattleCardFighterInfoCtx.SlotIndex;
		FightId = data.UId;
		IsCopy = phantomBattleCardFighterInfoCtx.IsCopy;
		RefreshFactorsByList((IEnumerable<int>)phantomBattleCardFighterInfoCtx.Factors, (IEnumerable<int>)phantomBattleCardFighterInfoCtx.LockFactors);
		RefreshHasActiveSkill();
		CanUse = true;
		EvolveNum = phantomBattleCardFighterInfoCtx.EvolveCount;
		IsUnLimitEvolve = phantomBattleCardFighterInfoCtx.CanUnlimitedEvolve;
		RefreshCost();
		RefreshCardType();
		SkillData.RefreshData(phantomBattleCardFighterInfoCtx.SkillUnlockInfo);
	}

	public void RefreshFightAttr(Dictionary<int, int> battleAttrMap)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		LastEffectCount = CurEffectCount;
		AttrMap.Clear();
		foreach (KeyValuePair<int, int> item in battleAttrMap)
		{
			PhantomBattleCardAttr key = (PhantomBattleCardAttr)item.Key;
			AttrMap[key] = item.Value;
		}
		EventSystem.Instance.Emit(EEventName.PhantomArenaCardAttrRefresh, CardId);
	}

	private void InitFactorsByList()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		ExtraFactors.Clear();
		PhantomBattleCard phantomBattleCardConfig = PhantomArenaConfig.Instance.GetPhantomBattleCardConfig(ConfigId);
		UnActiveFactors = new List<int>(phantomBattleCardConfig.GetCardFactorIdBytes().ToArray());
		EventSystem.Instance.Emit(EEventName.PhantomArenaCardFactorsRefresh, CardId);
	}

	private void RefreshFactorsByList(IEnumerable<int> factors, IEnumerable<int> unActiveFactors)
	{
		ExtraFactors.Clear();
		UnActiveFactors.Clear();
		foreach (int factor in factors)
		{
			ExtraFactors.Add(factor);
		}
		foreach (int unActiveFactor in unActiveFactors)
		{
			UnActiveFactors.Add(unActiveFactor);
		}
		EventSystem.Instance.Emit(EEventName.PhantomArenaCardFactorsRefresh, CardId);
	}

	public void NotifyRefreshCardData(Dictionary<int, int> factorMap, IEnumerable<int> unActiveFactors, bool canUnlimitedEvolve)
	{
		ExtraFactors.Clear();
		UnActiveFactors.Clear();
		foreach (KeyValuePair<int, int> item in factorMap)
		{
			int key = item.Key;
			int value = item.Value;
			for (int i = 0; i < value; i++)
			{
				ExtraFactors.Add(key);
			}
		}
		foreach (int unActiveFactor in unActiveFactors)
		{
			UnActiveFactors.Add(unActiveFactor);
		}
		IsUnLimitEvolve = canUnlimitedEvolve;
		EventSystem.Instance.Emit(EEventName.PhantomArenaCardFactorsRefresh, CardId);
	}

	public int GetFightValueByAttr(PhantomBattleCardAttr attr)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if (AttrMap.TryGetValue(attr, out var value))
		{
			return value;
		}
		return 0;
	}

	public EPhantomArenaCardValueChangeType ValueChangeTypeByBuff(PhantomBattleCardAttr attr)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Invalid comparison between Unknown and I4
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected I4, but got Unknown
		PhantomBattleCard phantomBattleCardConfig = PhantomArenaConfig.Instance.GetPhantomBattleCardConfig(ConfigId);
		if (!AttrMap.TryGetValue(attr, out var value))
		{
			value = 0;
		}
		int num = 0;
		int value2;
		if ((int)attr == 2)
		{
			num = phantomBattleCardConfig.Cost;
		}
		else if (phantomBattleCardConfig.InitAttack().TryGetValue((int)attr, out value2))
		{
			num = value2;
		}
		if (value == num)
		{
			return EPhantomArenaCardValueChangeType.None;
		}
		if (value > num)
		{
			return EPhantomArenaCardValueChangeType.Add;
		}
		return EPhantomArenaCardValueChangeType.Subtract;
	}

	public (bool, EPhantomCardSettingFailReason) IsOtherCardCanEvolve(PhantomCardData card)
	{
		if (card.IsFourCost)
		{
			return (false, EPhantomCardSettingFailReason.FourCostCantEvolve);
		}
		if (IsFourCost)
		{
			return (false, EPhantomCardSettingFailReason.FourCostCantBeEvolved);
		}
		if (IsUnLimitEvolve)
		{
			return (true, EPhantomCardSettingFailReason.None);
		}
		if (CardType == EPhantomArenaCardType.Tool)
		{
			return (false, EPhantomCardSettingFailReason.ToolCantEvolve);
		}
		int configCost = card.ConfigCost;
		if (configCost == 1 && (EvolveNum > 0 || ConfigCost == 3))
		{
			return (false, EPhantomCardSettingFailReason.OneCostCantEvolveOther);
		}
		if (configCost == 3 && EvolveNum != 1)
		{
			return (false, EPhantomCardSettingFailReason.ThreeCostCantEvolveOther);
		}
		return (true, EPhantomCardSettingFailReason.None);
	}
}
