using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TNpcUiInteractOptionUnion
{
	public TNpcUiInteractOption Type { get; set; }

	public object Value { get; set; }

	public TNpcUiInteractOptionUnion()
	{
		Type = TNpcUiInteractOption.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public INpcUiInteractOnAntiqueShopT AsINpcUiInteractOnAntiqueShop()
	{
		return As<INpcUiInteractOnAntiqueShopT>();
	}

	public static TNpcUiInteractOptionUnion FromINpcUiInteractOnAntiqueShop(INpcUiInteractOnAntiqueShopT _inpcuiinteractonantiqueshop)
	{
		return new TNpcUiInteractOptionUnion
		{
			Type = TNpcUiInteractOption.INpcUiInteractOnAntiqueShop,
			Value = _inpcuiinteractonantiqueshop
		};
	}

	public INpcUiInteractOnChengXiaoShanShopT AsINpcUiInteractOnChengXiaoShanShop()
	{
		return As<INpcUiInteractOnChengXiaoShanShopT>();
	}

	public static TNpcUiInteractOptionUnion FromINpcUiInteractOnChengXiaoShanShop(INpcUiInteractOnChengXiaoShanShopT _inpcuiinteractonchengxiaoshanshop)
	{
		return new TNpcUiInteractOptionUnion
		{
			Type = TNpcUiInteractOption.INpcUiInteractOnChengXiaoShanShop,
			Value = _inpcuiinteractonchengxiaoshanshop
		};
	}

	public INpcUiInteractOnDollGrabDeliveryT AsINpcUiInteractOnDollGrabDelivery()
	{
		return As<INpcUiInteractOnDollGrabDeliveryT>();
	}

	public static TNpcUiInteractOptionUnion FromINpcUiInteractOnDollGrabDelivery(INpcUiInteractOnDollGrabDeliveryT _inpcuiinteractondollgrabdelivery)
	{
		return new TNpcUiInteractOptionUnion
		{
			Type = TNpcUiInteractOption.INpcUiInteractOnDollGrabDelivery,
			Value = _inpcuiinteractondollgrabdelivery
		};
	}

	public INpcUiInteractOnGramophoneT AsINpcUiInteractOnGramophone()
	{
		return As<INpcUiInteractOnGramophoneT>();
	}

	public static TNpcUiInteractOptionUnion FromINpcUiInteractOnGramophone(INpcUiInteractOnGramophoneT _inpcuiinteractongramophone)
	{
		return new TNpcUiInteractOptionUnion
		{
			Type = TNpcUiInteractOption.INpcUiInteractOnGramophone,
			Value = _inpcuiinteractongramophone
		};
	}

	public INpcUiInteractOnHandInItemT AsINpcUiInteractOnHandInItem()
	{
		return As<INpcUiInteractOnHandInItemT>();
	}

	public static TNpcUiInteractOptionUnion FromINpcUiInteractOnHandInItem(INpcUiInteractOnHandInItemT _inpcuiinteractonhandinitem)
	{
		return new TNpcUiInteractOptionUnion
		{
			Type = TNpcUiInteractOption.INpcUiInteractOnHandInItem,
			Value = _inpcuiinteractonhandinitem
		};
	}

	public INpcUiInteractOnShopT AsINpcUiInteractOnShop()
	{
		return As<INpcUiInteractOnShopT>();
	}

	public static TNpcUiInteractOptionUnion FromINpcUiInteractOnShop(INpcUiInteractOnShopT _inpcuiinteractonshop)
	{
		return new TNpcUiInteractOptionUnion
		{
			Type = TNpcUiInteractOption.INpcUiInteractOnShop,
			Value = _inpcuiinteractonshop
		};
	}

	public INpcUiInteractOnShopNewT AsINpcUiInteractOnShopNew()
	{
		return As<INpcUiInteractOnShopNewT>();
	}

	public static TNpcUiInteractOptionUnion FromINpcUiInteractOnShopNew(INpcUiInteractOnShopNewT _inpcuiinteractonshopnew)
	{
		return new TNpcUiInteractOptionUnion
		{
			Type = TNpcUiInteractOption.INpcUiInteractOnShopNew,
			Value = _inpcuiinteractonshopnew
		};
	}

	public INpcUiInteractOnSoundBox3T AsINpcUiInteractOnSoundBox3()
	{
		return As<INpcUiInteractOnSoundBox3T>();
	}

	public static TNpcUiInteractOptionUnion FromINpcUiInteractOnSoundBox3(INpcUiInteractOnSoundBox3T _inpcuiinteractonsoundbox3)
	{
		return new TNpcUiInteractOptionUnion
		{
			Type = TNpcUiInteractOption.INpcUiInteractOnSoundBox3,
			Value = _inpcuiinteractonsoundbox3
		};
	}

	public INpcUiInteractOnSoundBox35T AsINpcUiInteractOnSoundBox35()
	{
		return As<INpcUiInteractOnSoundBox35T>();
	}

	public static TNpcUiInteractOptionUnion FromINpcUiInteractOnSoundBox35(INpcUiInteractOnSoundBox35T _inpcuiinteractonsoundbox35)
	{
		return new TNpcUiInteractOptionUnion
		{
			Type = TNpcUiInteractOption.INpcUiInteractOnSoundBox35,
			Value = _inpcuiinteractonsoundbox35
		};
	}

	public INpcUiInteractOnSunSpiritT AsINpcUiInteractOnSunSpirit()
	{
		return As<INpcUiInteractOnSunSpiritT>();
	}

	public static TNpcUiInteractOptionUnion FromINpcUiInteractOnSunSpirit(INpcUiInteractOnSunSpiritT _inpcuiinteractonsunspirit)
	{
		return new TNpcUiInteractOptionUnion
		{
			Type = TNpcUiInteractOption.INpcUiInteractOnSunSpirit,
			Value = _inpcuiinteractonsunspirit
		};
	}

	public INpcUiInteractOnVillageInfrT AsINpcUiInteractOnVillageInfr()
	{
		return As<INpcUiInteractOnVillageInfrT>();
	}

	public static TNpcUiInteractOptionUnion FromINpcUiInteractOnVillageInfr(INpcUiInteractOnVillageInfrT _inpcuiinteractonvillageinfr)
	{
		return new TNpcUiInteractOptionUnion
		{
			Type = TNpcUiInteractOption.INpcUiInteractOnVillageInfr,
			Value = _inpcuiinteractonvillageinfr
		};
	}

	public static int Pack(FlatBufferBuilder builder, TNpcUiInteractOptionUnion _o)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TNpcUiInteractOption.INpcUiInteractOnAntiqueShop => INpcUiInteractOnAntiqueShop.Pack(builder, _o.AsINpcUiInteractOnAntiqueShop()).Value, 
			TNpcUiInteractOption.INpcUiInteractOnChengXiaoShanShop => INpcUiInteractOnChengXiaoShanShop.Pack(builder, _o.AsINpcUiInteractOnChengXiaoShanShop()).Value, 
			TNpcUiInteractOption.INpcUiInteractOnDollGrabDelivery => INpcUiInteractOnDollGrabDelivery.Pack(builder, _o.AsINpcUiInteractOnDollGrabDelivery()).Value, 
			TNpcUiInteractOption.INpcUiInteractOnGramophone => INpcUiInteractOnGramophone.Pack(builder, _o.AsINpcUiInteractOnGramophone()).Value, 
			TNpcUiInteractOption.INpcUiInteractOnHandInItem => INpcUiInteractOnHandInItem.Pack(builder, _o.AsINpcUiInteractOnHandInItem()).Value, 
			TNpcUiInteractOption.INpcUiInteractOnShop => INpcUiInteractOnShop.Pack(builder, _o.AsINpcUiInteractOnShop()).Value, 
			TNpcUiInteractOption.INpcUiInteractOnShopNew => INpcUiInteractOnShopNew.Pack(builder, _o.AsINpcUiInteractOnShopNew()).Value, 
			TNpcUiInteractOption.INpcUiInteractOnSoundBox3 => INpcUiInteractOnSoundBox3.Pack(builder, _o.AsINpcUiInteractOnSoundBox3()).Value, 
			TNpcUiInteractOption.INpcUiInteractOnSoundBox35 => INpcUiInteractOnSoundBox35.Pack(builder, _o.AsINpcUiInteractOnSoundBox35()).Value, 
			TNpcUiInteractOption.INpcUiInteractOnSunSpirit => INpcUiInteractOnSunSpirit.Pack(builder, _o.AsINpcUiInteractOnSunSpirit()).Value, 
			TNpcUiInteractOption.INpcUiInteractOnVillageInfr => INpcUiInteractOnVillageInfr.Pack(builder, _o.AsINpcUiInteractOnVillageInfr()).Value, 
			_ => 0, 
		};
	}
}
