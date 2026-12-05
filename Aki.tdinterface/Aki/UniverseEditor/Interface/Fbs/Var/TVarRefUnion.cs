using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class TVarRefUnion
{
	public TVarRef Type { get; set; }

	public object Value { get; set; }

	public TVarRefUnion()
	{
		Type = TVarRef.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IConstVarRefT AsIConstVarRef()
	{
		return As<IConstVarRefT>();
	}

	public static TVarRefUnion FromIConstVarRef(IConstVarRefT _iconstvarref)
	{
		return new TVarRefUnion
		{
			Type = TVarRef.IConstVarRef,
			Value = _iconstvarref
		};
	}

	public IGlobalVarRefT AsIGlobalVarRef()
	{
		return As<IGlobalVarRefT>();
	}

	public static TVarRefUnion FromIGlobalVarRef(IGlobalVarRefT _iglobalvarref)
	{
		return new TVarRefUnion
		{
			Type = TVarRef.IGlobalVarRef,
			Value = _iglobalvarref
		};
	}

	public IOtherVarRefT AsIOtherVarRef()
	{
		return As<IOtherVarRefT>();
	}

	public static TVarRefUnion FromIOtherVarRef(IOtherVarRefT _iothervarref)
	{
		return new TVarRefUnion
		{
			Type = TVarRef.IOtherVarRef,
			Value = _iothervarref
		};
	}

	public ISelfVarRefT AsISelfVarRef()
	{
		return As<ISelfVarRefT>();
	}

	public static TVarRefUnion FromISelfVarRef(ISelfVarRefT _iselfvarref)
	{
		return new TVarRefUnion
		{
			Type = TVarRef.ISelfVarRef,
			Value = _iselfvarref
		};
	}

	public ISystemVarRefT AsISystemVarRef()
	{
		return As<ISystemVarRefT>();
	}

	public static TVarRefUnion FromISystemVarRef(ISystemVarRefT _isystemvarref)
	{
		return new TVarRefUnion
		{
			Type = TVarRef.ISystemVarRef,
			Value = _isystemvarref
		};
	}

	public static int Pack(FlatBufferBuilder builder, TVarRefUnion _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TVarRef.IConstVarRef => IConstVarRef.Pack(builder, _o.AsIConstVarRef()).Value, 
			TVarRef.IGlobalVarRef => IGlobalVarRef.Pack(builder, _o.AsIGlobalVarRef()).Value, 
			TVarRef.IOtherVarRef => IOtherVarRef.Pack(builder, _o.AsIOtherVarRef()).Value, 
			TVarRef.ISelfVarRef => ISelfVarRef.Pack(builder, _o.AsISelfVarRef()).Value, 
			TVarRef.ISystemVarRef => ISystemVarRef.Pack(builder, _o.AsISystemVarRef()).Value, 
			_ => 0, 
		};
	}
}
