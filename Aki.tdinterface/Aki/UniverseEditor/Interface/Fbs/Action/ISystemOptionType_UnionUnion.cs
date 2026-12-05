using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISystemOptionType_UnionUnion
{
	public ISystemOptionType_Union Type { get; set; }

	public object Value { get; set; }

	public ISystemOptionType_UnionUnion()
	{
		Type = ISystemOptionType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISystemOptionTypeT AsISystemOptionType()
	{
		return As<ISystemOptionTypeT>();
	}

	public static ISystemOptionType_UnionUnion FromISystemOptionType(ISystemOptionTypeT _isystemoptiontype)
	{
		return new ISystemOptionType_UnionUnion
		{
			Type = ISystemOptionType_Union.ISystemOptionType,
			Value = _isystemoptiontype
		};
	}

	public IRogueRandomEventOptionT AsIRogueRandomEventOption()
	{
		return As<IRogueRandomEventOptionT>();
	}

	public static ISystemOptionType_UnionUnion FromIRogueRandomEventOption(IRogueRandomEventOptionT _iroguerandomeventoption)
	{
		return new ISystemOptionType_UnionUnion
		{
			Type = ISystemOptionType_Union.IRogueRandomEventOption,
			Value = _iroguerandomeventoption
		};
	}

	public IPermanentRogueRandomEventT AsIPermanentRogueRandomEvent()
	{
		return As<IPermanentRogueRandomEventT>();
	}

	public static ISystemOptionType_UnionUnion FromIPermanentRogueRandomEvent(IPermanentRogueRandomEventT _ipermanentroguerandomevent)
	{
		return new ISystemOptionType_UnionUnion
		{
			Type = ISystemOptionType_Union.IPermanentRogueRandomEvent,
			Value = _ipermanentroguerandomevent
		};
	}

	public IGravityControlOptionT AsIGravityControlOption()
	{
		return As<IGravityControlOptionT>();
	}

	public static ISystemOptionType_UnionUnion FromIGravityControlOption(IGravityControlOptionT _igravitycontroloption)
	{
		return new ISystemOptionType_UnionUnion
		{
			Type = ISystemOptionType_Union.IGravityControlOption,
			Value = _igravitycontroloption
		};
	}

	public ILiveInteractScOptionT AsILiveInteractScOption()
	{
		return As<ILiveInteractScOptionT>();
	}

	public static ISystemOptionType_UnionUnion FromILiveInteractScOption(ILiveInteractScOptionT _iliveinteractscoption)
	{
		return new ISystemOptionType_UnionUnion
		{
			Type = ISystemOptionType_Union.ILiveInteractScOption,
			Value = _iliveinteractscoption
		};
	}

	public static int Pack(FlatBufferBuilder builder, ISystemOptionType_UnionUnion _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ISystemOptionType_Union.ISystemOptionType => ISystemOptionType.Pack(builder, _o.AsISystemOptionType()).Value, 
			ISystemOptionType_Union.IRogueRandomEventOption => IRogueRandomEventOption.Pack(builder, _o.AsIRogueRandomEventOption()).Value, 
			ISystemOptionType_Union.IPermanentRogueRandomEvent => IPermanentRogueRandomEvent.Pack(builder, _o.AsIPermanentRogueRandomEvent()).Value, 
			ISystemOptionType_Union.IGravityControlOption => IGravityControlOption.Pack(builder, _o.AsIGravityControlOption()).Value, 
			ISystemOptionType_Union.ILiveInteractScOption => ILiveInteractScOption.Pack(builder, _o.AsILiveInteractScOption()).Value, 
			_ => 0, 
		};
	}
}
