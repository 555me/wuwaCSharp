using System;
using Aki.Config;
using Aki.Protocol;

[Controller(0)]
public class ActivityLordGymController : ActivityControllerBase
{
	private static ActivityLordGymController? _Instance;

	public static ActivityLordGymController Instance => _Instance;

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return GetActivityResourceByVersion(GetLordGymVersion(data));
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return GetLordGymVersion(data) switch
		{
			ELordGymVersion.Fourth => (ActivitySubViewBase)new LordGymFourthActivitySubView(), 
			ELordGymVersion.Third5 => new LordGymThird5ActivitySubView(), 
			_ => new LordGymActivitySubView(), 
		};
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		return new LordGymActivityData();
	}

	private static ELordGymVersion GetLordGymVersion(ActivityBaseData data)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigLordGymActivityVersionByActivityId.GetConfig(data.Id, true);
		if (!config.HasValue)
		{
			return ELordGymVersion.Third5;
		}
		LordGymActivityVersion value = config.Value;
		return (ELordGymVersion)value.Version;
	}

	private static string GetActivityResourceByVersion(ELordGymVersion version)
	{
		return version switch
		{
			ELordGymVersion.Fourth => "UiItem_LordGym40Main", 
			ELordGymVersion.Third5 => "UiItem_LordGym35Main", 
			ELordGymVersion.Third => "UiItem_ActivityLordGymThird", 
			_ => "UiItem_ActivityLordGym", 
		};
	}

	public static ActivityLordGymController GetOrCreateInstance()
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
		_Instance = new ActivityLordGymController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityLordGymController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
