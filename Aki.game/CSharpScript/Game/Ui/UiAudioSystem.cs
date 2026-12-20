using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

namespace CSharpScript.Game.Ui;

[Controller(0)]
public class UiAudioSystem : ControllerBase
{
	private readonly struct ViewBgm(int ownerId, int depth, string eventName)
	{
		public readonly int OwnerId = ownerId;

		public readonly int Depth = depth;

		public readonly string EventName = eventName;
	}

	private const string RPTC_COVER_LEVEL_CLOSING = "RPTC_COVER_LEVEL_CLOSING";

	private const string RPTC_COVER_LEVEL_OPENING = "RPTC_COVER_LEVEL_OPENING";

	private const string RTPC_COVER_ALPHA = "RTPC_COVER_ALPHA";

	private const string RTPC_COVER_LEVEL = "RTPC_COVER_LEVEL";

	private const string RTPC_COVER_LEVEL_DELTA = "RTPC_COVER_LEVEL_DELTA";

	private readonly Dictionary<int, ViewBgm> ViewBgms = new Dictionary<int, ViewBgm>();

	private readonly Dictionary<int, UUIItem> ViewRootItems = new Dictionary<int, UUIItem>();

	private readonly Dictionary<int, string> ViewBgmOverrides = new Dictionary<int, string>();

	private readonly HashSet<int> ActiveBgmViewIds = new HashSet<int>();

	private readonly HashSet<UiAudioCoverState> AudioCovers = new HashSet<UiAudioCoverState>();

	private bool BgmEnabledInternal = true;

	private bool BgmDirty;

	private ViewBgm? PlayingBgm;

	private int PlayingBgmHandle;

	private float LastCoverLevel;

	private static UiAudioSystem? _Instance;

	public bool BgmEnabled
	{
		get
		{
			return BgmEnabledInternal;
		}
		set
		{
			if (BgmEnabledInternal != value)
			{
				BgmEnabledInternal = value;
				BgmDirty = true;
			}
		}
	}

	public static UiAudioSystem Instance => _Instance;

	protected override bool OnInit()
	{
		AddEvents();
		return true;
	}

	protected override bool OnClear()
	{
		RemoveEvents();
		ClearBgmState();
		AudioCovers.Clear();
		RefreshAudioCover();
		return true;
	}

	internal void AfterTick()
	{
		if (BgmDirty)
		{
			BgmDirty = false;
			RefreshPlayingBgm();
		}
	}

	internal void ActivateViewBgm(UiViewBase view)
	{
		ActiveBgmViewIds.Add(view.ComponentId);
		RefreshViewBgm(view);
		BgmDirty = true;
	}

	internal void DeactivateViewBgm(UiViewBase view)
	{
		ActiveBgmViewIds.Remove(view.ComponentId);
		if (RemoveViewBgm(view))
		{
			BgmDirty = true;
		}
	}

	internal void ReleaseViewBgm(UiViewBase view)
	{
		DeactivateViewBgm(view);
		ViewBgmOverrides.Remove(view.ComponentId);
	}

	public void PlayViewBgm(UiViewBase view, string eventName)
	{
		ViewBgmOverrides[view.ComponentId] = eventName;
		if (ActiveBgmViewIds.Contains(view.ComponentId))
		{
			RefreshViewBgm(view);
			BgmDirty = true;
		}
	}

	public void StopViewBgm(UiViewBase view)
	{
		ViewBgmOverrides.Remove(view.ComponentId);
		if (RemoveViewBgm(view))
		{
			BgmDirty = true;
		}
	}

	private void RefreshViewBgm(UiViewBase view)
	{
		bool flag = ViewBgmOverrides.TryGetValue(view.ComponentId, out string value);
		if (!flag)
		{
			value = view.GetBgm();
		}
		if (!flag && (!view.GetBgmSwitch() || string.IsNullOrEmpty(value)))
		{
			if (!view.ViewInfo.KeepLoopEvent)
			{
				RemoveViewBgm(view);
				return;
			}
			value = GetPlayingBgmEvent() ?? string.Empty;
		}
		SetViewBgm(view, value);
	}

	private void SetViewBgm(UiViewBase view, string eventName)
	{
		UUIItem rootItem = view.GetRootItem();
		if (rootItem != null)
		{
			ViewRootItems[view.ComponentId] = rootItem;
			ViewBgms[view.ComponentId] = new ViewBgm(view.ComponentId, rootItem.GetFlattenHierarchyIndex(), eventName);
		}
	}

	private bool RemoveViewBgm(UiViewBase view)
	{
		ViewRootItems.Remove(view.ComponentId);
		return ViewBgms.Remove(view.ComponentId);
	}

	private string? GetPlayingBgmEvent()
	{
		if (!PlayingBgm.HasValue)
		{
			return null;
		}
		return PlayingBgm.Value.EventName;
	}

