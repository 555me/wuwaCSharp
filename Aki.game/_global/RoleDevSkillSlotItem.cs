using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class RoleDevSkillSlotItem : UiPanelBase
{
	private enum EComponent
	{
		SpriteSkill,
		SpriteLock,
		TxtSkillNum,
		BtnSkillSlot
	}

	private int RoleId;

	private int SkillNodeId;

	private int CurrentLevel;

	private int NormalTargetLevel;

	private int PerfectTargetLevel;

	private bool IsPerfectPlan;

	private bool IsForecastRole;

	private Action? ClickCallback;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISpriteTransition)),
			(1, typeof(UUISprite)),
			(2, typeof(UUIText)),
			(3, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)> { (3, new Action(OnSkillSlotClick)) };
	}

	public void Refresh(ISkillSlotExtendData? data)
	{
		if (data != null)
		{
			RoleId = data.RoleId;
			SkillNodeId = data.SkillNodeId;
			CurrentLevel = data.CurrentLevel;
			NormalTargetLevel = data.NormalTargetLevel;
			PerfectTargetLevel = data.PerfectTargetLevel;
			IsForecastRole = RoleDevUtils.GetRoleTypeTagByRoleId(RoleId) == ERoleTypeTag.Forecast;
			RefreshSkillIcon();
			RefreshSkillLevel();
			RefreshLockState();
			bool selfInteractive = RoleModel.Instance.GetRoleInstanceById(RoleId) != null;
			UUIButtonComponent? button = GetButton(3);
			if (button != null)
			{
				((UUISelectableComponent)button).SetSelfInteractive(selfInteractive);
			}
		}
	}

	private void RefreshSkillIcon()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		if (IsForecastRole)
		{
			return;
		}
		Nullable skillTreeNode = RoleSkillConfig.Instance.GetSkillTreeNode(SkillNodeId);
		if (!skillTreeNode.HasValue)
		{
			return;
		}
		UUISpriteTransition uiSpriteTransition = GetUiSpriteTransition(0);
		if (uiSpriteTransition == null)
		{
			return;
		}
		string text = null;
		SkillTree value = skillTreeNode.Value;
		if (value.SkillId > 0)
		{
			RoleSkillConfig instance = RoleSkillConfig.Instance;
			value = skillTreeNode.Value;
			Nullable skillConfigById = instance.GetSkillConfigById(value.SkillId);
			if (skillConfigById.HasValue)
			{
				Skill value2 = skillConfigById.Value;
				text = value2.Icon;
			}
		}
		else
		{
			value = skillTreeNode.Value;
			text = value.PropertyNodeIcon;
		}
		if (!string.IsNullOrEmpty(text))
		{
			UniTaskExtensions.Forget(SetSpriteTransitionByPath(text, uiSpriteTransition, (EUISelectableSelectionState)5));
		}
	}

	private void RefreshSkillLevel()
	{
		UUIText text = GetText(2);
		if (text == null)
		{
			return;
		}
		if (IsForecastRole)
		{
			LguiUtil.Instance.SetLocalText(text, "LevelRichText", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { 1, 10 }));
		}
		else if (IsPerfectPlan)
		{
			string text2 = $"Lv.{CurrentLevel}/{PerfectTargetLevel}";
			if (CurrentLevel >= PerfectTargetLevel)
			{
				LguiUtil.Instance.SetLocalTextNew(text, "RoleProject_SkillLevel01", text2);
			}
			else
			{
				LguiUtil.Instance.SetLocalTextNew(text, "RoleProject_SkillLevel02", text2);
			}
		}
		else
		{
			string text3 = $"Lv.{CurrentLevel}/{NormalTargetLevel}";
			if (CurrentLevel >= NormalTargetLevel)
			{
				LguiUtil.Instance.SetLocalTextNew(text, "RoleProject_SkillLevel01", text3);
			}
			else
			{
				LguiUtil.Instance.SetLocalTextNew(text, "RoleProject_SkillLevel02", text3);
			}
		}
	}

	private void RefreshLockState()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		bool isForecastRole = IsForecastRole;
		UUISprite? sprite = GetSprite(1);
		UUISpriteTransition uiSpriteTransition = GetUiSpriteTransition(0);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(isForecastRole);
		}
		if (uiSpriteTransition != null)
		{
			((ULGUIBehaviour)uiSpriteTransition).RootUIComp.Get().SetUIActive(!isForecastRole);
		}
		if (uiSpriteTransition != null)
		{
			UUIItem val = ((ULGUIBehaviour)uiSpriteTransition).RootUIComp.Get();
			bool flag = isForecastRole;
			Nullable val2 = ((ULGUIBehaviour)uiSpriteTransition).RootUIComp.Get().changeColor;
			val.SetChangeColor(flag, ref val2);
		}
	}

	public void SetIsPerfectPlan(bool isPerfectPlan)
	{
		IsPerfectPlan = isPerfectPlan;
	}

	public void SetClickCallback(Action callback)
	{
		ClickCallback = callback;
	}

	private void OnSkillSlotClick()
	{
		ClickCallback?.Invoke();
	}
}
