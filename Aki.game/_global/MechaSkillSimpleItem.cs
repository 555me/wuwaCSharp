using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class MechaSkillSimpleItem : UiPanelBase
{
	private enum EComponents
	{
		SkillToggle,
		SkillIconSprite,
		LevelCounterTxt
	}

	private MechaSkillViewData? ViewData;

	private Action<int>? OnClickedAction;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUISprite)),
			(2, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnToggleClick)) };
	}

	protected override void OnBeforeShow()
	{
		Refresh();
	}

	public void SetOnClickedAction(Action<int> action)
	{
		OnClickedAction = action;
	}

	public void SetSkillTarget(MechaSkillViewData data)
	{
		ViewData = data;
	}

	public void Refresh()
	{
		ViewData.Refresh();
		RefreshView(ViewData);
	}

	public void SetToggleState(EToggleState state, bool fireEvent = false)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState(state, fireEvent, false, false);
	}

	public void SetToggleOnSelect(bool on)
	{
		UUIExtendToggle extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.bToggleOnSelect = on;
		}
	}

	public int GetSkillId()
	{
		return ViewData?.SkillId ?? 0;
	}

	private void OnToggleClick(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			OnClickedAction?.Invoke(ViewData.SkillId);
		}
	}

	private void RefreshView(MechaSkillViewData viewData)
	{
		if (!viewData.SkillConfig.HasValue)
		{
			Log.Instance.Error((ELogModule)357, (ELogAuthor)113, "机甲技能配置为空", new ReadOnlySpan<(string, object)>(("skillId", (object)viewData.SkillId)));
			return;
		}
		UUISprite sprite = GetSprite(1);
		string skillIcon = viewData.GetSkillIcon();
		bool flag = !string.IsNullOrEmpty(skillIcon);
		((UUIItem)sprite).SetUIActive(flag);
		if (flag)
		{
			SetSpriteByPath(skillIcon, sprite, setSize: false);
		}
		string skillTypeName = viewData.GetSkillTypeName();
		GetText(2).SetText(skillTypeName ?? "", true);
	}
}
