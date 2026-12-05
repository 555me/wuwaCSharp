using System;
using System.Collections.Generic;

[Model(0)]
public class RechargeModel : ModelBase
{
	private readonly Dictionary<int, RechargeInfo> RechargeInfoMap = new Dictionary<int, RechargeInfo>();

	private static RechargeModel? _Instance;

	public static RechargeModel Instance => _Instance;

	public void SetRechargeInfo(int payId, string amount, string productId)
	{
		if (!RechargeInfoMap.TryGetValue(payId, out RechargeInfo value))
		{
			value = new RechargeInfo();
		}
		value.Init(payId, FormatNumberString(amount), productId);
		RechargeInfoMap[payId] = value;
	}

	public string GetPayIdAmount(int payId)
	{
		if (RechargeInfoMap.TryGetValue(payId, out RechargeInfo value))
		{
			return value.Amount;
		}
		Log.Instance.Info((ELogModule)65, (ELogAuthor)28, "获取PayId的服务器价格失败", new ReadOnlySpan<(string, object)>(("id", (object)payId)));
		return "0";
	}

	private string FormatNumberString(string s)
	{
		if (float.TryParse(s, out var result))
		{
			string text = result.ToString();
			int num = text.IndexOf('.');
			if (num == -1 || (num != -1 && text.Length - num - 1 == 1))
			{
				return result.ToString("F2");
			}
			return text;
		}
		return s;
	}

	public string GetPayIdProductId(int payId)
	{
		if (RechargeInfoMap.TryGetValue(payId, out RechargeInfo value))
		{
			return value.ProductId;
		}
		Log.Instance.Info((ELogModule)65, (ELogAuthor)28, "获取PayId的商品名称价格失败", new ReadOnlySpan<(string, object)>(("id", (object)payId)));
		return "";
	}

	public static RechargeModel GetOrCreateInstance()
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
		_Instance = new RechargeModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static RechargeModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
