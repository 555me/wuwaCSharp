using AkiClient.Game.Aki.Data.UiNavigation.Enum;
using AkiClient.Game.Aki.Data.UiNavigation.Struct;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public class UiNavigationCursorModule
{
	private readonly SNavigationCursor Cursor;

	public UiNavigationCursorModule(SNavigationCursor cursor)
	{
		Cursor = cursor;
	}

	public FVector2D GetCursorOffset()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		return TEnumAsByte<ECursorOffsetType>.op_Implicit(Cursor.OffsetType) switch
		{
			ECursorOffsetType.Left => new FVector2D(0f, 0.5f), 
			ECursorOffsetType.Top => new FVector2D(0.5f, 1f), 
			ECursorOffsetType.Right => new FVector2D(1f, 0.5f), 
			ECursorOffsetType.Down => new FVector2D(0.5f, 0f), 
			_ => new FVector2D(0f, 0f), 
		};
	}

	public int GetCursorRotation()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		if (Cursor.OffsetType == TEnumAsByte<ECursorOffsetType>.op_Implicit(ECursorOffsetType.Left))
		{
			return 0;
		}
		if (Cursor.OffsetType == TEnumAsByte<ECursorOffsetType>.op_Implicit(ECursorOffsetType.Top))
		{
			return 270;
		}
		if (Cursor.OffsetType == TEnumAsByte<ECursorOffsetType>.op_Implicit(ECursorOffsetType.Right))
		{
			return 180;
		}
		if (Cursor.OffsetType == TEnumAsByte<ECursorOffsetType>.op_Implicit(ECursorOffsetType.Down))
		{
			return 90;
		}
		return 0;
	}

	public FVector2D GetBoundOffset()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		return TEnumAsByte<ECursorOffsetType>.op_Implicit(Cursor.OffsetType) switch
		{
			ECursorOffsetType.Left => new FVector2D((float)(-Cursor.BoundOffset), 0f), 
			ECursorOffsetType.Top => new FVector2D(0f, (float)Cursor.BoundOffset), 
			ECursorOffsetType.Right => new FVector2D((float)Cursor.BoundOffset, 0f), 
			ECursorOffsetType.Down => new FVector2D(0f, (float)(-Cursor.BoundOffset)), 
			_ => new FVector2D(0f, 0f), 
		};
	}
}
