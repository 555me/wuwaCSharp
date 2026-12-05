using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikeInstanceEntrySelectItem : GridProxyAbstract<RougePopularEntrie>
{
	public class ERoguelikeInstanceEntrySelectItem
	{
		public const int TextureIcon = 0;

		public const int TxtTitle = 1;

		public const int TxtBuffNumber = 2;

		public const int TxtDescription = 3;

		public const int ExtendToggle = 4;
	}

	public Action<int, bool, UUIExtendToggle>? OnSelectBuff;

	public Func<UUIExtendToggle, bool>? CheckCanExecuteChange;

	public int DataId;

	public override void Refresh(RougePopularEntrie data, bool isSelected, int gridIndex)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		DataId = data.Id;
		bool flag = RoguelikeInstanceEntrySelectView.SelectIndexList.Contains(data.Id);
		UUIExtendToggle? extendToggle = GetExtendToggle(4);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)(flag ? 1 : 0), false, false, false);
		}
		UUIExtendToggle? extendToggle2 = GetExtendToggle(4);
		if (extendToggle2 == null || !((FScriptDelegate)extendToggle2.CanExecuteChange).IsBound())
		{
			UUIExtendToggle? extendToggle3 = GetExtendToggle(4);
			if (extendToggle3 != null)
			{
				((FScriptDelegate)extendToggle3.CanExecuteChange).Unbind();
			}
		}
		UUIExtendToggle? extendToggle4 = GetExtendToggle(4);
		if (extendToggle4 != null)
		{
			extendToggle4.CanExecuteChange.Bind((Func<bool>)(() => CheckCanExecuteChange == null || CheckCanExecuteChange(GetExtendToggle(4))));
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(1), data.Title);
		if (data.Category == 0)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(2), "Roguelike_Instance_Entry_Buff_Number", new _003C_003Ez__ReadOnlySingleElementList<object>(Math.Abs(data.Rate / 100).ToString()));
		}
		else if (data.Category == 1)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(2), "Roguelike_Instance_Entry_DeBuff_Number", new _003C_003Ez__ReadOnlySingleElementList<object>(Math.Abs(data.Rate / 100).ToString()));
		}
		SetTextureByPath(data.Icon, GetTexture(0));
		LguiUtil.Instance.SetLocalTextNew(GetText(3), data.Describe, data.DescriptionParam());
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIExtendToggle));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(4);
		if (extendToggle != null)
		{
			extendToggle.OnStateChange.Add((Action<EToggleState>)OnToggleStateChange);
		}
	}

	protected void OnToggleStateChange(EToggleState state)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		if (OnSelectBuff != null)
		{
			OnSelectBuff(DataId, (int)state == 1, GetExtendToggle(4));
		}
	}

	public bool IsToggleSelected()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		return (int)GetExtendToggle(4).GetToggleState() == 1;
	}

	public void SetToggleInteractive(bool isInteractive)
	{
		((UUISelectableComponent)GetExtendToggle(4)).SetSelfInteractive(isInteractive);
	}
}
