using System;

public interface IPhantomArenaStartViewData
{
	string ContentTextId { get; set; }

	bool IsOwn { get; set; }

	Action? Callback { get; set; }
}
