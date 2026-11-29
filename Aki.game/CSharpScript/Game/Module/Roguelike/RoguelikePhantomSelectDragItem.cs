using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikePhantomSelectDragItem : GridProxyAbstract<IPhantomSelectItemData>
{
	private class EComponents
	{
		public const int TogSelf = 0;

		public const int TexPhantom = 1;

		public const int ItemLock = 2;
	}

	public Action<IPhantomSelectItemData, bool>? OnSelectCallback;

	public Func<bool, bool>? CanToggleStateChange;

	private IPhantomSelectItemData? CurrentData;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnClickToggle));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		GetExtendToggle(0).CanExecuteChange.Bind((Func<bool>)CanToggleStateChangeInternal);
	}

	private bool CanToggleStateChangeInternal()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Invalid comparison between Unknown and I4
		if (CanToggleStateChange != null)
		{
			EToggleState toggleState = GetExtendToggle(0).GetToggleState();
			return CanToggleStateChange((int)toggleState == 1);
		}
		return true;
	}

	private void OnClickToggle(EToggleState toggleState)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		OnSelectCallback?.Invoke(CurrentData, (int)toggleState == 1);
	}

	public void SetToggleInteractive(bool bInteract)
	{
		((UUISelectableComponent)GetExtendToggle(0)).SetSelfInteractive(bInteract);
	}

	public override void Refresh(IPhantomSelectItemData data, bool isSelected, int gridIndex)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		CurrentData = data;
		GetItem(2).SetUIActive(data.IsLock);
		Nullable roguePhantomConfig = RoguelikeConfig.Instance.GetRoguePhantomConfig(data.PhantomId);
		if (roguePhantomConfig.HasValue)
		{
			RoguePokemon value = roguePhantomConfig.Value;
			SetTextureByPath(value.PokemonIcon, GetTexture(1));
		}
	}

	public override void OnDeselected(bool fireEvent)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)0, fireEvent, false, false);
	}

	public override void OnSelected(bool fireEvent)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)1, fireEvent, false, false);
	}
}
