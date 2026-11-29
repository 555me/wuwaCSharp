using System;
using System.Collections.Generic;
using Aki.Game.RedDot.RedDots.VehicleSystem;
using CSharpScript.Game.Common.Event;

namespace Aki.Game.RedDot.RedDots.MechaSystem;

public abstract class RedDotMechaDevelopBase : RedDotVehicleBase
{
	protected virtual bool CheckAttributeTabEvents => false;

	protected virtual bool CheckDiyTabEvents => false;

	protected virtual bool CheckSkillTabEvents => false;

	protected virtual bool CheckStuntTabEvents => false;

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.OnFunctionOpenUpdate, (Delegate)new Action<EFunctionType, bool>(OnFunctionOpenUpdate));
		EventSystem.Instance.Add(EEventName.OnFunctionOpenUpdateNotify, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.MechaDiyEquippedChange, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.MechaGrowthInfoChanged, (Action)EventCheck);
		if (CheckAttributeTabEvents || CheckSkillTabEvents)
		{
			EventSystem.Instance.Add(EEventName.OnLoadingNetDataDone, (Action)EventCheck);
			EventSystem.Instance.Add(EEventName.OnResponseCommonItemFinished, (Action)EventCheck);
			EventSystem.Instance.Add(EEventName.OnCommonItemCountAnyChange, (Delegate)new Action<int, int>(OnCommonItemCountAnyChange));
			EventSystem.Instance.Add(EEventName.MechaLevelUp, (Delegate)new Action<int, int, int>(OnMechaLevelUp));
		}
		if (CheckDiyTabEvents)
		{
			EventSystem.Instance.Add(EEventName.MechaDiyRedDotChanged, (Action)EventCheck);
		}
		if (CheckSkillTabEvents)
		{
			EventSystem.Instance.Add(EEventName.MechaSkillLevelUp, (Delegate)new Action<int>(OnSkillLevelUp));
			EventSystem.Instance.Add(EEventName.OnPlayerCurrencyChange, (Delegate)new Action<int>(OnPlayerCurrencyChange));
		}
		if (CheckStuntTabEvents)
		{
			EventSystem.Instance.Add(EEventName.MechaStuntUnlockChanged, (Delegate)new Action<EMechaStuntType, IReadOnlyList<int>>(OnStuntUnlockChanged));
			EventSystem.Instance.Add(EEventName.MechaPendingStuntRedDotUpdated, (Action)EventCheck);
			EventSystem.Instance.Add(EEventName.MechaStuntViewed, (Delegate)new Action<EMechaStuntType, int>(OnStuntViewed));
		}
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.OnFunctionOpenUpdate, (Delegate)new Action<EFunctionType, bool>(OnFunctionOpenUpdate));
		EventSystem.Instance.Remove(EEventName.OnFunctionOpenUpdateNotify, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.MechaGrowthInfoChanged, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.MechaDiyEquippedChange, (Action)EventCheck);
		if (CheckAttributeTabEvents || CheckSkillTabEvents)
		{
			EventSystem.Instance.Remove(EEventName.OnLoadingNetDataDone, (Action)EventCheck);
			EventSystem.Instance.Remove(EEventName.OnResponseCommonItemFinished, (Action)EventCheck);
			EventSystem.Instance.Remove(EEventName.OnCommonItemCountAnyChange, (Delegate)new Action<int, int>(OnCommonItemCountAnyChange));
			EventSystem.Instance.Remove(EEventName.MechaLevelUp, (Delegate)new Action<int, int, int>(OnMechaLevelUp));
		}
		if (CheckDiyTabEvents)
		{
			EventSystem.Instance.Remove(EEventName.MechaDiyRedDotChanged, (Action)EventCheck);
		}
		if (CheckSkillTabEvents)
		{
			EventSystem.Instance.Remove(EEventName.MechaSkillLevelUp, (Delegate)new Action<int>(OnSkillLevelUp));
			EventSystem.Instance.Remove(EEventName.OnPlayerCurrencyChange, (Delegate)new Action<int>(OnPlayerCurrencyChange));
		}
		if (CheckStuntTabEvents)
		{
			EventSystem.Instance.Remove(EEventName.MechaStuntUnlockChanged, (Delegate)new Action<EMechaStuntType, IReadOnlyList<int>>(OnStuntUnlockChanged));
			EventSystem.Instance.Remove(EEventName.MechaPendingStuntRedDotUpdated, (Action)EventCheck);
			EventSystem.Instance.Remove(EEventName.MechaStuntViewed, (Delegate)new Action<EMechaStuntType, int>(OnStuntViewed));
		}
	}

	protected virtual bool IsStuntTypeRelevant(EMechaStuntType stuntType)
	{
		return false;
	}

	protected override void OnFunctionOpenUpdate(EFunctionType functionType, bool isOpen)
	{
		if (functionType == EFunctionType.MechaDevelop)
		{
			EventCheck();
		}
	}

	protected override void OnCommonItemCountAnyChange(int itemId, int count)
	{
		if (CheckSkillTabEvents || itemId == MechaSystemConfig.Instance.ExpItemId)
		{
			EventCheck();
		}
	}

	private void OnMechaLevelUp(int modelId, int fromLevel, int toLevel)
	{
		EventCheck();
	}

	private void OnSkillLevelUp(int skillId)
	{
		EventCheck();
	}

	private void OnStuntUnlockChanged(EMechaStuntType stuntType, IReadOnlyList<int> stuntIds)
	{
		if (IsStuntTypeRelevant(stuntType))
		{
			EventCheck();
		}
	}

	private void OnStuntViewed(EMechaStuntType stuntType, int stuntId)
	{
		if (IsStuntTypeRelevant(stuntType))
		{
			EventCheck();
		}
	}
}
