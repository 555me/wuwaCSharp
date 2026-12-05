using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class INoRenderPortalMode_UnionUnion
{
	public INoRenderPortalMode_Union Type { get; set; }

	public object Value { get; set; }

	public INoRenderPortalMode_UnionUnion()
	{
		Type = INoRenderPortalMode_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public INoRenderPortalModeT AsINoRenderPortalMode()
	{
		return As<INoRenderPortalModeT>();
	}

	public static INoRenderPortalMode_UnionUnion FromINoRenderPortalMode(INoRenderPortalModeT _inorenderportalmode)
	{
		return new INoRenderPortalMode_UnionUnion
		{
			Type = INoRenderPortalMode_Union.INoRenderPortalMode,
			Value = _inorenderportalmode
		};
	}

	public IStaticNoRenderPortalT AsIStaticNoRenderPortal()
	{
		return As<IStaticNoRenderPortalT>();
	}

	public static INoRenderPortalMode_UnionUnion FromIStaticNoRenderPortal(IStaticNoRenderPortalT _istaticnorenderportal)
	{
		return new INoRenderPortalMode_UnionUnion
		{
			Type = INoRenderPortalMode_Union.IStaticNoRenderPortal,
			Value = _istaticnorenderportal
		};
	}

	public static int Pack(FlatBufferBuilder builder, INoRenderPortalMode_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			INoRenderPortalMode_Union.INoRenderPortalMode => INoRenderPortalMode.Pack(builder, _o.AsINoRenderPortalMode()).Value, 
			INoRenderPortalMode_Union.IStaticNoRenderPortal => IStaticNoRenderPortal.Pack(builder, _o.AsIStaticNoRenderPortal()).Value, 
			_ => 0, 
		};
	}
}
