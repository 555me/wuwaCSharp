using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.RogueBattle;

public class RougeBattleAttributeBuffItem : GridProxyAbstract<int>
{
	private int BuffId;

	public Action<int>? OnClickCall;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUISprite)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIExtendToggle)),
			(12, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (11, new Action<EToggleState>(OnClick)) };
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		BuffId = data;
		UUIItem? item = GetItem(10);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		Nullable rogueResCharacterBuff = RogueBattleConfig.Instance.GetRogueResCharacterBuff(BuffId);
		RogueResCharacterBuff value = rogueResCharacterBuff.Value;
		SetSpriteByPath(value.AffixIcon, GetSprite(9), setSize: false);
	}

	private void OnClick(EToggleState state)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(11);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)0, false, false, false);
		}
		OnClickCall?.Invoke(BuffId);
	}
}
