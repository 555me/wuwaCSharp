using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using UnrealEngine;

namespace Aki.Game.Module.MainLineProgress;

[Controller(0)]
public class MainLineProgressController : UiControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitLoginDataAsync_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MainLineProgressController _003C_003E4__this;

		private Awaiter<(bool, bool)> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MainLineProgressController mainLineProgressController = _003C_003E4__this;
			try
			{
				Awaiter<(bool, bool)> val;
				if (num != 0)
				{
					val = UniTask.WhenAll<bool, bool>(mainLineProgressController.RequestRegionBadgesAsync(), mainLineProgressController.RequestQuestHandBookAsync()).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(bool, bool)>, _003CInitLoginDataAsync_003Ed__26>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				var (flag, flag2) = val.GetResult();
				if (flag && flag2)
				{
					mainLineProgressController.IsLoginDataPending = false;
					mainLineProgressController.TryShowTips();
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRequestQuestHandBookAsync_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public MainLineProgressController _003C_003E4__this;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Expected Obj, but got Unknown
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Invalid comparison between Unknown and I4
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MainLineProgressController mainLineProgressController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					IllustratedInfoRequest val = IllustratedInfoRequest.Create();
					val.TypeList.Add((IllustratedType)7);
					val2 = Net.Instance.CallAsync((ERequestMessageId)20418, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestQuestHandBookAsync_003Ed__28>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				IllustratedInfoResponse val3 = (IllustratedInfoResponse)val2.GetResult();
				if (val3 == null || (int)val3.ErrorCode != 0)
				{
					result = false;
				}
				else
				{
					List<(int, uint)> list = new List<(int, uint)>();
					IEnumerator<IllustratedClass> enumerator = val3.IllustratedClassList.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							IllustratedClass current = enumerator.Current;
							if ((int)current.Type != 7)
							{
								continue;
							}
							IEnumerator<IllustratedEntry> enumerator2 = current.IllustratedEntryList.GetEnumerator();
							try
							{
								while (enumerator2.MoveNext())
								{
									IllustratedEntry current2 = enumerator2.Current;
									if (current2.Id > 0 && HandBookModel.Instance.GetClientHandBookType(current.Type, current2.PhotographSubType) == EHandBookTabType.Quest)
									{
										list.Add((current2.Id, current2.CreateTime));
									}
								}
							}
							finally
							{
								if (num < 0)
								{
									enumerator2?.Dispose();
								}
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
					MainLineProgressModel.Instance.MergePhotoEntries(list);
					mainLineProgressController.RefreshRedDots();
					result = true;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRequestRegionBadgesAsync_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public MainLineProgressController _003C_003E4__this;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Expected Obj, but got Unknown
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MainLineProgressController mainLineProgressController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<IMessage> val;
				if (num != 0)
				{
					val = Net.Instance.CallAsync((ERequestMessageId)24085, (IMessage)(object)MainLineProgressInfoRequest.Create(), 0).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestRegionBadgesAsync_003Ed__27>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				MainLineProgressInfoResponse val2 = (MainLineProgressInfoResponse)val.GetResult();
				if (val2 == null || (int)val2.ErrorCode != 0)
				{
					result = false;
				}
				else
				{
					MainLineProgressModel.Instance.UpdateServerBadges((IEnumerable<int>)val2.RegionBadgeIds);
					mainLineProgressController.RefreshRedDots();
					result = true;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private const int FallbackTipsDurationMs = 3000;

	private bool IsLoginDataPending = true;

	private string TraceId = "";

	private static MainLineProgressController? _Instance;

	public static MainLineProgressController Instance => _Instance;

	protected override bool OnClear()
	{
		IsLoginDataPending = true;
		return true;
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)19727, (Action<IMessage, CallbackStatus>)OnProgressUpdateNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)19727);
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.OnLoadingNetDataDone, (Action)OnLoadingNetDataDone);
		EventSystem.Instance.Add(EEventName.OnServerStorageInfoInited, (Action)OnServerStorageInfoInited);
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)OnBattleViewShow);
		EventSystem.Instance.Add(EEventName.ShowFloatTips, (Action)OnBattleViewShow);
		EventSystem.Instance.Add<EHandBookTabType, int>(EEventName.OnHandBookDataUpdate, OnHandBookDataUpdate);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnLoadingNetDataDone, (Action)OnLoadingNetDataDone);
		EventSystem.Instance.Remove(EEventName.OnServerStorageInfoInited, (Action)OnServerStorageInfoInited);
		EventSystem.Instance.Remove(EEventName.WorldDone, (Action)OnBattleViewShow);
		EventSystem.Instance.Remove(EEventName.ShowFloatTips, (Action)OnBattleViewShow);
		EventSystem.Instance.Remove(EEventName.OnHandBookDataUpdate, (Delegate)new Action<EHandBookTabType, int>(OnHandBookDataUpdate));
	}

	private void OnLoadingNetDataDone()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		IsLoginDataPending = true;
		UniTaskExtensions.Forget(InitLoginDataAsync());
	}

	private void OnBattleViewShow()
	{
		TryShowTips();
	}

	private void OnHandBookDataUpdate(EHandBookTabType type, int id)
	{
		uint unlockTime = HandBookModel.Instance.GetHandBookInfo(type, id)?.CreateTimeStampSecond ?? 0;
		if (MainLineProgressModel.Instance.CachePhotoEntry(type, id, unlockTime))
		{
			RefreshRedDots();
			if (!IsLoginDataPending)
			{
				TryShowTips();
			}
		}
	}

	private void OnProgressUpdateNotify(IMessage? message, CallbackStatus? status)
	{
		MainLineProgressUpdateNotify val = (MainLineProgressUpdateNotify)(object)((message is MainLineProgressUpdateNotify) ? message : null);
		if (val != null)
		{
			MainLineProgressModel.Instance.UpdateServerBadges((IEnumerable<int>)val.RegionBadgeIds);
			RefreshRedDots();
			TryShowTips();
		}
	}

	private void OnServerStorageInfoInited()
	{
		MainLineProgressModel.Instance.InitTipsRecordStorage();
	}

	private void RefreshRedDots()
	{
		EventSystem.Instance.Emit(EEventName.MainLineProgressRedDotChanged);
	}

	public void MarkChapterRedDotRead(int chapterId)
	{
		if (MainLineProgressModel.Instance.MarkChapterRedDotRead(chapterId))
		{
			RefreshRedDots();
		}
	}

	public void MarkRegionBadgeRedDotRead(int regionId)
	{
		if (MainLineProgressModel.Instance.MarkRegionBadgeRedDotRead(regionId))
		{
			RefreshRedDots();
		}
	}

	public void MarkRegionBadgeSwitchPlayed(int regionId)
	{
		MainLineProgressModel.Instance.MarkRegionBadgeSwitchPlayed(regionId);
	}

	public void OpenRegionSwitchView()
	{
		TraceId = ((long)TimeUtil.Instance.GetServerTimeStamp()).ToString();
		UiManager.Instance.OpenView(EUiViewName.MainLineProgressRegionSwitchView);
	}

	public void OpenRegionView(int regionId)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		Nullable regionById = MainLineProgressConfig.Instance.GetRegionById(regionId);
		if (regionById.HasValue)
		{
			MainLineRegion value = regionById.Value;
			switch ((EMainLineProgressRegionType)value.Type)
			{
			case EMainLineProgressRegionType.MengZhou:
				UiManager.Instance.OpenView(EUiViewName.MainLineProgressMengZhouView, regionId);
				break;
			case EMainLineProgressRegionType.NewUnion:
				UiManager.Instance.OpenView(EUiViewName.MainLineProgressNewUnionView, regionId);
				break;
			}
		}
	}

	public void OpenChapterView(int chapterId)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		Nullable chapterById = MainLineProgressConfig.Instance.GetChapterById(chapterId);
		if (!chapterById.HasValue)
		{
			return;
		}
		MainLineProgressConfig instance = MainLineProgressConfig.Instance;
		MainLineQuest value = chapterById.Value;
		Nullable regionById = instance.GetRegionById(value.RegionId);
		if (regionById.HasValue)
		{
			MainLineRegion value2 = regionById.Value;
			switch ((EMainLineProgressRegionType)value2.Type)
			{
			case EMainLineProgressRegionType.MengZhou:
				UiManager.Instance.OpenView(EUiViewName.MainLineProgressMengZhouNodeView, chapterId);
				break;
			case EMainLineProgressRegionType.NewUnion:
				UiManager.Instance.OpenView(EUiViewName.MainLineProgressNewUnionNodeView, chapterId);
				break;
			}
		}
	}

	public void OpenMedalView(int regionId, bool needChangeStateColor = true)
	{
		UiManager.Instance.OpenView(EUiViewName.MainLineProgressMedalView, new MainLineProgressMedalViewParams
		{
			RegionId = regionId,
			NeedChangeStateColor = needChangeStateColor
		});
	}

	public void OpenPhotoView(IReadOnlyList<int> nodeIds, int clickedIndex)
	{
		List<int> list = new List<int>();
		int num = -1;
		for (int i = 0; i < nodeIds.Count; i++)
		{
			if (MainLineProgressModel.Instance.IsNodeFinished(nodeIds[i]))
			{
				if (i == clickedIndex)
				{
					num = list.Count;
				}
				list.Add(nodeIds[i]);
			}
		}
		if (num >= 0)
		{
			UiManager.Instance.OpenView(EUiViewName.MainLineProgressPhotoView, new MainLineProgressPhotoViewParams
			{
				NodeIds = list,
				Index = num
			});
		}
	}

	public void LogReportCountryClick(int regionId)
	{
		MainLineProgressCountryClickLogEvent logData = new MainLineProgressCountryClickLogEvent
		{
			i_country_id = regionId,
			i_country_progress = MainLineProgressModel.Instance.GetRegionProgress(regionId).Finished,
			s_trace_id = TraceId
		};
		LogReportController.Instance.LogReport(logData);
	}

	public void LogReportChapterEnter(int chapterId)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		Nullable chapterById = MainLineProgressConfig.Instance.GetChapterById(chapterId);
		if (chapterById.HasValue)
		{
			MainLineQuest value = chapterById.Value;
			int regionId = value.RegionId;
			MainLineProgressChapterEnterLogEvent logData = new MainLineProgressChapterEnterLogEvent
			{
				i_country_id = regionId,
				i_country_progress = MainLineProgressModel.Instance.GetRegionProgress(regionId).Finished,
				i_chapter_id = chapterId,
				i_chapter_progress = MainLineProgressModel.Instance.GetChapterProgress(chapterId).Finished,
				s_trace_id = TraceId
			};
			LogReportController.Instance.LogReport(logData);
		}
	}

	public void LogReportUnlockJump(EMainLineProgressUnlockEntrance entrance, int regionId, int chapterId = 0)
	{
		MainLineProgressUnlockJumpLogEvent logData = new MainLineProgressUnlockJumpLogEvent
		{
			i_entrance = (int)entrance,
			i_country_id = regionId,
			i_chapter_id = chapterId
		};
		LogReportController.Instance.LogReport(logData);
	}

	public void LogReportBadgeClick(int regionId)
	{
		MainLineProgressBadgeClickLogEvent logData = new MainLineProgressBadgeClickLogEvent
		{
			i_country_id = regionId,
			i_status = (MainLineProgressModel.Instance.IsBadgeUnlocked(regionId) ? 1 : 0),
			s_trace_id = TraceId
		};
		LogReportController.Instance.LogReport(logData);
	}

	[AsyncStateMachine(typeof(_003CInitLoginDataAsync_003Ed__26))]
	private UniTask InitLoginDataAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitLoginDataAsync_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitLoginDataAsync_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestRegionBadgesAsync_003Ed__27))]
	private UniTask<bool> RequestRegionBadgesAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestRegionBadgesAsync_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestRegionBadgesAsync_003Ed__27>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestQuestHandBookAsync_003Ed__28))]
	private UniTask<bool> RequestQuestHandBookAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestQuestHandBookAsync_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestQuestHandBookAsync_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void TryShowTips()
	{
		MainLineProgressModel instance = MainLineProgressModel.Instance;
		if (!FunctionModel.Instance.IsOpen(EFunctionType.MainLineProgress) || IsLoginDataPending || !instance.IsTipsRecordStorageReady || !GameModeModel.Instance.WorldDone)
		{
			return;
		}
		var (list, chapterIds) = instance.CollectUnplayedTips();
		foreach (int item in list)
		{
			if (instance.MarkRegionBadgeTip(item))
			{
				SubmitRegionBadgeTips(item);
			}
		}
		int num = instance.MarkMainShowChaptersAndGetLatest(chapterIds);
		if (num > 0)
		{
			SubmitSummaryTips(num);
		}
	}

	private void SubmitRegionBadgeTips(int regionId)
	{
		MainLineProgressTipsViewParams param = new MainLineProgressTipsViewParams
		{
			RegionId = regionId,
			DurationMs = GetTipsDuration("MainLineProgressMedalShowTime")
		};
		UiManager.Instance.OpenView(EUiViewName.MainLineProgressMedalTipsView, param);
	}

	private void SubmitSummaryTips(int chapterId)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		Nullable chapterById = MainLineProgressConfig.Instance.GetChapterById(chapterId);
		if (chapterById.HasValue)
		{
			MainLineQuest value = chapterById.Value;
			int regionId = value.RegionId;
			Nullable regionById = MainLineProgressConfig.Instance.GetRegionById(regionId);
			if (regionById.HasValue)
			{
				MainLineProgressTipsViewParams mainLineProgressTipsViewParams = new MainLineProgressTipsViewParams
				{
					ChapterId = chapterId,
					RegionId = regionId
				};
				MainLineRegion value2 = regionById.Value;
				mainLineProgressTipsViewParams.SummaryIcon = value2.SummaryIcon;
				value = chapterById.Value;
				mainLineProgressTipsViewParams.SummaryDesc = value.Title;
				mainLineProgressTipsViewParams.DurationMs = GetTipsDuration("MainLineProgressSumShowTime");
				MainLineProgressTipsViewParams param = mainLineProgressTipsViewParams;
				UiManager.Instance.OpenView(EUiViewName.MainLineProgressSummaryTipsView, param);
			}
		}
	}

	private int GetTipsDuration(string key)
	{
		int? intConfig = ConfigCommonParamById.GetIntConfig(key);
		if (!(intConfig > 0))
		{
			return 3000;
		}
		return intConfig.Value;
	}

	public void RefreshRegionMusicState(int regionId, string incompleteMusicKey, string completeMusicKey)
	{
		string text = (MainLineProgressModel.Instance.IsBadgeUnlocked(regionId) ? completeMusicKey : incompleteMusicKey);
		AudioSystem.Instance.SetState("music_zhuxian_jindu", text, true);
	}

	public void ScrollPhotoIntoSafeArea(UUIScrollViewWithScrollbarComponent scrollView, UUIItem? target)
	{
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Invalid comparison between Unknown and I4
		if (target == null)
		{
			return;
		}
		AUIBaseActor viewport = scrollView.GetViewport();
		float? num;
		if (viewport == null)
		{
			num = null;
		}
		else
		{
			UUIItem uIItem = viewport.GetUIItem();
			num = ((uIItem != null) ? new float?(uIItem.GetWidth()) : ((float?)null));
		}
		float? num2 = num;
		float valueOrDefault = num2.GetValueOrDefault();
		AUIBaseActor content = ((UUIScrollViewComponent)scrollView).GetContent();
		float? num3;
		if (content == null)
		{
			num3 = null;
		}
		else
		{
			UUIItem uIItem2 = content.GetUIItem();
			num3 = ((uIItem2 != null) ? new float?(uIItem2.GetWidth()) : ((float?)null));
		}
		num2 = num3;
		float num4 = num2.GetValueOrDefault() - valueOrDefault;
		if (!(num4 <= 0f))
		{
			float num5 = Math.Min(200f, Math.Max(0f, (valueOrDefault - target.GetWidth()) * 0.5f));
			EOutOfBoundsType val = (EOutOfBoundsType)0;
			EOutOfBoundsType val2 = (EOutOfBoundsType)0;
			scrollView.GetOutOfBottomBoundsType(target, ref val, ref val2, 0f - num5);
			if ((int)val2 != 0)
			{
				float value = (((int)val2 == 1) ? (target.GetAnchorOffsetX() - num5) : (target.GetAnchorOffsetX() + target.GetWidth() - (valueOrDefault - num5)));
				((UUIScrollViewComponent)scrollView).StopMovement();
				((UUIScrollViewComponent)scrollView).SetScrollProgress(1f - Math.Clamp(value, 0f, num4) / num4);
			}
		}
	}

	public static MainLineProgressController GetOrCreateInstance()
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
		_Instance = new MainLineProgressController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MainLineProgressController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
