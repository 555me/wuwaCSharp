using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class INavMeshSourceTypeBase_UnionUnion
{
	public INavMeshSourceTypeBase_Union Type { get; set; }

	public object Value { get; set; }

	public INavMeshSourceTypeBase_UnionUnion()
	{
		Type = INavMeshSourceTypeBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public INavMeshSourceTypeBaseT AsINavMeshSourceTypeBase()
	{
		return As<INavMeshSourceTypeBaseT>();
	}

	public static INavMeshSourceTypeBase_UnionUnion FromINavMeshSourceTypeBase(INavMeshSourceTypeBaseT _inavmeshsourcetypebase)
	{
		return new INavMeshSourceTypeBase_UnionUnion
		{
			Type = INavMeshSourceTypeBase_Union.INavMeshSourceTypeBase,
			Value = _inavmeshsourcetypebase
		};
	}

	public INavMeshAkiEntitySourceT AsINavMeshAkiEntitySource()
	{
		return As<INavMeshAkiEntitySourceT>();
	}

	public static INavMeshSourceTypeBase_UnionUnion FromINavMeshAkiEntitySource(INavMeshAkiEntitySourceT _inavmeshakientitysource)
	{
		return new INavMeshSourceTypeBase_UnionUnion
		{
			Type = INavMeshSourceTypeBase_Union.INavMeshAkiEntitySource,
			Value = _inavmeshakientitysource
		};
	}

	public static int Pack(FlatBufferBuilder builder, INavMeshSourceTypeBase_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			INavMeshSourceTypeBase_Union.INavMeshSourceTypeBase => INavMeshSourceTypeBase.Pack(builder, _o.AsINavMeshSourceTypeBase()).Value, 
			INavMeshSourceTypeBase_Union.INavMeshAkiEntitySource => INavMeshAkiEntitySource.Pack(builder, _o.AsINavMeshAkiEntitySource()).Value, 
			_ => 0, 
		};
	}
}
