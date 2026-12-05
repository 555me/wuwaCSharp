using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Ui;

public class UiTimeDilation : Singleton
{
	public bool Enable = true;

	private bool GmSwitchInternal;

	private int? InTimeFlowViewId;

	private bool IsHookInHighLevel;

	private UiViewInfoForTimeDilation? CacheTimeDilationData;

	private UiViewInfoForTimeDilation? TimeDilationData;

	private float PanelQteTimeScale = 1f;

	private SnapshotData? SnapShotData;

	private List<int> ViewIdList = new List<int>();

	private Dictionary<int, UiViewInfoForTimeDilation> TimeDilationMap = new Dictionary<int, UiViewInfoForTimeDilation>();

	private HashSet<string> WaitSetTimeDilationTagSet = new HashSet<string>();

	private static UiTimeDilation? _instance;

	public bool GmSwitch
	{
		get
		{
			return GmSwitchInternal;
		}
		set
		{
			GmSwitchInternal = value;
		}
	}

	private float TimeDilation
	{
		get
		{
			if (TimeDilationData == null)
			{
				return 1f;
			}
			return TimeDilationData.TimeDilation;
		}
	}

	private int ViewId
	{
		get
		{
			if (TimeDilationData == null)
			{
				return 0;
			}
			return TimeDilationData.ViewId;
		}
	}

	private EUiViewName? DebugName => TimeDilationData?.DebugName;

	private string Reason
	{
		get
		{
			if (TimeDilationData == null)
			{
				return "UiTimeDilation";
			}
			return TimeDilationData.Reason;
		}
	}

	private bool IsUiTimeDilationGamePause
	{
		get
		{
			if (TimeDilationData != null)
			{
				return (double)TimeDilationData.TimeDilation < 0.0001;
			}
			return false;
		}
	}

	public bool IsUiTimeDilated
	{
		get
		{
			if (TimeDilationData != null)
			{
				return TimeDilationData.TimeDilation < 1f;
			}
			return false;
		}
	}

	public static UiTimeDilation Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new UiTimeDilation();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public IUiViewInfoForTimeDilation? GetTimeDilationDataCopy()
	{
		if (TimeDilationData != null)
		{
			new UiViewInfoForTimeDilation
			{
				TimeDilation = TimeDilationData.TimeDilation,
				ViewId = TimeDilationData.ViewId,
				DebugName = TimeDilationData.DebugName,
				Reason = TimeDilationData.Reason
			};
		}
		return null;
	}

