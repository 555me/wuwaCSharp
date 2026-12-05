using System.Runtime.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Touch;

public class RealVisual : IDragVisual
{
	public int SourceUid { get; }

	public int ConfigId { get; }

	public EDragSourceKind Source { get; }

	public EDangoBrawlTemplateType TemplateType { get; }

	public EDangoBrawlRotate Rotate { get; set; }

	public IDangoBrawlDraggableView DraggableItem { get; }

	public DragPayloadFollower[] Followers { get; }

	public FVector2D DragAnchorOffset
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public RealVisual(EDragSourceKind source, int sourceUid, int configId, EDangoBrawlTemplateType type, EDangoBrawlRotate rotate, IDangoBrawlDraggableView draggable, DragPayloadFollower[] followers)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		DragAnchorOffset = new FVector2D(0f, 0f);
		base._002Ector();
		Source = source;
		SourceUid = sourceUid;
		ConfigId = configId;
		TemplateType = type;
		Rotate = rotate;
		DraggableItem = draggable;
		Followers = followers;
	}

	public FVector2D GetLguiTopLeft()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		UUIItem draggableRootItem = DraggableItem.GetDraggableRootItem();
		if (!((UnrealObject)draggableRootItem).IsValid())
		{
			return new FVector2D(0f, 0f);
		}
		return DangoBrawlUtil.GetItemTopLeft(draggableRootItem) ?? new FVector2D(0f, 0f);
	}

	public void MoveTo(FVector2D pointerLguiPos)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		UUIItem draggableRootItem = DraggableItem.GetDraggableRootItem();
		if (!((UnrealObject)draggableRootItem).IsValid())
		{
			return;
		}
		UUIItem parentAsUIItem = draggableRootItem.GetParentAsUIItem();
		if (parentAsUIItem == null)
		{
			return;
		}
		FVector lGUISpaceAbsolutePosition = parentAsUIItem.GetLGUISpaceAbsolutePosition();
		FVector2D pivot = draggableRootItem.GetPivot();
		float width = draggableRootItem.GetWidth();
		float height = draggableRootItem.GetHeight();
		FVector2D val = DangoBrawlUtil.PointerToItemCenter(pointerLguiPos, DragAnchorOffset);
		float num = val.X + (pivot.X - 0.5f) * width;
		float num2 = val.Y + (pivot.Y - 0.5f) * height;
		draggableRootItem.SetUIRelativeLocation(new FVector(num - lGUISpaceAbsolutePosition.X, num2 - lGUISpaceAbsolutePosition.Y, 0f));
		DraggableItem.OnMoving();
		DragPayloadFollower[] followers = Followers;
		foreach (DragPayloadFollower dragPayloadFollower in followers)
		{
			UUIItem draggableRootItem2 = dragPayloadFollower.View.GetDraggableRootItem();
			if (((UnrealObject)draggableRootItem2).IsValid())
			{
				UUIItem parentAsUIItem2 = draggableRootItem2.GetParentAsUIItem();
				if (parentAsUIItem2 != null)
				{
					FVector lGUISpaceAbsolutePosition2 = parentAsUIItem2.GetLGUISpaceAbsolutePosition();
					float num3 = num + dragPayloadFollower.OffsetToPrimary.X;
					float num4 = num2 + dragPayloadFollower.OffsetToPrimary.Y;
					draggableRootItem2.SetUIRelativeLocation(new FVector(num3 - lGUISpaceAbsolutePosition2.X, num4 - lGUISpaceAbsolutePosition2.Y, 0f));
					dragPayloadFollower.View.OnMoving();
				}
			}
		}
	}

	public void Destroy()
	{
	}
}
