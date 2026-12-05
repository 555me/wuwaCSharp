using System;
using Aki.Config;

[Model(0)]
public class MediumItemGridModel : ModelBase
{
	public int ItemGridCoolDownSecond;

	public string AttackBuffSpritePath;

	public string DefenseBuffSpritePath;

	public string RestoreHealthBuffSpritePath;

	public string RechargeBuffSpritePath;

	public string ResurrectionBuffSpritePath;

	public string ExploreBuffSpritePath;

	private static MediumItemGridModel? _Instance;

	public static MediumItemGridModel Instance => _Instance;

	protected override bool OnInit()
	{
		ItemGridCoolDownSecond = ConfigCommonParamById.GetIntConfig("ItemGridCoolDownSecond").Value;
		AttackBuffSpritePath = UiResourceConfig.Instance.GetResourcePath("SP_ItemIconAttack");
		DefenseBuffSpritePath = UiResourceConfig.Instance.GetResourcePath("SP_ItemIconShield");
		RestoreHealthBuffSpritePath = UiResourceConfig.Instance.GetResourcePath("SP_ItemIconHeart");
		RechargeBuffSpritePath = UiResourceConfig.Instance.GetResourcePath("SP_ItemIconPhysical");
		ResurrectionBuffSpritePath = UiResourceConfig.Instance.GetResourcePath("SP_ItemIconRecover");
		ExploreBuffSpritePath = UiResourceConfig.Instance.GetResourcePath("T_Iconpropertyabsorbup_UI");
		return true;
	}

	protected override bool OnClear()
	{
		return true;
	}

	public static MediumItemGridModel GetOrCreateInstance()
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
		_Instance = new MediumItemGridModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MediumItemGridModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
