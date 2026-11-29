using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IDarkTideDropItemBase_UnionUnion
{
	public IDarkTideDropItemBase_Union Type { get; set; }

	public object Value { get; set; }

	public IDarkTideDropItemBase_UnionUnion()
	{
		Type = IDarkTideDropItemBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IDarkTideDropItemBaseT AsIDarkTideDropItemBase()
	{
		return As<IDarkTideDropItemBaseT>();
	}

	public static IDarkTideDropItemBase_UnionUnion FromIDarkTideDropItemBase(IDarkTideDropItemBaseT _idarktidedropitembase)
	{
		return new IDarkTideDropItemBase_UnionUnion
		{
			Type = IDarkTideDropItemBase_Union.IDarkTideDropItemBase,
			Value = _idarktidedropitembase
		};
	}

	public IDarkTideDropItemItemT AsIDarkTideDropItemItem()
	{
		return As<IDarkTideDropItemItemT>();
	}

	public static IDarkTideDropItemBase_UnionUnion FromIDarkTideDropItemItem(IDarkTideDropItemItemT _idarktidedropitemitem)
	{
		return new IDarkTideDropItemBase_UnionUnion
		{
			Type = IDarkTideDropItemBase_Union.IDarkTideDropItemItem,
			Value = _idarktidedropitemitem
		};
	}

	public IDarkTideDropItemPhantomT AsIDarkTideDropItemPhantom()
	{
		return As<IDarkTideDropItemPhantomT>();
	}

	public static IDarkTideDropItemBase_UnionUnion FromIDarkTideDropItemPhantom(IDarkTideDropItemPhantomT _idarktidedropitemphantom)
	{
		return new IDarkTideDropItemBase_UnionUnion
		{
			Type = IDarkTideDropItemBase_Union.IDarkTideDropItemPhantom,
			Value = _idarktidedropitemphantom
		};
	}

	public IDarkTideDropItemWeaponT AsIDarkTideDropItemWeapon()
	{
		return As<IDarkTideDropItemWeaponT>();
	}

	public static IDarkTideDropItemBase_UnionUnion FromIDarkTideDropItemWeapon(IDarkTideDropItemWeaponT _idarktidedropitemweapon)
	{
		return new IDarkTideDropItemBase_UnionUnion
		{
			Type = IDarkTideDropItemBase_Union.IDarkTideDropItemWeapon,
			Value = _idarktidedropitemweapon
		};
	}

	public static int Pack(FlatBufferBuilder builder, IDarkTideDropItemBase_UnionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IDarkTideDropItemBase_Union.IDarkTideDropItemBase => IDarkTideDropItemBase.Pack(builder, _o.AsIDarkTideDropItemBase()).Value, 
			IDarkTideDropItemBase_Union.IDarkTideDropItemItem => IDarkTideDropItemItem.Pack(builder, _o.AsIDarkTideDropItemItem()).Value, 
			IDarkTideDropItemBase_Union.IDarkTideDropItemPhantom => IDarkTideDropItemPhantom.Pack(builder, _o.AsIDarkTideDropItemPhantom()).Value, 
			IDarkTideDropItemBase_Union.IDarkTideDropItemWeapon => IDarkTideDropItemWeapon.Pack(builder, _o.AsIDarkTideDropItemWeapon()).Value, 
			_ => 0, 
		};
	}
}