	public void Init()
	{
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.OpenView, SetTimeFlowView);
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, ResetTimeFlowView);
		EventSystem.Instance.Add(EEventName.ResetModuleAfterResetToBattleView, (Action)ResetTimeDilation);
		EventSystem.Instance.Add(EEventName.ClearWorld, (Action)ResetTimeDilation);
		EventSystem.Instance.Add(EEventName.ChangeMode, (Action)ForceResetTimeDilation);
		EventSystem.Instance.Add(EEventName.UpdatePanelQteWorldTimeDilation, (Delegate)new Action<float>(UpdatePanelQteTimeDilation));
		EventSystem.Instance.Add(EEventName.ReConnectSuccess, (Action)DeleteServerConnectTag);
		EventSystem.Instance.Add<bool, string>(EEventName.OnSequenceCameraStatus, HandleCameraSequenceTag);
		EventSystem.Instance.Add(EEventName.EnterGameSuccess, (Action)DeleteServerConnectTag);
		EventSystem.Instance.Add(EEventName.OnStartLoadingState, (Action)AddLoadingTag);
		EventSystem.Instance.Add(EEventName.OnFinishLoadingState, (Action)RemoveLoadingTag);
		EventSystem.Instance.Add(EEventName.AddLevelLoadingTimeDilationTag, (Action)AddLevelLoadingTag);
		EventSystem.Instance.Add(EEventName.RemoveLevelLoadingTimeDilationTag, (Action)RemoveLevelLoadingTag);
		EventSystem.Instance.Add(EEventName.RogueLevelLoadingLockTimeDilation, (Action)AddRogueLevelLoadingTag);
		EventSystem.Instance.Add(EEventName.RogueLevelLoadingUnlockTimeDilation, (Action)RemoveRogueLevelLoadingTag);
	}

	public void Destroy()
	{
		EventSystem.Instance.Remove(EEventName.OpenView, (Delegate)new Action<EUiViewName, int>(SetTimeFlowView));
		EventSystem.Instance.Remove(EEventName.CloseView, (Delegate)new Action<EUiViewName, int>(ResetTimeFlowView));
		EventSystem.Instance.Remove(EEventName.ResetModuleAfterResetToBattleView, (Action)ResetTimeDilation);
		EventSystem.Instance.Remove(EEventName.ClearWorld, (Action)ResetTimeDilation);
		EventSystem.Instance.Remove(EEventName.ChangeMode, (Action)ForceResetTimeDilation);
		EventSystem.Instance.Remove(EEventName.UpdatePanelQteWorldTimeDilation, (Delegate)new Action<float>(UpdatePanelQteTimeDilation));
		EventSystem.Instance.Remove(EEventName.ReConnectSuccess, (Action)DeleteServerConnectTag);
		EventSystem.Instance.Remove(EEventName.OnSequenceCameraStatus, (Delegate)new Action<bool, string>(HandleCameraSequenceTag));
		EventSystem.Instance.Remove(EEventName.EnterGameSuccess, (Action)DeleteServerConnectTag);
		EventSystem.Instance.Remove(EEventName.OnStartLoadingState, (Action)AddLoadingTag);
		EventSystem.Instance.Remove(EEventName.OnFinishLoadingState, (Action)RemoveLoadingTag);
		EventSystem.Instance.Remove(EEventName.AddLevelLoadingTimeDilationTag, (Action)AddLevelLoadingTag);
		EventSystem.Instance.Remove(EEventName.RemoveLevelLoadingTimeDilationTag, (Action)RemoveLevelLoadingTag);
		EventSystem.Instance.Remove(EEventName.RogueLevelLoadingLockTimeDilation, (Action)AddRogueLevelLoadingTag);
		EventSystem.Instance.Remove(EEventName.RogueLevelLoadingUnlockTimeDilation, (Action)RemoveRogueLevelLoadingTag);
	}

	private void PrintDebugReason(float dilation, string debugReason)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("原因", debugReason);
		buffer[1] = ("是否触发真时停", (double)dilation < 0.0001);
		instance.Info((ELogModule)128, (ELogAuthor)10, "输出外部调用时停原因", (ReadOnlySpan<(string, object)>)buffer);
	}

	private void SaveCacheTimeDilationData(UiViewInfoForTimeDilation viewInfo)
	{
		if (CacheTimeDilationData == null || CacheTimeDilationData.TimeDilation == 1f)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("触发界面", viewInfo.DebugName);
			buffer[1] = ("界面Id", viewInfo.ViewId);
			instance.Info((ELogModule)128, (ELogAuthor)10, "缓存数据添加", (ReadOnlySpan<(string, object)>)buffer);
			CacheTimeDilationData = viewInfo;
		}
	}

	private bool SetGameTimeDilationPrivate(UiViewInfoForTimeDilation viewInfo)
	{
		if (GameModeModel.Instance == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("触发界面", viewInfo.DebugName);
			buffer[1] = ("界面Id", viewInfo.ViewId);
			instance.Info((ELogModule)128, (ELogAuthor)10, "GameModeModel不存在,不允许设置界面时停", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		if (InMultiplayerWorld())
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("触发界面", viewInfo.DebugName);
			buffer2[1] = ("界面Id", viewInfo.ViewId);
			instance2.Info((ELogModule)128, (ELogAuthor)10, "联机状态,不允许设置界面时停", (ReadOnlySpan<(string, object)>)buffer2);
			return false;
		}
		TrySetTimeDilation(viewInfo);
		Log instance3 = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
		buffer3[0] = ("触发界面", viewInfo.DebugName);
		buffer3[1] = ("设置流速", viewInfo.TimeDilation);
		buffer3[2] = ("界面Id", viewInfo.ViewId);
		instance3.Info((ELogModule)128, (ELogAuthor)10, "界面时停设置", (ReadOnlySpan<(string, object)>)buffer3);
		return true;
	}

	private void TrySetTimeDilation(UiViewInfoForTimeDilation viewInfo)
	{
		float timeDilation = viewInfo.TimeDilation;
		TimeDilationData = ((timeDilation != 1f) ? viewInfo : null);
		PrintDebugReason(timeDilation, viewInfo.Reason);
		if (IsHookInHighLevel)
		{
			Log.Instance.Info((ELogModule)128, (ELogAuthor)10, "界面时停被更高级别时停影响，实际未生效", default(ReadOnlySpan<(string, object)>));
		}
		else if (!GmSwitch)
		{
			if ((double)timeDilation < 0.0001)
			{
				GameModeController.Instance.SetGamePaused(bPaused: true, "UiTimeDilation");
			}
			else
			{
				GameModeController.Instance.SetGamePaused(bPaused: false, "UiTimeDilation", timeDilation * PanelQteTimeScale);
			}
		}
		else
		{
			GameModeController.Instance.SetTimeDilation(timeDilation * PanelQteTimeScale);
		}
	}

	private void SetTimeFlowView(EUiViewName viewName, int viewId)
	{
		UiViewBase view = UiManager.Instance.GetView(viewId);
		if (view != null)
		{
			float timeDilation = view.GetTimeDilation();
			AddViewData(viewName, viewId, timeDilation);
			if (!InTimeFlowViewId.HasValue && !(Math.Abs(timeDilation - 1f) < 1E-06f) && SetGameTimeDilation(new UiViewInfoForTimeDilation
			{
				ViewId = viewId,
				TimeDilation = timeDilation,
				DebugName = viewName,
				Reason = "UiTimeDilation"
			}))
			{
				InTimeFlowViewId = viewId;
			}
		}
	}

	public bool SetGameTimeDilation(UiViewInfoForTimeDilation viewInfo)
	{
		if (!Net.Instance.IsServerConnected())
		{
			AddWaitSetTimeDilationTag("ServerConnect");
		}
		if (InSnapShotWaitTimeDilation())
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("触发界面", viewInfo.DebugName);
			buffer[1] = ("界面Id", viewInfo.ViewId);
			buffer[2] = ("Tag", WaitSetTimeDilationTagSet);
			instance.Info((ELogModule)128, (ELogAuthor)10, "指定Plot层级,有需要等待设置时停的tag,不允许设置界面时停", (ReadOnlySpan<(string, object)>)buffer);
			SnapShotSaveCacheTimeDilationData(viewInfo);
			return false;
		}
		if (InWaitTimeDilation())
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("触发界面", viewInfo.DebugName);
			buffer2[1] = ("界面Id", viewInfo.ViewId);
			buffer2[2] = ("Tag", WaitSetTimeDilationTagSet);
			instance2.Info((ELogModule)128, (ELogAuthor)10, "有需要等待设置时停的tag,不允许设置界面时停", (ReadOnlySpan<(string, object)>)buffer2);
			SaveCacheTimeDilationData(viewInfo);
			return false;
		}
		return SetGameTimeDilationPrivate(viewInfo);
	}

	private void ResetTimeFlowView(EUiViewName name, int viewId)
	{
		RemoveSnapShopViewData(viewId);
		RemoveViewData(viewId);
		if (CacheTimeDilationData != null && CacheTimeDilationData.ViewId == viewId)
		{
			CacheTimeDilationData = null;
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("恢复界面", name);
			buffer[1] = ("界面Id", viewId);
			instance.Info((ELogModule)128, (ELogAuthor)10, "缓存的数据清除", (ReadOnlySpan<(string, object)>)buffer);
			if (InTimeFlowViewId == viewId)
			{
				InTimeFlowViewId = null;
			}
		}
		else if (viewId == InTimeFlowViewId && SetGameTimeDilation(new UiViewInfoForTimeDilation
		{
			ViewId = viewId,
			TimeDilation = 1f,
			DebugName = name,
			Reason = "UiTimeDilation"
		}))
		{
			InTimeFlowViewId = null;
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("恢复界面", name);
			buffer2[1] = ("界面Id", viewId);
			instance2.Info((ELogModule)128, (ELogAuthor)10, "界面时停恢复", (ReadOnlySpan<(string, object)>)buffer2);
			SetNextViewTimeDilation();
		}
	}

	private void ResetTimeDilation()
	{
		if (GameModeModel.Instance != null && !InMultiplayerWorld() && Net.Instance.IsServerConnected())
		{
			ForceResetTimeDilation();
		}
	}

	private void ForceResetTimeDilation()
	{
		TimeDilationData = null;
		Log.Instance.Info((ELogModule)128, (ELogAuthor)10, "时停强制重置为1", default(ReadOnlySpan<(string, object)>));
		if (!GmSwitch)
		{
			GameModeController.Instance.SetGamePaused(bPaused: false, "UiTimeDilation");
		}
		else
		{
			GameModeController.Instance.SetTimeDilation(1f);
		}
		CacheTimeDilationData = null;
		InTimeFlowViewId = null;
		SnapShotData = null;
	}

	private bool InMultiplayerWorld()
	{
		if (GameModeModel.Instance != null)
		{
			return GameModeModel.Instance.IsMulti;
		}
		return false;
	}

	public void SetTimeDilationHighLevel(float timeDilation, string reason)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("时停参数", timeDilation);
		buffer[1] = ("Reason", reason);
		instance.Info((ELogModule)128, (ELogAuthor)10, "设置高级别时停", (ReadOnlySpan<(string, object)>)buffer);
		IsHookInHighLevel = true;
		if (!GmSwitch)
		{
			if ((double)timeDilation < 0.0001)
			{
				GameModeController.Instance.SetGamePaused(bPaused: true, reason);
			}
			else
			{
				GameModeController.Instance.SetGamePaused(bPaused: false, "UiTimeDilation", timeDilation);
			}
		}
		else
		{
			GameModeController.Instance.SetTimeDilation(timeDilation);
		}
	}

	public void ResetTimeDilationHighLevel(string reason)
	{
		Log.Instance.Info((ELogModule)128, (ELogAuthor)10, "恢复高级别时停", default(ReadOnlySpan<(string, object)>));
		IsHookInHighLevel = false;
		GameModeController.Instance.SetGamePaused(IsUiTimeDilationGamePause, "UiTimeDilation");
		float timeDilation = TimeDilation;
		if (!GmSwitch)
		{
			if ((double)timeDilation < 0.0001)
			{
				GameModeController.Instance.SetGamePaused(bPaused: false, reason);
			}
			else
			{
				GameModeController.Instance.SetGamePaused(bPaused: false, reason, timeDilation);
			}
		}
		else
		{
			GameModeController.Instance.SetTimeDilation(timeDilation);
		}
	}

	private void UpdatePanelQteTimeDilation(float scale)
	{
		if (PanelQteTimeScale != scale)
		{
			PanelQteTimeScale = scale;
			if (TimeDilation != 0f)
			{
				UiViewInfoForTimeDilation viewInfo = TimeDilationData ?? new UiViewInfoForTimeDilation
				{
					ViewId = ViewId,
					TimeDilation = TimeDilation,
					DebugName = DebugName,
					Reason = Reason
				};
				TrySetTimeDilation(viewInfo);
			}
		}
	}

	private void DeleteServerConnectTag()
	{
		DeleteWaitSetTimeDilationTag("ServerConnect");
	}

	private void HandleCameraSequenceTag(bool bInCameraSequence, string cameraName)
	{
		if (!(cameraName != "MainCamera"))
		{
			if (bInCameraSequence)
			{
				AddWaitSetTimeDilationTag("CameraSequence");
			}
			else
			{
				DeleteWaitSetTimeDilationTag("CameraSequence");
			}
		}
	}

	private void AddLoadingTag()
	{
		AddWaitSetTimeDilationTag("Loading");
	}

	private void RemoveLoadingTag()
	{
		DeleteWaitSetTimeDilationTag("Loading");
	}

	private void AddLevelLoadingTag()
	{
		AddWaitSetTimeDilationTag("LevelLoading");
	}

	private void RemoveLevelLoadingTag()
	{
		DeleteWaitSetTimeDilationTag("LevelLoading");
	}

	private void AddRogueLevelLoadingTag()
	{
		AddWaitSetTimeDilationTag("RogueLevelLoading");
	}

	private void RemoveRogueLevelLoadingTag()
	{
		DeleteWaitSetTimeDilationTag("RogueLevelLoading");
	}

	public void AddViewData(EUiViewName name, int viewId, float timeDilation)
	{
		if (timeDilation < 1f)
		{
			ViewIdList.Add(viewId);
			TimeDilationMap[viewId] = new UiViewInfoForTimeDilation
			{
				ViewId = viewId,
				TimeDilation = timeDilation,
				DebugName = name,
				Reason = "UiTimeDilation"
			};
		}
	}

	public void RemoveViewData(int viewId)
	{
		if (TimeDilationMap.Remove(viewId))
		{
			int num = ViewIdList.IndexOf(viewId);
			if (num >= 0)
			{
				ViewIdList.RemoveAt(num);
			}
		}
	}

	public void SetNextViewTimeDilation()
	{
		if (ViewIdList.Count == 0)
		{
			return;
		}
		int num = ViewIdList[0];
		ViewIdList.RemoveAt(0);
		if (num != 0)
		{
			UiViewInfoForTimeDilation value = null;
			TimeDilationMap.TryGetValue(num, out value);
			if (value != null && SetGameTimeDilation(value))
			{
				InTimeFlowViewId = num;
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("界面", value.DebugName);
				buffer[1] = ("界面Id", num);
				instance.Info((ELogModule)128, (ELogAuthor)10, "界面时停设置下个数据", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
	}

	public void AddWaitSetTimeDilationTag(string tag)
	{
		if (SnapShotData != null)
		{
			SnapShotData.WaitSetTimeDilationTagSet.Add(tag);
			Log.Instance.Info((ELogModule)128, (ELogAuthor)10, "指定Plot层级,添加等待设置时停的tag", new ReadOnlySpan<(string, object)>(("Tag", (object)tag)));
		}
		else
		{
			WaitSetTimeDilationTagSet.Add(tag);
			Log.Instance.Info((ELogModule)128, (ELogAuthor)10, "添加等待设置时停的tag", new ReadOnlySpan<(string, object)>(("Tag", (object)tag)));
		}
		if (TimeDilationData != null)
		{
			Log.Instance.Info((ELogModule)128, (ELogAuthor)10, "目前存在界面正在时停中,缓存并且临时恢复", new ReadOnlySpan<(string, object)>(("Tag", (object)tag)));
			SaveCacheTimeDilationData(TimeDilationData);
			SetGameTimeDilationPrivate(new UiViewInfoForTimeDilation
			{
				ViewId = TimeDilationData.ViewId,
				TimeDilation = 1f,
				DebugName = TimeDilationData.DebugName,
				Reason = TimeDilationData.Reason
			});
		}
	}

	public void DeleteWaitSetTimeDilationTag(string tag)
	{
		if (SnapShotData != null)
		{
			if (SnapShotData.CacheTimeDilationTagSet.Contains(tag))
			{
				if (SnapShotData.CacheTimeDilationTagSet.Remove(tag))
				{
					Log.Instance.Info((ELogModule)128, (ELogAuthor)10, "指定Plot层级,缓存数据中删除等待设置时停的tag", new ReadOnlySpan<(string, object)>(("Tag", (object)tag)));
				}
			}
			else if (SnapShotData.WaitSetTimeDilationTagSet.Remove(tag))
			{
				Log.Instance.Info((ELogModule)128, (ELogAuthor)10, "指定Plot层级,删除等待设置时停的tag", new ReadOnlySpan<(string, object)>(("Tag", (object)tag)));
			}
			SnapShotData.WaitSetTimeDilationTagSet.Remove(tag);
			Log.Instance.Info((ELogModule)128, (ELogAuthor)10, "指定Plot层级,删除等待设置时停的tag", new ReadOnlySpan<(string, object)>(("Tag", (object)tag)));
		}
		else if (WaitSetTimeDilationTagSet.Remove(tag))
		{
			Log.Instance.Info((ELogModule)128, (ELogAuthor)10, "删除等待设置时停的tag", new ReadOnlySpan<(string, object)>(("Tag", (object)tag)));
		}
		TriggerCacheTimeDilationData();
	}

	private bool InWaitTimeDilation()
	{
		return WaitSetTimeDilationTagSet.Count > 0;
	}

	private void TriggerCacheTimeDilationData()
	{
		if (CacheTimeDilationData != null)
		{
			if (InTimeFlowViewId.HasValue && InTimeFlowViewId != CacheTimeDilationData.ViewId)
			{
				CacheTimeDilationData = null;
			}
			else if (SetGameTimeDilation(CacheTimeDilationData))
			{
				InTimeFlowViewId = CacheTimeDilationData.ViewId;
				EUiViewName? debugName = CacheTimeDilationData.DebugName;
				CacheTimeDilationData = null;
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("界面", debugName);
				buffer[1] = ("界面Id", InTimeFlowViewId);
				instance.Info((ELogModule)128, (ELogAuthor)10, "缓存数据设置成功", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
	}

	private void ClearCurrentData()
	{
		InTimeFlowViewId = null;
		CacheTimeDilationData = null;
		TimeDilationData = null;
		TimeDilationMap = new Dictionary<int, UiViewInfoForTimeDilation>();
		ViewIdList = new List<int>();
		WaitSetTimeDilationTagSet = new HashSet<string>();
	}

	private void CreateSnapShotData()
	{
		if (SnapShotData == null)
		{
			SnapShotData = new SnapshotData();
			SnapShotData.InTimeFlowViewId = InTimeFlowViewId;
			SnapShotData.CacheTimeDilationData = CacheTimeDilationData;
			SnapShotData.TimeDilationData = TimeDilationData;
			SnapShotData.TimeDilationMap = TimeDilationMap;
			SnapShotData.ViewIdList = ViewIdList;
			SnapShotData.CacheTimeDilationTagSet = WaitSetTimeDilationTagSet;
		}
	}

	private void RestoreSnapShotData()
	{
		if (SnapShotData != null)
		{
			if (SnapShotData.InTimeFlowViewId.HasValue)
			{
				InTimeFlowViewId = SnapShotData.InTimeFlowViewId;
			}
			CacheTimeDilationData = SnapShotData.CacheTimeDilationData;
			TimeDilationData = SnapShotData.TimeDilationData;
			TimeDilationMap = SnapShotData.TimeDilationMap;
			ViewIdList = SnapShotData.ViewIdList;
			WaitSetTimeDilationTagSet = SnapShotData.CacheTimeDilationTagSet;
			SnapShotData = null;
		}
	}

	private void RemoveSnapShopViewData(int viewId)
	{
		if (SnapShotData == null)
		{
			return;
		}
		if (SnapShotData.TimeDilationMap.Remove(viewId))
		{
			int num = SnapShotData.ViewIdList.IndexOf(viewId);
			if (num >= 0)
			{
				SnapShotData.ViewIdList.RemoveAt(num);
				Log.Instance.Info((ELogModule)128, (ELogAuthor)10, "时停数据快照期间时停集合数据被删除", default(ReadOnlySpan<(string, object)>));
			}
		}
		if (SnapShotData.CacheTimeDilationData != null && SnapShotData.CacheTimeDilationData.ViewId == viewId)
		{
			Log.Instance.Info((ELogModule)128, (ELogAuthor)10, "时停数据快照期间时停缓存时停数据被删除", default(ReadOnlySpan<(string, object)>));
			SnapShotData.CacheTimeDilationData = null;
		}
		if (SnapShotData.InTimeFlowViewId == viewId)
		{
			Log.Instance.Info((ELogModule)128, (ELogAuthor)10, "时停数据快照期间第一个触发时停界面数据被删除", default(ReadOnlySpan<(string, object)>));
			SnapShotData.TimeDilationData = null;
			SnapShotData.InTimeFlowViewId = null;
		}
	}

	public void TemporarySaveData()
	{
		Log.Instance.Info((ELogModule)128, (ELogAuthor)10, "[OpenView]指定Plot层级打开界面,临时进行数据快照,重置时停表现", default(ReadOnlySpan<(string, object)>));
		CreateSnapShotData();
		ClearCurrentData();
		GameModeController.Instance.SetGamePaused(bPaused: false, "UiTimeDilation");
	}

	public void RestoreSaveData()
	{
		Log.Instance.Info((ELogModule)128, (ELogAuthor)10, "[CloseView]指定Plot层级关闭界面,还原数据快照,设置时停表现", default(ReadOnlySpan<(string, object)>));
		RestoreSnapShotData();
		if (TimeDilationData != null)
		{
			SetGameTimeDilation(TimeDilationData);
		}
	}

	private bool InSnapShotWaitTimeDilation()
	{
		if (SnapShotData == null)
		{
			return false;
		}
		return SnapShotData.WaitSetTimeDilationTagSet.Count > 0;
	}

	private void SnapShotSaveCacheTimeDilationData(UiViewInfoForTimeDilation viewInfo)
	{
		if (SnapShotData != null && (SnapShotData.CacheTimeDilationData == null || SnapShotData.CacheTimeDilationData.TimeDilation == 1f))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("触发界面", viewInfo.DebugName);
			buffer[1] = ("界面Id", viewInfo.ViewId);
			instance.Info((ELogModule)128, (ELogAuthor)10, "指定Plot层级,缓存数据添加", (ReadOnlySpan<(string, object)>)buffer);
			CacheTimeDilationData = viewInfo;
		}
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		UiTimeDilation? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static UiTimeDilation()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
