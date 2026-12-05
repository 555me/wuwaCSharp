using System;
using System.Runtime.CompilerServices;
using Aki.Config;

public class FurnitureGetWayViewData : IFurnitureGetWayViewData
{
	public Furniture FurnitureConfig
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

	public EFurnitureLockReason LockReason { get; set; }

	public string LockReasonTextId { get; set; }

	public string[]? LockReasonTextParams { get; set; }

	public Action? JumpFunction { get; set; }

	public Action? ConfirmFunction { get; set; }
}
