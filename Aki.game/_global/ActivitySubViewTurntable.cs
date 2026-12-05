using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Quest;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ActivitySubViewTurntable : ActivitySubViewBase
{
	private interface ISpriteLoader
	{
		UUISprite Sprite { get; set; }

		int Index { get; set; }

		bool IsCurrent { get; set; }
	}

	private class SpriteLoader : ISpriteLoader
	{
		public UUISprite Sprite { get; set; }

		public int Index { get; set; }

		public bool IsCurrent { get; set; }
	}

	private class EComponents
	{
		public const int PanelItem = 0;

		public const int TitleItem = 1;

		public const int PanelQuest = 2;

		public const int QuestItem = 3;

		public const int ToggleLayout = 4;

		public const int Turntable = 5;

		public const int Toggle = 6;

		public const int FunctionArea = 7;

		public const int TurntableAnim = 8;

		public const int Sprite01A = 9;

		public const int Sprite01B = 10;

		public const int Sprite02A = 11;

		public const int Sprite03A = 12;

		public const int SpriteIndex = 13;

		public const int PanelDaily = 14;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivitySubViewTurntable _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_019f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_016d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivitySubViewTurntable activitySubViewTurntable = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					UUIItem item = activitySubViewTurntable.GetItem(1);
					activitySubViewTurntable.TitleComponent = new ActivityTitleTypeA();
					list.Add(activitySubViewTurntable.TitleComponent.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner()));
					UUIItem item2 = activitySubViewTurntable.GetItem(3);
					activitySubViewTurntable.QuestItem = new ActivityTurntableQuestItem();
					list.Add(activitySubViewTurntable.QuestItem.CreateByActorAsync(((UActorComponent)item2).GetOwner()));
					activitySubViewTurntable.GetItem(2).SetUIActive(false);
					UUIItem item3 = activitySubViewTurntable.GetItem(14);
					activitySubViewTurntable.DailyPanel = new ActivityTurntableDailyPanel(activitySubViewTurntable.ActivityTurntableData);
					list.Add(activitySubViewTurntable.DailyPanel.CreateByActorAsync(((UActorComponent)item3).GetOwner()));
					UUIItem item4 = activitySubViewTurntable.GetItem(5);
					activitySubViewTurntable.Turntable = new ActivityTurntableComponent();
					list.Add(activitySubViewTurntable.Turntable.CreateThenShowByActorAsync(((UActorComponent)item4).GetOwner()));
					UUIItem item5 = activitySubViewTurntable.GetItem(8);
					activitySubViewTurntable.TurntableAnim = new ActivityTurntableComponent();
					list.Add(activitySubViewTurntable.TurntableAnim.CreateThenShowByActorAsync(((UActorComponent)item5).GetOwner()));
					UUIItem item6 = activitySubViewTurntable.GetItem(7);
					activitySubViewTurntable.FunctionalArea = new ActivityFunctionalTypeA(activitySubViewTurntable.ActivityBaseData);
					list.Add(activitySubViewTurntable.FunctionalArea.CreateThenShowByActorAsync(((UActorComponent)item6).GetOwner()));
					activitySubViewTurntable.ToggleLayout = new GenericLayout<ActivityTurntableToggleGroupItem, int>((UUILayoutBase)(object)activitySubViewTurntable.GetHorizontalLayout(4), activitySubViewTurntable.InitToggleItem);
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__18>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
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
	private struct _003CRefreshRound_003Ed__46 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivitySubViewTurntable _003C_003E4__this;

		public int roundId;

		public bool needAnim;

		public int lastRoundId;

		private bool _003CneedSwitchAnim_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0201: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_01de: Unknown result type (might be due to invalid IL or missing references)
			//IL_01df: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivitySubViewTurntable activitySubViewTurntable = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					activitySubViewTurntable.CurrentSelectRoundId = roundId;
					_003CneedSwitchAnim_003E5__2 = needAnim && lastRoundId >= 0;
					if (_003CneedSwitchAnim_003E5__2)
					{
						val2 = activitySubViewTurntable.RefreshTurntable(lastRoundId, activitySubViewTurntable.TurntableAnim);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshRound_003Ed__46>(ref val, ref this);
							return;
						}
						goto IL_00b8;
					}
					goto IL_00d7;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b8;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0174;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0174:
					val.GetResult();
					if (_003CneedSwitchAnim_003E5__2)
					{
						string sequenceName = ((lastRoundId < roundId) ? "PageDown" : "PageUp");
						val2 = activitySubViewTurntable.LevelSequencePlayer.PlaySequenceAsync(sequenceName, new CustomPromise<bool>(), blockClick: true);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshRound_003Ed__46>(ref val, ref this);
							return;
						}
						break;
					}
					goto end_IL_000e;
					IL_00b8:
					val.GetResult();
					activitySubViewTurntable.TurntableAnim.SetUiActive(visibility: true);
					activitySubViewTurntable.Turntable.SetUiActive(visibility: false);
					goto IL_00d7;
					IL_00d7:
					val2 = UniTask.WhenAll((IEnumerable<UniTask>)new List<UniTask>
					{
						activitySubViewTurntable.RefreshTurntable(roundId, activitySubViewTurntable.Turntable),
						activitySubViewTurntable.RefreshTitle(roundId, (lastRoundId >= 0) ? lastRoundId : roundId)
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshRound_003Ed__46>(ref val, ref this);
						return;
					}
					goto IL_0174;
				}
				val.GetResult();
				end_IL_000e:;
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
	private struct _003CRefreshTitle_003Ed__45 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivitySubViewTurntable _003C_003E4__this;

		public int roundId;

		public int lastRoundId;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Expected Obj, but got Unknown
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivitySubViewTurntable activitySubViewTurntable = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					ActivitySubViewTurntable activitySubViewTurntable2 = _003C_003E4__this;
					int loadingCount = 0;
					UniTaskCompletionSource loadingPromise = new UniTaskCompletionSource();
					Action<bool> callback = (bool isSuccess) =>
					{
						loadingCount++;
						if (loadingCount == activitySubViewTurntable2.SpriteLoaderList.Count)
						{
							loadingPromise.TrySetResult();
						}
					};
					List<ISpriteLoader>.Enumerator enumerator = activitySubViewTurntable.SpriteLoaderList.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							ISpriteLoader current = enumerator.Current;
							int index = (current.IsCurrent ? roundId : lastRoundId);
							string path = activitySubViewTurntable.SpritePathList[index][current.Index];
							activitySubViewTurntable.SetSpriteByPath(path, current.Sprite, setSize: false, null, callback);
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					UniTask task = loadingPromise.Task;
					val = task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshTitle_003Ed__45>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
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
	private struct _003CRefreshTurntable_003Ed__47 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivitySubViewTurntable _003C_003E4__this;

		public int roundId;

		public ActivityTurntableComponent turntable;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivitySubViewTurntable activitySubViewTurntable = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<int> list = activitySubViewTurntable.ActivityTurntableData.RoundRewardIdMap[roundId];
					List<ITurntableReward> list2 = new List<ITurntableReward>();
					List<int>.Enumerator enumerator = list.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							int current = enumerator.Current;
							ITurntableReward item = activitySubViewTurntable.ActivityTurntableData.AllRewardInfo[current];
							list2.Add(item);
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					UniTask val = turntable.Refresh(list2);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshTurntable_003Ed__47>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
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

	protected ActivityTurntableData? ActivityTurntableData;

	private ActivityTitleTypeA? TitleComponent;

	private ActivityFunctionalTypeA? FunctionalArea;

	private ActivityTurntableQuestItem? QuestItem;

	private ActivityTurntableDailyPanel? DailyPanel;

	private ActivityTurntableComponent? Turntable;

	private ActivityTurntableComponent? TurntableAnim;

	private GenericLayout<ActivityTurntableToggleGroupItem, int>? ToggleLayout;

	private int CurrentSelectRoundId = -1;

	private bool IsQuestLockTimeShow;

	private long QuestLockTime;

	private bool InTurntableRun;

	private int[][] TitleIdNameList = new int[3][]
	{
		new int[3] { 1, 2, 3 },
		new int[3] { 2, 1, 3 },
		new int[3] { 3, 1, 2 }
	};

	private readonly List<ISpriteLoader> SpriteLoaderList = new List<ISpriteLoader>();

	private readonly List<string[]> SpritePathList = new List<string[]>();

	protected override void OnRegisterComponent()
	{
		int num = 15;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUISprite));
		num2++;
		span[num2] = (10, typeof(UUISprite));
		num2++;
		span[num2] = (11, typeof(UUISprite));
		num2++;
		span[num2] = (12, typeof(UUISprite));
		num2++;
		span[num2] = (13, typeof(UUISprite));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnSetData()
	{
		ActivityTurntableData = ActivityBaseData as ActivityTurntableData;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__18))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		TitleComponent.SetActivityBaseData(ActivityBaseData);
		TitleComponent.SetTitleByText(ActivityBaseData.GetTitle());
		FunctionalArea.FunctionButton.SetFunction(OnClickedTurntableRun);
		FunctionalArea.SetFunctionRedDotVisible(bVisible: true);
		TurntableAnim.SetActive(visibility: false);
		TurntableAnim.Activate = false;
		InitTitleSprite();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.TurntableStartRun, OnTurntableStartRun);
		EventSystem.Instance.Add<int>(EEventName.RefreshCommonActivityRedDot, OnRefreshCommonActivityRedDot);
		EventSystem.Instance.Add(EEventName.ActivityCrossDayRefresh, (Action)OnActivityCrossDayRefresh);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.TurntableStartRun, (Delegate)new Action<int>(OnTurntableStartRun));
		EventSystem.Instance.Remove(EEventName.RefreshCommonActivityRedDot, (Delegate)new Action<int>(OnRefreshCommonActivityRedDot));
		EventSystem.Instance.Remove(EEventName.ActivityCrossDayRefresh, (Action)OnActivityCrossDayRefresh);
	}

	protected override void OnRefreshView()
	{
		RefreshPanel();
		RefreshToggleItem();
		EventSystem.Instance.Emit(EEventName.SetActivityViewCurrency, (IReadOnlyList<int>)new _003C_003Ez__ReadOnlySingleElementList<int>(ActivityTurntableData.TurntableCostConfigId));
		if (ActivityTurntableData.IsUnLock())
		{
			ActivityTurntableData.SaveUnlockRedDot();
		}
		if (ActivityTurntableData.TurntableType == ETurntableType.Daily)
		{
			ActivityTurntableData.SaveDailyRedDot();
		}
	}

	protected override void OnBeforeDestroy()
	{
		SpriteLoaderList.Clear();
		SpritePathList.Clear();
	}

	protected override void OnTimer(float gap)
	{
		RefreshTimerText();
	}

	private void OnRefreshCommonActivityRedDot(int id)
	{
		if (id == ActivityTurntableData.Id && ActivityTurntableData.TurntableType == ETurntableType.Quest)
		{
			RefreshQuestRedDot();
		}
	}

	private void OnActivityCrossDayRefresh()
	{
		RefreshPanel();
		if (ActivityTurntableData.CheckIfInShowTime() && ActivityTurntableData.TurntableType == ETurntableType.Daily && !InTurntableRun && ActivityTurntableData.IsActivityUnFinished())
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.DailyTurntableRefresh);
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
	}

	private void RefreshPanel()
	{
		if (ActivityTurntableData.TurntableType == ETurntableType.Quest)
		{
			RefreshQuest();
		}
		else if (ActivityTurntableData.TurntableType == ETurntableType.Daily)
		{
			RefreshDaily();
		}
	}

	private void RefreshQuestRedDot()
	{
		bool redDot = ActivityTurntableData.IsHasNewQuestRedDot();
		QuestItem?.SetRedDot(redDot);
	}

	private void RefreshQuest()
	{
		IsQuestLockTimeShow = false;
		int currentQuestProgress = ActivityTurntableData.GetCurrentQuestProgress();
		int count = ActivityTurntableData.QuestList.Count;
		GetItem(2).SetUIActive(currentQuestProgress < count);
		QuestItem.SetActive(currentQuestProgress < count);
		if (currentQuestProgress == count)
		{
			return;
		}
		QuestItem.SetTitle("TurntableActivity_Progress", currentQuestProgress.ToString(), count.ToString());
		int currentQuestIndex = ActivityTurntableData.GetCurrentQuestIndex();
		int num = ActivityTurntableData.QuestList[currentQuestIndex];
		ITurntableQuestInfo turntableQuestInfo = ActivityTurntableData.QuestStateMap[num];
		IQuest questConfig = QuestNewModel.Instance.GetQuestConfig(num);
		int? num2 = ((questConfig != null) ? questConfig.RewardId : ((int?)null));
		if (num2 == 0)
		{
			return;
		}
		List<TItem> previewReward = ActivityTurntableData.GetPreviewReward(num2);
		if (previewReward.Count >= 1)
		{
			bool isFinished = false;
			switch (turntableQuestInfo.QuestState)
			{
			case 1:
			case 2:
			{
				string text = ((questConfig != null) ? questConfig.TidName : null);
				string txt = ((text != null) ? PublicUtil.Instance.GetConfigTextByKey(text) : "");
				QuestItem.SetTxt(txt);
				break;
			}
			case 3:
			{
				isFinished = true;
				IsQuestLockTimeShow = true;
				int key = ActivityTurntableData.QuestList[currentQuestIndex + 1];
				ITurntableQuestInfo turntableQuestInfo2 = ActivityTurntableData.QuestStateMap[key];
				QuestLockTime = turntableQuestInfo2.QuestUnlockStamp;
				RefreshTimerText();
				break;
			}
			}
			QuestItem.Refresh(isFinished, previewReward[0], num, ActivityTurntableData.Id);
			RefreshQuestRedDot();
		}
	}

	private void RefreshTimerText()
	{
		var (flag, timeTextByText, _) = GetTimeVisibleAndRemainTime();
		TitleComponent.SetTimeTextVisible(flag);
		if (flag)
		{
			TitleComponent.SetTimeTextByText(timeTextByText);
		}
		if (IsQuestLockTimeShow)
		{
			QuestItem.SetTxtById("TurntableActivity_TaskDesc", GetRemainQuestUnlockTimeText(QuestLockTime));
		}
	}

	private string GetRemainQuestUnlockTimeText(long endTime)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		double serverTime = TimeUtil.Instance.GetServerTime();
		double num = Math.Max((double)endTime - serverTime, 1.0);
		(ETimeType, ETimeType) questLockTimeTypeData = GetQuestLockTimeTypeData(num);
		return TimeUtil.Instance.GetCountDownDataFormat2(num, questLockTimeTypeData.Item1, questLockTimeTypeData.Item2).CountDownText ?? "";
	}

	private (ETimeType, ETimeType) GetQuestLockTimeTypeData(double remainTime)
	{
		if (remainTime > 86400.0)
		{
			return ((ETimeType)3, (ETimeType)2);
		}
		if (remainTime > 3600.0)
		{
			return ((ETimeType)2, (ETimeType)1);
		}
		if (remainTime > 60.0)
		{
			return ((ETimeType)1, (ETimeType)0);
		}
		return ((ETimeType)0, (ETimeType)0);
	}

	private void RefreshDaily()
	{
		bool flag = ActivityTurntableData.IsActivityUnFinished();
		DailyPanel.SetActive(flag);
		if (flag)
		{
			DailyPanel.Refresh();
		}
	}

	private void RefreshFunctionState()
	{
		bool flag = ActivityTurntableData.GetCurrentRoundId() == CurrentSelectRoundId;
		bool flag2 = ActivityTurntableData.IsRoundUnFinished(CurrentSelectRoundId);
		bool flag3 = ActivityTurntableData.IsHasRewardRedDot();
		if (!flag2)
		{
			RefreshFunctionalFinished();
		}
		else if (!flag)
		{
			RefreshFunctionalLock("TurntableActivity_ForbidTips02");
		}
		else if (flag3)
		{
			RefreshFunctionalRun();
		}
		else
		{
			RefreshFunctionalLock("TurntableActivity_ForbidTips01");
		}
	}

	private void RefreshFunctionalFinished()
	{
		FunctionalArea.FunctionButton.SetActive(visibility: false);
		FunctionalArea.SetPanelConditionVisible(bVisible: false);
		FunctionalArea.SetActivatePanelConditionVisible(bVisible: true);
	}

	private void RefreshFunctionalLock(string textId)
	{
		FunctionalArea.FunctionButton.SetActive(visibility: false);
		FunctionalArea.SetPanelConditionVisible(bVisible: true);
		FunctionalArea.SetLockTextByTextId(textId);
		FunctionalArea.SetActivatePanelConditionVisible(bVisible: false);
	}

	private void RefreshFunctionalRun()
	{
		FunctionalArea.FunctionButton.SetActive(visibility: true);
		FunctionalArea.SetPanelConditionVisible(bVisible: false);
		FunctionalArea.SetActivatePanelConditionVisible(bVisible: false);
	}

	private ActivityTurntableToggleGroupItem InitToggleItem()
	{
		return new ActivityTurntableToggleGroupItem
		{
			ToggleCallBack = ToggleCallBack
		};
	}

	private void ToggleCallBack(int roundId, bool state)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		if (state)
		{
			if (CurrentSelectRoundId >= 0 && CurrentSelectRoundId != roundId)
			{
				ToggleLayout.GetLayoutItemByIndex(CurrentSelectRoundId).SetToggleState(bSelectOn: false);
			}
			UniTaskExtensions.Forget(RefreshRound(roundId, CurrentSelectRoundId));
			RefreshFunctionState();
		}
	}

	private void RefreshToggleItem()
	{
		ToggleLayout.RefreshByData(ActivityTurntableData.RoundIdList, () =>
		{
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			int currentRoundId = ActivityTurntableData.GetCurrentRoundId();
			List<ActivityTurntableToggleGroupItem> layoutItemList = ToggleLayout.GetLayoutItemList();
			for (int i = 0; i < ActivityTurntableData.RoundIdList.Count; i++)
			{
				int num = ActivityTurntableData.RoundIdList[i];
				bool flag = ActivityTurntableData.IsRoundUnFinished(num);
				layoutItemList[i].SetToggleDisable(!flag);
				bool bSelectOn = num == currentRoundId;
				layoutItemList[i].SetToggleState(bSelectOn);
			}
			UniTaskExtensions.Forget(RefreshRound(currentRoundId, CurrentSelectRoundId, needAnim: false));
			RefreshFunctionState();
		});
	}

	private void OnClickedTurntableRun()
	{
		ActivityController.Instance.JumpAndLog(ActivityBaseData, () =>
		{
			if (ActivityTurntableData.GetActivityCurrencyCount() >= ActivityTurntableData.TurntableCostCount)
			{
				ActivityTurntableController.RequestTurntableRun(ActivityTurntableData.Id);
			}
		});
	}

	private void InitTitleSprite()
	{
		(int, int, bool)[] array = new (int, int, bool)[5]
		{
			(9, 0, true),
			(10, 0, false),
			(11, 1, true),
			(12, 2, true),
			(13, 0, true)
		};
		int[][] titleIdNameList = TitleIdNameList;
		foreach (int[] obj in titleIdNameList)
		{
			List<string> list = new List<string>();
			int[] array2 = obj;
			foreach (int value in array2)
			{
				string resourceId = $"SP_TurntableTitleRound{value}";
				string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
				list.Add(resourcePath);
			}
			SpritePathList.Add(list.ToArray());
		}
		(int, int, bool)[] array3 = array;
		for (int i = 0; i < array3.Length; i++)
		{
			(int, int, bool) tuple = array3[i];
			UUISprite sprite = GetSprite(tuple.Item1);
			SpriteLoader item = new SpriteLoader
			{
				Sprite = sprite,
				Index = tuple.Item2,
				IsCurrent = tuple.Item3
			};
			SpriteLoaderList.Add(item);
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshTitle_003Ed__45))]
	private UniTask RefreshTitle(int roundId, int lastRoundId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshTitle_003Ed__45 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.roundId = roundId;
		obj.lastRoundId = lastRoundId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshTitle_003Ed__45>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshRound_003Ed__46))]
	private UniTask RefreshRound(int roundId, int lastRoundId, bool needAnim = true)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshRound_003Ed__46 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.roundId = roundId;
		obj.lastRoundId = lastRoundId;
		obj.needAnim = needAnim;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshRound_003Ed__46>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshTurntable_003Ed__47))]
	private UniTask RefreshTurntable(int roundId, ActivityTurntableComponent turntable)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshTurntable_003Ed__47 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.roundId = roundId;
		obj.turntable = turntable;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshTurntable_003Ed__47>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void OnCommonViewStateChange(bool show)
	{
		string sequenceName = (show ? "TurnTableOut" : "TurnTableIn");
		LevelSequencePlayer.PlayLevelSequenceByName(sequenceName, blockClick: true);
	}

	private void OnTurntableStartRun(int rewardId)
	{
		int currentRoundId = ActivityTurntableData.GetCurrentRoundId();
		int lastSelectRoundId = CurrentSelectRoundId;
		InTurntableRun = true;
		EventSystem.Instance.Emit(EEventName.SetActivityViewState, false, EActivityViewState.Global, (bool?)true);
		Turntable.RunTurntableByRewardId(rewardId, () =>
		{
			ActivityTurntableController.ShowTurntableItemObtain(ActivityTurntableData.GetRunResult(), () =>
			{
				EventSystem.Instance.Emit(EEventName.SetActivityViewState, true, EActivityViewState.Global, (bool?)true);
				InTurntableRun = false;
				if (currentRoundId != lastSelectRoundId)
				{
					ScrollingTipsController.Instance.ShowTipsByTextId("TurntableActivity_Tips01");
				}
			});
			RefreshPanel();
			RefreshToggleItem();
		});
	}
}
