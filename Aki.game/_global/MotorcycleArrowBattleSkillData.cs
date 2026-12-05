using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Input;
using CSharpScript.Game.Module.GameMainView.Data;
using CSharpScript.Game.Module.SkillButtonUi;
using UnrealEngine;

public class MotorcycleArrowBattleSkillData : BattleSkillDataBase
{
	private bool IsEnableInternal;

	private readonly int SkillId;

	private Nullable SkillButtonConfig;

	private TMap<EKSC_AttrType, int>? AttrMap;

	private UKSC_AttrSet? AttrSet;

	private readonly EKSC_AttrType KscAttrId = (EKSC_AttrType)211;

	private readonly EKSC_AttrType MaxKscAttributeId = (EKSC_AttrType)210;

	private readonly Nullable FrameSpriteColor;

	private readonly Nullable MaxAttributeColor;

	private readonly string MaxAttributeEffect = "";

	private readonly string MaxAttributeEffectPc = "";

	public FOnKSCAttrChange? DelegateAttrChange;

	public FOnKSCAttrChange? DelegateMaxAttrChange;

	public MotorcycleArrowBattleSkillData(int skillId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		SkillId = skillId;
		IsVisibleInternal = false;
		string stringConfig = ConfigCommonParamById.GetStringConfig("MotorArrowSkillColor");
		if (!string.IsNullOrEmpty(stringConfig))
		{
			FrameSpriteColor = FColor.FromHex(stringConfig);
		}
		string stringConfig2 = ConfigCommonParamById.GetStringConfig("MotorArrowSkillEffectColor");
		if (!string.IsNullOrEmpty(stringConfig2))
		{
			FColor val = FColor.FromHex(stringConfig2);
			MaxAttributeColor = new FLinearColor(ref val);
		}
		string stringConfig3 = ConfigCommonParamById.GetStringConfig("MotorArrowSkillEffectPath");
		if (!string.IsNullOrEmpty(stringConfig3))
		{
			MaxAttributeEffect = stringConfig3;
		}
		string stringConfig4 = ConfigCommonParamById.GetStringConfig("MotorArrowSkillEffectPathPC");
		if (!string.IsNullOrEmpty(stringConfig4))
		{
			MaxAttributeEffectPc = stringConfig4;
		}
	}

	protected override void OnInitData()
	{
		if (SkillId != 0)
		{
			SkillButtonConfig = GetActiveSkillButtonConfig();
		}
	}

