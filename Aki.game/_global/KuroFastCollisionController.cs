using System;
using UnrealEngine;

[Controller(0)]
public class KuroFastCollisionController : ControllerBase
{
	private static KuroFastCollisionController? _Instance;

	public static KuroFastCollisionController Instance => _Instance;

	public UKuroFastCollisionAlgorithm? CreateAlgorithm(UClass algorithmClass, bool tickEnabled)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		UKuroFastCollisionSubsystem? kfcSubsystem = GetKfcSubsystem();
		UKuroFastCollisionAlgorithm obj = ((kfcSubsystem != null) ? kfcSubsystem.CreateAlgorithm(TSubclassOf<UKuroFastCollisionAlgorithm>.op_Implicit(algorithmClass), tickEnabled) : null);
		if (obj != null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("algorithmClass", algorithmClass);
			buffer[1] = ("tickEnabled", tickEnabled);
			instance.Info((ELogModule)144, (ELogAuthor)29, "KFC算法创建成功", (ReadOnlySpan<(string, object)>)buffer);
			return obj;
		}
		Log.Instance.Error((ELogModule)144, (ELogAuthor)29, "KFC算法创建失败", new ReadOnlySpan<(string, object)>(("algorithmClass", (object)algorithmClass)));
		return obj;
	}

	public void DestroyAlgorithm(UKuroFastCollisionAlgorithm? algorithm)
	{
		UKuroFastCollisionSubsystem? kfcSubsystem = GetKfcSubsystem();
		if (kfcSubsystem != null)
		{
			kfcSubsystem.DestroyAlgorithm(algorithm);
		}
		Log.Instance.Info((ELogModule)144, (ELogAuthor)29, "KFC算法已销毁", new ReadOnlySpan<(string, object)>(("algorithmClass", (object)algorithm)));
	}

	private UKuroFastCollisionSubsystem? GetKfcSubsystem()
	{
		return UKuroFastCollisionSubsystem.Get((UObject)(object)GlobalData.World);
	}

	public static KuroFastCollisionController GetOrCreateInstance()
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
		_Instance = new KuroFastCollisionController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static KuroFastCollisionController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
