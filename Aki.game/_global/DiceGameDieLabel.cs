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

	private UUIItem? HoverFeedbackPanel;

	private UUIItem? PressFeedbackPanel;

	private UUIItem? HoldFeedbackPanel;

	private bool SwipeCandidateHighlighted;

	private bool? LastGamepadInteractive;

	internal bool IsSwipeCandidateHighlighted => SwipeCandidateHighlighted;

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
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(5);
		HoverFeedbackPanel = DiceGameUtil.FindUIItem(RootItem, "PnlSele");
		PressFeedbackPanel = DiceGameUtil.FindUIItem(RootItem, "PnlPress");
		HoldFeedbackPanel = DiceGameUtil.FindUIItem(RootItem, "PnlHold");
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
		extendToggle.bToggleOnSelect = false;
		extendToggle.bCheckToggleSelected = false;
		extendToggle.CanExecuteChange.Bind((Func<bool>)(() => false));
		extendToggle.OnPointDownCallBack.Bind((Action<EToggleState>)OnTogglePointerDown);
		extendToggle.OnPointUpCallBack.Bind((Action<EToggleState>)OnTogglePointerUp);
		extendToggle.OnPointCancelCallBack.Bind((Action<EToggleState>)OnTogglePointerCancel);
		ResetInteractionVisuals();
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
		if (owner == ((UActorComponent)RootItem).GetOwner() || owner == GetOriginalActor())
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

	internal void ResetInteractionVisuals()
	{
		if (RootActor != null && ((UnrealObject)RootActor).IsValid())
		{
			RootActor.ClearAllSequence();
		}
		SwipeCandidateHighlighted = false;
		UUIItem? hoverFeedbackPanel = HoverFeedbackPanel;
		if (hoverFeedbackPanel != null)
		{
			hoverFeedbackPanel.SetAlpha(0f);
		}
		UUIItem? pressFeedbackPanel = PressFeedbackPanel;
		if (pressFeedbackPanel != null)
		{
			pressFeedbackPanel.SetAlpha(0f);
		}
		UUIItem? holdFeedbackPanel = HoldFeedbackPanel;
		if (holdFeedbackPanel != null)
		{
			holdFeedbackPanel.SetAlpha(0f);
		}
	}

	internal void SetSwipeCandidateHighlighted(bool highlighted)
	{
		if (SwipeCandidateHighlighted != highlighted)
		{
			SwipeCandidateHighlighted = highlighted;
			float alpha = 0f;
			if (highlighted)
			{
				alpha = 1f;
			}
			UUIItem? hoverFeedbackPanel = HoverFeedbackPanel;
			if (hoverFeedbackPanel != null)
			{
				hoverFeedbackPanel.SetAlpha(alpha);
			}
		}
	}

	internal void SetGamepadInteractive(bool interactive)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetRaycastTarget(interactive);
		}
		UUIExtendToggle extendToggle = GetExtendToggle(5);
		if (extendToggle == null || !((UnrealObject)extendToggle).IsValid())
		{
			return;
		}
		if (LastGamepadInteractive != interactive)
		{
			LastGamepadInteractive = interactive;
			if (!interactive)
			{
				ResetInteractionVisuals();
			}
			((UUISelectableComponent)extendToggle).SetSelfInteractive(interactive);
		}
		UUIItem val = ((ULGUIBehaviour)extendToggle).RootUIComp.Get();
		if (val != null && ((UnrealObject)val).IsValid() && val != RootItem)
		{
			val.SetRaycastTarget(interactive);
		}
	}

	internal void Bind(int incId)
	{
		if (IncId != incId)
		{
			IncId = incId;
			DisplayedPoint = null;
			DisplayStyle = null;
			ResetInteractionVisuals();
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
		HoverFeedbackPanel = null;
		PressFeedbackPanel = null;
		HoldFeedbackPanel = null;
		LastGamepadInteractive = null;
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

	internal UUIItem? GetNavigationFocusUiItem()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(5);
		UUIItem val = ((extendToggle != null) ? ((ULGUIBehaviour)extendToggle).GetRootComponent() : null);
		if (val != null && ((UnrealObject)val).IsValid())
		{
			AActor owner = ((UActorComponent)val).GetOwner();
			if (((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(TsUiNavigationBehaviorListener.StaticClass())) : null) != null)
			{
				return val;
			}
		}
		if (RootItem != null && ((UnrealObject)RootItem).IsValid())
		{
			AActor owner2 = ((UActorComponent)RootItem).GetOwner();
			if (((owner2 != null) ? owner2.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(TsUiNavigationBehaviorListener.StaticClass())) : null) != null)
			{
				return RootItem;
			}
		}
		UUIItem originalItem = GetOriginalItem();
		if (originalItem != null && ((UnrealObject)originalItem).IsValid())
		{
			AActor owner3 = ((UActorComponent)originalItem).GetOwner();
			if (((owner3 != null) ? owner3.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(TsUiNavigationBehaviorListener.StaticClass())) : null) != null)
			{
				return originalItem;
			}
		}
		return val ?? RootItem;
	}

	internal UUIItem? GetGuideButtonUiItem()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(5);
		if (extendToggle == null)
		{
			return null;
		}
		return ((ULGUIBehaviour)extendToggle).GetRootComponent();
	}

	internal UUIItem? GetGuidePanel()
	{
		return GetItem(4);
	}
}
