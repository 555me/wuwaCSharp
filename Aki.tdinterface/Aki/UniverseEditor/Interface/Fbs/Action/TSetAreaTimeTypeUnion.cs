using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TSetAreaTimeTypeUnion
{
	public TSetAreaTimeType Type { get; set; }

	public object Value { get; set; }

	public TSetAreaTimeTypeUnion()
	{
		Type = TSetAreaTimeType.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISetAreaTimeLockT AsISetAreaTimeLock()
	{
		return As<ISetAreaTimeLockT>();
	}

	public static TSetAreaTimeTypeUnion FromISetAreaTimeLock(ISetAreaTimeLockT _isetareatimelock)
	{
		return new TSetAreaTimeTypeUnion
		{
			Type = TSetAreaTimeType.ISetAreaTimeLock,
			Value = _isetareatimelock
		};
	}

	public ISetAreaTimeUnLockT AsISetAreaTimeUnLock()
	{
		return As<ISetAreaTimeUnLockT>();
	}

	public static TSetAreaTimeTypeUnion FromISetAreaTimeUnLock(ISetAreaTimeUnLockT _isetareatimeunlock)
	{
		return new TSetAreaTimeTypeUnion
		{
			Type = TSetAreaTimeType.ISetAreaTimeUnLock,
			Value = _isetareatimeunlock
		};
	}

	public static int Pack(FlatBufferBuilder builder, TSetAreaTimeTypeUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TSetAreaTimeType.ISetAreaTimeLock => ISetAreaTimeLock.Pack(builder, _o.AsISetAreaTimeLock()).Value, 
			TSetAreaTimeType.ISetAreaTimeUnLock => ISetAreaTimeUnLock.Pack(builder, _o.AsISetAreaTimeUnLock()).Value, 
			_ => 0, 
		};
	}
}
