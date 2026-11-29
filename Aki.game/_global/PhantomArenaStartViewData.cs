using System;

public class PhantomArenaStartViewData : IPhantomArenaStartViewData
{
	public string ContentTextId { get; set; }

	public bool IsOwn { get; set; }

	public Action? Callback { get; set; }
}
