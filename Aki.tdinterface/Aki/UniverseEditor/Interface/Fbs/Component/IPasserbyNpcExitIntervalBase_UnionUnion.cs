using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPasserbyNpcExitIntervalBase_UnionUnion
{
	public IPasserbyNpcExitIntervalBase_Union Type { get; set; }

	public object Value { get; set; }

	public IPasserbyNpcExitIntervalBase_UnionUnion()
	{
		Type = IPasserbyNpcExitIntervalBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IPasserbyNpcExitIntervalBaseT AsIPasserbyNpcExitIntervalBase()
	{
		return As<IPasserbyNpcExitIntervalBaseT>();
	}

	public static IPasserbyNpcExitIntervalBase_UnionUnion FromIPasserbyNpcExitIntervalBase(IPasserbyNpcExitIntervalBaseT _ipasserbynpcexitintervalbase)
	{
		return new IPasserbyNpcExitIntervalBase_UnionUnion
		{
			Type = IPasserbyNpcExitIntervalBase_Union.IPasserbyNpcExitIntervalBase,
			Value = _ipasserbynpcexitintervalbase
		};
	}

	public IPasserbyNpcPerNpcRandomExitIntervalT AsIPasserbyNpcPerNpcRandomExitInterval()
	{
		return As<IPasserbyNpcPerNpcRandomExitIntervalT>();
	}

	public static IPasserbyNpcExitIntervalBase_UnionUnion FromIPasserbyNpcPerNpcRandomExitInterval(IPasserbyNpcPerNpcRandomExitIntervalT _ipasserbynpcpernpcrandomexitinterval)
	{
		return new IPasserbyNpcExitIntervalBase_UnionUnion
		{
			Type = IPasserbyNpcExitIntervalBase_Union.IPasserbyNpcPerNpcRandomExitInterval,
			Value = _ipasserbynpcpernpcrandomexitinterval
		};
	}

	public static int Pack(FlatBufferBuilder builder, IPasserbyNpcExitIntervalBase_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IPasserbyNpcExitIntervalBase_Union.IPasserbyNpcExitIntervalBase => IPasserbyNpcExitIntervalBase.Pack(builder, _o.AsIPasserbyNpcExitIntervalBase()).Value, 
			IPasserbyNpcExitIntervalBase_Union.IPasserbyNpcPerNpcRandomExitInterval => IPasserbyNpcPerNpcRandomExitInterval.Pack(builder, _o.AsIPasserbyNpcPerNpcRandomExitInterval()).Value, 
			_ => 0, 
		};
	}
}
