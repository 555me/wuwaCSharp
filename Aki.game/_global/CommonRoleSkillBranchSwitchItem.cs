using System;
using CSharpScript.Game.Ui;
using UnrealEngine;

public abstract class CommonRoleSkillBranchSwitchItem : UiPanelBase
{
	protected CommonRoleSkillBranchSwitchFunction? CommonRoleSkillBranchSwitchFunction;

	public Action<int>? SwitchBranchHandler;

	protected abstract SkillBranchSwitchItemGroup[] CollectBranchItems();

	protected abstract UUIExtendToggle GetBranchToggle();

	protected CommonRoleSkillBranchSwitchFunction CreateCommonRoleSkillBranchSwitchFunction()
	{
		return new CommonRoleSkillBranchSwitchFunction
		{
			Toggle = GetBranchToggle(),
			SkillItemGroups = CollectBranchItems(),
			SetSpriteByPath = (string path, UUISprite uiSprite, bool setSize) =>
			{
				SetSpriteByPath(path, uiSprite, setSize);
			},
			SwitchBranchHandler = SwitchBranchHandler
		};
	}

	protected override void OnStart()
	{
		CommonRoleSkillBranchSwitchFunction = CreateCommonRoleSkillBranchSwitchFunction();
	}

	protected void OnToggleStateChange(EToggleState state)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		CommonRoleSkillBranchSwitchFunction?.OnToggleStateChange(state);
	}

	public void SetActiveBranchIndex(int index)
	{
		CommonRoleSkillBranchSwitchFunction?.SetActiveBranchIndex(index);
	}

	public void RefreshIcon(Func<int, string> handler)
	{
		CommonRoleSkillBranchSwitchFunction?.RefreshIcon(handler);
	}

	public void SetToggleInteractive(bool interactive)
	{
		UUIExtendToggle branchToggle = GetBranchToggle();
		if (branchToggle != null)
		{
			((UUISelectableComponent)branchToggle).SetSelfInteractive(interactive);
		}
	}
}
