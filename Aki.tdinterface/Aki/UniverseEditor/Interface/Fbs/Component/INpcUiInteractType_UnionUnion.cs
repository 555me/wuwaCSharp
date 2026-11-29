using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class INpcUiInteractType_UnionUnion
{
	public INpcUiInteractType_Union Type { get; set; }

	public object Value { get; set; }

	public INpcUiInteractType_UnionUnion()
	{
		Type = INpcUiInteractType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public INpcUiInteractTypeT AsINpcUiInteractType()
	{
		return As<INpcUiInteractTypeT>();
	}

	public static INpcUiInteractType_UnionUnion FromINpcUiInteractType(INpcUiInteractTypeT _inpcuiinteracttype)
	{
		return new INpcUiInteractType_UnionUnion
		{
			Type = INpcUiInteractType_Union.INpcUiInteractType,
			Value = _inpcuiinteracttype
		};
	}

	public INpcUiInteractOnHandInItemT AsINpcUiInteractOnHandInItem()
	{
		return As<INpcUiInteractOnHandInItemT>();
	}

	public static INpcUiInteractType_UnionUnion FromINpcUiInteractOnHandInItem(INpcUiInteractOnHandInItemT _inpcuiinteractonhandinitem)
	{
		return new INpcUiInteractType_UnionUnion
		{
			Type = INpcUiInteractType_Union.INpcUiInteractOnHandInItem,
			Value = _inpcuiinteractonhandinitem
		};
	}

	public INpcUiInteractOnShopT AsINpcUiInteractOnShop()
	{
		return As<INpcUiInteractOnShopT>();
	}

	public static INpcUiInteractType_UnionUnion FromINpcUiInteractOnShop(INpcUiInteractOnShopT _inpcuiinteractonshop)
	{
		return new INpcUiInteractType_UnionUnion
		{
			Type = INpcUiInteractType_Union.INpcUiInteractOnShop,
			Value = _inpcuiinteractonshop
		};
	}

	public INpcUiInteractOnAntiqueShopT AsINpcUiInteractOnAntiqueShop()
	{
		return As<INpcUiInteractOnAntiqueShopT>();
	}

	public static INpcUiInteractType_UnionUnion FromINpcUiInteractOnAntiqueShop(INpcUiInteractOnAntiqueShopT _inpcuiinteractonantiqueshop)
	{
		return new INpcUiInteractType_UnionUnion
		{
			Type = INpcUiInteractType_Union.INpcUiInteractOnAntiqueShop,
			Value = _inpcuiinteractonantiqueshop
		};
	}

	public INpcUiInteractOnChengXiaoShanShopT AsINpcUiInteractOnChengXiaoShanShop()
	{
		return As<INpcUiInteractOnChengXiaoShanShopT>();
	}

	public static INpcUiInteractType_UnionUnion FromINpcUiInteractOnChengXiaoShanShop(INpcUiInteractOnChengXiaoShanShopT _inpcuiinteractonchengxiaoshanshop)
	{
		return new INpcUiInteractType_UnionUnion
		{
			Type = INpcUiInteractType_Union.INpcUiInteractOnChengXiaoShanShop,
			Value = _inpcuiinteractonchengxiaoshanshop
		};
	}

	public INpcUiInteractOnGramophoneT AsINpcUiInteractOnGramophone()
	{
		return As<INpcUiInteractOnGramophoneT>();
	}

	public static INpcUiInteractType_UnionUnion FromINpcUiInteractOnGramophone(INpcUiInteractOnGramophoneT _inpcuiinteractongramophone)
	{
		return new INpcUiInteractType_UnionUnion
		{
			Type = INpcUiInteractType_Union.INpcUiInteractOnGramophone,
			Value = _inpcuiinteractongramophone
		};
	}

	public INpcUiInteractOnSoundBox3T AsINpcUiInteractOnSoundBox3()
	{
		return As<INpcUiInteractOnSoundBox3T>();
	}

	public static INpcUiInteractType_UnionUnion FromINpcUiInteractOnSoundBox3(INpcUiInteractOnSoundBox3T _inpcuiinteractonsoundbox3)
	{
		return new INpcUiInteractType_UnionUnion
		{
			Type = INpcUiInteractType_Union.INpcUiInteractOnSoundBox3,
			Value = _inpcuiinteractonsoundbox3
		};
	}

	public INpcUiInteractOnSunSpiritT AsINpcUiInteractOnSunSpirit()
	{
		return As<INpcUiInteractOnSunSpiritT>();
	}

	public static INpcUiInteractType_UnionUnion FromINpcUiInteractOnSunSpirit(INpcUiInteractOnSunSpiritT _inpcuiinteractonsunspirit)
	{
		return new INpcUiInteractType_UnionUnion
		{
			Type = INpcUiInteractType_Union.INpcUiInteractOnSunSpirit,
			Value = _inpcuiinteractonsunspirit
		};
	}

	public INpcUiInteractOnShopNewT AsINpcUiInteractOnShopNew()
	{
		return As<INpcUiInteractOnShopNewT>();
	}

	public static INpcUiInteractType_UnionUnion FromINpcUiInteractOnShopNew(INpcUiInteractOnShopNewT _inpcuiinteractonshopnew)
	{
		return new INpcUiInteractType_UnionUnion
		{
			Type = INpcUiInteractType_Union.INpcUiInteractOnShopNew,
			Value = _inpcuiinteractonshopnew
		};
	}

	public INpcUiInteractOnVillageInfrT AsINpcUiInteractOnVillageInfr()
	{
		return As<INpcUiInteractOnVillageInfrT>();
	}

	public static INpcUiInteractType_UnionUnion FromINpcUiInteractOnVillageInfr(INpcUiInteractOnVillageInfrT _inpcuiinteractonvillageinfr)
	{
		return new INpcUiInteractType_UnionUnion
		{
			Type = INpcUiInteractType_Union.INpcUiInteractOnVillageInfr,
			Value = _inpcuiinteractonvillageinfr
		};
	}

	public INpcUiInteractOnSoundBox35T AsINpcUiInteractOnSoundBox35()
	{
		return As<INpcUiInteractOnSoundBox35T>();
	}

	public static INpcUiInteractType_UnionUnion FromINpcUiInteractOnSoundBox35(INpcUiInteractOnSoundBox35T _inpcuiinteractonsoundbox35)
	{
		return new INpcUiInteractType_UnionUnion
		{
			Type = INpcUiInteractType_Union.INpcUiInteractOnSoundBox35,
			Value = _inpcuiinteractonsoundbox35
		};
	}

	public INpcUiInteractOnDollGrabDeliveryT AsINpcUiInteractOnDollGrabDelivery()
	{
		return As<INpcUiInteractOnDollGrabDeliveryT>();
	}

	public static INpcUiInteractType_UnionUnion FromINpcUiInteractOnDollGrabDelivery(INpcUiInteractOnDollGrabDeliveryT _inpcuiinteractondollgrabdelivery)
	{
		return new INpcUiInteractType_UnionUnion
		{
			Type = INpcUiInteractType_Union.INpcUiInteractOnDollGrabDelivery,
			Value = _inpcuiinteractondollgrabdelivery
		};
	}

	public static int Pack(FlatBufferBuilder builder, INpcUiInteractType_UnionUnion _o)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			INpcUiInteractType_Union.INpcUiInteractType => INpcUiInteractType.Pack(builder, _o.AsINpcUiInteractType()).Value, 
			INpcUiInteractType_Union.INpcUiInteractOnHandInItem => INpcUiInteractOnHandInItem.Pack(builder, _o.AsINpcUiInteractOnHandInItem()).Value, 
			INpcUiInteractType_Union.INpcUiInteractOnShop => INpcUiInteractOnShop.Pack(builder, _o.AsINpcUiInteractOnShop()).Value, 
			INpcUiInteractType_Union.INpcUiInteractOnAntiqueShop => INpcUiInteractOnAntiqueShop.Pack(builder, _o.AsINpcUiInteractOnAntiqueShop()).Value, 
			INpcUiInteractType_Union.INpcUiInteractOnChengXiaoShanShop => INpcUiInteractOnChengXiaoShanShop.Pack(builder, _o.AsINpcUiInteractOnChengXiaoShanShop()).Value, 
			INpcUiInteractType_Union.INpcUiInteractOnGramophone => INpcUiInteractOnGramophone.Pack(builder, _o.AsINpcUiInteractOnGramophone()).Value, 
			INpcUiInteractType_Union.INpcUiInteractOnSoundBox3 => INpcUiInteractOnSoundBox3.Pack(builder, _o.AsINpcUiInteractOnSoundBox3()).Value, 
			INpcUiInteractType_Union.INpcUiInteractOnSunSpirit => INpcUiInteractOnSunSpirit.Pack(builder, _o.AsINpcUiInteractOnSunSpirit()).Value, 
			INpcUiInteractType_Union.INpcUiInteractOnShopNew => INpcUiInteractOnShopNew.Pack(builder, _o.AsINpcUiInteractOnShopNew()).Value, 
			INpcUiInteractType_Union.INpcUiInteractOnVillageInfr => INpcUiInteractOnVillageInfr.Pack(builder, _o.AsINpcUiInteractOnVillageInfr()).Value, 
			INpcUiInteractType_Union.INpcUiInteractOnSoundBox35 => INpcUiInteractOnSoundBox35.Pack(builder, _o.AsINpcUiInteractOnSoundBox35()).Value, 
			INpcUiInteractType_Union.INpcUiInteractOnDollGrabDelivery => INpcUiInteractOnDollGrabDelivery.Pack(builder, _o.AsINpcUiInteractOnDollGrabDelivery()).Value, 
			_ => 0, 
		};
	}
}
