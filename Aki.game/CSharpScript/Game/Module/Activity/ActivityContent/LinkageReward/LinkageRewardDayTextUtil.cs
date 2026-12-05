using System;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.LinkageReward;

public static class LinkageRewardDayTextUtil
{
	private static UUITextTransition? TryGetUiTextTransition(UUIText? text)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if (text == null)
		{
			return null;
		}
		AActor owner = ((UActorComponent)text).GetOwner();
		AActor obj = ((owner is AUIBaseActor) ? owner : null);
		UActorComponent obj2 = ((obj != null) ? obj.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUITextTransition.StaticClass())) : null);
		return (UUITextTransition?)(object)((obj2 is UUITextTransition) ? obj2 : null);
	}

	private static void SetStateFontColor(FTextTransitionInfoOfState state, FColor color)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		state.FontColor = color;
		state.bSetFontColor = true;
	}

	private static void SetDayTextTransitionUniform(UUITextTransition transition, FColor color)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		FTextTransitionInfo transitionInfo = transition.TransitionInfo;
		SetStateFontColor(transitionInfo.NormalTransition, color);
		SetStateFontColor(transitionInfo.HighlightedTransition, color);
		SetStateFontColor(transitionInfo.PressedTransition, color);
		SetStateFontColor(transitionInfo.DisabledTransition, color);
	}

	private static void SetDayTextTransitionPending(UUITextTransition transition, FColor normal, FColor hover, FColor pressed)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		FTextTransitionInfo transitionInfo = transition.TransitionInfo;
		SetStateFontColor(transitionInfo.NormalTransition, normal);
		SetStateFontColor(transitionInfo.HighlightedTransition, hover);
		SetStateFontColor(transitionInfo.PressedTransition, pressed);
		SetStateFontColor(transitionInfo.DisabledTransition, normal);
	}

	public static void ApplyLinkageRewardKeepMilestoneDayTextStyle(UUIText? text, ETimePointRewardState state)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		if (text == null)
		{
			return;
		}
		FColor val = FColor.FromHex("fefe22");
		FColor hover = FColor.FromHex("fdffa3");
		FColor val2 = FColor.FromHex("4dfdff");
		UUITextTransition val3 = TryGetUiTextTransition(text);
		switch (state)
		{
		case ETimePointRewardState.UnlockAndUnClaimed:
		{
			((UUIItem)text).useChangeColor = true;
			if (val3 != null)
			{
				SetDayTextTransitionPending(val3, val, hover, val);
			}
			Nullable val4 = val;
			((UUIItem)text).SetChangeColor(true, ref val4);
			((UUIItem)text).SetColor(val);
			break;
		}
		case ETimePointRewardState.Lock:
		case ETimePointRewardState.UnlockAndClaimed:
		{
			((UUIItem)text).useChangeColor = false;
			if (val3 != null)
			{
				SetDayTextTransitionUniform(val3, val2);
			}
			Nullable val4 = val2;
			((UUIItem)text).SetChangeColor(false, ref val4);
			((UUIItem)text).SetColor(val2);
			break;
		}
		}
	}

	public static void ApplyLinkageRewardDayTextStyle(UUIText? text, ETimePointRewardState state)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		if (text == null)
		{
			return;
		}
		FColor val = FColor.FromHex("fefe22");
		FColor hover = FColor.FromHex("fdffa3");
		FColor val2 = FColor.FromHex("8694a0");
		FColor val3 = FColor.FromHex("4dfdff");
		UUITextTransition val4 = TryGetUiTextTransition(text);
		switch (state)
		{
		case ETimePointRewardState.UnlockAndUnClaimed:
		{
			((UUIItem)text).useChangeColor = true;
			if (val4 != null)
			{
				SetDayTextTransitionPending(val4, val, hover, val);
			}
			Nullable val5 = val;
			((UUIItem)text).SetChangeColor(true, ref val5);
			((UUIItem)text).SetColor(val);
			break;
		}
		case ETimePointRewardState.UnlockAndClaimed:
		{
			((UUIItem)text).useChangeColor = false;
			if (val4 != null)
			{
				SetDayTextTransitionUniform(val4, val2);
			}
			Nullable val5 = val2;
			((UUIItem)text).SetChangeColor(false, ref val5);
			((UUIItem)text).SetColor(val2);
			break;
		}
		case ETimePointRewardState.Lock:
		{
			((UUIItem)text).useChangeColor = false;
			if (val4 != null)
			{
				SetDayTextTransitionUniform(val4, val3);
			}
			Nullable val5 = val3;
			((UUIItem)text).SetChangeColor(false, ref val5);
			((UUIItem)text).SetColor(val3);
			break;
		}
		}
	}
}
