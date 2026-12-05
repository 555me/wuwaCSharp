using System;
using UnrealEngine;

public class CommonRoleSkillBranchSwitchFunction
{
	public SkillBranchSwitchItemGroup[]? SkillItemGroups;

	public Action<int>? SwitchBranchHandler;

	public UUIExtendToggle? Toggle;

	public Action<string, UUISprite, bool>? SetSpriteByPath;

	public void OnToggleStateChange(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		int num = (((int)state != 1) ? 1 : 0);
		SetActiveBranchIndex(num);
		SwitchBranchHandler?.Invoke(num);
	}

	private void SetSkillBranchState(int index, bool state)
	{
		SkillBranchSwitchItemGroup[]? skillItemGroups = SkillItemGroups;
		((skillItemGroups != null) ? skillItemGroups[index] : null)?.ActiveIndexHandler?.Invoke(state);
	}

	public void SetActiveBranchIndex(int index)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? toggle = Toggle;
		if (toggle != null)
		{
			toggle.SetToggleState((EToggleState)(index != 1), false, false, false);
		}
		for (int i = 0; i < SkillItemGroups?.Length; i++)
		{
			SetSkillBranchState(i, i == index);
		}
	}

	public void RefreshIcon(Func<int, string> handler)
	{
		for (int i = 0; i < SkillItemGroups?.Length; i++)
		{
			SkillBranchSwitchItemGroup[]? skillItemGroups = SkillItemGroups;
			UUISprite val = ((skillItemGroups != null) ? skillItemGroups[i].SpriteTagIcon : null);
			if (val != null)
			{
				SetSpriteByPath?.Invoke(handler(i), val, arg3: false);
			}
		}
	}
}
