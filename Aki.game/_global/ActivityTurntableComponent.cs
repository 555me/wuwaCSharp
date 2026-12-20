using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ActivityTurntableComponent : UiPanelBase
{
	private class EComponents
	{
		public const int Grid1 = 0;

		public const int Grid2 = 1;

		public const int Grid3 = 2;

		public const int Grid4 = 3;

		public const int Grid5 = 4;

		public const int Grid6 = 5;

		public const int Grid7 = 6;

		public const int Grid8 = 7;

		public const int Rotator = 8;
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass23_0
	{
		public ActivityTurntableComponent _003C_003E4__this;

		public float rotateAngle;

		public Action finishedCallback;

		internal void _003CRunTurntableAnimation_003Eb__0()
		{
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			UUIItem? item = _003C_003E4__this.GetItem(8);
			FRotator val = new FRotator(0f, 0f, 0f);
			item.SetUIRelativeRotation(ref val);
			_003C_003E4__this.RotateAllGridInner(rotateAngle);
			finishedCallback?.Invoke();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateRewardItem_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AActor itemActor;

		public ActivityTurntableComponent _003C_003E4__this;

		private ActivityTurntableGrid _003CrewardItem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityTurntableComponent activityTurntableComponent = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CrewardItem_003E5__2 = new ActivityTurntableGrid();
					UniTask val = _003CrewardItem_003E5__2.CreateThenShowByActorAsync(itemActor);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateRewardItem_003Ed__16>(ref val2, ref this);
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
				activityTurntableComponent.RewardItemList.Add(_003CrewardItem_003E5__2);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CrewardItem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CrewardItem_003E5__2 = null;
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
	private struct _003COnBeforeStartAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityTurntableComponent _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityTurntableComponent activityTurntableComponent = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					activityTurntableComponent.RewardItemList.Clear();
					int[] array = new int[8] { 0, 1, 2, 3, 4, 5, 6, 7 };
					List<UniTask> list = new List<UniTask>();
					int[] array2 = array;
					foreach (int name in array2)
					{
						list.Add(activityTurntableComponent.CreateRewardItem(((UActorComponent)activityTurntableComponent.GetItem(name)).GetOwner()));
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val2, ref this);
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
				activityTurntableComponent.LevelSequencePlayer = new LevelSequencePlayer(activityTurntableComponent.RootItem);
				activityTurntableComponent.AnimationRotateTime = ConfigCommonParamById.GetIntConfig("TurntableActivitytRotateLoopTime") ?? 500;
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
	private struct _003CPlayTurntableAnimation_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityTurntableComponent _003C_003E4__this;

		public string sequenceName;

		public bool blockClick;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityTurntableComponent activityTurntableComponent = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = activityTurntableComponent.LevelSequencePlayer.PlaySequenceAsync(sequenceName, new CustomPromise<bool>(), blockClick);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayTurntableAnimation_003Ed__29>(ref val2, ref this);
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
	private struct _003CRefresh_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public List<ITurntableReward> rewardList;

		public ActivityTurntableComponent _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityTurntableComponent activityTurntableComponent = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0100;
				}
				if (rewardList.Count == 8)
				{
					List<UniTask> list = new List<UniTask>();
					for (int i = 0; i < rewardList.Count; i++)
					{
						UniTask item = activityTurntableComponent.RewardItemList[i].Refresh(rewardList[i]);
						list.Add(item);
					}
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefresh_003Ed__20>(ref val, ref this);
						return;
					}
					goto IL_0100;
				}
				Log.Instance.Warn((ELogModule)202, (ELogAuthor)38, "[转盘活动] 转盘奖励数量配置不正确", new ReadOnlySpan<(string, object)>(("Count", (object)rewardList.Count)));
				goto end_IL_000e;
				IL_0100:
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
	private struct _003CRunTurntableAnimation_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityTurntableComponent _003C_003E4__this;

		public Action finishedCallback;

		public int rewardId;

		private _003C_003Ec__DisplayClass23_0 _003C_003E8__1;

		private bool _003CisSpecial_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityTurntableComponent activityTurntableComponent = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003C_003E8__1 = new _003C_003Ec__DisplayClass23_0();
					_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
					_003C_003E8__1.finishedCallback = finishedCallback;
					(float, bool, bool) rotateInfoByRewardId = activityTurntableComponent.GetRotateInfoByRewardId(rewardId);
					_003C_003E8__1.rotateAngle = rotateInfoByRewardId.Item1;
					_003CisSpecial_003E5__2 = rotateInfoByRewardId.Item2;
					bool item = rotateInfoByRewardId.Item3;
					activityTurntableComponent.AnimationRotateAngle = _003C_003E8__1.rotateAngle;
					string sequenceName = "Start01";
					if (_003CisSpecial_003E5__2)
					{
						sequenceName = "Start03";
					}
					else if (item)
					{
						sequenceName = "Start02";
					}
					UniTask val = activityTurntableComponent.PlayTurntableAnimation(sequenceName, blockClick: true);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRunTurntableAnimation_003Ed__23>(ref val2, ref this);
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
				Action action = () =>
				{
					//IL_001b: Unknown result type (might be due to invalid IL or missing references)
					//IL_0020: Unknown result type (might be due to invalid IL or missing references)
					UUIItem? item2 = _003C_003E8__1._003C_003E4__this.GetItem(8);
					FRotator val3 = new FRotator(0f, 0f, 0f);
					item2.SetUIRelativeRotation(ref val3);
					_003C_003E8__1._003C_003E4__this.RotateAllGridInner(_003C_003E8__1.rotateAngle);
					_003C_003E8__1.finishedCallback?.Invoke();
				};
				if (_003CisSpecial_003E5__2)
				{
					UiManager.Instance.OpenViewAsync(EUiViewName.ActivityTurntableRewardView, action);
				}
				else
				{
					action();
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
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

	private readonly List<ActivityTurntableGrid> RewardItemList = new List<ActivityTurntableGrid>();

	protected LevelSequencePlayer? LevelSequencePlayer;

	private TimerHandle? AnimationTimerId;

	private float AnimationTime;

	private float AnimationRotateAngle;

	private FRotator AnimationRotator = new FRotator();

	public bool Activate = true;

	private float AnimationRotateTime;

	private const int TURNTABLE_GRID_SIZE = 8;

	private const int ROTATE_DEFAULT_ANGLE = -90;

	private const int ROTATE_GRID_ANGLE = -45;

	private const int ROTATE_LOOP_ANIMATION_TIME = 500;

	private const string TURNTABLE_ROTATE_PARAM = "TurntableRotate";

	protected override void OnRegisterComponent()
	{
		int num = 9;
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
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__15))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateRewardItem_003Ed__16))]
	private UniTask CreateRewardItem(AActor itemActor)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateRewardItem_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.itemActor = itemActor;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateRewardItem_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		EventSystem.Instance.Add<string>(EEventName.OnActivitySequenceEmitEvent, OnActivitySequenceEmitEvent);
	}

	protected override void OnBeforeHide()
	{
		EventSystem.Instance.Remove(EEventName.OnActivitySequenceEmitEvent, (Delegate)new Action<string>(OnActivitySequenceEmitEvent));
	}

	protected override void OnBeforeDestroy()
	{
		RemoveAnimationTimer();
	}

	[AsyncStateMachine(typeof(_003CRefresh_003Ed__20))]
	public UniTask Refresh(List<ITurntableReward> rewardList)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefresh_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.rewardList = rewardList;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefresh_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnActivitySequenceEmitEvent(string param)
	{
		if (!(param != "TurntableRotate") && Activate)
		{
			StartRotateGrid(AnimationRotateAngle);
		}
	}

	public void RunTurntableByRewardId(int rewardId, Action? finishedCallback = null)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.ContinueWith(RunTurntableAnimation(rewardId, finishedCallback), (Action)(() =>
		{
			finishedCallback?.Invoke();
		}));
	}

	[AsyncStateMachine(typeof(_003CRunTurntableAnimation_003Ed__23))]
	private UniTask RunTurntableAnimation(int rewardId, Action? finishedCallback = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRunTurntableAnimation_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.rewardId = rewardId;
		obj.finishedCallback = finishedCallback;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRunTurntableAnimation_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private (float, bool, bool) GetRotateInfoByRewardId(int rewardId)
	{
		int num = -1;
		bool item = false;
		bool item2 = false;
		for (int i = 0; i < RewardItemList.Count; i++)
		{
			if (RewardItemList[i].RewardId == rewardId)
			{
				num = i;
				item = RewardItemList[i].IsSpecial;
				item2 = RewardItemList[i].IsGoldenQuality;
				break;
			}
		}
		if (num < 0)
		{
			return (-1f, item, item2);
		}
		return (-90 + -45 * num, item, item2);
	}

	private void StartRotateGrid(float rotateAngle)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected Obj, but got Unknown
		if (rotateAngle != 0f)
		{
			RotateAllGridInner(0f - rotateAngle);
			AnimationTime = 0f;
			AnimationTimerId = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)((float deltaTime) =>
			{
				RunAnimationTimer(deltaTime, rotateAngle);
			}), 20f, 1f, (Stat)null, (string)null, true);
		}
	}

	private void RotateAllGridInner(float changeAngle)
	{
		foreach (ActivityTurntableGrid rewardItem in RewardItemList)
		{
			rewardItem.Rotate(changeAngle);
		}
	}

	private void RunAnimationTimer(float deltaTime, float totalAngle)
	{
		AnimationTime += deltaTime;
		float num = Math.Min(AnimationTime / AnimationRotateTime, 1f);
		AnimationRotator.Pitch = 0f;
		AnimationRotator.Roll = 0f;
		AnimationRotator.Yaw = num * totalAngle;
		GetItem(8).SetUIRelativeRotation(ref AnimationRotator);
		if (AnimationTime >= AnimationRotateTime)
		{
			RemoveAnimationTimer();
		}
	}

	private void RemoveAnimationTimer()
	{
		if (TimerSystem.GameplayTimeInstance.Has(AnimationTimerId))
		{
			TimerSystem.GameplayTimeInstance.Remove(AnimationTimerId);
			AnimationTimerId = null;
			AnimationTime = 0f;
		}
	}

	[AsyncStateMachine(typeof(_003CPlayTurntableAnimation_003Ed__29))]
	private UniTask PlayTurntableAnimation(string sequenceName, bool blockClick = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayTurntableAnimation_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.sequenceName = sequenceName;
		obj.blockClick = blockClick;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayTurntableAnimation_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public ActivityTurntableComponent()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
	}
}
