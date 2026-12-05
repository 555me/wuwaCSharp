using System;
using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, Size = 1)]
public readonly struct EventArgs : IEventArgs
{
	public bool Invoke(Enum name, Delegate handle)
	{
		if (handle is Action action)
		{
			action();
		}
		else
		{
			if (!(handle is GenericEventHandler genericEventHandler))
			{
				EventArgsUtils.CastFail(typeof(Action), handle, name);
				return false;
			}
			genericEventHandler();
		}
		return true;
	}

	public bool Invoke(long name, Delegate handle)
	{
		if (handle is Action action)
		{
			action();
		}
		else
		{
			if (!(handle is GenericEventHandler genericEventHandler))
			{
				EventArgsUtils.CastFail(typeof(Action), handle, name);
				return false;
			}
			genericEventHandler();
		}
		return true;
	}
}
public readonly struct EventArgs<T1>(T1 p1) : IEventArgs
{
	public bool Invoke(Enum name, Delegate handle)
	{
		if (handle is Action<T1> action)
		{
			action(p1);
		}
		else
		{
			if (!(handle is GenericEventHandler genericEventHandler))
			{
				EventArgsUtils.CastFail(typeof(Action<T1>), handle, name);
				return false;
			}
			genericEventHandler(p1);
		}
		return true;
	}

	public bool Invoke(long name, Delegate handle)
	{
		if (handle is Action<T1> action)
		{
			action(p1);
		}
		else
		{
			if (!(handle is GenericEventHandler genericEventHandler))
			{
				EventArgsUtils.CastFail(typeof(Action<T1>), handle, name);
				return false;
			}
			genericEventHandler(p1);
		}
		return true;
	}
}
public readonly struct EventArgs<T1, T2>(T1 p1, T2 p2) : IEventArgs
{
	public bool Invoke(Enum name, Delegate handle)
	{
		if (handle is Action<T1, T2> action)
		{
			action(p1, p2);
		}
		else
		{
			if (!(handle is GenericEventHandler genericEventHandler))
			{
				EventArgsUtils.CastFail(typeof(Action<T1, T2>), handle, name);
				return false;
			}
			genericEventHandler(p1, p2);
		}
		return true;
	}

	public bool Invoke(long name, Delegate handle)
	{
		if (handle is Action<T1, T2> action)
		{
			action(p1, p2);
		}
		else
		{
			if (!(handle is GenericEventHandler genericEventHandler))
			{
				EventArgsUtils.CastFail(typeof(Action<T1, T2>), handle, name);
				return false;
			}
			genericEventHandler(p1, p2);
		}
		return true;
	}
}
public readonly struct EventArgs<T1, T2, T3>(T1 p1, T2 p2, T3 p3) : IEventArgs
{
	public bool Invoke(Enum name, Delegate handle)
	{
		if (handle is Action<T1, T2, T3> action)
		{
			action(p1, p2, p3);
		}
		else
		{
			if (!(handle is GenericEventHandler genericEventHandler))
			{
				EventArgsUtils.CastFail(typeof(Action<T1, T2, T3>), handle, name);
				return false;
			}
			genericEventHandler(p1, p2, p3);
		}
		return true;
	}

	public bool Invoke(long name, Delegate handle)
	{
		if (handle is Action<T1, T2, T3> action)
		{
			action(p1, p2, p3);
		}
		else
		{
			if (!(handle is GenericEventHandler genericEventHandler))
			{
				EventArgsUtils.CastFail(typeof(Action<T1, T2, T3>), handle, name);
				return false;
			}
			genericEventHandler(p1, p2, p3);
		}
		return true;
	}
}
public readonly struct EventArgs<T1, T2, T3, T4>(T1 p1, T2 p2, T3 p3, T4 p4) : IEventArgs
{
	public bool Invoke(Enum name, Delegate handle)
	{
		if (handle is Action<T1, T2, T3, T4> action)
		{
			action(p1, p2, p3, p4);
		}
		else
		{
			if (!(handle is GenericEventHandler genericEventHandler))
			{
				EventArgsUtils.CastFail(typeof(Action<T1, T2, T3, T4>), handle, name);
				return false;
			}
			genericEventHandler(p1, p2, p3, p4);
		}
		return true;
	}

	public bool Invoke(long name, Delegate handle)
	{
		if (handle is Action<T1, T2, T3, T4> action)
		{
			action(p1, p2, p3, p4);
		}
		else
		{
			if (!(handle is GenericEventHandler genericEventHandler))
			{
				EventArgsUtils.CastFail(typeof(Action<T1, T2, T3, T4>), handle, name);
				return false;
			}
			genericEventHandler(p1, p2, p3, p4);
		}
		return true;
	}
}
public readonly struct EventArgs<T1, T2, T3, T4, T5>(T1 p1, T2 p2, T3 p3, T4 p4, T5 p5) : IEventArgs
{
	public bool Invoke(Enum name, Delegate handle)
	{
		if (handle is Action<T1, T2, T3, T4, T5> action)
		{
			action(p1, p2, p3, p4, p5);
		}
		else
		{
			if (!(handle is GenericEventHandler genericEventHandler))
			{
				EventArgsUtils.CastFail(typeof(Action<T1, T2, T3, T4, T5>), handle, name);
				return false;
			}
			genericEventHandler(p1, p2, p3, p4, p5);
		}
		return true;
	}

	public bool Invoke(long name, Delegate handle)
	{
		if (handle is Action<T1, T2, T3, T4, T5> action)
		{
			action(p1, p2, p3, p4, p5);
		}
		else
		{
			if (!(handle is GenericEventHandler genericEventHandler))
			{
				EventArgsUtils.CastFail(typeof(Action<T1, T2, T3, T4, T5>), handle, name);
				return false;
			}
			genericEventHandler(p1, p2, p3, p4, p5);
		}
		return true;
	}
}
public readonly struct EventArgs<T1, T2, T3, T4, T5, T6>(T1 p1, T2 p2, T3 p3, T4 p4, T5 p5, T6 p6) : IEventArgs
{
	public bool Invoke(Enum name, Delegate handle)
	{
		if (handle is Action<T1, T2, T3, T4, T5, T6> action)
		{
			action(p1, p2, p3, p4, p5, p6);
		}
		else
		{
			if (!(handle is GenericEventHandler genericEventHandler))
			{
				EventArgsUtils.CastFail(typeof(Action<T1, T2, T3, T4, T5, T6>), handle, name);
				return false;
			}
			genericEventHandler(p1, p2, p3, p4, p5, p6);
		}
		return true;
	}

	public bool Invoke(long name, Delegate handle)
	{
		if (handle is Action<T1, T2, T3, T4, T5, T6> action)
		{
			action(p1, p2, p3, p4, p5, p6);
		}
		else
		{
			if (!(handle is GenericEventHandler genericEventHandler))
			{
				EventArgsUtils.CastFail(typeof(Action<T1, T2, T3, T4, T5, T6>), handle, name);
				return false;
			}
			genericEventHandler(p1, p2, p3, p4, p5, p6);
		}
		return true;
	}
}
public readonly struct EventArgs<T1, T2, T3, T4, T5, T6, T7>(T1 p1, T2 p2, T3 p3, T4 p4, T5 p5, T6 p6, T7 p7) : IEventArgs
{
	public bool Invoke(Enum name, Delegate handle)
	{
		if (handle is Action<T1, T2, T3, T4, T5, T6, T7> action)
		{
			action(p1, p2, p3, p4, p5, p6, p7);
		}
		else
		{
			if (!(handle is GenericEventHandler genericEventHandler))
			{
				EventArgsUtils.CastFail(typeof(Action<T1, T2, T3, T4, T5, T6, T7>), handle, name);
				return false;
			}
			genericEventHandler(p1, p2, p3, p4, p5, p6, p7);
		}
		return true;
	}

	public bool Invoke(long name, Delegate handle)
	{
		if (handle is Action<T1, T2, T3, T4, T5, T6, T7> action)
		{
			action(p1, p2, p3, p4, p5, p6, p7);
		}
		else
		{
			if (!(handle is GenericEventHandler genericEventHandler))
			{
				EventArgsUtils.CastFail(typeof(Action<T1, T2, T3, T4, T5, T6, T7>), handle, name);
				return false;
			}
			genericEventHandler(p1, p2, p3, p4, p5, p6, p7);
		}
		return true;
	}
}
