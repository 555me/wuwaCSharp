using System;

public readonly struct EventHandleEntry
{
	public readonly Delegate Handle;

	public readonly EHandleType HandleType;

	public EventHandleEntry(Delegate handle, EHandleType handleType)
	{
		ArgumentNullException.ThrowIfNull(handle, "handle");
		Handle = handle;
		HandleType = handleType;
	}
}
