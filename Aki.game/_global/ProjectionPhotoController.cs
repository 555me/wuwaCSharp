using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Ui;

public class ProjectionPhotoController : ControllerBase
{
	private static ProjectionPhotoController? _Instance;

	public static ProjectionPhotoController Instance => _Instance;

	public void StartProjectionPhotoGameplay(long entityId, int pbDataId, IProjectionMachine config, Action<bool> finishCallback)
	{
		UiManager.Instance.OpenView(EUiViewName.ProjectionPhotoView, new ProjectionPhotoViewParams
		{
			EntityId = entityId,
			PbDataId = pbDataId,
			Config = config,
			FinishCallback = finishCallback
		});
	}

	public static ProjectionPhotoController GetOrCreateInstance()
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
		_Instance = new ProjectionPhotoController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ProjectionPhotoController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
