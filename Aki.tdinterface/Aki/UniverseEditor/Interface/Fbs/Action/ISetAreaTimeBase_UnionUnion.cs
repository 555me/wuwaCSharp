using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetAreaTimeBase_UnionUnion
{
	public ISetAreaTimeBase_Union Type { get; set; }

	public object Value { get; set; }

	public ISetAreaTimeBase_UnionUnion()
	{
		Type = ISetAreaTimeBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISetAreaTimeBaseT AsISetAreaTimeBase()
	{
		return As<ISetAreaTimeBaseT>();
	}

	public static ISetAreaTimeBase_UnionUnion FromISetAreaTimeBase(ISetAreaTimeBaseT _isetareatimebase)
	{
		return new ISetAreaTimeBase_UnionUnion
		{
			Type = ISetAreaTimeBase_Union.ISetAreaTimeBase,
			Value = _isetareatimebase
		};
	}

	public ISetAreaTimeLockT AsISetAreaTimeLock()
	{
		return As<ISetAreaTimeLockT>();
	}

	public static ISetAreaTimeBase_UnionUnion FromISetAreaTimeLock(ISetAreaTimeLockT _isetareatimelock)
	{
		return new ISetAreaTimeBase_UnionUnion
		{
			Type = ISetAreaTimeBase_Union.ISetAreaTimeLock,
			Value = _isetareatimelock
		};
	}

	public ISetAreaTimeUnLockT AsISetAreaTimeUnLock()
	{
		return As<ISetAreaTimeUnLockT>();
	}

	public static ISetAreaTimeBase_UnionUnion FromISetAreaTimeUnLock(ISetAreaTimeUnLockT _isetareatimeunlock)
	{
		return new ISetAreaTimeBase_UnionUnion
		{
			Type = ISetAreaTimeBase_Union.ISetAreaTimeUnLock,
			Value = _isetareatimeunlock
		};
	}

	public static int Pack(FlatBufferBuilder builder, ISetAreaTimeBase_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ISetAreaTimeBase_Union.ISetAreaTimeBase => ISetAreaTimeBase.Pack(builder, _o.AsISetAreaTimeBase()).Value, 
			ISetAreaTimeBase_Union.ISetAreaTimeLock => ISetAreaTimeLock.Pack(builder, _o.AsISetAreaTimeLock()).Value, 
			ISetAreaTimeBase_Union.ISetAreaTimeUnLock => ISetAreaTimeUnLock.Pack(builder, _o.AsISetAreaTimeUnLock()).Value, 
			_ => 0, 
		};
	}
}
