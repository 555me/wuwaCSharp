using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TSystemOptionUnion
{
	public TSystemOption Type { get; set; }

	public object Value { get; set; }

	public TSystemOptionUnion()
	{
		Type = TSystemOption.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IGravityControlOptionT AsIGravityControlOption()
	{
		return As<IGravityControlOptionT>();
	}

	public static TSystemOptionUnion FromIGravityControlOption(IGravityControlOptionT _igravitycontroloption)
	{
		return new TSystemOptionUnion
		{
			Type = TSystemOption.IGravityControlOption,
			Value = _igravitycontroloption
		};
	}

	public ILiveInteractScOptionT AsILiveInteractScOption()
	{
		return As<ILiveInteractScOptionT>();
	}

	public static TSystemOptionUnion FromILiveInteractScOption(ILiveInteractScOptionT _iliveinteractscoption)
	{
		return new TSystemOptionUnion
		{
			Type = TSystemOption.ILiveInteractScOption,
			Value = _iliveinteractscoption
		};
	}

	public IPermanentRogueRandomEventT AsIPermanentRogueRandomEvent()
	{
		return As<IPermanentRogueRandomEventT>();
	}

	public static TSystemOptionUnion FromIPermanentRogueRandomEvent(IPermanentRogueRandomEventT _ipermanentroguerandomevent)
	{
		return new TSystemOptionUnion
		{
			Type = TSystemOption.IPermanentRogueRandomEvent,
			Value = _ipermanentroguerandomevent
		};
	}

	public IRogueRandomEventOptionT AsIRogueRandomEventOption()
	{
		return As<IRogueRandomEventOptionT>();
	}

	public static TSystemOptionUnion FromIRogueRandomEventOption(IRogueRandomEventOptionT _iroguerandomeventoption)
	{
		return new TSystemOptionUnion
		{
			Type = TSystemOption.IRogueRandomEventOption,
			Value = _iroguerandomeventoption
		};
	}

	public static int Pack(FlatBufferBuilder builder, TSystemOptionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TSystemOption.IGravityControlOption => IGravityControlOption.Pack(builder, _o.AsIGravityControlOption()).Value, 
			TSystemOption.ILiveInteractScOption => ILiveInteractScOption.Pack(builder, _o.AsILiveInteractScOption()).Value, 
			TSystemOption.IPermanentRogueRandomEvent => IPermanentRogueRandomEvent.Pack(builder, _o.AsIPermanentRogueRandomEvent()).Value, 
			TSystemOption.IRogueRandomEventOption => IRogueRandomEventOption.Pack(builder, _o.AsIRogueRandomEventOption()).Value, 
			_ => 0, 
		};
	}
}
