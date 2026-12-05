using System;
using Aki.Config;

[Model(0)]
public class AttributeModel : ModelBase
{
	private static AttributeModel? _Instance;

	public static AttributeModel Instance => _Instance;

	public string GetFormatAttributeValueString(int id, double value, bool isRatio = false)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		PropertyIndex value2 = PropertyIndexConfig.Instance.GetPropertyIndexInfo(id).Value;
		if (value2.IsPercent)
		{
			int num = 100;
			return MathUtils.Instance.GetFloatPointFloorString(value / (double)num, 1) + "%";
		}
		if (isRatio)
		{
			int num2 = 100;
			return MathUtils.Instance.GetFloatPointFloorString(value * (double)num2, 1) + "%";
		}
		return Math.Floor(value).ToString();
	}

	public string GetFormatAttributeValueByAddType(double value, int addType)
	{
		return addType switch
		{
			1 => TipsDataTool.GetPropRatioValue(value, isRatio: false).ToString() ?? "", 
			2 => TipsDataTool.GetPropRatioValue(value, isRatio: true) + "%", 
			3 => value + "s", 
			_ => value.ToString(), 
		};
	}

	public static AttributeModel GetOrCreateInstance()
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
		_Instance = new AttributeModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static AttributeModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
