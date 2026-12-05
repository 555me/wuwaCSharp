using System;
using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Camera;

[Controller(0)]
public class CameraNearClipController : ControllerBase
{
	private int CurrentNearClipId;

	private ICameraNearClipAction<CameraBaseNearClipConfig>? CurrentNearClipAction;

	private readonly Dictionary<CameraNearClipConfig, ICameraNearClipAction<CameraBaseNearClipConfig>> CurrentNearClipActionMap = new Dictionary<CameraNearClipConfig, ICameraNearClipAction<CameraBaseNearClipConfig>>();

	private readonly Dictionary<int, CameraNearClipConfig> CameraNearClipConfigMap = new Dictionary<int, CameraNearClipConfig>();

	private readonly PriorityQueue<CameraNearClipConfig> CameraNearClipConfigList;

	public int LevelEventAdjustPlayerCameraNearClipId;

	public int SequenceCameraPlayerComponentNearClipId;

	public int TsAnimNotifyStateNearClipId;

	private static CameraNearClipController? _Instance;

	public static CameraNearClipController Instance => _Instance;

	public CameraNearClipController()
	{
		CameraNearClipConfigList = new PriorityQueue<CameraNearClipConfig>((Comparison<CameraNearClipConfig>)CompareCameraNearClipConfigPriority);
	}

	private int CompareCameraNearClipConfigPriority(CameraNearClipConfig a, CameraNearClipConfig b)
	{
		if (a.Priority == b.Priority)
		{
			return -1;
		}
		return b.Priority - a.Priority;
	}

	public int EnableRelativeNearClip(int priority, float distance)
	{
		CameraNearClipConfig cameraNearClipConfig = new CameraNearClipConfig(priority);
		cameraNearClipConfig.SetRelativeNearClip(ECameraRelativeNearClipTargetType.CameraTarget, distance);
		CameraNearClipConfigList.Push(cameraNearClipConfig);
		CameraNearClipConfigMap[cameraNearClipConfig.Id] = cameraNearClipConfig;
		UpdateCameraNearClip();
		return cameraNearClipConfig.Id;
	}

	public int EnableAbsoluteNearClip(int priority, float distance)
	{
		CameraNearClipConfig cameraNearClipConfig = new CameraNearClipConfig(priority);
		cameraNearClipConfig.SetAbsoluteNearClip(distance);
		CameraNearClipConfigList.Push(cameraNearClipConfig);
		CameraNearClipConfigMap[cameraNearClipConfig.Id] = cameraNearClipConfig;
		UpdateCameraNearClip();
		return cameraNearClipConfig.Id;
	}

	public void DisableCameraNearClip(int id)
	{
		if (CameraNearClipConfigMap.TryGetValue(id, out CameraNearClipConfig value))
		{
			value.MarkDelete = true;
			if (CurrentNearClipActionMap.TryGetValue(value, out ICameraNearClipAction<CameraBaseNearClipConfig> value2))
			{
				value2.End();
				CurrentNearClipActionMap.Remove(value);
			}
		}
		if (id == CurrentNearClipId)
		{
			ClearCurrent("因为禁用销毁，id: " + id);
		}
		UpdateCameraNearClip();
	}

	public CameraNearClipConfig? GetCameraNearClipConfig()
	{
		while (!CameraNearClipConfigList.Empty)
		{
			CameraNearClipConfig top = CameraNearClipConfigList.Top;
			if (top == null)
			{
				return null;
			}
			if (top.MarkDelete || !top.IsValid())
			{
				CameraNearClipConfigList.Pop();
				CameraNearClipConfigMap.Remove(top.Id);
				continue;
			}
			return top;
		}
		return null;
	}

	public void ClearLevelEventAdjustPlayerCameraNearClip()
	{
		if (LevelEventAdjustPlayerCameraNearClipId > 0)
		{
			DisableCameraNearClip(LevelEventAdjustPlayerCameraNearClipId);
			LevelEventAdjustPlayerCameraNearClipId = 0;
		}
	}

	public void EnableLevelEventAdjustPlayerCameraNearClip(float? nearClipDistanceToTarget)
	{
		ClearLevelEventAdjustPlayerCameraNearClip();
		if (nearClipDistanceToTarget.HasValue)
		{
			if (nearClipDistanceToTarget <= 0f)
			{
				Log.Instance.Error((ELogModule)28, (ELogAuthor)58, "[CameraNearClip][Invalid Near Clip Distance", new ReadOnlySpan<(string, object)>(("distance", (object)nearClipDistanceToTarget)));
			}
			else
			{
				LevelEventAdjustPlayerCameraNearClipId = EnableRelativeNearClip(1000, nearClipDistanceToTarget.Value);
			}
		}
	}

	public void ClearSequenceCameraPlayerComponentNearClip()
	{
		if (SequenceCameraPlayerComponentNearClipId > 0)
		{
			DisableCameraNearClip(SequenceCameraPlayerComponentNearClipId);
			SequenceCameraPlayerComponentNearClipId = 0;
		}
	}

