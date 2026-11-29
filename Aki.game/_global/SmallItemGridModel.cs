using System;
using Aki.Config;

[Model(0)]
public class SmallItemGridModel : ModelBase
{
	public int ItemGridCoolDownSecond;

	public int ItemGridNameMaxLength;

	public string DefaultQualitySpritePath;

	private static SmallItemGridModel? _Instance;

	public static SmallItemGridModel Instance => _Instance;

	protected override bool OnInit()
	{
		ItemGridNameMaxLength = ConfigCommonParamById.GetIntConfig("ItemGridNameMaxLength").Value;
		DefaultQualitySpritePath = UiResourceConfig.Instance.GetResourcePath("SP_QualityVisionB");
		ItemGridCoolDownSecond = ConfigCommonParamById.GetIntConfig("ItemGridCoolDownSecond").Value;
		return true;
	}

	public static SmallItemGridModel GetOrCreateInstance()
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
		_Instance = new SmallItemGridModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static SmallItemGridModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
