using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.RogueBattle;

public class RogueBattleRoleAffixDetailToggle : GridProxyAbstract<int>
{
	public int Id;

	public Action<int>? OnSelectCallback;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUIExtendToggle))
		};
	}

	private void OnClickExtendToggle(EToggleState _)
	{
		OnSelectCallback?.Invoke(GridIndex);
	}

	public override void Refresh(int id, bool isSelected, int gridIndex)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		Id = id;
		Nullable rogueResCharacterBuff = RogueBattleConfig.Instance.GetRogueResCharacterBuff(id);
		if (rogueResCharacterBuff.HasValue)
		{
			RogueResCharacterBuff value = rogueResCharacterBuff.Value;
			SetSpriteByPath(value.AffixIcon, GetSprite(0), setSize: false);
			UUIExtendToggle? extendToggle = GetExtendToggle(1);
			if (extendToggle != null)
			{
				extendToggle.SetToggleState((EToggleState)(isSelected ? 1 : 0), false, false, false);
			}
			UUIExtendToggle? extendToggle2 = GetExtendToggle(1);
			((FMulticastScriptDelegate)extendToggle2.OnStateChange).Clear();
			extendToggle2.OnStateChange.Add((Action<EToggleState>)OnClickExtendToggle);
		}
	}

	public override void OnSelected(bool fireEvent)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(1).SetToggleState((EToggleState)1, false, false, false);
	}

	public override void OnDeselected(bool fireEvent)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(1).SetToggleState((EToggleState)0, false, false, false);
	}
}
