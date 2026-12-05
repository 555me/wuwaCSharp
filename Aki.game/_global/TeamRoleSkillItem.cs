using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class TeamRoleSkillItem : GridProxyAbstract<TeamRoleSkillData>
{
	private enum EChildType
	{
		IconSprite,
		ExtendToggle
	}

	private TeamRoleSkillData? Data;

	public Action<EToggleState, TeamRoleSkillData>? Callback;

	protected override void OnStart()
	{
		GetExtendToggle(1).OnStateChange.Add((Action<EToggleState>)((EToggleState state) =>
		{
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			if (Data != null)
			{
				Callback?.Invoke(state, Data);
			}
		}));
	}

	protected override void OnBeforeDestroy()
	{
		((FMulticastScriptDelegate)GetExtendToggle(1).OnStateChange).Clear();
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUIExtendToggle))
		};
	}

	public override void OnSelected(bool fireEvent)
	{
		GetExtendToggle(1).SetToggleStateForce((EToggleState)1, false, false, false);
	}

	public override void OnDeselected(bool fireEvent)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(1).SetToggleState((EToggleState)0, false, false, false);
	}

	public override void Refresh(TeamRoleSkillData data, bool isSelected, int gridIndex)
	{
		Data = data;
		SetSpriteByPath(data.SkillIcon, GetSprite(0), setSize: false);
	}

	public void BindOnSkillStateChange(Action<EToggleState, TeamRoleSkillData> callback)
	{
		Callback = callback;
	}
}
