using System;

public interface IEventArgs
{
	bool Invoke(Enum name, Delegate handle);

	bool Invoke(long name, Delegate handle);
}
