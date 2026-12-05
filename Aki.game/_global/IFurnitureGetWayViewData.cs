using System;
using Aki.Config;

public interface IFurnitureGetWayViewData
{
	Furniture FurnitureConfig { get; set; }

	EFurnitureLockReason LockReason { get; set; }

	string LockReasonTextId { get; set; }

	string[]? LockReasonTextParams { get; set; }

	Action? JumpFunction { get; set; }

	Action? ConfirmFunction { get; set; }
}
