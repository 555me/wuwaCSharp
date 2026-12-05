using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TDarkTideDropItemUnion
{
	public TDarkTideDropItem Type { get; set; }

	public object Value { get; set; }

	public TDarkTideDropItemUnion()
	{
		Type = TDarkTideDropItem.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IDarkTideDropItemItemT AsIDarkTideDropItemItem()
	{
		return As<IDarkTideDropItemItemT>();
	}

	public static TDarkTideDropItemUnion FromIDarkTideDropItemItem(IDarkTideDropItemItemT _idarktidedropitemitem)
	{
		return new TDarkTideDropItemUnion
		{
			Type = TDarkTideDropItem.IDarkTideDropItemItem,
			Value = _idarktidedropitemitem
		};
	}

	public IDarkTideDropItemPhantomT AsIDarkTideDropItemPhantom()
	{
		return As<IDarkTideDropItemPhantomT>();
	}

	public static TDarkTideDropItemUnion FromIDarkTideDropItemPhantom(IDarkTideDropItemPhantomT _idarktidedropitemphantom)
	{
		return new TDarkTideDropItemUnion
		{
			Type = TDarkTideDropItem.IDarkTideDropItemPhantom,
			Value = _idarktidedropitemphantom
		};
	}

	public IDarkTideDropItemWeaponT AsIDarkTideDropItemWeapon()
	{
		return As<IDarkTideDropItemWeaponT>();
	}

	public static TDarkTideDropItemUnion FromIDarkTideDropItemWeapon(IDarkTideDropItemWeaponT _idarktidedropitemweapon)
	{
		return new TDarkTideDropItemUnion
		{
			Type = TDarkTideDropItem.IDarkTideDropItemWeapon,
			Value = _idarktidedropitemweapon
		};
	}

	public static int Pack(FlatBufferBuilder builder, TDarkTideDropItemUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TDarkTideDropItem.IDarkTideDropItemItem => IDarkTideDropItemItem.Pack(builder, _o.AsIDarkTideDropItemItem()).Value, 
			TDarkTideDropItem.IDarkTideDropItemPhantom => IDarkTideDropItemPhantom.Pack(builder, _o.AsIDarkTideDropItemPhantom()).Value, 
			TDarkTideDropItem.IDarkTideDropItemWeapon => IDarkTideDropItemWeapon.Pack(builder, _o.AsIDarkTideDropItemWeapon()).Value, 
			_ => 0, 
		};
	}
}
