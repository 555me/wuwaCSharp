using System;

[Model(0)]
public class SpecialTransitionModel : ModelBase
{
	private ISpecialTransitionParams? SpecialTransitionParams;

	private static SpecialTransitionModel? _Instance;

	public static SpecialTransitionModel Instance => _Instance;

	public ISpecialTransitionParams? GetSpecialTransitionParams()
	{
		return SpecialTransitionParams;
	}

	public bool SetSpecialTransitionParams(ISpecialTransitionParams @params)
	{
		if (SpecialTransitionParams != null)
		{
			Log.Instance.Error((ELogModule)124, (ELogAuthor)88, "SpecialTransitionParams已存在,被重复设置", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		SpecialTransitionParams = @params;
		return true;
	}

	public void ClearSpecialTransitionParams()
	{
		SpecialTransitionParams = null;
	}

	public bool IsLoadingMode()
	{
		return SpecialTransitionParams?.LoadingType.HasValue ?? false;
	}

	protected override bool OnClear()
	{
		SpecialTransitionParams = null;
		return true;
	}

	public static SpecialTransitionModel GetOrCreateInstance()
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
		_Instance = new SpecialTransitionModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static SpecialTransitionModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
