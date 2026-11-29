using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IAtomicProcessBase_UnionUnion
{
	public IAtomicProcessBase_Union Type { get; set; }

	public object Value { get; set; }

	public IAtomicProcessBase_UnionUnion()
	{
		Type = IAtomicProcessBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IAtomicProcessBaseT AsIAtomicProcessBase()
	{
		return As<IAtomicProcessBaseT>();
	}

	public static IAtomicProcessBase_UnionUnion FromIAtomicProcessBase(IAtomicProcessBaseT _iatomicprocessbase)
	{
		return new IAtomicProcessBase_UnionUnion
		{
			Type = IAtomicProcessBase_Union.IAtomicProcessBase,
			Value = _iatomicprocessbase
		};
	}

	public IAtomicProcessStoveCoreFallT AsIAtomicProcessStoveCoreFall()
	{
		return As<IAtomicProcessStoveCoreFallT>();
	}

	public static IAtomicProcessBase_UnionUnion FromIAtomicProcessStoveCoreFall(IAtomicProcessStoveCoreFallT _iatomicprocessstovecorefall)
	{
		return new IAtomicProcessBase_UnionUnion
		{
			Type = IAtomicProcessBase_Union.IAtomicProcessStoveCoreFall,
			Value = _iatomicprocessstovecorefall
		};
	}

	public static int Pack(FlatBufferBuilder builder, IAtomicProcessBase_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IAtomicProcessBase_Union.IAtomicProcessBase => IAtomicProcessBase.Pack(builder, _o.AsIAtomicProcessBase()).Value, 
			IAtomicProcessBase_Union.IAtomicProcessStoveCoreFall => IAtomicProcessStoveCoreFall.Pack(builder, _o.AsIAtomicProcessStoveCoreFall()).Value, 
			_ => 0, 
		};
	}
}
