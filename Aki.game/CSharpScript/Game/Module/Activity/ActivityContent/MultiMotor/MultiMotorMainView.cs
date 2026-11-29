using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MultiMotor;

public class MultiMotorMainView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	private class EComponents
	{
		public const int TopMapItem = 0;

		public const int LapCountText = 1;

		public const int TimeText = 2;

		public const int ContentItem = 3;

		public const int RankTempItem = 4;

		public const int BroadcastItem = 5;

		public const int BroadcastTitleText = 6;

		public const int BroadcastDesText = 7;

		public const int MissionItem = 8;

		public const int TimeItem = 9;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateRankItem_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MultiMotorMainView _003C_003E4__this;

		public int index;

		public int playerId;

		private MultiMotorRankItem _003Citem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MultiMotorMainView multiMotorMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					AActor owner = ((UActorComponent)multiMotorMainView.CreateItemActor()).GetOwner();
					_003Citem_003E5__2 = new MultiMotorRankItem();
					UniTask val = _003Citem_003E5__2.CreateThenShowByActorAsync(owner);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateRankItem_003Ed__23>(ref val2, ref this);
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
				float offsetY = multiMotorMainView.DefaultOffsetY - (float)(index * (multiMotorMainView.GridItemHeight + 20));
				_003Citem_003E5__2.InitPlayerId(playerId, multiMotorMainView.LerpCurve, offsetY);
				_003Citem_003E5__2.RefreshRankNumber(0);
				multiMotorMainView.RankItemMap[playerId] = _003Citem_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Citem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Citem_003E5__2 = null;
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
	private struct _003CInitLayout_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MultiMotorMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MultiMotorMainView multiMotorMainView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ea;
				}
				multiMotorMainView.InitGridItemHeight();
				List<UniTask> list = new List<UniTask>();
				multiMotorMainView.DefaultOffsetY = multiMotorMainView.GetItem(4).GetAnchorOffsetY();
				Dictionary<int, int> levelRankBattleMap = MultiMotorModel.Instance.GetLevelRankBattleMap();
				if (levelRankBattleMap != null)
				{
					int num2 = 0;
					Dictionary<int, int>.Enumerator enumerator = levelRankBattleMap.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							list.Add(multiMotorMainView.CreateRankItem(enumerator.Current.Key, num2++));
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitLayout_003Ed__21>(ref val, ref this);
						return;
					}
					goto IL_00ea;
				}
				goto end_IL_000e;
				IL_00ea:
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
	private struct _003CInitMoveCurve_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MultiMotorMainView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MultiMotorMainView multiMotorMainView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					MultiMotorMainView multiMotorMainView2 = _003C_003E4__this;
					CustomPromise<bool> promise = new CustomPromise<bool>();
					string resourcePath = UiResourceConfig.Instance.GetResourcePath("RacingBetsRankChangeCurve");
					ResourceSystem.Instance.LoadAsync<UCurveFloat>(resourcePath, (Action<UCurveFloat, string>)((UCurveFloat? curve, string _) =>
					{
						multiMotorMainView2.LerpCurve = curve;
						promise.SetResult(true);
					}), (EResourceLoadPriority)102, multiMotorMainView.MemoryTag);
					val = promise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CInitMoveCurve_003Ed__20>(ref val, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MultiMotorMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MultiMotorMainView multiMotorMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					multiMotorMainView.LevelData = (multiMotorMainView.OpenParam as MultiMotorLevelData) ?? null;
					List<UniTask> list = new List<UniTask>
					{
						multiMotorMainView.InitMoveCurve(),
						multiMotorMainView.InitLayout()
					};
					multiMotorMainView.MapItem = new MultiMotorParkourMapItem(multiMotorMainView.LevelData);
					list.Add(multiMotorMainView.MapItem.CreateThenShowByActorAsync(((UActorComponent)multiMotorMainView.GetItem(0)).GetOwner()));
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
				multiMotorMainView.BroadcastSequencePlayer = new LevelSequencePlayer(multiMotorMainView.GetItem(5));
				multiMotorMainView.BroadcastSequencePlayer.BindSequenceCloseEvent(multiMotorMainView.OnBroadcastSequenceClose);
				BattleUiModel.Instance.ChildViewData.SetChildrenVisible(EBattleUiVisibleReason.DriveMotorcycle, new _003C_003Ez__ReadOnlyArray<EBattleUiChild>(new EBattleUiChild[7]
				{
					EBattleUiChild.Mission,
					EBattleUiChild.MiniMap,
					EBattleUiChild.Formation,
					EBattleUiChild.GamepadFormation,
					EBattleUiChild.TopButton,
					EBattleUiChild.HomeButton,
					EBattleUiChild.RoleState
				}), bVisible: false);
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

	private const float TWEEN_DURATION = 0.3f;

	private const int ITEM_HEIGHT_INTERVAL = 20;

	private const int BROADCAST_TIME = 5000;

	private MultiMotorLevelData LevelData;

	private readonly Dictionary<int, MultiMotorRankItem> RankItemMap = new Dictionary<int, MultiMotorRankItem>();

	private readonly HashSet<int> CreatingRankItemSet = new HashSet<int>();

	protected UCurveFloat LerpCurve;

	protected float DefaultOffsetY;

	protected int GridItemHeight;

	private MultiMotorParkourMapItem MapItem;

	private long StartFlowTime;

	private LevelSequencePlayer BroadcastSequencePlayer;

	private TimerHandle? BroadcastTimerHandle;

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.MultiMotorRankInfoRefresh, (Action)OnMultiMotorLevelRankBattleUpdate);
		EventSystem.Instance.Add(EEventName.MultiMotorStart, (Action)ShowAfterMatchStart);
		EventSystem.Instance.Add<int>(EEventName.MultiMotorPassLine, OnMultiMotorPassLine);
		EventSystem.Instance.Add<int, int>(EEventName.MultiMotorBuffRefresh, OnMultiMotorBuffRefresh);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.MultiMotorRankInfoRefresh, (Action)OnMultiMotorLevelRankBattleUpdate);
		EventSystem.Instance.Remove(EEventName.MultiMotorStart, (Action)ShowAfterMatchStart);
		EventSystem.Instance.Remove(EEventName.MultiMotorPassLine, (Delegate)new Action<int>(OnMultiMotorPassLine));
		EventSystem.Instance.Remove(EEventName.MultiMotorBuffRefresh, (Delegate)new Action<int, int>(OnMultiMotorBuffRefresh));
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

	protected override void OnBeforeDestroy()
	{
		ClearBroadcastTimer();
		BattleUiModel.Instance.ChildViewData.SetChildrenVisible(EBattleUiVisibleReason.DriveMotorcycle, new _003C_003Ez__ReadOnlyArray<EBattleUiChild>(new EBattleUiChild[7]
		{
			EBattleUiChild.Mission,
			EBattleUiChild.MiniMap,
			EBattleUiChild.Formation,
			EBattleUiChild.GamepadFormation,
			EBattleUiChild.TopButton,
			EBattleUiChild.HomeButton,
			EBattleUiChild.RoleState
		}), bVisible: true);
	}

	[AsyncStateMachine(typeof(_003CInitMoveCurve_003Ed__20))]
	private UniTask InitMoveCurve()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitMoveCurve_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitMoveCurve_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitLayout_003Ed__21))]
	private UniTask InitLayout()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitLayout_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitLayout_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitGridItemHeight()
	{
		GridItemHeight = (int)GetItem(4).Height;
	}

	[AsyncStateMachine(typeof(_003CCreateRankItem_003Ed__23))]
	private UniTask CreateRankItem(int playerId, int index)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateRankItem_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.playerId = playerId;
		obj.index = index;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateRankItem_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private UUIItem CreateItemActor()
	{
		UUIItem item = GetItem(4);
		return LguiUtil.Instance.CopyItem(item, (USceneComponent?)(object)GetItem(3));
	}

	protected override void OnStart()
	{
		GetItem(5).SetUIActive(false);
		GetItem(4).SetUIActive(false);
		ShowBeforeMatchStart();
		MoonTogetherModel.Instance.IsInMoonTogether = true;
	}

	protected override void OnBeforeShow()
	{
		MultiMotorController.Instance?.OnMultiMotorMainViewOpened();
	}

	private void ShowBeforeMatchStart()
	{
		Log.Instance.Info((ELogModule)316, (ELogAuthor)5, "ShowBeforeMatchStart", default(ReadOnlySpan<(string, object)>));
		GetItem(9).SetUIActive(false);
		GetItem(8).SetUIActive(false);
	}

	private void ShowAfterMatchStart()
	{
		Log.Instance.Info((ELogModule)316, (ELogAuthor)5, "ShowAfterMatchStart", new ReadOnlySpan<(string, object)>(("StartFlowTime", (object)MultiMotorModel.Instance.StartFlowTime)));
		GetItem(9).SetUIActive(true);
		GetItem(8).SetUIActive(true);
		ShowBroadcast(1);
		StartFlowTime = MultiMotorModel.Instance.StartFlowTime;
	}

	private void OnMultiMotorPassLine(int playerId)
	{
		Dictionary<int, int> levelRankBattleMap = MultiMotorModel.Instance.GetLevelRankBattleMap();
		int key = ((levelRankBattleMap != null && levelRankBattleMap.TryGetValue(playerId, out var value)) ? value : 0);
		int broadcastGroup = (int)(MultiMotorDefine.MultiMotorRankToBroadcastGroup.TryGetValue(key, out var value2) ? value2 : EMultiMotorBroadcastGroup.MatchPassLine);
		ShowBroadcast(broadcastGroup);
	}

	private void OnMultiMotorBuffRefresh(int playerId, int buffId)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		if (playerId != PlayerInfoModel.Instance.GetId())
		{
			return;
		}
		Nullable motorBuffById = MultiMotorConfig.Instance.GetMotorBuffById(buffId);
		if (motorBuffById.HasValue)
		{
			MotorOnlineBuff value = motorBuffById.Value;
			if (value.BroadcastGroup != 0)
			{
				value = motorBuffById.Value;
				ShowBroadcast(value.BroadcastGroup);
			}
		}
	}

	private void RefreshRankInfo()
	{
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, int> levelRankBattleMap = MultiMotorModel.Instance.GetLevelRankBattleMap();
		if (levelRankBattleMap == null)
		{
			return;
		}
		foreach (KeyValuePair<int, int> item in levelRankBattleMap)
		{
			int playerId = item.Key;
			int rankNumber = item.Value;
			if (!RankItemMap.TryGetValue(playerId, out MultiMotorRankItem value) && !CreatingRankItemSet.Contains(playerId))
			{
				CreatingRankItemSet.Add(playerId);
				int index = RankItemMap.Count + CreatingRankItemSet.Count - 1;
				UniTaskExtensions.ContinueWith(CreateRankItem(playerId, index), (Action)(() =>
				{
					CreatingRankItemSet.Remove(playerId);
					if (RankItemMap.TryGetValue(playerId, out MultiMotorRankItem value2))
					{
						value2.RefreshRankNumber(rankNumber);
						float offsetY2 = DefaultOffsetY - (float)((rankNumber - 1) * (GridItemHeight + 20));
						value2.RefreshOffsetY(offsetY2);
					}
				}));
			}
			else
			{
				value?.RefreshRankNumber(rankNumber);
				float offsetY = DefaultOffsetY - (float)((rankNumber - 1) * (GridItemHeight + 20));
				value?.RefreshOffsetY(offsetY);
			}
		}
	}

	private void OnMultiMotorLevelRankBattleUpdate()
	{
		RefreshRankInfo();
	}

	protected override void OnTick(float delta)
	{
		MapItem.UpdatePlayerPosition();
		RefreshTimeText();
		foreach (KeyValuePair<int, MultiMotorRankItem> item in RankItemMap)
		{
			item.Value.TickAccelerateCountdown(delta);
		}
	}

	public void ShowBroadcast(int broadcastGroup)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Expected Obj, but got Unknown
		IReadOnlyList<OnlineMotorBroadcast> motorBroadcastByGroup = MultiMotorConfig.Instance.GetMotorBroadcastByGroup(broadcastGroup);
		if (motorBroadcastByGroup != null && motorBroadcastByGroup.Count > 0)
		{
			OnlineMotorBroadcast val = motorBroadcastByGroup[(int)MathUtils.Instance.GetRandomRange(0.0, (double)(motorBroadcastByGroup.Count - 1))];
			LguiUtil.Instance.SetLocalTextNew(GetText(6), val.Speaker);
			LguiUtil.Instance.SetLocalTextNew(GetText(7), val.Content);
			GetItem(5).SetUIActive(true);
			BroadcastSequencePlayer.PlayLevelSequenceByName("Start");
			ClearBroadcastTimer();
			BroadcastTimerHandle = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				BroadcastTimerHandle = null;
				BroadcastSequencePlayer.PlayLevelSequenceByName("Close");
			}), 5000f, (Stat)null, (string)null, true, 1f);
		}
	}

	private void OnBroadcastSequenceClose(string sequenceName)
	{
		if (sequenceName == "Close")
		{
			GetItem(5).SetUIActive(false);
		}
	}

	private void ClearBroadcastTimer()
	{
		if (BroadcastTimerHandle != null)
		{
			BroadcastTimerHandle.Remove();
			BroadcastTimerHandle = null;
		}
	}

	private void RefreshTimeText()
	{
		if (StartFlowTime == 0L)
		{
			return;
		}
		double num = (TimeUtil.Instance.GetServerTimeStamp() - (double)StartFlowTime) * TimeUtil.Instance.Millisecond;
		if (Time.Instance.FlowTimeDilation != 0f)
		{
			long num2 = (long)Math.Floor(num % TimeUtil.Instance.Hour / TimeUtil.Instance.Minute);
			string value = ((num2 < 10) ? "0" : "") + num2;
			long num3 = (long)Math.Floor(num % TimeUtil.Instance.Minute);
			string value2 = ((num3 < 10) ? "0" : "") + num3;
			long num4 = (long)Math.Floor((num - Math.Floor(num)) * 100.0);
			string value3 = ((num4 < 10) ? "0" : "") + num4;
			UUIText? text = GetText(2);
			if (text != null)
			{
				text.SetText($"{value}:{value2}:{value3}", true);
			}
		}
	}
}
