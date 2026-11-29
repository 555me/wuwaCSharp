using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPasserbyNpcSource_UnionUnion
{
	public IPasserbyNpcSource_Union Type { get; set; }

	public object Value { get; set; }

	public IPasserbyNpcSource_UnionUnion()
	{
		Type = IPasserbyNpcSource_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IPasserbyNpcSourceT AsIPasserbyNpcSource()
	{
		return As<IPasserbyNpcSourceT>();
	}

	public static IPasserbyNpcSource_UnionUnion FromIPasserbyNpcSource(IPasserbyNpcSourceT _ipasserbynpcsource)
	{
		return new IPasserbyNpcSource_UnionUnion
		{
			Type = IPasserbyNpcSource_Union.IPasserbyNpcSource,
			Value = _ipasserbynpcsource
		};
	}

	public IPasserbyNpcTemplateSourceT AsIPasserbyNpcTemplateSource()
	{
		return As<IPasserbyNpcTemplateSourceT>();
	}

	public static IPasserbyNpcSource_UnionUnion FromIPasserbyNpcTemplateSource(IPasserbyNpcTemplateSourceT _ipasserbynpctemplatesource)
	{
		return new IPasserbyNpcSource_UnionUnion
		{
			Type = IPasserbyNpcSource_Union.IPasserbyNpcTemplateSource,
			Value = _ipasserbynpctemplatesource
		};
	}

	public static int Pack(FlatBufferBuilder builder, IPasserbyNpcSource_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IPasserbyNpcSource_Union.IPasserbyNpcSource => IPasserbyNpcSource.Pack(builder, _o.AsIPasserbyNpcSource()).Value, 
			IPasserbyNpcSource_Union.IPasserbyNpcTemplateSource => IPasserbyNpcTemplateSource.Pack(builder, _o.AsIPasserbyNpcTemplateSource()).Value, 
			_ => 0, 
		};
	}
}
