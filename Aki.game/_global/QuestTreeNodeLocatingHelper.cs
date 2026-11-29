using System;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class QuestTreeNodeLocatingHelper
{
	private readonly UUIScrollViewComponent Scroll;

	public ULTweener? MoveTweener;

	public QuestTreeNodeLocatingHelper(UUIScrollViewComponent scroll)
	{
		Scroll = scroll;
	}

	public void LocateToNode(UUIItem? target, bool tween = false, bool useScreenAsRoot = false)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		if (Scroll == null || target == null)
		{
			return;
		}
		Scroll.StopMovement();
		AUIBaseActor content = Scroll.GetContent();
		UUIItem val = ((content != null) ? content.GetUIItem() : null);
		if (val == null)
		{
			return;
		}
		UUIItem parentAsUIItem = val.GetParentAsUIItem();
		if (parentAsUIItem == null)
		{
			return;
		}
		FTransform val2 = ((USceneComponent)parentAsUIItem).K2_GetComponentToWorld();
		FTransform val3 = ((USceneComponent)target).K2_GetComponentToWorld();
		FVector val4 = val2.InverseTransformPosition(ref val3.Translation);
		FVector lGUISpaceAbsolutePosition = parentAsUIItem.GetLGUISpaceAbsolutePosition();
		FVector translation = ((USceneComponent)val).GetRelativeTransform().Translation;
		UUIItem val5 = (UUIItem)(useScreenAsRoot ? ((object)UiLayer.Instance.GetLayerRootUiItem(ELayerType.Normal)) : ((object)((ULGUIBehaviour)Scroll).GetRootComponent()));
		if (val5 != null)
		{
			float width = val5.GetWidth();
			float height = val5.GetHeight();
			float num = val5.GetLGUISpaceAbsolutePosition().X - lGUISpaceAbsolutePosition.X;
			float num2 = val5.GetLGUISpaceAbsolutePosition().Y - lGUISpaceAbsolutePosition.Y;
			float num3 = val.GetWidth() * ((USceneComponent)val).RelativeScale3D.X;
			float num4 = val.GetHeight() * ((USceneComponent)val).RelativeScale3D.Y;
			float num5 = num - Math.Max(num3 - width, 0f) - val5.GetPivot().X * width + val.GetPivot().X * num3;
			float num6 = num - val5.GetPivot().X * width + val.GetPivot().X * num3;
			float num7 = num2 + Math.Max(num4 - height, 0f) + val5.GetPivot().Y * height - val.GetPivot().Y * num4;
			float num8 = num2 + val5.GetPivot().Y * height - val.GetPivot().Y * num4;
			if (num4 < height)
			{
				num8 += (num4 - height) * 0.5f;
				num7 = num8;
			}
			float num9 = width * 0.5f - lGUISpaceAbsolutePosition.X - (0.5f - target.GetPivot().X) * target.GetWidth();
			float num10 = height * 0.5f - lGUISpaceAbsolutePosition.Y - (0.5f - target.GetPivot().Y) * target.GetHeight();
			float num11 = num9 - val4.X + translation.X;
			float num12 = num10 - val4.Y + translation.Y;
			translation.X = MathUtils.Instance.Clamp(num11, num5, num6);
			translation.Y = MathUtils.Instance.Clamp(num12, num8, num7);
			if (MoveTweener != null)
			{
				MoveTweener.Kill(false);
			}
			if (tween)
			{
				MoveTweener = ULTweenBPLibrary.LocalPositionTo((USceneComponent)(object)val, translation, 0.5f, 0f, (LTweenEase)5);
			}
			else
			{
				val.SetUIRelativeLocation(translation);
			}
		}
	}

	public void Clear()
	{
		if (MoveTweener != null)
		{
			MoveTweener.Kill(false);
			MoveTweener = null;
		}
	}
}
