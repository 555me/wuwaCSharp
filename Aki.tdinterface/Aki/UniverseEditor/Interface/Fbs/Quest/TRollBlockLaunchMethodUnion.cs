using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class TRollBlockLaunchMethodUnion
{
	public TRollBlockLaunchMethod Type { get; set; }

	public object Value { get; set; }

	public TRollBlockLaunchMethodUnion()
	{
		Type = TRollBlockLaunchMethod.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IRollBlockLaunchMethodInteractT AsIRollBlockLaunchMethodInteract()
	{
		return As<IRollBlockLaunchMethodInteractT>();
	}

	public static TRollBlockLaunchMethodUnion FromIRollBlockLaunchMethodInteract(IRollBlockLaunchMethodInteractT _irollblocklaunchmethodinteract)
	{
		return new TRollBlockLaunchMethodUnion
		{
			Type = TRollBlockLaunchMethod.IRollBlockLaunchMethodInteract,
			Value = _irollblocklaunchmethodinteract
		};
	}

	public IRollBlockLaunchMethodRangeT AsIRollBlockLaunchMethodRange()
	{
		return As<IRollBlockLaunchMethodRangeT>();
	}

	public static TRollBlockLaunchMethodUnion FromIRollBlockLaunchMethodRange(IRollBlockLaunchMethodRangeT _irollblocklaunchmethodrange)
	{
		return new TRollBlockLaunchMethodUnion
		{
			Type = TRollBlockLaunchMethod.IRollBlockLaunchMethodRange,
			Value = _irollblocklaunchmethodrange
		};
	}

	public static int Pack(FlatBufferBuilder builder, TRollBlockLaunchMethodUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TRollBlockLaunchMethod.IRollBlockLaunchMethodInteract => IRollBlockLaunchMethodInteract.Pack(builder, _o.AsIRollBlockLaunchMethodInteract()).Value, 
			TRollBlockLaunchMethod.IRollBlockLaunchMethodRange => IRollBlockLaunchMethodRange.Pack(builder, _o.AsIRollBlockLaunchMethodRange()).Value, 
			_ => 0, 
		};
	}
}
