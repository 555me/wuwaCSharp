using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Prepare.DeckBuilder;

public class DeckBuilderElementTabItem : GridProxyAbstract<ICardTabItemData>
{
	private static class EComponents
	{
		public const int ItemToggle = 0;

		public const int ElementTexture = 1;

		public const int LightSprite1 = 2;

		public const int LightSprite2 = 3;

		public const int RedDotItem = 4;

		public const int DisableItem = 5;

		public const int MaxItem = 6;
	}

	protected ICardTabItemData? Data;

	public Action<int>? OnToggleSelect;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUITexture)),
			(2, typeof(UUISprite)),
			(3, typeof(UUISprite)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnToggleSelectInternal)) };
	}

	private void OnToggleSelectInternal(EToggleState toggleState)
	{
		OnToggleSelect?.Invoke(GridIndex);
	}

	public override void Refresh(ICardTabItemData data, bool isSelected, int gridIndex)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		SetTextureShowUntilLoaded(data.TabTexturePath, GetTexture(1));
		FColor color = FColor.FromHex(data.TabElementColor);
		((UUIItem)GetSprite(2)).SetColor(color);
		((UUIItem)GetSprite(3)).SetColor(color);
		if (isSelected)
		{
			OnSelected(fireEvent: false);
		}
		else
		{
			OnDeselected(fireEvent: false);
		}
		RefreshRedDotState();
		RefreshDisableState();
		RefreshMaxState();
	}

	public override void OnSelected(bool fireEvent)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)1, fireEvent, false, false);
		}
	}

	public override void OnDeselected(bool fireEvent)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)0, fireEvent, false, false);
		}
	}

	public void RefreshRedDotState()
	{
		GetItem(4).SetUIActive(Data.ShowRedDot);
	}

	public void RefreshDisableState()
	{
		GetItem(5).SetUIActive(Data.IsDisable);
	}

	public void RefreshMaxState()
	{
		GetItem(6).SetUIActive(Data.IsArrivedMax);
	}
}
