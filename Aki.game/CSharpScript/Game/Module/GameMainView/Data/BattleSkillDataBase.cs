using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Aki.Protocol;
using CSharpScript.Game.Input;
using CSharpScript.Game.Module.Battle;
using CSharpScript.Game.Module.BattleUi.Views;
using CSharpScript.Game.Module.SkillButtonUi;

namespace CSharpScript.Game.Module.GameMainView.Data;

public abstract class BattleSkillDataBase : ISkillButtonData
{
	private string ActionName = "";

	private bool IsExploreSkillChange;

	public int MaxAttributeId;

	protected bool IsShowLongPressInternal;

	protected float LongPressDuration;

	protected bool IsConfigShowLongPress;

	protected bool IsVisibleInternal = true;

	public bool IsExploreAsFight { get; }

	public ESkillButtonAttributeUsageMode AttributeUsageMode { get; }

	public int[]? AttributeUsageParams { get; }

	public EAttributeType AttributeId
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
	}

	public bool IsEnableSlideControl { get; }

	public bool IsLimitCountCustom { get; }

	public int RemainingCountCustom { get; }

	public int TotalCoolDownCustom { get; }

	public bool HideCoolDownTextCustom { get; }

	public bool IsLimitCountVehicleSkill { get; }

	public int RemainingCountVehicleSkill { get; }

	public EInputAction[]? SharedHoldRingFxActions { get; }

	public bool IsEnableDotIndicator { get; }

	public int DotIndicatorCount { get; }

	public void InitData(string actionName)
	{
		ActionName = actionName;
		OnInitData();
	}

	protected virtual void OnInitData()
	{
	}

	public virtual EInputAction GetActionType()
	{
		return EInputAction.None;
	}

	public string GetInputAction()
	{
		return GetActionName();
	}

	public virtual bool IsEnableInput()
	{
		return true;
	}

	public virtual double GetLongPressTime()
	{
		return 0.0;
	}

	public virtual void RefreshLongPressTime()
	{
	}

	public virtual bool? GetIsLongPressControlCamera()
	{
		return false;
	}

	public string? GetActionName()
	{
		return ActionName;
	}

	public virtual bool? IsMultiStageSkill()
	{
		return false;
	}

	public virtual string GetMultiSkillTexturePath()
	{
		return "";
	}

	public virtual string? GetSkillTexturePath()
	{
		return "";
	}

	public virtual int GetSkillId()
	{
		return 0;
	}

	public virtual string? GetSkillIconName()
	{
		return "";
	}

	public virtual MultiSkillInfo? GetMultiSkillInfo()
	{
		return null;
	}

	public virtual GroupSkillCdInfo? GetGroupSkillCdInfo()
	{
		return null;
	}

	public virtual bool HasCdComponent()
	{
		return false;
	}

	public virtual float GetSkillRemainingCoolDown()
	{
		return 0f;
	}

	public virtual bool IsCdVisible()
	{
		return false;
	}

	public virtual void RefreshIsEnable()
	{
	}

	public virtual bool IsVehicleSkillInCd()
	{
		return false;
	}

	public virtual float GetRemainingCoolDownCustom()
	{
		return 0f;
	}

	public virtual float GetAttribute()
	{
		return 0f;
	}

	public virtual float GetMaxAttribute()
	{
		return 0f;
	}

	public virtual ESkillButtonType GetButtonType()
	{
		return ESkillButtonType.None;
	}

	public virtual bool IsSkillInItemUseCd()
	{
		return false;
	}

	public virtual bool IsEquippedItemBanReqUse()
	{
		return false;
	}

	public virtual bool IsSkillInItemUseBuffCd()
	{
		return false;
	}

	public virtual (double, double) GetEquippedItemUsingBuffCd()
	{
		return (0.0, 0.0);
	}

	public virtual bool IsSkillInItemUseSkillCd()
	{
		return false;
	}

	public virtual (double, double) GetEquippedItemUsingSkillCd()
	{
		return (0.0, 0.0);
	}

	public virtual (double, double) GetVehicleSkillCd()
	{
		return (0.0, 0.0);
	}

	public bool GetExploreSkillChange()
	{
		return IsExploreSkillChange;
	}

	public void SetExploreSkillChange(bool isExploreSkillChange)
	{
		IsExploreSkillChange = isExploreSkillChange;
	}

	public virtual string GetMaxAttributeEffectPath()
	{
		return "";
	}

	public virtual Nullable GetMaxAttributeColor()
	{
		return null;
	}

	public virtual Nullable GetDynamicEffectConfig()
	{
		return null;
	}

	public virtual int GetCdCompletedEffectId()
	{
		return 0;
	}

	public virtual Nullable GetCdCompletedEffectConfig()
	{
		return null;
	}

	public virtual bool HasConfigFollower()
	{
		return false;
	}

	public virtual Nullable GetFrameSpriteColor()
	{
		return null;
	}

	public virtual bool HasAttribute()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		if ((int)AttributeId != 0)
		{
			return MaxAttributeId != 0;
		}
		return false;
	}

	public virtual bool IsEnable()
	{
		return true;
	}

	public virtual void InitVehicleHandle()
	{
	}

	public bool IsShowLongPress()
	{
		return IsShowLongPressInternal;
	}

	public virtual void RefreshIsShowLongPress()
	{
	}

	public virtual void RefreshLongPressDuration()
	{
	}

	public double GetLongPressDuration()
	{
		return LongPressDuration;
	}

	public virtual bool GetIsLongPressing()
	{
		return false;
	}

	public bool GetIsConfigShowLongPress()
	{
		return IsConfigShowLongPress;
	}

	public void SetIsConfigShowLongPress(bool value)
	{
		IsConfigShowLongPress = value;
	}

	public bool IsVisible()
	{
		return IsVisibleInternal;
	}

	public virtual int GetMaxAttributeBurstEffectId()
	{
		return 0;
	}

	public virtual Nullable GetMaxAttributeBurstEffectConfig()
	{
		return null;
	}

	public virtual bool IsEnableLongPress()
	{
		return false;
	}

	public virtual SkillButtonTypeFormationData? GetFormationData()
	{
		return null;
	}

	public virtual bool IsSkillIdChangeByTag()
	{
		return false;
	}

	public List<EInputAction>? GetValidSharedHoldRingFxActions()
	{
		return null;
	}
}
