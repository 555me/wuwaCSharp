using System;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class QuestTreeNodeLocatingHelper
{
	private FVector OffsetVector = new FVector(0f, 0f, 0f);

	private readonly UUIScrollViewComponent Scroll;

	public ULTweener? MoveTweener;

	public QuestTreeNodeLocatingHelper(UUIScrollViewComponent scroll)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		Scroll = scroll;
	}

	public void LocateToNode(UUIItem? target, bool tween = false, bool useScreenAsRoot = false)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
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
		FVector lGUISpaceAbsolutePosition = target.GetLGUISpaceAbsolutePosition();
		FVector lGUISpaceAbsolutePosition2 = val.GetLGUISpaceAbsolutePosition();
		UUIItem val2 = (UUIItem)(useScreenAsRoot ? ((object)UiLayer.Instance.GetLayerRootUiItem(ELayerType.Normal)) : ((object)((ULGUIBehaviour)Scroll).GetRootComponent()));
		if (val2 != null)
		{
			float width = val2.GetWidth();
			float height = val2.GetHeight();
			float x = val2.GetLGUISpaceAbsolutePosition().X;
			float y = val2.GetLGUISpaceAbsolutePosition().Y;
			float num = val.GetWidth() * ((USceneComponent)val).RelativeScale3D.X;
			float num2 = val.GetHeight() * ((USceneComponent)val).RelativeScale3D.Y;
			float num3 = x - Math.Max(num - width, 0f) - val2.GetPivot().X * width + val.GetPivot().X * num;
			float num4 = x - val2.GetPivot().X * width + val.GetPivot().X * num;
			float num5 = y + Math.Max(num2 - height, 0f) + val2.GetPivot().Y * height - val.GetPivot().Y * num2;
			float num6 = y + val2.GetPivot().Y * height - val.GetPivot().Y * num2;
			if (num2 < height)
			{
				num6 += (num2 - height) * 0.5f;
				num5 = num6;
			}
			float num7 = width * 0.5f - (0.5f - target.GetPivot().X) * target.GetWidth();
			float num8 = height * 0.5f - (0.5f - target.GetPivot().Y) * target.GetHeight();
			float num9 = num7 - lGUISpaceAbsolutePosition.X + lGUISpaceAbsolutePosition2.X;
			float num10 = num8 - lGUISpaceAbsolutePosition.Y + lGUISpaceAbsolutePosition2.Y;
			OffsetVector.X = MathUtils.Instance.Clamp(num9, num3, num4);
			OffsetVector.Y = MathUtils.Instance.Clamp(num10, num6, num5);
			if (MoveTweener != null)
			{
				MoveTweener.Kill(false);
			}
			if (tween)
			{
				FVector translation = ((USceneComponent)val).GetRelativeTransform().Translation;
				float num11 = OffsetVector.X - lGUISpaceAbsolutePosition2.X;
				float num12 = OffsetVector.Y - lGUISpaceAbsolutePosition2.Y;
				translation.X += num11;
				translation.Y += num12;
				MoveTweener = ULTweenBPLibrary.LocalPositionTo((USceneComponent)(object)val, translation, 0.5f, 0f, (LTweenEase)5);
			}
			else
			{
				val.SetLGUISpaceAbsolutePosition(ref OffsetVector);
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
