using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Prepare.RoleSelect;

public class PhantomArenaRoleSkillItem : GridProxyAbstract<PhantomArenaRoleSkillItemData>
{
	private static class EComponents
	{
		public const int ItemToggle = 0;

		public const int SkillTexture = 1;
	}

	protected bool IsSelected;

	protected PhantomArenaRoleSkillItemData? Data;

	public Action<int>? OnToggleSelect;

	public PhantomArenaRoleSkillItem()
	{
		GridIndex = -1;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUITexture))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnToggleSelectInternal)) };
	}

	public override void Refresh(PhantomArenaRoleSkillItemData data, bool isSelected, int gridIndex)
	{
		GridIndex = gridIndex;
		Data = data;
		SetTextureByPath(data.IconPath, GetTexture(1));
		SetSelected(isSelected);
	}

	private void OnToggleSelectInternal(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			OnToggleSelect?.Invoke(GridIndex);
		}
	}

	public override void OnSelected(bool fireEvent)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)1, false, false, false);
		}
	}

	public override void OnDeselected(bool fireEvent)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)0, false, false, false);
		}
	}

	public void SetSelected(bool isSelected)
	{
		if (IsSelected != isSelected)
		{
			IsSelected = isSelected;
			if (IsSelected)
			{
				OnSelected(fireEvent: false);
			}
			else
			{
				OnDeselected(fireEvent: false);
			}
		}
	}
}
