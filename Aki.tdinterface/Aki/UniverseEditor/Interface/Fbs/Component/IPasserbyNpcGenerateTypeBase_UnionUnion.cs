using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPasserbyNpcGenerateTypeBase_UnionUnion
{
	public IPasserbyNpcGenerateTypeBase_Union Type { get; set; }

	public object Value { get; set; }

	public IPasserbyNpcGenerateTypeBase_UnionUnion()
	{
		Type = IPasserbyNpcGenerateTypeBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IPasserbyNpcGenerateTypeBaseT AsIPasserbyNpcGenerateTypeBase()
	{
		return As<IPasserbyNpcGenerateTypeBaseT>();
	}

	public static IPasserbyNpcGenerateTypeBase_UnionUnion FromIPasserbyNpcGenerateTypeBase(IPasserbyNpcGenerateTypeBaseT _ipasserbynpcgeneratetypebase)
	{
		return new IPasserbyNpcGenerateTypeBase_UnionUnion
		{
			Type = IPasserbyNpcGenerateTypeBase_Union.IPasserbyNpcGenerateTypeBase,
			Value = _ipasserbynpcgeneratetypebase
		};
	}

	public IPasserbyNpcRandomStandGenerateT AsIPasserbyNpcRandomStandGenerate()
	{
		return As<IPasserbyNpcRandomStandGenerateT>();
	}

	public static IPasserbyNpcGenerateTypeBase_UnionUnion FromIPasserbyNpcRandomStandGenerate(IPasserbyNpcRandomStandGenerateT _ipasserbynpcrandomstandgenerate)
	{
		return new IPasserbyNpcGenerateTypeBase_UnionUnion
		{
			Type = IPasserbyNpcGenerateTypeBase_Union.IPasserbyNpcRandomStandGenerate,
			Value = _ipasserbynpcrandomstandgenerate
		};
	}

	public static int Pack(FlatBufferBuilder builder, IPasserbyNpcGenerateTypeBase_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IPasserbyNpcGenerateTypeBase_Union.IPasserbyNpcGenerateTypeBase => IPasserbyNpcGenerateTypeBase.Pack(builder, _o.AsIPasserbyNpcGenerateTypeBase()).Value, 
			IPasserbyNpcGenerateTypeBase_Union.IPasserbyNpcRandomStandGenerate => IPasserbyNpcRandomStandGenerate.Pack(builder, _o.AsIPasserbyNpcRandomStandGenerate()).Value, 
			_ => 0, 
		};
	}
}
