using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class DeadEyeFloaterShooterView(UiViewInfo ViewInfo) : UiTickViewBase(ViewInfo)
{
	private class EViewComponent
	{
		public const int AimItem = 0;

		public const int AimTargetItemRoot = 1;

		public const int LaunchBtn = 2;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitAimItem_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DeadEyeFloaterShooterView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DeadEyeFloaterShooterView deadEyeFloaterShooterView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					deadEyeFloaterShooterView.AimItem = new DeadEyeAimItem();
					UniTask val = deadEyeFloaterShooterView.AimItem.CreateByActorAsync(((UActorComponent)deadEyeFloaterShooterView.GetItem(0)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitAimItem_003Ed__13>(ref val2, ref this);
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
	private struct _003CInitTargetItems_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DeadEyeFloaterShooterView _003C_003E4__this;

		public IReadOnlyList<EntityHandle> targetEntityHandles;

		public IReadOnlyList<Vector> targetLocations;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0198: Unknown result type (might be due to invalid IL or missing references)
			//IL_019d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0180: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DeadEyeFloaterShooterView deadEyeFloaterShooterView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					deadEyeFloaterShooterView.TargetItem.Clear();
					UUIItem item = deadEyeFloaterShooterView.GetItem(1);
					List<UniTask> list = new List<UniTask>(targetEntityHandles.Count + targetLocations.Count);
					IEnumerator<EntityHandle> enumerator = targetEntityHandles.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							EntityHandle current = enumerator.Current;
							if (!current.Valid)
							{
								continue;
							}
							WorldEntity? entity = current.Entity;
							if (entity != null && ((Entity)entity).IsInit)
							{
								BaseActorComponent component = ((Entity)current.Entity).GetComponent<BaseActorComponent>();
								if (component != null)
								{
									DeadEyeFloaterShooterTargetItem deadEyeFloaterShooterTargetItem = new DeadEyeFloaterShooterTargetItem(component.ActorLocation, deadEyeFloaterShooterView.AimItem.GetAimRange(), current);
									list.Add(deadEyeFloaterShooterTargetItem.CreateByResourceIdAsync("UiItem_PointNew", item));
									deadEyeFloaterShooterView.TargetItem.Add(deadEyeFloaterShooterTargetItem);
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
					IEnumerator<Vector> enumerator2 = targetLocations.GetEnumerator();
					try
					{
						while (enumerator2.MoveNext())
						{
							DeadEyeFloaterShooterTargetItem deadEyeFloaterShooterTargetItem2 = new DeadEyeFloaterShooterTargetItem(enumerator2.Current.ToUeVector(false), deadEyeFloaterShooterView.AimItem.GetAimRange());
							list.Add(deadEyeFloaterShooterTargetItem2.CreateThenShowByResourceIdAsync("UiItem_PointNew", item));
							deadEyeFloaterShooterView.TargetItem.Add(deadEyeFloaterShooterTargetItem2);
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator2?.Dispose();
						}
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitTargetItems_003Ed__14>(ref val2, ref this);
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
	private struct _003CLaunchImp_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DeadEyeFloaterShooterView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DeadEyeFloaterShooterView deadEyeFloaterShooterView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					List<DeadEyeFloaterShooterTargetItem>.Enumerator enumerator = deadEyeFloaterShooterView.TargetItem.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							DeadEyeFloaterShooterTargetItem current = enumerator.Current;
							if (!current.IsLocked)
							{
								list.Add(current.PlayClickSequence());
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					if (deadEyeFloaterShooterView.AimItem != null)
					{
						list.Add(UniTask<bool>.op_Implicit(deadEyeFloaterShooterView.AimItem.HideAsync()));
					}
					deadEyeFloaterShooterView.ButtonSequencePlayer?.PlayLevelSequenceByName("Close");
					DeadEyeModeModel.Instance.EnterNextStage();
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLaunchImp_003Ed__19>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DeadEyeFloaterShooterView _003C_003E4__this;

		private List<EntityHandle> _003CfocusEntities_003E5__2;

		private List<Vector> _003CtargetLocations_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DeadEyeFloaterShooterView deadEyeFloaterShooterView = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_011d;
					}
					UUIButtonComponent button = deadEyeFloaterShooterView.GetButton(2);
					deadEyeFloaterShooterView.ButtonSequencePlayer = new LevelSequencePlayer(TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)button).RootUIComp));
					DeadEyeModeModel instance = DeadEyeModeModel.Instance;
					_003CfocusEntities_003E5__2 = instance.GetFocusEntities();
					_003CtargetLocations_003E5__3 = instance.GetTargetLocations();
					val2 = deadEyeFloaterShooterView.InitAimItem();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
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
				val2 = deadEyeFloaterShooterView.InitTargetItems(_003CfocusEntities_003E5__2, _003CtargetLocations_003E5__3);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
					return;
				}
				goto IL_011d;
				IL_011d:
				val.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CfocusEntities_003E5__2 = null;
				_003CtargetLocations_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CfocusEntities_003E5__2 = null;
			_003CtargetLocations_003E5__3 = null;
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
	private struct _003CPlayTargetItemStartSequence_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DeadEyeFloaterShooterView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DeadEyeFloaterShooterView deadEyeFloaterShooterView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					deadEyeFloaterShooterView.TargetItem[deadEyeFloaterShooterView.PlayStartSequenceTargetItemIndex].ShowAsync();
					UniTask val = TimerSystem.GameplayTimeInstance.Wait(200f, (Stat)null);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayTargetItemStartSequence_003Ed__16>(ref val2, ref this);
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
				deadEyeFloaterShooterView.PlayStartSequenceTargetItemIndex++;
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

	private const string END_AUDIO_NAME = "play_sfx_motorcycle_dead_eye_slow_motion_end";

	private DeadEyeAimItem? AimItem;

	private readonly List<DeadEyeFloaterShooterTargetItem> TargetItem = new List<DeadEyeFloaterShooterTargetItem>();

	private int PlayStartSequenceTargetItemIndex;

	private int CurrentLockedCount;

	private LevelSequencePlayer? ButtonSequencePlayer;

	private float CurrentDelayTime;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnLaunchButtonClick));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__10))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAfterShow()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		DeadEyeAimItem? aimItem = AimItem;
		if (aimItem != null)
		{
			UniTaskExtensions.Forget<bool>(aimItem.ShowAsync());
		}
	}

	protected override void OnTick(float delta)
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		CurrentLockedCount = 0;
		CurrentDelayTime += delta;
		foreach (DeadEyeFloaterShooterTargetItem item in TargetItem)
		{
			item.OnTick(delta);
			if (item.IsLocked)
			{
				CurrentLockedCount++;
			}
		}
		bool uIActive = CurrentLockedCount == TargetItem.Count;
		UUIButtonComponent? button = GetButton(2);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(uIActive);
		}
		if ((double)CurrentDelayTime * TimeUtil.Instance.Millisecond * (double)DeadEyeModeModel.Instance.TimeConsumption >= (double)DeadEyeModeModel.Instance.MaxEnergy)
		{
			OnLaunchButtonClick();
		}
	}

	[AsyncStateMachine(typeof(_003CInitAimItem_003Ed__13))]
	private UniTask InitAimItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitAimItem_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitAimItem_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitTargetItems_003Ed__14))]
	private UniTask InitTargetItems(IReadOnlyList<EntityHandle> targetEntityHandles, IReadOnlyList<Vector> targetLocations)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CInitTargetItems_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.targetEntityHandles = targetEntityHandles;
		obj.targetLocations = targetLocations;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitTargetItems_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ShowTargetItemImp()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if (PlayStartSequenceTargetItemIndex < TargetItem.Count)
		{
			UniTaskExtensions.ContinueWith(PlayTargetItemStartSequence(), (Action)ShowTargetItemImp);
		}
	}

	[AsyncStateMachine(typeof(_003CPlayTargetItemStartSequence_003Ed__16))]
	private UniTask PlayTargetItemStartSequence()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayTargetItemStartSequence_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayTargetItemStartSequence_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAfterDestroy()
	{
		AudioSystem.Instance.PostEvent("play_sfx_motorcycle_dead_eye_slow_motion_end");
		DeadEyeModeModel.Instance.EnterNextStage();
	}

	private void OnLaunchButtonClick()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		if ((DeadEyeModeModel.Instance.CurrentEnergy == 0f || CurrentLockedCount != 0) && DeadEyeModeModel.Instance.CurDeadEyeModeStage != EDeadEyeModeStage.WaitSettlement)
		{
			UniTaskExtensions.ContinueWith(LaunchImp(), (Action)(() =>
			{
				CloseMe();
			}));
		}
	}

	[AsyncStateMachine(typeof(_003CLaunchImp_003Ed__19))]
	private UniTask LaunchImp()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLaunchImp_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLaunchImp_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
