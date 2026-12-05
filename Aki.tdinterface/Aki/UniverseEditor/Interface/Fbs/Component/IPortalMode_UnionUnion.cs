using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPortalMode_UnionUnion
{
	public IPortalMode_Union Type { get; set; }

	public object Value { get; set; }

	public IPortalMode_UnionUnion()
	{
		Type = IPortalMode_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IPortalModeT AsIPortalMode()
	{
		return As<IPortalModeT>();
	}

	public static IPortalMode_UnionUnion FromIPortalMode(IPortalModeT _iportalmode)
	{
		return new IPortalMode_UnionUnion
		{
			Type = IPortalMode_Union.IPortalMode,
			Value = _iportalmode
		};
	}

	public IStaticPortalT AsIStaticPortal()
	{
		return As<IStaticPortalT>();
	}

	public static IPortalMode_UnionUnion FromIStaticPortal(IStaticPortalT _istaticportal)
	{
		return new IPortalMode_UnionUnion
		{
			Type = IPortalMode_Union.IStaticPortal,
			Value = _istaticportal
		};
	}

	public IDynamicPortalT AsIDynamicPortal()
	{
		return As<IDynamicPortalT>();
	}

	public static IPortalMode_UnionUnion FromIDynamicPortal(IDynamicPortalT _idynamicportal)
	{
		return new IPortalMode_UnionUnion
		{
			Type = IPortalMode_Union.IDynamicPortal,
			Value = _idynamicportal
		};
	}

	public static int Pack(FlatBufferBuilder builder, IPortalMode_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IPortalMode_Union.IPortalMode => IPortalMode.Pack(builder, _o.AsIPortalMode()).Value, 
			IPortalMode_Union.IStaticPortal => IStaticPortal.Pack(builder, _o.AsIStaticPortal()).Value, 
			IPortalMode_Union.IDynamicPortal => IDynamicPortal.Pack(builder, _o.AsIDynamicPortal()).Value, 
			_ => 0, 
		};
	}
}
