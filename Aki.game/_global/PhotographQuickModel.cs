using System;
using CSharpScript.Game.Camera;
using UnrealEngine;

[Model(0)]
public class PhotographQuickModel : ModelBase
{
	private PhotoCameraHandler? CaptureHandler;

	private static PhotographQuickModel? _Instance;

	public static PhotographQuickModel Instance => _Instance;

	public PhotoCameraHandler? GetHandler()
	{
		return CaptureHandler;
	}

	public void ClearHandler()
	{
		CaptureHandler?.Clear();
		CaptureHandler = null;
	}

	public void InitHandlerForCaptureCollect()
	{
		AActor target = CameraController.Instance.GetMainPlayerCameraManager().ViewTarget.Target;
		ACameraActor val = (ACameraActor)(object)((target is ACameraActor) ? target : null);
		if (val == null)
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)97, "InitHandlerForCaptureCollect 缺少相机Actor", default(ReadOnlySpan<(string, object)>));
			return;
		}
		FightCameraHandler fightCameraHandler = new FightCameraHandler();
		fightCameraHandler.Init(val);
		CaptureHandler = fightCameraHandler;
	}

	public static PhotographQuickModel GetOrCreateInstance()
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
		_Instance = new PhotographQuickModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static PhotographQuickModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
