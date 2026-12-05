using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikeRoleAffixDetailToggle : GridProxyAbstract<int>
{
	private class EComponent
	{
		public const int SpriteIcon = 0;

		public const int ExtendToggle = 1;
	}

	public int Id;

	public Action<int>? OnSelectCallback;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIExtendToggle));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action<EToggleState>(OnClickExtendToggle));
		BtnBindInfo = list2;
	}

	private void OnClickExtendToggle(EToggleState toggleState)
	{
		OnSelectCallback?.Invoke(GridIndex);
	}

	public override void Refresh(int id, bool isSelected, int gridIndex)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		Id = id;
		Nullable rogueCharacterBuffConfig = RoguelikeConfig.Instance.GetRogueCharacterBuffConfig(id);
		if (rogueCharacterBuffConfig.HasValue)
		{
			RogueCharacterBuff value = rogueCharacterBuffConfig.Value;
			SetSpriteByPath(value.AffixIcon, GetSprite(0), setSize: false);
			UUIExtendToggle? extendToggle = GetExtendToggle(1);
			if (extendToggle != null)
			{
				extendToggle.SetToggleState((EToggleState)(isSelected ? 1 : 0), false, false, false);
			}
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
