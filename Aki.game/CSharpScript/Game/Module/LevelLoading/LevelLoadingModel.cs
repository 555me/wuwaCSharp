using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.LevelLoading;

[Model(0)]
public class LevelLoadingModel : ModelBase
{
	public CustomPromise? CameraFadeShowPromise;

	public CustomPromise? CameraFadeHidePromise;

	private readonly Dictionary<ELoadingReason, ELoadingPerform> OpenLoadingReason = new Dictionary<ELoadingReason, ELoadingPerform>();

	private readonly Dictionary<ELoadingPerform, int> LoadingPerforms = new Dictionary<ELoadingPerform, int>();

	private bool IsLoadingInternal;

	private static LevelLoadingModel? _Instance;

	public bool IsLoading => IsLoadingInternal;

	public static LevelLoadingModel Instance => _Instance;

	protected override bool OnClear()
	{
		OpenLoadingReason.Clear();
		LoadingPerforms.Clear();
		return true;
	}

	public void SetLoadingState(bool value)
	{
		if (IsLoadingInternal == value)
		{
			return;
		}
		IsLoadingInternal = value;
		if (!value)
		{
			ClearLoadingReason();
			ClearLoadingPerforms();
			Log.Instance.Info((ELogModule)127, (ELogAuthor)7, "LevelLoading:LoadingModeDisable", default(ReadOnlySpan<(string, object)>));
			if (LoadModeManager.Instance.IsReasonTargetNotDefault((ELoadModeReason)5))
			{
				LoadModeManager.Instance.ResetLoadModeByReason((ELoadModeReason)5);
			}
			EventSystem.Instance.Emit(EEventName.RemoveLevelLoadingTimeDilationTag);
		}
		else
		{
			Log.Instance.Info((ELogModule)127, (ELogAuthor)7, "LevelLoading:LoadingModeEnable", default(ReadOnlySpan<(string, object)>));
			LoadModeManager.Instance.SetLoadModeByReason((ELoadMode)3, (ELoadModeReason)5);
			EventSystem.Instance.Emit(EEventName.AddLevelLoadingTimeDilationTag);
		}
	}

	public void AddLoadingReason(ELoadingReason reason, ELoadingPerform perform)
	{
		OpenLoadingReason[reason] = perform;
		AddLoadingPerform(perform);
		Log.Instance.Info((ELogModule)127, (ELogAuthor)19, "LevelLoading:AddLoadingReason", new ReadOnlySpan<(string, object)>(("reason", (object)reason)));
	}

	public void RemoveLoadingReason(ELoadingReason reason)
	{
		ELoadingPerform? performByReason = GetPerformByReason(reason);
		OpenLoadingReason.Remove(reason);
		RemoveLoadingPerform(performByReason);
		Log.Instance.Info((ELogModule)127, (ELogAuthor)19, "LevelLoading:RemoveLoadingReason", new ReadOnlySpan<(string, object)>(("reason", (object)reason)));
	}

	public void AddLoadingPerform(ELoadingPerform perform)
	{
		int valueOrDefault = LoadingPerforms.GetValueOrDefault(perform, 0);
		LoadingPerforms[perform] = valueOrDefault + 1;
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("perform", perform);
		buffer[1] = ("count", valueOrDefault + 1);
		instance.Info((ELogModule)127, (ELogAuthor)19, "LevelLoading:AddLoadingPerform", (ReadOnlySpan<(string, object)>)buffer);
	}

	public void RemoveLoadingPerform(ELoadingPerform? perform)
	{
		if (perform.HasValue && LoadingPerforms.TryGetValue(perform.Value, out var value))
		{
			int num = value - 1;
			LoadingPerforms[perform.Value] = num;
			if (num <= 0)
			{
				LoadingPerforms.Remove(perform.Value);
				Log.Instance.Info((ELogModule)127, (ELogAuthor)19, "LevelLoading:RemoveLoadingPerform", new ReadOnlySpan<(string, object)>(("perform", (object)perform)));
			}
		}
	}

	public ELoadingPerform? GetPerformByReason(ELoadingReason reason)
	{
		if (!OpenLoadingReason.TryGetValue(reason, out var value))
		{
			return null;
		}
		return value;
	}

	public List<ELoadingReason> GetReasonsByPerform(ELoadingPerform targetPerform)
	{
		List<ELoadingReason> list = new List<ELoadingReason>();
		foreach (var (item, eLoadingPerform2) in OpenLoadingReason)
		{
			if (targetPerform == eLoadingPerform2)
			{
				list.Add(item);
			}
		}
		return list;
	}

	private void ClearLoadingReason()
	{
		OpenLoadingReason.Clear();
		Log.Instance.Info((ELogModule)127, (ELogAuthor)19, "LevelLoading:ClearLoadingReason", default(ReadOnlySpan<(string, object)>));
	}

	public void ClearLoadingPerforms()
	{
		LoadingPerforms.Clear();
		Log.Instance.Info((ELogModule)127, (ELogAuthor)19, "LevelLoading:ClearLoadingPerforms", default(ReadOnlySpan<(string, object)>));
	}

	public bool CheckLoadingPerformsEmpty()
	{
		return LoadingPerforms.Count == 0;
	}

	public bool CheckLoadingPerformExist(ELoadingPerform? perform)
	{
		if (!IsLoading)
		{
			return false;
		}
		if (!perform.HasValue)
		{
			return false;
		}
		if (LoadingPerforms.TryGetValue(perform.Value, out var value) && value > 0)
		{
			return true;
		}
		return false;
	}

	public void FinishCameraShowPromise()
	{
		CustomPromise? cameraFadeShowPromise = CameraFadeShowPromise;
		if (cameraFadeShowPromise != null)
		{
			cameraFadeShowPromise.SetResult();
		}
		CameraFadeShowPromise = null;
	}

	public void FinishCameraHidePromise()
	{
		CustomPromise? cameraFadeHidePromise = CameraFadeHidePromise;
		if (cameraFadeHidePromise != null)
		{
			cameraFadeHidePromise.SetResult();
		}
		CameraFadeHidePromise = null;
	}

	public static LevelLoadingModel GetOrCreateInstance()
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
		_Instance = new LevelLoadingModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static LevelLoadingModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
