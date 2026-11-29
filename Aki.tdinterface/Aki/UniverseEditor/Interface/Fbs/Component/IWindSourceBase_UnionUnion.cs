using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IWindSourceBase_UnionUnion
{
	public IWindSourceBase_Union Type { get; set; }

	public object Value { get; set; }

	public IWindSourceBase_UnionUnion()
	{
		Type = IWindSourceBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IWindSourceBaseT AsIWindSourceBase()
	{
		return As<IWindSourceBaseT>();
	}

	public static IWindSourceBase_UnionUnion FromIWindSourceBase(IWindSourceBaseT _iwindsourcebase)
	{
		return new IWindSourceBase_UnionUnion
		{
			Type = IWindSourceBase_Union.IWindSourceBase,
			Value = _iwindsourcebase
		};
	}

	public IWindDirectionalT AsIWindDirectional()
	{
		return As<IWindDirectionalT>();
	}

	public static IWindSourceBase_UnionUnion FromIWindDirectional(IWindDirectionalT _iwinddirectional)
	{
		return new IWindSourceBase_UnionUnion
		{
			Type = IWindSourceBase_Union.IWindDirectional,
			Value = _iwinddirectional
		};
	}

	public static int Pack(FlatBufferBuilder builder, IWindSourceBase_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IWindSourceBase_Union.IWindSourceBase => IWindSourceBase.Pack(builder, _o.AsIWindSourceBase()).Value, 
			IWindSourceBase_Union.IWindDirectional => IWindDirectional.Pack(builder, _o.AsIWindDirectional()).Value, 
			_ => 0, 
		};
	}
}
