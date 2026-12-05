using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class DeadEyeModeView(UiViewInfo UiViewInfo) : UiTickViewBase(UiViewInfo)
{
	private class EViewComponent
	{
		public const int AimItem = 0;

		public const int AimTargetItemRoot = 1;

		public const int ProgressItem = 2;

		public const int ProgressItem2 = 3;

		public const int AllLockedTips = 4;

		public const int LaunchBtn = 5;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitAimItem_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DeadEyeModeView _003C_003E4__this;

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
			DeadEyeModeView deadEyeModeView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					deadEyeModeView.AimItem = new DeadEyeAimItem();
					UniTask val = deadEyeModeView.AimItem.CreateByActorAsync(((UActorComponent)deadEyeModeView.GetItem(0)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitAimItem_003Ed__15>(ref val2, ref this);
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
	private struct _003CInitProgressItem_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DeadEyeModeView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DeadEyeModeView deadEyeModeView = _003C_003E4__this;
			try
			{
				Awaiter val3;
				if (num != 0)
				{
					deadEyeModeView.DeadEyeProgressItem = new DeadEyeProgressItem();
					bool flag = MotorcycleDevelopModel.Instance.IsLinkTimeNodeActivated();
					UUIItem item = deadEyeModeView.GetItem(2);
					UUIItem item2 = deadEyeModeView.GetItem(3);
					item.SetUIActive(!flag);
					item2.SetUIActive(flag);
					UUIItem val = (flag ? item2 : item);
					UniTask val2 = deadEyeModeView.DeadEyeProgressItem.CreateByActorAsync(((UActorComponent)val).GetOwner());
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitProgressItem_003Ed__16>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val3.GetResult();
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
	private struct _003CInitTargetItems_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DeadEyeModeView _003C_003E4__this;

		public IEnumerable<EntityHandle> targetEntityHandles;

		public IEnumerable<Vector> targetLocations;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_0186: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DeadEyeModeView deadEyeModeView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					deadEyeModeView.TargetItem.Clear();
					UUIItem item = deadEyeModeView.GetItem(1);
					List<UniTask> list = new List<UniTask>();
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
									DeadEyeTargetItem deadEyeTargetItem = new DeadEyeTargetItem(component.ActorLocation, deadEyeModeView.AimItem.GetAimRange(), current);
									list.Add(deadEyeTargetItem.CreateByResourceIdAsync("UiItem_LaHaiLuoTiaoTaiPointNew", item));
									deadEyeModeView.TargetItem.Add(deadEyeTargetItem);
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
							DeadEyeTargetItem deadEyeTargetItem2 = new DeadEyeTargetItem(enumerator2.Current.ToUeVector(false), deadEyeModeView.AimItem.GetAimRange());
							list.Add(deadEyeTargetItem2.CreateThenShowByResourceIdAsync("UiItem_LaHaiLuoTiaoTaiPointNew", item));
							deadEyeModeView.TargetItem.Add(deadEyeTargetItem2);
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
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitTargetItems_003Ed__17>(ref val2, ref this);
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
	private struct _003CLaunchImp_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DeadEyeModeView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DeadEyeModeView deadEyeModeView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					List<DeadEyeTargetItem>.Enumerator enumerator = deadEyeModeView.TargetItem.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							DeadEyeTargetItem current = enumerator.Current;
							if (!current.IsLocked)
							{
								list.Add(UniTask<bool>.op_Implicit(current.HideAsync()));
							}
							else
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
					if (deadEyeModeView.AimItem != null)
					{
						list.Add(UniTask<bool>.op_Implicit(deadEyeModeView.AimItem.HideAsync()));
					}
					if (deadEyeModeView.DeadEyeProgressItem != null)
					{
						list.Add(UniTask<bool>.op_Implicit(deadEyeModeView.DeadEyeProgressItem.HideAsync()));
					}
					deadEyeModeView.ButtonSequencePlayer?.PlayLevelSequenceByName("Close");
					if (deadEyeModeView.TipsSequencePlayer != null)
					{
						CustomPromise<bool> stopPromise = new CustomPromise<bool>();
						deadEyeModeView.TipsSequencePlayer.PlaySequenceAsync("Close", stopPromise);
					}
					DeadEyeModeModel.Instance.EnterNextStage();
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLaunchImp_003Ed__22>(ref val2, ref this);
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

		public DeadEyeModeView _003C_003E4__this;

		private List<EntityHandle> _003CfocusEntities_003E5__2;

		private List<Vector> _003CtargetLocations_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0196: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DeadEyeModeView deadEyeModeView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
				{
					UUIItem item = deadEyeModeView.GetItem(4);
					deadEyeModeView.TipsSequencePlayer = new LevelSequencePlayer(item);
					item.SetUIActive(false);
					UUIButtonComponent button = deadEyeModeView.GetButton(5);
					deadEyeModeView.ButtonSequencePlayer = new LevelSequencePlayer(TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)button).RootUIComp));
					DeadEyeModeModel instance = DeadEyeModeModel.Instance;
					_003CfocusEntities_003E5__2 = instance.GetFocusEntities();
					_003CtargetLocations_003E5__3 = instance.GetTargetLocations();
					val2 = deadEyeModeView.InitAimItem();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_00d5;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d5;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0137;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0137:
					val.GetResult();
					val2 = deadEyeModeView.InitTargetItems(_003CfocusEntities_003E5__2, _003CtargetLocations_003E5__3);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
						return;
					}
					break;
					IL_00d5:
					val.GetResult();
					val2 = deadEyeModeView.InitProgressItem();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_0137;
				}
				val.GetResult();
				deadEyeModeView.CurrentLockedCount = 0;
				UUIButtonComponent? button2 = deadEyeModeView.GetButton(5);
				if (button2 != null)
				{
					((ULGUIBehaviour)button2).SetEnable(false);
				}
				EventSystem.Instance.Add(EEventName.DeadEyeModeTargetPointLocked, (Action)deadEyeModeView.OnTargetPointLocked);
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
	private struct _003CPlayTargetItemStartSequence_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DeadEyeModeView _003C_003E4__this;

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
			DeadEyeModeView deadEyeModeView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					deadEyeModeView.TargetItem[deadEyeModeView.PlayStartSequenceTargetItemIndex].ShowAsync();
					UniTask val = TimerSystem.GameplayTimeInstance.Wait(200f, (Stat)null);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayTargetItemStartSequence_003Ed__20>(ref val2, ref this);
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
				deadEyeModeView.PlayStartSequenceTargetItemIndex++;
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

	private DeadEyeAimItem? AimItem;

	private DeadEyeProgressItem? DeadEyeProgressItem;

	private readonly List<DeadEyeTargetItem> TargetItem = new List<DeadEyeTargetItem>();

	private int PlayStartSequenceTargetItemIndex;

	private int CurrentLockedCount;

	private LevelSequencePlayer? ButtonSequencePlayer;

	private LevelSequencePlayer? TipsSequencePlayer;

	protected override void OnRegisterComponent()
	{
		int num = 6;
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
		span[num2] = (5, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (5, new Action(OnLaunchButtonClick));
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
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		ShowTargetItemList();
		DeadEyeProgressItem?.Show();
		DeadEyeAimItem? aimItem = AimItem;
		if (aimItem != null)
		{
			UniTaskExtensions.Forget<bool>(aimItem.ShowAsync());
		}
	}

	protected override void OnAfterDestroy()
	{
		EventSystem.Instance.Remove(EEventName.DeadEyeModeTargetPointLocked, (Action)OnTargetPointLocked);
		DeadEyeModeModel.Instance.EnterNextStage();
	}

	protected override void OnTick(float delta)
	{
		foreach (DeadEyeTargetItem item in TargetItem)
		{
			item.OnTick(delta);
		}
		DeadEyeProgressItem?.OnTick(delta);
		if (DeadEyeModeModel.Instance.CurrentEnergy == 0f)
		{
			OnLaunchButtonClick();
		}
	}

	private void OnTargetPointLocked()
	{
		CurrentLockedCount = 0;
		foreach (DeadEyeTargetItem item2 in TargetItem)
		{
			if (item2.IsLocked)
			{
				CurrentLockedCount++;
			}
		}
		bool flag = CurrentLockedCount == TargetItem.Count;
		UUIButtonComponent? button = GetButton(5);
		if (button != null)
		{
			((ULGUIBehaviour)button).SetEnable(CurrentLockedCount > 0);
		}
		if (flag && DeadEyeModeModel.Instance.CurDeadEyeModeStage == EDeadEyeModeStage.AimInput)
		{
			UUIItem? item = GetItem(4);
			if (item != null)
			{
				item.SetUIActive(true);
			}
			TipsSequencePlayer?.PlayLevelSequenceByName("Start");
		}
	}

	[AsyncStateMachine(typeof(_003CInitAimItem_003Ed__15))]
	private UniTask InitAimItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitAimItem_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitAimItem_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitProgressItem_003Ed__16))]
	private UniTask InitProgressItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitProgressItem_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitProgressItem_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitTargetItems_003Ed__17))]
	private UniTask InitTargetItems(IEnumerable<EntityHandle> targetEntityHandles, IEnumerable<Vector> targetLocations)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CInitTargetItems_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.targetEntityHandles = targetEntityHandles;
		obj.targetLocations = targetLocations;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitTargetItems_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ShowTargetItemList()
	{
		TargetItem.Sort((DeadEyeTargetItem a, DeadEyeTargetItem b) =>
		{
			double x = a.GetScreenPositionWithoutClamp().X;
			double x2 = b.GetScreenPositionWithoutClamp().X;
			if (x < x2)
			{
				return -1;
			}
			return (x > x2) ? 1 : 0;
		});
		PlayStartSequenceTargetItemIndex = 0;
		if (TargetItem.Count != 0)
		{
			ShowTargetItemImp();
		}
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

	[AsyncStateMachine(typeof(_003CPlayTargetItemStartSequence_003Ed__20))]
	private UniTask PlayTargetItemStartSequence()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayTargetItemStartSequence_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayTargetItemStartSequence_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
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

	[AsyncStateMachine(typeof(_003CLaunchImp_003Ed__22))]
	private UniTask LaunchImp()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLaunchImp_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLaunchImp_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
