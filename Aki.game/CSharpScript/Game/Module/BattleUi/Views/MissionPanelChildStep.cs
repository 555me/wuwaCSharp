using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Quest;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class MissionPanelChildStep(EMissionItemView viewId, int stepId) : StepWithStatusItem(viewId, stepId), IStaticVariableResetter
{
	private enum EChildComponent
	{
		Root = 5,
		LockIcon,
		ProgressBar
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CEndShow_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MissionPanelChildStep _003C_003E4__this;

		public bool bSkipAnim;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MissionPanelChildStep missionPanelChildStep = _003C_003E4__this;
			try
			{
				Awaiter val2;
				Awaiter<bool> val;
				UniTask val3;
				switch (num)
				{
				default:
				{
					missionPanelChildStep.LevelSequencePlayer?.PlayLevelSequenceByName("Close");
					bool flag = missionPanelChildStep.CheckVisible();
					missionPanelChildStep.CloseSequencePromise = new CustomPromise<bool>();
					if (bSkipAnim || !flag)
					{
						missionPanelChildStep.LevelSequencePlayer.EndSequenceLastFrame("Close");
					}
					val = missionPanelChildStep.CloseSequencePromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CEndShow_003Ed__34>(ref val, ref this);
						return;
					}
					goto IL_00ce;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ce;
				case 1:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0133;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0133:
					val2.GetResult();
					val = missionPanelChildStep.HideAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CEndShow_003Ed__34>(ref val, ref this);
						return;
					}
					break;
					IL_00ce:
					val.GetResult();
					val3 = missionPanelChildStep.Refresh(null, null);
					val2 = val3.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CEndShow_003Ed__34>(ref val2, ref this);
						return;
					}
					goto IL_0133;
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
	private struct _003COnBeforeStartAsync_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MissionPanelChildStep _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private StepProgressBarController _003CprogressBarController_003E5__2;

		private void MoveNext()
		{
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MissionPanelChildStep missionPanelChildStep = _003C_003E4__this;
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
						goto IL_00f2;
					}
					val2 = ((StepBaseItem)missionPanelChildStep).OnBeforeStartAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__26>(ref val, ref this);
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
				UUIItem item = missionPanelChildStep.GetItem(7);
				if (item != null)
				{
					_003CprogressBarController_003E5__2 = new StepProgressBarController(item);
					val2 = _003CprogressBarController_003E5__2.CreateByResourceIdAsync("UiItem_MissionBar", item);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__26>(ref val, ref this);
						return;
					}
					goto IL_00f2;
				}
				goto end_IL_000e;
				IL_00f2:
				val.GetResult();
				missionPanelChildStep.StepControllers[EStepControllerType.ProgressBar] = _003CprogressBarController_003E5__2;
				_003CprogressBarController_003E5__2 = null;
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
	private struct _003COnConfigRefresh_003Ed__47 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MissionPanelChildStep _003C_003E4__this;

		public IMissionItemViewShowData showData;

		public MissionViewStepTextInfoBase config;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MissionPanelChildStep missionPanelChildStep = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = ((StepWithStatusItem)missionPanelChildStep).OnConfigRefresh(showData, config);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnConfigRefresh_003Ed__47>(ref val2, ref this);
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
				missionPanelChildStep.IsMeetPreCondition = true;
				missionPanelChildStep.UnlockAnimEventPlay = false;
				missionPanelChildStep.IsDeferHideForCompleteAnim = false;
				missionPanelChildStep.LastValidDescribeText = string.Empty;
				missionPanelChildStep.LevelSequencePlayer?.StopCurrentSequence(needEvent: true, toLastFrame: true);
				if (missionPanelChildStep.DeferHideForCompleteAnimDelayHandle != null)
				{
					TimerSystem.Instance.Remove(missionPanelChildStep.DeferHideForCompleteAnimDelayHandle);
					missionPanelChildStep.DeferHideForCompleteAnimDelayHandle = null;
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
	private struct _003COnReset_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MissionPanelChildStep _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MissionPanelChildStep missionPanelChildStep = _003C_003E4__this;
			try
			{
				Awaiter val;
				Awaiter<bool> val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_012a;
					}
					missionPanelChildStep.IsDeferHideForCompleteAnim = false;
					missionPanelChildStep.LastValidDescribeText = string.Empty;
					missionPanelChildStep.LevelSequencePlayer?.StopCurrentSequence(needEvent: true, toLastFrame: true);
					if (missionPanelChildStep.DeferHideForCompleteAnimDelayHandle != null)
					{
						TimerSystem.Instance.Remove(missionPanelChildStep.DeferHideForCompleteAnimDelayHandle);
						missionPanelChildStep.DeferHideForCompleteAnimDelayHandle = null;
					}
					val2 = missionPanelChildStep.HideAsync().GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnReset_003Ed__36>(ref val2, ref this);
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
				UUIItem? item = missionPanelChildStep.GetItem(5);
				if (item != null)
				{
					item.SetUIActive(false);
				}
				UniTask val3 = ((StepWithStatusItem)missionPanelChildStep).OnReset();
				val = val3.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnReset_003Ed__36>(ref val, ref this);
					return;
				}
				goto IL_012a;
				IL_012a:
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
	private struct _003CPlayUnlockAnim_003Ed__41 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MissionPanelChildStep _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MissionPanelChildStep missionPanelChildStep = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e9;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0190;
				}
				if (missionPanelChildStep.LevelSequencePlayer != null)
				{
					missionPanelChildStep.IsUnlockAnimPlaying = true;
					missionPanelChildStep.CurUnlockAnimEventTag = UnlockAnimEventPlayTag;
					EventSystem.Instance.Add<string>(EEventName.OnActivitySequenceEmitEvent, missionPanelChildStep.OnActivitySequenceEmitEvent);
					missionPanelChildStep.LevelSequencePlayer.StopCurrentSequence(needEvent: true, toLastFrame: true);
					missionPanelChildStep.LevelSequencePlayer.PlayLevelSequenceByName("Unlock");
					missionPanelChildStep.UnlockSequenceEventPromise = new CustomPromise<bool>();
					val = missionPanelChildStep.UnlockSequenceEventPromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPlayUnlockAnim_003Ed__41>(ref val, ref this);
						return;
					}
					goto IL_00e9;
				}
				goto end_IL_000e;
				IL_0190:
				val.GetResult();
				EventSystem.Instance.Remove(EEventName.OnActivitySequenceEmitEvent, (Delegate)new Action<string>(missionPanelChildStep.OnActivitySequenceEmitEvent));
				missionPanelChildStep.UnlockAnimEventPlay = false;
				missionPanelChildStep.IsUnlockAnimPlaying = false;
				missionPanelChildStep.IsMeetPreCondition = true;
				UUISprite? sprite = missionPanelChildStep.GetSprite(6);
				if (sprite != null)
				{
					((UUIItem)sprite).SetUIActive(false);
				}
				goto end_IL_000e;
				IL_00e9:
				val.GetResult();
				missionPanelChildStep.UnlockAnimEventPlay = true;
				UUIText? describeTextComp = missionPanelChildStep.DescribeTextComp;
				if (describeTextComp != null)
				{
					((UUIItem)describeTextComp).SetColor(missionPanelChildStep.WhiteColor);
				}
				if (missionPanelChildStep.Config is BehaviorTreeStepTextInfo behaviorTreeStepTextInfo)
				{
					behaviorTreeStepTextInfo.UsePreStateText = false;
				}
				missionPanelChildStep.UnlockSequenceEndPromise = new CustomPromise<bool>();
				val = missionPanelChildStep.UnlockSequenceEndPromise.Promise.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPlayUnlockAnim_003Ed__41>(ref val, ref this);
					return;
				}
				goto IL_0190;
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
	private struct _003CStartShow_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MissionPanelChildStep _003C_003E4__this;

		public bool bSkipAnim;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MissionPanelChildStep missionPanelChildStep = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0121;
					}
					val = missionPanelChildStep.ShowAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CStartShow_003Ed__33>(ref val, ref this);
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
				missionPanelChildStep.LevelSequencePlayer?.PlayLevelSequenceByName("Start");
				bool flag = missionPanelChildStep.CheckVisible();
				missionPanelChildStep.StartSequencePromise = new CustomPromise<bool>();
				if (bSkipAnim || !flag)
				{
					missionPanelChildStep.LevelSequencePlayer.EndSequenceLastFrame("Start");
				}
				val = missionPanelChildStep.StartSequencePromise.Promise.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CStartShow_003Ed__33>(ref val, ref this);
					return;
				}
				goto IL_0121;
				IL_0121:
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

	private const string UNLOCK_ANIM = "Unlock";

	private readonly FColor WhiteColor = FColor.FromHex("ECE5D8FF");

	private readonly FColor GrayColor = FColor.FromHex("ADADADFF");

	private readonly FColor GreenColor = FColor.FromHex("C9F797FF");

	protected LevelSequencePlayer? LevelSequencePlayer;

	private CustomPromise<bool>? StartSequencePromise;

	private CustomPromise<bool>? CloseSequencePromise;

	private CustomPromise<bool>? UnlockSequenceEndPromise;

	private CustomPromise<bool>? UnlockSequenceEventPromise;

	private Nullable CompletedColor;

	private Nullable FailedColor;

	private OneOf<string, EQuestScheduleType> CurType = OneOf<string, EQuestScheduleType>.op_Implicit((EQuestScheduleType)0);

	private bool IsMeetPreCondition = true;

	private bool IsUnlockAnimPlaying;

	private bool UnlockAnimEventPlay;

	private bool IsDeferHideForCompleteAnim;

	private TimerHandle? DeferHideForCompleteAnimDelayHandle;

	private string LastValidDescribeText = string.Empty;

	private static int UnlockAnimEventPlayTag;

	private int CurUnlockAnimEventTag;

	public override bool IsDescribeTextVisible
	{
		get
		{
			if (IsDeferHideForCompleteAnim)
			{
				return true;
			}
			return base.IsDescribeTextVisible;
		}
	}

	static MissionPanelChildStep()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		UnlockAnimEventPlayTag = 0;
	}

	public static void ResetStaticDefaultValue()
	{
		UnlockAnimEventPlayTag = 0;
	}

	protected override void OnRegisterComponent()
	{
		base.OnRegisterComponent();
		ComponentRegisterInfos.Add((5, typeof(UUIItem)));
		ComponentRegisterInfos.Add((6, typeof(UUISprite)));
		ComponentRegisterInfos.Add((7, typeof(UUIItem)));
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__26))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		base.OnStart();
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		LevelSequencePlayer.BindSequenceCloseEvent(OnSequenceClose);
		RootActor.OnSequencePlayEvent.Bind((Action<string, string>)OnSequencePlayEvent);
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUISprite? sprite = GetSprite(6);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(false);
		}
		UUIItem? item2 = GetItem(7);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		UActorComponent componentByClass = ((AActor)RootActor).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUISizeControlByOther.StaticClass()));
		UUISizeControlByOther val = (UUISizeControlByOther)(object)((componentByClass is UUISizeControlByOther) ? componentByClass : null);
		if (val != null)
		{
			val.bSizeZeroWhenNotActive = true;
		}
		else
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)73, "MissionPanelChildStep 无法获取UISizeControlByOther", default(ReadOnlySpan<(string, object)>));
		}
		UpdateRootVisibleByTextVisible();
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.OnActivitySequenceEmitEvent, (Delegate)new Action<string>(OnActivitySequenceEmitEvent));
		if (DeferHideForCompleteAnimDelayHandle != null)
		{
			TimerSystem.Instance.Remove(DeferHideForCompleteAnimDelayHandle);
			DeferHideForCompleteAnimDelayHandle = null;
		}
	}

	protected override void OnAfterShow()
	{
		LevelSequencePlayer?.ResumeSequence();
		UpdateRootVisibleByTextVisible();
	}

	protected override void OnAfterHide()
	{
		LevelSequencePlayer?.PauseSequence();
	}

	[AsyncStateMachine(typeof(_003CStartShow_003Ed__33))]
	public UniTask StartShow(bool bSkipAnim)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CStartShow_003Ed__33 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.bSkipAnim = bSkipAnim;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CStartShow_003Ed__33>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CEndShow_003Ed__34))]
	public UniTask EndShow(bool bSkipAnim)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CEndShow_003Ed__34 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.bSkipAnim = bSkipAnim;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CEndShow_003Ed__34>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override bool CheckVisible()
	{
		bool result = base.CheckVisible();
		UpdateRootVisibleByTextVisible();
		return result;
	}

	[AsyncStateMachine(typeof(_003COnReset_003Ed__36))]
	public override UniTask OnReset()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnReset_003Ed__36 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnReset_003Ed__36>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void UpdateStepInfo()
	{
		UpdateSpriteAndColor();
		UpdatePreCondition();
		base.UpdateStepInfo();
		if (DescribeTextVisible)
		{
			LastValidDescribeText = DescribeTextComp.GetText();
		}
		if (IsDeferHideForCompleteAnim)
		{
			DescribeTextComp.SetText(LastValidDescribeText, true);
			DescribeTextVisible = true;
		}
		UpdateRootVisibleByTextVisible();
		UpdateProgressBar();
	}

	private void UpdateProgressBar()
	{
	}

	private void UpdateRootVisibleByTextVisible()
	{
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(IsDescribeTextVisible);
		}
	}

	private void UpdatePreCondition()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (IsUnlockAnimPlaying)
		{
			return;
		}
		bool flag = CheckMeetPreCondition();
		if (IsMeetPreCondition == flag)
		{
			return;
		}
		if (flag)
		{
			UniTaskExtensions.Forget(PlayUnlockAnim());
			return;
		}
		IsMeetPreCondition = false;
		((UUIItem)DescribeTextComp).SetColor(GrayColor);
		UUISprite? sprite = GetSprite(6);
		if (sprite != null)
		{
			((UUIItem)sprite).SetAlpha(1f);
		}
		UUISprite? sprite2 = GetSprite(6);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(true);
		}
		if (Config is BehaviorTreeStepTextInfo behaviorTreeStepTextInfo)
		{
			behaviorTreeStepTextInfo.UsePreStateText = true;
		}
	}

	[AsyncStateMachine(typeof(_003CPlayUnlockAnim_003Ed__41))]
	public UniTask PlayUnlockAnim()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayUnlockAnim_003Ed__41 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayUnlockAnim_003Ed__41>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override bool CheckCanShowStatusRoot()
	{
		if (!IsMeetPreCondition)
		{
			return UnlockAnimEventPlay;
		}
		return base.CheckCanShowStatusRoot();
	}

	protected override bool CheckCanUpdateStatusNode()
	{
		return IsMeetPreCondition;
	}

	protected bool CheckMeetPreCondition()
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Invalid comparison between Unknown and I4
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Invalid comparison between Unknown and I4
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		if (!(Config is BehaviorTreeStepTextInfo behaviorTreeStepTextInfo))
		{
			return true;
		}
		BaseBehaviorTree behaviorTree = GeneralLogicTreeModel.Instance.GetBehaviorTree((ShowData?.Id).Value);
		if (behaviorTree == null || (int)behaviorTree.BtType == 1)
		{
			return true;
		}
		IQuestScheduleType questScheduleType = behaviorTreeStepTextInfo.QuestScheduleType;
		if ((int)questScheduleType.Type == 1)
		{
			IQuestScheduleType obj = ((questScheduleType is IQuestScheduleChildQuestCompleted) ? questScheduleType : null);
			ITitlePreState val = ((obj != null) ? ((IQuestScheduleChildQuestCompleted)obj).TitlePreState : null);
			if (val != null)
			{
				GeneralLogicTreeContext context = GeneralLogicTreeContext.Create(behaviorTree.BtType, behaviorTree.TreeIncId, behaviorTree.TreeConfigId);
				return LevelGeneralController.Instance.CheckConditionNew(val.SwitchConditions, null, context);
			}
		}
		return true;
	}

	private void UpdateSpriteAndColor()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Invalid comparison between Unknown and I4
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Invalid comparison between Unknown and I4
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Invalid comparison between Unknown and I4
		//IL_028f: Invalid comparison between Unknown and I4
		if (Config == null)
		{
			return;
		}
		OneOf<string, EQuestScheduleType> val = OneOf<string, EQuestScheduleType>.op_Implicit((EQuestScheduleType)0);
		if (Config is FishingEntrustStepTextInfo fishingEntrustStepTextInfo)
		{
			val = OneOf<string, EQuestScheduleType>.op_Implicit(fishingEntrustStepTextInfo.QuestScheduleType);
		}
		else if (Config is BehaviorTreeStepTextInfo { QuestScheduleType: not null } behaviorTreeStepTextInfo)
		{
			val = OneOf<string, EQuestScheduleType>.op_Implicit(behaviorTreeStepTextInfo.QuestScheduleType.Type);
		}
		if (CurType == val)
		{
			return;
		}
		CurType = val;
		if (val.IsT1)
		{
			if (val.AsT1 == "FishingEntrust")
			{
				CompletedColor = GreenColor;
				FailedColor = GrayColor;
				string resourcePath = UiResourceConfig.Instance.GetResourcePath("SP_MissionState");
				string resourcePath2 = UiResourceConfig.Instance.GetResourcePath("SP_MissionComplete");
				string resourcePath3 = UiResourceConfig.Instance.GetResourcePath("SP_MissionLose");
				SetSpriteByPath(resourcePath, StepStatusNode, setSize: true);
				SetSpriteByPath(resourcePath2, StepSuccess, setSize: true);
				SetSpriteByPath(resourcePath3, StepLose, setSize: true);
			}
			return;
		}
		EQuestScheduleType asT = val.AsT2;
		if ((int)asT != 1)
		{
			if (asT - 9 <= 1)
			{
				ETimeLeftIconType val2 = ((val == OneOf<string, EQuestScheduleType>.op_Implicit((EQuestScheduleType)10)) ? ((IQuestScheduleMeetCondition)((BehaviorTreeStepTextInfo)Config).QuestScheduleType).IconType : ((IQuestScheduleTimeLeft)((BehaviorTreeStepTextInfo)Config).QuestScheduleType).IconType);
				CompletedColor = WhiteColor;
				FailedColor = GrayColor;
				string resourceId = (((int)val2 == 1) ? "SP_DailyTowerStarBg" : "SP_ComStateOffline");
				string resourcePath4 = UiResourceConfig.Instance.GetResourcePath(resourceId);
				SetSpriteByPath(resourcePath4, StepStatusNode, setSize: true);
				string resourceId2 = (((int)val2 == 1) ? "SP_DailyTowerStar" : "SP_ComStateOnline");
				string resourcePath5 = UiResourceConfig.Instance.GetResourcePath(resourceId2);
				SetSpriteByPath(resourcePath5, StepSuccess, setSize: true);
				SetSpriteByPath(resourcePath4, StepLose, setSize: true);
			}
		}
		else
		{
			CompletedColor = GreenColor;
			FailedColor = GrayColor;
			string resourcePath6 = UiResourceConfig.Instance.GetResourcePath("SP_MissionState");
			string resourcePath7 = UiResourceConfig.Instance.GetResourcePath("SP_MissionComplete");
			string resourcePath8 = UiResourceConfig.Instance.GetResourcePath("SP_MissionLose");
			SetSpriteByPath(resourcePath6, StepStatusNode, setSize: true);
			SetSpriteByPath(resourcePath7, StepSuccess, setSize: true);
			SetSpriteByPath(resourcePath8, StepLose, setSize: true);
		}
	}

	protected override void OnStatusChanged(EStatusType status, EStepStatusRefreshReason reason)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Expected Obj, but got Unknown
		string text = null;
		switch (status)
		{
		case EStatusType.None:
			((UUIItem)DescribeTextComp).SetColor(WhiteColor);
			break;
		case EStatusType.Success:
			text = "Success";
			break;
		case EStatusType.Fail:
			text = "Fail";
			break;
		}
		if (!string.IsNullOrEmpty(text))
		{
			LevelSequencePlayer.StopCurrentSequence(needEvent: true, toLastFrame: true);
			LevelSequencePlayer.PlayLevelSequenceByName(text);
			if (reason != EStepStatusRefreshReason.StatusChange)
			{
				LevelSequencePlayer.EndSequenceLastFrame(text);
				IsDeferHideForCompleteAnim = !CheckOriginalTextVisible();
				if (IsDeferHideForCompleteAnim)
				{
					DeferHideForCompleteAnimDelayHandle = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
					{
						LevelSequencePlayer.PlayLevelSequenceByName("Close");
						DeferHideForCompleteAnimDelayHandle = null;
					}), 1000f, (Stat)null, (string)null, true, 1f);
				}
			}
			else
			{
				IsDeferHideForCompleteAnim = !CheckOriginalTextVisible();
			}
		}
		else
		{
			IsDeferHideForCompleteAnim = false;
		}
	}

	[AsyncStateMachine(typeof(_003COnConfigRefresh_003Ed__47))]
	protected override UniTask OnConfigRefresh(IMissionItemViewShowData showData, MissionViewStepTextInfoBase? config)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003COnConfigRefresh_003Ed__47 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.showData = showData;
		obj.config = config;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnConfigRefresh_003Ed__47>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private bool CheckOriginalTextVisible()
	{
		if (StepControllers.TryGetValue(EStepControllerType.MotionArtText, out StepControllerBase value) && value.Enable)
		{
			return false;
		}
		if (ShowData == null || Config == null)
		{
			return false;
		}
		if (StringUtils.IsBlank(MissionViewStepTextUtil.GetStepTextByConfig(ShowData.Id, Config)))
		{
			return false;
		}
		return true;
	}

	private void OnSequenceClose(string sequenceName)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		switch (sequenceName)
		{
		case "Success":
		{
			UUIText? describeTextComp2 = DescribeTextComp;
			if (describeTextComp2 != null)
			{
				((UUIItem)describeTextComp2).SetColor(CompletedColor.Value);
			}
			if (IsDeferHideForCompleteAnim && DeferHideForCompleteAnimDelayHandle == null)
			{
				LevelSequencePlayer.PlayLevelSequenceByName("Close");
			}
			break;
		}
		case "Fail":
		{
			UUIText? describeTextComp = DescribeTextComp;
			if (describeTextComp != null)
			{
				((UUIItem)describeTextComp).SetColor(FailedColor.Value);
			}
			if (IsDeferHideForCompleteAnim && DeferHideForCompleteAnimDelayHandle == null)
			{
				LevelSequencePlayer.PlayLevelSequenceByName("Close");
			}
			break;
		}
		case "Start":
		{
			CustomPromise<bool>? startSequencePromise = StartSequencePromise;
			if (startSequencePromise != null && startSequencePromise.IsPending)
			{
				StartSequencePromise.SetResult(true);
			}
			break;
		}
		case "Close":
		{
			CustomPromise<bool>? closeSequencePromise = CloseSequencePromise;
			if (closeSequencePromise != null && closeSequencePromise.IsPending)
			{
				CloseSequencePromise.SetResult(true);
			}
			IsDeferHideForCompleteAnim = false;
			if (DeferHideForCompleteAnimDelayHandle != null)
			{
				TimerSystem.Instance.Remove(DeferHideForCompleteAnimDelayHandle);
				DeferHideForCompleteAnimDelayHandle = null;
			}
			break;
		}
		case "Unlock":
		{
			CustomPromise<bool>? unlockSequenceEndPromise = UnlockSequenceEndPromise;
			if (unlockSequenceEndPromise != null && unlockSequenceEndPromise.IsPending)
			{
				UnlockSequenceEndPromise.SetResult(true);
			}
			break;
		}
		}
	}

	private void OnActivitySequenceEmitEvent(string sequenceName)
	{
		OnSequencePlayEvent(sequenceName, null);
	}

	private void OnSequencePlayEvent(string sequenceName, string _)
	{
		if (!(sequenceName == "Unlock"))
		{
			return;
		}
		if (CurUnlockAnimEventTag == UnlockAnimEventPlayTag)
		{
			CustomPromise<bool>? unlockSequenceEventPromise = UnlockSequenceEventPromise;
			if (unlockSequenceEventPromise != null && unlockSequenceEventPromise.IsPending)
			{
				UnlockSequenceEventPromise.SetResult(true);
			}
		}
		UnlockAnimEventPlayTag++;
	}
}
