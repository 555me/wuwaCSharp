using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class PayShopConfig : ConfigBase
{
	private static PayShopConfig? _Instance;

	public static PayShopConfig Instance => _Instance;

	public string GetPayShopGoodsLocalText(string textId)
	{
		return ConfigMultiTextLang.GetLocalTextNew(textId, (string)null);
	}

	public PayShop GetPayShopConfig(int payShopId)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigPayShopById.GetConfig(payShopId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)10, "查询商城数据失败,查看商业化商城表格PayShop", new ReadOnlySpan<(string, object)>(("商城ID", (object)payShopId)));
		}
		return config.Value;
	}

	public PayShopDirectGoods GetPayShopDirectGoods(int goodsId)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigPayShopDirectGoodsByGoodsId.GetConfig(goodsId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)10, "查询直购商品ID数据失败,查看商业化商城表格PayShopDirectGoods", new ReadOnlySpan<(string, object)>(("直购商品ID", (object)goodsId)));
		}
		return config.Value;
	}

	public PayShopCondition GetPayShopCondition(int conditionId)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigPayShopConditionById.GetConfig(conditionId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)10, "查询商品条件ID数据失败,查看商业化商城表格PayShopCondition", new ReadOnlySpan<(string, object)>(("商品条件ID", (object)conditionId)));
		}
		return config.Value;
	}

	public string GetPayShopConditionLocalText(string textId)
	{
		return ConfigMultiTextLang.GetLocalTextNew(textId, (string)null);
	}

	public string GetShopDiscountLabel(int type)
	{
		return $"ShopDiscountLabel_{type}";
	}

	public int GetMonthCardShopId()
	{
		return ConfigCommonParamById.GetIntConfig("MonthCardPayItemId").Value;
	}

	public int GetMonthCardRewardId()
	{
		return ConfigCommonParamById.GetIntConfig("MonthCardRewardId").Value;
	}

	public IReadOnlyList<int> GetRecommendRoleSkinIdList()
	{
		return ConfigCommonParamById.GetIntArrayConfig("RecommendRoleSkinId");
	}

	public PayShopRecommend GetRecommendDataById(int id)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigPayShopRecommendById.GetConfig(id, true).Value;
	}

	public int GetBuySkinDetailWeaponCameraId()
	{
		return ConfigCommonParamById.GetIntConfig("BuySkinDetailWeaponCameraId").Value;
	}

	public int GetBuySkinDetailRoleCameraId()
	{
		return ConfigCommonParamById.GetIntConfig("BuySkinDetailRoleCameraId").Value;
	}

	public string GetBuySkinDetailRoleCameraConfigId()
	{
		return ConfigCommonParamById.GetStringConfig("BuySkinDetailRoleCameraConfigId");
	}

	public string GetBuySkinDetailWeaponCameraConfigId()
	{
		return ConfigCommonParamById.GetStringConfig("BuySkinDetailWeaponCameraConfigId");
	}

	public int GetPreviewPayGiftItemTemplateId()
	{
		return ConfigCommonParamById.GetIntConfig("PayGiftTemplateId").Value;
	}

	public static PayShopConfig GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new PayShopConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static PayShopConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
