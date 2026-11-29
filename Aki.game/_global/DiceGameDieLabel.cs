using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Core.Common;
using CSharpScript.Game.Ui;
using UnrealEngine;

internal sealed class DiceGameDieLabel : UiPanelBase
{
	private enum EComponents
	{
		DefaultPointArtText,
		InvalidPointArtText,
		GreenPointBackground,
		RedPointBackground,
		PnlGuide,
		DiceToggle,
		DefaultPointBackground
	}

	private const float LabelHeightOffset = 62f;

	internal int IncId;

	internal Action<int>? GamepadPressStarted;

	internal Action<int>? GamepadPressReleased;

	internal Action<int>? GamepadPressCancelled;

	private int? DisplayedPoint;

	private DiceGameDiceSelectionStyle? DisplayStyle;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIArtText));
		num2++;
		span[num2] = (1, typeof(UUIArtText));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (6, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(5);
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetBubbleUpToParent(false);
		}
		UUIItem val = ((ULGUIBehaviour)extendToggle).RootUIComp.Get();
		if (val != null)
		{
			val.SetBubbleUpToParent(false);
		}
		extendToggle.CanExecuteChange.Bind((Func<bool>)(() => false));
		extendToggle.OnPointDownCallBack.Bind((Action<EToggleState>)OnTogglePointerDown);
		extendToggle.OnPointUpCallBack.Bind((Action<EToggleState>)OnTogglePointerUp);
		extendToggle.OnPointCancelCallBack.Bind((Action<EToggleState>)OnTogglePointerCancel);
		SetGamepadInteractive(interactive: false);
	}

	private void OnTogglePointerDown(EToggleState _)
	{
		if (IncId > 0 && Info.Instance.IsInGamepad())
		{
			GamepadPressStarted?.Invoke(IncId);
		}
	}

	private void OnTogglePointerUp(EToggleState _)
	{
		if (IncId > 0 && Info.Instance.IsInGamepad())
		{
			GamepadPressReleased?.Invoke(IncId);
		}
	}

	private void OnTogglePointerCancel(EToggleState _)
	{
		if (IncId > 0 && Info.Instance.IsInGamepad())
		{
			GamepadPressCancelled?.Invoke(IncId);
		}
	}

	internal bool MatchesNavigationOwner(AActor? owner)
	{
		if (owner == null || !((UnrealObject)owner).IsValid() || RootItem == null || !((UnrealObject)RootItem).IsValid())
		{
			return false;
		}
		if (owner == ((UActorComponent)RootItem).GetOwner())
		{
			return true;
		}
		UUIExtendToggle extendToggle = GetExtendToggle(5);
		if (extendToggle != null && ((UnrealObject)extendToggle).IsValid())
		{
			return owner == ((UActorComponent)extendToggle).GetOwner();
		}
		return false;
	}

	internal void SetGamepadInteractive(bool interactive)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetRaycastTarget(interactive);
		}
		UUIExtendToggle extendToggle = GetExtendToggle(5);
		if (extendToggle != null && ((UnrealObject)extendToggle).IsValid())
		{
			((UUISelectableComponent)extendToggle).SetSelfInteractive(interactive);
			UUIItem val = ((ULGUIBehaviour)extendToggle).RootUIComp.Get();
			if (val != null && ((UnrealObject)val).IsValid() && val != RootItem)
			{
				val.SetRaycastTarget(interactive);
			}
		}
	}

	internal void Bind(int incId)
	{
		if (IncId != incId)
		{
			IncId = incId;
			DisplayedPoint = null;
			DisplayStyle = null;
		}
	}

	protected override void OnBeforeDestroy()
	{
		UUIExtendToggle extendToggle = GetExtendToggle(5);
		if (extendToggle != null && ((UnrealObject)extendToggle).IsValid())
		{
			((FScriptDelegate)extendToggle.CanExecuteChange).Unbind();
			((FScriptDelegate)extendToggle.OnPointDownCallBack).Unbind();
			((FScriptDelegate)extendToggle.OnPointUpCallBack).Unbind();
			((FScriptDelegate)extendToggle.OnPointCancelCallBack).Unbind();
		}
		GamepadPressStarted = null;
		GamepadPressReleased = null;
		GamepadPressCancelled = null;
	}

	internal void Refresh(int point, DiceGameDiceSelectionStyle style)
	{
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		if (DisplayedPoint != point || DisplayStyle != style)
		{
			((UUIItem)GetSprite(2)).SetUIActive(style == DiceGameDiceSelectionStyle.Green);
			((UUIItem)GetSprite(3)).SetUIActive(style == DiceGameDiceSelectionStyle.Red);
			DisplayStyle = style;
			DisplayedPoint = point;
			UUIArtText artText = GetArtText(0);
			UUIArtText artText2 = GetArtText(1);
			string text = point.ToString();
			artText.SetText(text);
			artText2.SetText(text);
			bool flag = style != DiceGameDiceSelectionStyle.Normal;
			Nullable val = ((UUIItem)artText).changeColor;
			((UUIItem)artText).SetChangeColor(flag, ref val);
			bool flag2 = style == DiceGameDiceSelectionStyle.Red;
			val = ((UUIItem)artText2).changeColor;
			((UUIItem)artText2).SetChangeColor(flag2, ref val);
			((UUIItem)artText).SetUIActive(style != DiceGameDiceSelectionStyle.Red);
			((UUIItem)artText2).SetUIActive(style == DiceGameDiceSelectionStyle.Red);
		}
	}

	internal void SetScreenPosition(FVector2D position, UUIItem canvasRoot)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		PlaceAtScreenPosition(GetRootItem(), position, canvasRoot, 62f);
	}

	internal static void PlaceAtScreenPosition(UUIItem root, FVector2D position, UUIItem canvasRoot, float heightOffset)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		FVector2D position2 = DiceGameUtil.ConvertScreenToCanvasPosition(position, canvasRoot);
		position2.Y -= heightOffset;
		root.SetAnchorOffset(DiceGameUtil.ConvertCanvasPositionToAnchorOffset(root, canvasRoot, position2));
	}

	internal UUIItem? GetGuidePanel()
	{
		return GetItem(4);
	}
}
