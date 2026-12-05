using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IExhibitItemType_UnionUnion
{
	public IExhibitItemType_Union Type { get; set; }

	public object Value { get; set; }

	public IExhibitItemType_UnionUnion()
	{
		Type = IExhibitItemType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IExhibitItemTypeT AsIExhibitItemType()
	{
		return As<IExhibitItemTypeT>();
	}

	public static IExhibitItemType_UnionUnion FromIExhibitItemType(IExhibitItemTypeT _iexhibititemtype)
	{
		return new IExhibitItemType_UnionUnion
		{
			Type = IExhibitItemType_Union.IExhibitItemType,
			Value = _iexhibititemtype
		};
	}

	public IPhantomExhibitConfigT AsIPhantomExhibitConfig()
	{
		return As<IPhantomExhibitConfigT>();
	}

	public static IExhibitItemType_UnionUnion FromIPhantomExhibitConfig(IPhantomExhibitConfigT _iphantomexhibitconfig)
	{
		return new IExhibitItemType_UnionUnion
		{
			Type = IExhibitItemType_Union.IPhantomExhibitConfig,
			Value = _iphantomexhibitconfig
		};
	}

	public IWeaponExhibitConfigT AsIWeaponExhibitConfig()
	{
		return As<IWeaponExhibitConfigT>();
	}

	public static IExhibitItemType_UnionUnion FromIWeaponExhibitConfig(IWeaponExhibitConfigT _iweaponexhibitconfig)
	{
		return new IExhibitItemType_UnionUnion
		{
			Type = IExhibitItemType_Union.IWeaponExhibitConfig,
			Value = _iweaponexhibitconfig
		};
	}

	public static int Pack(FlatBufferBuilder builder, IExhibitItemType_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IExhibitItemType_Union.IExhibitItemType => IExhibitItemType.Pack(builder, _o.AsIExhibitItemType()).Value, 
			IExhibitItemType_Union.IPhantomExhibitConfig => IPhantomExhibitConfig.Pack(builder, _o.AsIPhantomExhibitConfig()).Value, 
			IExhibitItemType_Union.IWeaponExhibitConfig => IWeaponExhibitConfig.Pack(builder, _o.AsIWeaponExhibitConfig()).Value, 
			_ => 0, 
		};
	}
}
