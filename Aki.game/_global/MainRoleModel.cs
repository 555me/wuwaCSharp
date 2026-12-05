using System;

[Model(0)]
public class MainRoleModel : ModelBase
{
	private long CanChangeSexTime;

	private EElementChangeState ElementChangeState;

	private static MainRoleModel? _Instance;

	public static MainRoleModel Instance => _Instance;

	public void MarkElementChanged()
	{
		if (ElementChangeState == EElementChangeState.None)
		{
			ElementChangeState = EElementChangeState.Changed;
		}
	}

	public bool IsElementChanged()
	{
		return ElementChangeState == EElementChangeState.Changed;
	}

	public void MarkElementChangeTriggered()
	{
		if (ElementChangeState == EElementChangeState.Changed)
		{
			ElementChangeState = EElementChangeState.Triggered;
		}
	}

	public void ResetElementChangeState()
	{
		ElementChangeState = EElementChangeState.None;
	}

	public void UpdateCanChangeSexTime(long time)
	{
		CanChangeSexTime = time;
	}

	public bool CanChangeSex()
	{
		return TimeUtil.Instance.GetServerTimeStamp() >= (double)CanChangeSexTime;
	}

	public double GetCanChangeSexTime()
	{
		return CanChangeSexTime;
	}

	public static MainRoleModel GetOrCreateInstance()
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
		_Instance = new MainRoleModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MainRoleModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
