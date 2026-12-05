using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Input;
using CSharpScript.Game.Module.Battle;
using CSharpScript.Game.Module.SkillButtonUi;

namespace CSharpScript.Game.Module.BattleUi.Views;

public interface ISkillButtonData
{
	bool IsExploreAsFight { get; }

	bool IsEnableSlideControl { get; }

	int TotalCoolDownCustom { get; }

	bool HideCoolDownTextCustom { get; }

	EAttributeType AttributeId { get; }

	ESkillButtonAttributeUsageMode AttributeUsageMode { get; }

	int[]? AttributeUsageParams { get; }

	bool IsLimitCountCustom { get; }

	int RemainingCountCustom { get; }

	bool IsLimitCountVehicleSkill { get; }

	int RemainingCountVehicleSkill { get; }

	bool IsEnableDotIndicator { get; }

	int DotIndicatorCount { get; }

	bool IsEnable();

	bool IsVisible();

	bool IsEnableInput();

	void RefreshIsEnable();

	ESkillButtonType GetButtonType();

	bool GetExploreSkillChange();

	void SetExploreSkillChange(bool isExploreSkillChange);

	bool HasConfigFollower();

	SkillButtonTypeFormationData? GetFormationData();

	EInputAction GetActionType();

	string GetInputAction();

	bool IsEnableLongPress();

	bool IsShowLongPress();

	bool GetIsLongPressing();

	bool GetIsConfigShowLongPress();

	bool? GetIsLongPressControlCamera();

	double GetLongPressTime();

	double GetLongPressDuration();

	void RefreshLongPressTime();

	void RefreshLongPressDuration();

	float GetRemainingCoolDownCustom();

	float GetSkillRemainingCoolDown();

	bool HasCdComponent();

	bool IsCdVisible();

	int GetSkillId();

	string? GetSkillIconName();

	string? GetActionName();

	string? GetSkillTexturePath();

	bool IsSkillIdChangeByTag();

	bool? IsMultiStageSkill();

	string? GetMultiSkillTexturePath();

	MultiSkillInfo? GetMultiSkillInfo();

	GroupSkillCdInfo? GetGroupSkillCdInfo();

	bool HasAttribute();

	float GetAttribute();

	float GetMaxAttribute();

	string? GetMaxAttributeEffectPath();

	Nullable GetMaxAttributeColor();

	int GetMaxAttributeBurstEffectId();

	Nullable GetMaxAttributeBurstEffectConfig();

	bool IsVehicleSkillInCd();

	(double remainTime, double totalTime) GetVehicleSkillCd();

	void InitVehicleHandle();

	bool IsSkillInItemUseBuffCd();

	(double remainTime, double totalTime) GetEquippedItemUsingBuffCd();

	bool IsSkillInItemUseSkillCd();

	(double remainTime, double totalTime) GetEquippedItemUsingSkillCd();

	Nullable GetFrameSpriteColor();

	Nullable GetCdCompletedEffectConfig();

	Nullable GetDynamicEffectConfig();

	int GetCdCompletedEffectId();

	List<EInputAction>? GetValidSharedHoldRingFxActions();
}
