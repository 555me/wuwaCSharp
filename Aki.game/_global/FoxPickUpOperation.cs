internal sealed class FoxPickUpOperation
{
	public int Handle { get; }

	public bool IsPickUp { get; }

	public int PickUpHandle { get; }

	public int ItemId { get; set; }

	public bool KeepMouthClosed { get; set; }

	public FoxPickUpOperation(int handle, bool isPickUp, int pickUpHandle, int itemId, bool keepMouthClosed)
	{
		Handle = handle;
		IsPickUp = isPickUp;
		PickUpHandle = pickUpHandle;
		ItemId = itemId;
		KeepMouthClosed = keepMouthClosed;
	}
}
