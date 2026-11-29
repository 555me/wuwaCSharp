using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IDynamicPortalCreateMode_UnionUnion
{
	public IDynamicPortalCreateMode_Union Type { get; set; }

	public object Value { get; set; }

	public IDynamicPortalCreateMode_UnionUnion()
	{
		Type = IDynamicPortalCreateMode_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IDynamicPortalCreateModeT AsIDynamicPortalCreateMode()
	{
		return As<IDynamicPortalCreateModeT>();
	}

	public static IDynamicPortalCreateMode_UnionUnion FromIDynamicPortalCreateMode(IDynamicPortalCreateModeT _idynamicportalcreatemode)
	{
		return new IDynamicPortalCreateMode_UnionUnion
		{
			Type = IDynamicPortalCreateMode_Union.IDynamicPortalCreateMode,
			Value = _idynamicportalcreatemode
		};
	}

	public IDynamicPortalByBulletT AsIDynamicPortalByBullet()
	{
		return As<IDynamicPortalByBulletT>();
	}

	public static IDynamicPortalCreateMode_UnionUnion FromIDynamicPortalByBullet(IDynamicPortalByBulletT _idynamicportalbybullet)
	{
		return new IDynamicPortalCreateMode_UnionUnion
		{
			Type = IDynamicPortalCreateMode_Union.IDynamicPortalByBullet,
			Value = _idynamicportalbybullet
		};
	}

	public static int Pack(FlatBufferBuilder builder, IDynamicPortalCreateMode_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IDynamicPortalCreateMode_Union.IDynamicPortalCreateMode => IDynamicPortalCreateMode.Pack(builder, _o.AsIDynamicPortalCreateMode()).Value, 
			IDynamicPortalCreateMode_Union.IDynamicPortalByBullet => IDynamicPortalByBullet.Pack(builder, _o.AsIDynamicPortalByBullet()).Value, 
			_ => 0, 
		};
	}
}