	private Nullable GetActiveSkillButtonConfig()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<SkillGameplayButton> configList = ConfigSkillGameplayButtonByGameplayType.GetConfigList(5, true);
		if (configList == null)
		{
			return null;
		}
		string actionName = GetActionName();
		for (int i = 0; i < configList.Count; i++)
		{
			SkillGameplayButton value = configList[i];
			if (value.ActionName == actionName)
			{
				return value;
			}
		}
		return null;
	}

	public override int GetSkillId()
	{
		return SkillId;
	}

	public override string? GetSkillTexturePath()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		ref Nullable skillButtonConfig = ref SkillButtonConfig;
		if (!skillButtonConfig.HasValue)
		{
			return null;
		}
		SkillGameplayButton valueOrDefault = skillButtonConfig.GetValueOrDefault();
		return valueOrDefault.SkillIcon;
	}

	public override EInputAction GetActionType()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		if (SkillButtonConfig.HasValue)
		{
			SkillGameplayButton value = SkillButtonConfig.Value;
			return (EInputAction)(byte)value.ButtonType;
		}
		return EInputAction.None;
	}

	public override ESkillButtonType GetButtonType()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		if (SkillButtonConfig.HasValue)
		{
			SkillGameplayButton value = SkillButtonConfig.Value;
			return (ESkillButtonType)value.ButtonType;
		}
		return ESkillButtonType.None;
	}

	public override Nullable GetFrameSpriteColor()
	{
		return FrameSpriteColor;
	}

	public override Nullable GetMaxAttributeColor()
	{
		return MaxAttributeColor;
	}

	public override string GetMaxAttributeEffectPath()
	{
		if (!Info.Instance.IsInTouch())
		{
			return MaxAttributeEffectPc;
		}
		return MaxAttributeEffect;
	}

	public override void RefreshIsEnable()
	{
		float attribute = GetAttribute();
		float maxAttribute = GetMaxAttribute();
		if (attribute >= maxAttribute && attribute > 0f)
		{
			IsEnableInternal = true;
		}
		else
		{
			IsEnableInternal = false;
		}
	}

	public override bool IsEnable()
	{
		return IsEnableInternal;
	}

	public override float GetAttribute()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (AttrMap == null)
		{
			return 0f;
		}
		int num = default;
		return AttrMap.TryGetValue(KscAttrId, ref num) ? num : 0;
	}

	public override float GetMaxAttribute()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (AttrMap == null)
		{
			return 0f;
		}
		int num = default;
		return AttrMap.TryGetValue(MaxKscAttributeId, ref num) ? num : 0;
	}

	public override bool HasAttribute()
	{
		return true;
	}

	public void InitAttrData(AKSC_Entity kscEntity)
	{
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		object obj;
		if (kscEntity == null)
		{
			obj = null;
		}
		else
		{
			UKSC_SkillComp skillComp = kscEntity.GetSkillComp();
			obj = ((skillComp != null) ? skillComp.AttrSet_ : null);
		}
		UKSC_AttrSet val = (UKSC_AttrSet)obj;
		TMap<EKSC_AttrType, int> val2 = ((val != null) ? val.Attrs_ : null);
		if (val2 == null)
		{
			Log.Instance.Error((ELogModule)69, (ELogAuthor)86, "[摩托战斗]技能按钮获取属性失败", default(ReadOnlySpan<(string, object)>));
			return;
		}
		Log.Instance.Info((ELogModule)69, (ELogAuthor)86, "[摩托战斗]技能按钮获取属性成功", default(ReadOnlySpan<(string, object)>));
		AttrMap = val2;
		AttrSet = val;
		DelegateAttrChange = DelegateUtils.ToManualReleaseDelegate<FOnKSCAttrChange>((Delegate)new Action<EKSC_AttrType, int>(OnAttrChange));
		val.AssignAttrListen(KscAttrId, ref DelegateAttrChange);
		DelegateMaxAttrChange = DelegateUtils.ToManualReleaseDelegate<FOnKSCAttrChange>((Delegate)new Action<EKSC_AttrType, int>(OnMaxAttrChange));
		val.AssignAttrListen(MaxKscAttributeId, ref DelegateMaxAttrChange);
		RefreshIsEnable();
	}

	private void OnAttrChange(EKSC_AttrType attrType, int value)
	{
		UpdateAttrChange();
	}

	private void OnMaxAttrChange(EKSC_AttrType attrType, int value)
	{
		UpdateAttrChange();
	}

	protected void UpdateAttrChange()
	{
		RefreshIsEnable();
		EventSystem.Instance.Emit(EEventName.OnSkillButtonAttributeRefresh, GetButtonType());
	}

	public void SetVisible(bool visible)
	{
		IsVisibleInternal = visible;
	}

	public void Clear()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		if (AttrSet != null)
		{
			if (DelegateAttrChange != null)
			{
				AttrSet.RemoveAttrListen(KscAttrId, ref DelegateAttrChange);
				DelegateAttrChange = null;
			}
			if (DelegateMaxAttrChange != null)
			{
				AttrSet.RemoveAttrListen(MaxKscAttributeId, ref DelegateMaxAttrChange);
				DelegateMaxAttrChange = null;
			}
			AttrSet = null;
		}
		DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<EKSC_AttrType, int>(OnAttrChange));
		DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<EKSC_AttrType, int>(OnMaxAttrChange));
	}
}
