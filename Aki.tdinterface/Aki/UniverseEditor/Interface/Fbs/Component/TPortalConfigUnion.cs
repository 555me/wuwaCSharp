using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TPortalConfigUnion
{
	public TPortalConfig Type { get; set; }

	public object Value { get; set; }

	public TPortalConfigUnion()
	{
		Type = TPortalConfig.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IDynamicPortalT AsIDynamicPortal()
	{
		return As<IDynamicPortalT>();
	}

	public static TPortalConfigUnion FromIDynamicPortal(IDynamicPortalT _idynamicportal)
	{
		return new TPortalConfigUnion
		{
			Type = TPortalConfig.IDynamicPortal,
			Value = _idynamicportal
		};
	}

	public IStaticPortalT AsIStaticPortal()
	{
		return As<IStaticPortalT>();
	}

	public static TPortalConfigUnion FromIStaticPortal(IStaticPortalT _istaticportal)
	{
		return new TPortalConfigUnion
		{
			Type = TPortalConfig.IStaticPortal,
			Value = _istaticportal
		};
	}

	public static int Pack(FlatBufferBuilder builder, TPortalConfigUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TPortalConfig.IDynamicPortal => IDynamicPortal.Pack(builder, _o.AsIDynamicPortal()).Value, 
			TPortalConfig.IStaticPortal => IStaticPortal.Pack(builder, _o.AsIStaticPortal()).Value, 
			_ => 0, 
		};
	}
}