	public void AddAudioCover(UiAudioCoverState state)
	{
		AudioCovers.Add(state);
		AudioSystem.Instance.SetRtpcValue("RPTC_COVER_LEVEL_OPENING", state.Level, (Nullable)null);
		RefreshAudioCover();
	}

	public void RemoveAudioCover(UiAudioCoverState state)
	{
		if (AudioCovers.Remove(state))
		{
			AudioSystem.Instance.SetRtpcValue("RPTC_COVER_LEVEL_CLOSING", state.Level, (Nullable)null);
			RefreshAudioCover();
		}
	}

	private void RefreshPlayingBgm()
	{
		ViewBgm? viewBgm = FindTopViewBgm();
		if (IsPlayingSameBgm(viewBgm))
		{
			PlayingBgm = viewBgm;
			return;
		}
		if (PlayingBgmHandle != 0)
		{
			AudioSystem.Instance.ExecuteAction(PlayingBgmHandle, (EAudioActionType)0, (Nullable)null);
			PlayingBgmHandle = 0;
		}
		PlayingBgm = viewBgm;
		if (viewBgm.HasValue)
		{
			ViewBgm value = viewBgm.Value;
			if (!string.IsNullOrEmpty(value.EventName))
			{
				PlayingBgmHandle = AudioSystem.Instance.PostEvent(value.EventName);
			}
		}
	}

	private ViewBgm? FindTopViewBgm()
	{
		if (!BgmEnabled || ViewBgms.Count == 0)
		{
			return null;
		}
		ViewBgm? result = null;
		foreach (ViewBgm value2 in ViewBgms.Values)
		{
			if (ActiveBgmViewIds.Contains(value2.OwnerId) && ViewRootItems.TryGetValue(value2.OwnerId, out UUIItem value) && ObjectUtils.IsValid((UObject)(object)value))
			{
				int flattenHierarchyIndex = value.GetFlattenHierarchyIndex();
				if (flattenHierarchyIndex < 0)
				{
					BgmDirty = true;
				}
				else if (!result.HasValue || flattenHierarchyIndex >= result.Value.Depth)
				{
					result = new ViewBgm(value2.OwnerId, flattenHierarchyIndex, value2.EventName);
				}
			}
		}
		return result;
	}

	private void OnStackViewTransitionStart(UiViewBase? hideView, UiViewBase? showView)
	{
		if (showView != null)
		{
			RefreshViewBgm(showView);
			if (hideView != null)
			{
				RemoveViewBgm(hideView);
			}
		}
	}

	private void AddEvents()
	{
		EventSystem.Instance.Add<UiViewBase, UiViewBase>(EEventName.StackViewTransitionStart, OnStackViewTransitionStart);
	}

	private void RemoveEvents()
	{
		EventSystem.Instance.Remove<UiViewBase, UiViewBase>(EEventName.StackViewTransitionStart, OnStackViewTransitionStart);
	}

	private void ClearBgmState()
	{
		ViewBgms.Clear();
		ViewRootItems.Clear();
		ViewBgmOverrides.Clear();
		ActiveBgmViewIds.Clear();
		BgmDirty = false;
		PlayingBgm = null;
		if (PlayingBgmHandle != 0)
		{
			AudioSystem.Instance.ExecuteAction(PlayingBgmHandle, (EAudioActionType)0, (Nullable)null);
			PlayingBgmHandle = 0;
		}
	}

	private bool IsPlayingSameBgm(ViewBgm? bgm)
	{
		if (!PlayingBgm.HasValue)
		{
			return !bgm.HasValue;
		}
		if (!bgm.HasValue)
		{
			return false;
		}
		return PlayingBgm.Value.EventName == bgm.Value.EventName;
	}

	private void RefreshAudioCover()
	{
		float num = 0f;
		float num2 = 0f;
		foreach (UiAudioCoverState audioCover in AudioCovers)
		{
			if (num < audioCover.Level)
			{
				num = audioCover.Level;
			}
			num2 = num2 + audioCover.Alpha - num2 * audioCover.Alpha;
		}
		AudioSystem.Instance.SetRtpcValue("RTPC_COVER_LEVEL", num, (Nullable)null);
		AudioSystem.Instance.SetRtpcValue("RTPC_COVER_ALPHA", num2, (Nullable)null);
		float num3 = num - LastCoverLevel;
		LastCoverLevel = num;
		AudioSystem.Instance.SetRtpcValue("RTPC_COVER_LEVEL_DELTA", num3, (Nullable)null);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("RTPC_COVER_LEVEL", num);
		buffer[1] = ("RTPC_COVER_ALPHA", num2);
		buffer[2] = ("RTPC_COVER_LEVEL_DELTA", num3);
		instance.Info((ELogModule)34, (ELogAuthor)10, "Audio计算结果", (ReadOnlySpan<(string, object)>)buffer);
	}

	public static UiAudioSystem GetOrCreateInstance()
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
		_Instance = new UiAudioSystem();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static UiAudioSystem()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
