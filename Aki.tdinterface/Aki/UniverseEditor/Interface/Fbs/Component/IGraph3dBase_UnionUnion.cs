using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IGraph3dBase_UnionUnion
{
	public IGraph3dBase_Union Type { get; set; }

	public object Value { get; set; }

	public IGraph3dBase_UnionUnion()
	{
		Type = IGraph3dBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IGraph3dBaseT AsIGraph3dBase()
	{
		return As<IGraph3dBaseT>();
	}

	public static IGraph3dBase_UnionUnion FromIGraph3dBase(IGraph3dBaseT _igraph3dbase)
	{
		return new IGraph3dBase_UnionUnion
		{
			Type = IGraph3dBase_Union.IGraph3dBase,
			Value = _igraph3dbase
		};
	}

	public IGraph3dNormalT AsIGraph3dNormal()
	{
		return As<IGraph3dNormalT>();
	}

	public static IGraph3dBase_UnionUnion FromIGraph3dNormal(IGraph3dNormalT _igraph3dnormal)
	{
		return new IGraph3dBase_UnionUnion
		{
			Type = IGraph3dBase_Union.IGraph3dNormal,
			Value = _igraph3dnormal
		};
	}

	public static int Pack(FlatBufferBuilder builder, IGraph3dBase_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IGraph3dBase_Union.IGraph3dBase => IGraph3dBase.Pack(builder, _o.AsIGraph3dBase()).Value, 
			IGraph3dBase_Union.IGraph3dNormal => IGraph3dNormal.Pack(builder, _o.AsIGraph3dNormal()).Value, 
			_ => 0, 
		};
	}
}
