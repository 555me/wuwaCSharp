using System;

namespace CSharpScript.Game.Module.SubLevelLoading;

[Model(0)]
public class SubLevelLoadingModel : ModelBase
{
	private EScreenEffectType ScreenEffectInternal;

	private GameModePromise? LoadSubLevelPromiseInternal;

	private static SubLevelLoadingModel? _Instance;

	public EScreenEffectType ScreenEffect
	{
		get
		{
			return ScreenEffectInternal;
		}
		set
		{
			ScreenEffectInternal = value;
		}
	}

	public GameModePromise? LoadSubLevelPromise
	{
		get
		{
			return LoadSubLevelPromiseInternal;
		}
		set
		{
			LoadSubLevelPromiseInternal = value;
		}
	}

	public static SubLevelLoadingModel Instance => _Instance;

	protected override bool OnLeaveLevel()
	{
		return true;
	}

	protected override bool OnClear()
	{
		ScreenEffectInternal = EScreenEffectType.ScreenEffectNone;
		LoadingModel.Instance.ScreenEffect = EScreenEffectType.ScreenEffectNone;
		LoadSubLevelPromiseInternal = null;
		return true;
	}

	public static SubLevelLoadingModel GetOrCreateInstance()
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
		_Instance = new SubLevelLoadingModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static SubLevelLoadingModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