	public void EnableSequenceCameraPlayerComponentNearClip(float clipDistance)
	{
		ClearSequenceCameraPlayerComponentNearClip();
		if (clipDistance <= 0f)
		{
			Log.Instance.Error((ELogModule)28, (ELogAuthor)58, "[CameraNearClip][Invalid Sequence Near Clip Distance", new ReadOnlySpan<(string, object)>(("distance", (object)clipDistance)));
		}
		else
		{
			SequenceCameraPlayerComponentNearClipId = EnableAbsoluteNearClip(2000, clipDistance);
		}
	}

	public void ClearTsAnimNotifyStateNearClip()
	{
		if (TsAnimNotifyStateNearClipId > 0)
		{
			DisableCameraNearClip(TsAnimNotifyStateNearClipId);
			TsAnimNotifyStateNearClipId = 0;
		}
	}

	public void EnableTsAnimNotifyStateNearClip(float clipDistance)
	{
		ClearTsAnimNotifyStateNearClip();
		if (clipDistance <= 0f)
		{
			Log.Instance.Error((ELogModule)28, (ELogAuthor)58, "[CameraNearClip][Invalid ANS Near Clip Distance", new ReadOnlySpan<(string, object)>(("distance", (object)clipDistance)));
		}
		else
		{
			TsAnimNotifyStateNearClipId = EnableAbsoluteNearClip(500, clipDistance);
		}
	}

	private void UpdateCameraNearClip()
	{
		CameraNearClipConfig cameraNearClipConfig = GetCameraNearClipConfig();
		if (cameraNearClipConfig == null)
		{
			ClearCurrent("没有有效配置");
		}
		else
		{
			if (CurrentNearClipId == cameraNearClipConfig.Id)
			{
				return;
			}
			if (CurrentNearClipAction != null)
			{
				CurrentNearClipAction.Pause();
			}
			ClearCurrent("将要更新新裁剪面，还原默认裁剪面");
			ICameraNearClipAction<CameraBaseNearClipConfig> cameraNearClipAction = null;
			if (CurrentNearClipActionMap.TryGetValue(cameraNearClipConfig, out ICameraNearClipAction<CameraBaseNearClipConfig> value))
			{
				if (value == null)
				{
					Log.Instance.Error((ELogModule)28, (ELogAuthor)58, "[CameraNearClip][不应该出现此情况][错误的缓存对象]", default(ReadOnlySpan<(string, object)>));
					return;
				}
				value.Resume();
			}
			else
			{
				if (cameraNearClipConfig.Type == ECameraNearClipType.Relative)
				{
					CameraRelativeNearClipConfig config = (CameraRelativeNearClipConfig)cameraNearClipConfig.CameraBaseNearClip;
					cameraNearClipAction = CameraNearClipConstructorFactory.Create(cameraNearClipConfig.Type, cameraNearClipConfig.Id, config);
				}
				else if (cameraNearClipConfig.Type == ECameraNearClipType.Absolute)
				{
					CameraAbsoluteNearClipConfig config2 = (CameraAbsoluteNearClipConfig)cameraNearClipConfig.CameraBaseNearClip;
					cameraNearClipAction = CameraNearClipConstructorFactory.Create(cameraNearClipConfig.Type, cameraNearClipConfig.Id, config2);
				}
				if (cameraNearClipAction == null)
				{
					Log.Instance.Error((ELogModule)28, (ELogAuthor)58, "[CameraNearClip][请补充对应类型实现]", new ReadOnlySpan<(string, object)>(("Type", (object)cameraNearClipConfig.Type)));
					return;
				}
				CurrentNearClipActionMap[cameraNearClipConfig] = cameraNearClipAction;
				cameraNearClipAction.Start();
			}
			CurrentNearClipId = cameraNearClipConfig.Id;
			CurrentNearClipAction = cameraNearClipAction;
		}
	}

	protected override bool OnClear()
	{
		ClearAll("CameraNearClipController触发OnClear");
		return true;
	}

	private void ClearCurrent(string reason)
	{
		Log.Instance.Info((ELogModule)28, (ELogAuthor)58, "[CameraNearClip][还原近裁剪面]", new ReadOnlySpan<(string, object)>(("reason", (object)reason)));
		CurrentNearClipId = 0;
		CurrentNearClipAction = null;
		UKuroCameraFunctionLibrary.DelaySetNearClipPlane(10f);
	}

	public void ClearAll(string reason)
	{
		ClearCurrent(reason);
		foreach (KeyValuePair<CameraNearClipConfig, ICameraNearClipAction<CameraBaseNearClipConfig>> item in CurrentNearClipActionMap)
		{
			item.Value.End();
		}
		CurrentNearClipActionMap.Clear();
		CameraNearClipConfigMap.Clear();
		CameraNearClipConfigList.Clear();
	}

	public static CameraNearClipController GetOrCreateInstance()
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
		_Instance = new CameraNearClipController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static CameraNearClipController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
