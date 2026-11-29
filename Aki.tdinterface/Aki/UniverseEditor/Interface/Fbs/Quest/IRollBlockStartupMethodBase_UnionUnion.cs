using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IRollBlockStartupMethodBase_UnionUnion
{
	public IRollBlockStartupMethodBase_Union Type { get; set; }

	public object Value { get; set; }

	public IRollBlockStartupMethodBase_UnionUnion()
	{
		Type = IRollBlockStartupMethodBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IRollBlockStartupMethodBaseT AsIRollBlockStartupMethodBase()
	{
		return As<IRollBlockStartupMethodBaseT>();
	}

	public static IRollBlockStartupMethodBase_UnionUnion FromIRollBlockStartupMethodBase(IRollBlockStartupMethodBaseT _irollblockstartupmethodbase)
	{
		return new IRollBlockStartupMethodBase_UnionUnion
		{
			Type = IRollBlockStartupMethodBase_Union.IRollBlockStartupMethodBase,
			Value = _irollblockstartupmethodbase
		};
	}

	public IRollBlockLaunchMethodInteractT AsIRollBlockLaunchMethodInteract()
	{
		return As<IRollBlockLaunchMethodInteractT>();
	}

	public static IRollBlockStartupMethodBase_UnionUnion FromIRollBlockLaunchMethodInteract(IRollBlockLaunchMethodInteractT _irollblocklaunchmethodinteract)
	{
		return new IRollBlockStartupMethodBase_UnionUnion
		{
			Type = IRollBlockStartupMethodBase_Union.IRollBlockLaunchMethodInteract,
			Value = _irollblocklaunchmethodinteract
		};
	}

	public IRollBlockLaunchMethodRangeT AsIRollBlockLaunchMethodRange()
	{
		return As<IRollBlockLaunchMethodRangeT>();
	}

	public static IRollBlockStartupMethodBase_UnionUnion FromIRollBlockLaunchMethodRange(IRollBlockLaunchMethodRangeT _irollblocklaunchmethodrange)
	{
		return new IRollBlockStartupMethodBase_UnionUnion
		{
			Type = IRollBlockStartupMethodBase_Union.IRollBlockLaunchMethodRange,
			Value = _irollblocklaunchmethodrange
		};
	}

	public static int Pack(FlatBufferBuilder builder, IRollBlockStartupMethodBase_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IRollBlockStartupMethodBase_Union.IRollBlockStartupMethodBase => IRollBlockStartupMethodBase.Pack(builder, _o.AsIRollBlockStartupMethodBase()).Value, 
			IRollBlockStartupMethodBase_Union.IRollBlockLaunchMethodInteract => IRollBlockLaunchMethodInteract.Pack(builder, _o.AsIRollBlockLaunchMethodInteract()).Value, 
			IRollBlockStartupMethodBase_Union.IRollBlockLaunchMethodRange => IRollBlockLaunchMethodRange.Pack(builder, _o.AsIRollBlockLaunchMethodRange()).Value, 
			_ => 0, 
		};
	}
}
