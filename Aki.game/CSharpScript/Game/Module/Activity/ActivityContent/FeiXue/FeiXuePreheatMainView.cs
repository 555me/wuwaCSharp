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

namespace CSharpScript.Game.Module.Activity.ActivityContent.FeiXue;

public class FeiXuePreheatMainView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeiXuePreheatMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0318: Unknown result type (might be due to invalid IL or missing references)
			//IL_031d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0324: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_0168: Unknown result type (might be due to invalid IL or missing references)
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_0207: Unknown result type (might be due to invalid IL or missing references)
			//IL_020c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0229: Unknown result type (might be due to invalid IL or missing references)
			//IL_022e: Unknown result type (might be due to invalid IL or missing references)
			//IL_024b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0250: Unknown result type (might be due to invalid IL or missing references)
			//IL_026d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0272: Unknown result type (might be due to invalid IL or missing references)
			//IL_028f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0294: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FeiXuePreheatMainView feiXuePreheatMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					feiXuePreheatMainView.PanelDay1L = new FeiXueDayLeftPanel();
					feiXuePreheatMainView.PanelDay2L = new FeiXueDayLeftPanel();
					feiXuePreheatMainView.PanelDay3L = new FeiXueDayLeftPanel();
					feiXuePreheatMainView.PanelDay4L = new FeiXueDayLeftPanel();
					feiXuePreheatMainView.PanelDay5L = new FeiXueDayLeftPanel();
					feiXuePreheatMainView.PanelDay6L = new FeiXueDayLeftPanel();
					feiXuePreheatMainView.PanelDay7L = new FeiXueDayLeftPanel();
					feiXuePreheatMainView.PanelDay1R = new FeiXueDayRightPanel();
					feiXuePreheatMainView.PanelDay2R = new FeiXueDayRightPanel();
					feiXuePreheatMainView.PanelDay3R = new FeiXueDayRightPanel();
					feiXuePreheatMainView.PanelDay4R = new FeiXueDayRightPanel();
					feiXuePreheatMainView.PanelDay5R = new FeiXueDayRightPanel();
					feiXuePreheatMainView.PanelDay6R = new FeiXueDayRightPanel();
					feiXuePreheatMainView.PanelDay7R = new FeiXueDayRightPanel();
					feiXuePreheatMainView.BtnGo = new FeiXueGoBtnItem();
					feiXuePreheatMainView.FeiXueCheckDetailItem = new FeiXueCheckDetailItem();
					UniTask val = UniTask.WhenAll(new UniTask[16]
					{
						feiXuePreheatMainView.PanelDay1L.CreateThenShowByActorAsync(((UActorComponent)feiXuePreheatMainView.GetItem(2)).GetOwner()),
						feiXuePreheatMainView.PanelDay2L.CreateThenShowByActorAsync(((UActorComponent)feiXuePreheatMainView.GetItem(5)).GetOwner()),
						feiXuePreheatMainView.PanelDay3L.CreateThenShowByActorAsync(((UActorComponent)feiXuePreheatMainView.GetItem(8)).GetOwner()),
						feiXuePreheatMainView.PanelDay4L.CreateThenShowByActorAsync(((UActorComponent)feiXuePreheatMainView.GetItem(11)).GetOwner()),
						feiXuePreheatMainView.PanelDay5L.CreateThenShowByActorAsync(((UActorComponent)feiXuePreheatMainView.GetItem(14)).GetOwner()),
						feiXuePreheatMainView.PanelDay6L.CreateThenShowByActorAsync(((UActorComponent)feiXuePreheatMainView.GetItem(17)).GetOwner()),
						feiXuePreheatMainView.PanelDay7L.CreateThenShowByActorAsync(((UActorComponent)feiXuePreheatMainView.GetItem(20)).GetOwner()),
						feiXuePreheatMainView.PanelDay1R.CreateThenShowByActorAsync(((UActorComponent)feiXuePreheatMainView.GetItem(3)).GetOwner()),
						feiXuePreheatMainView.PanelDay2R.CreateThenShowByActorAsync(((UActorComponent)feiXuePreheatMainView.GetItem(6)).GetOwner()),
						feiXuePreheatMainView.PanelDay3R.CreateThenShowByActorAsync(((UActorComponent)feiXuePreheatMainView.GetItem(9)).GetOwner()),
						feiXuePreheatMainView.PanelDay4R.CreateThenShowByActorAsync(((UActorComponent)feiXuePreheatMainView.GetItem(12)).GetOwner()),
						feiXuePreheatMainView.PanelDay5R.CreateThenShowByActorAsync(((UActorComponent)feiXuePreheatMainView.GetItem(15)).GetOwner()),
						feiXuePreheatMainView.PanelDay6R.CreateThenShowByActorAsync(((UActorComponent)feiXuePreheatMainView.GetItem(18)).GetOwner()),
						feiXuePreheatMainView.PanelDay7R.CreateThenShowByActorAsync(((UActorComponent)feiXuePreheatMainView.GetItem(21)).GetOwner()),
						feiXuePreheatMainView.BtnGo.CreateThenShowByActorAsync(((UActorComponent)feiXuePreheatMainView.GetItem(26)).GetOwner()),
						feiXuePreheatMainView.FeiXueCheckDetailItem.CreateThenShowByActorAsync(((UActorComponent)feiXuePreheatMainView.GetButton(29)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__26>(ref val2, ref this);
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
				feiXuePreheatMainView.PanelDayLeftList = new List<FeiXueDayLeftPanel> { feiXuePreheatMainView.PanelDay1L, feiXuePreheatMainView.PanelDay2L, feiXuePreheatMainView.PanelDay3L, feiXuePreheatMainView.PanelDay4L, feiXuePreheatMainView.PanelDay5L, feiXuePreheatMainView.PanelDay6L, feiXuePreheatMainView.PanelDay7L };
				feiXuePreheatMainView.PanelDayRightList = new List<FeiXueDayRightPanel> { feiXuePreheatMainView.PanelDay1R, feiXuePreheatMainView.PanelDay2R, feiXuePreheatMainView.PanelDay3R, feiXuePreheatMainView.PanelDay4R, feiXuePreheatMainView.PanelDay5R, feiXuePreheatMainView.PanelDay6R, feiXuePreheatMainView.PanelDay7R };
				feiXuePreheatMainView.PanelDayMiddleList = new List<UUISprite>
				{
					feiXuePreheatMainView.GetSprite(1),
					feiXuePreheatMainView.GetSprite(4),
					feiXuePreheatMainView.GetSprite(7),
					feiXuePreheatMainView.GetSprite(10),
					feiXuePreheatMainView.GetSprite(13),
					feiXuePreheatMainView.GetSprite(16),
					feiXuePreheatMainView.GetSprite(19)
				};
				AUIBaseActor? rootActor = feiXuePreheatMainView.RootActor;
				if (rootActor != null)
				{
					rootActor.OnSequencePlayEvent.Bind((Action<string, string>)feiXuePreheatMainView.OnPlaySequenceEvent);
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
	private struct _003CPlayAllDoneAnimation_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeiXuePreheatMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FeiXuePreheatMainView feiXuePreheatMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = feiXuePreheatMainView.LevelSequencePlayer.PlaySequenceAsync("Done_All", new CustomPromise<bool>());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayAllDoneAnimation_003Ed__31>(ref val2, ref this);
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
	private struct _003CPlayDoneAnimationByIndex_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeiXuePreheatMainView _003C_003E4__this;

		public int index;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FeiXuePreheatMainView feiXuePreheatMainView = _003C_003E4__this;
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
						goto IL_0131;
					}
					string sequenceTypeByIndex = feiXuePreheatMainView.GetSequenceTypeByIndex(index);
					val2 = feiXuePreheatMainView.LevelSequencePlayer.PlaySequenceAsync(sequenceTypeByIndex, new CustomPromise<bool>());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayDoneAnimationByIndex_003Ed__33>(ref val, ref this);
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
				List<FeiXuePreheatTaskData> taskDataList = feiXuePreheatMainView.ActivityData.GetTaskDataList();
				feiXuePreheatMainView.PanelDayLeftList[index].SetPanelItemActive(isFinish: true);
				feiXuePreheatMainView.RefreshMiddleShow(taskDataList);
				val2 = feiXuePreheatMainView.PanelDayRightList[index].PlayDoneSequence();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayDoneAnimationByIndex_003Ed__33>(ref val, ref this);
					return;
				}
				goto IL_0131;
				IL_0131:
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
	private struct _003CPlayQuestSequence_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeiXuePreheatMainView _003C_003E4__this;

		private int _003ClastDoingIndex_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01de: Unknown result type (might be due to invalid IL or missing references)
			//IL_016d: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Unknown result type (might be due to invalid IL or missing references)
			//IL_019e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FeiXuePreheatMainView feiXuePreheatMainView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					if (feiXuePreheatMainView.ActivityData != null)
					{
						int lastFinishedTaskIndex = feiXuePreheatMainView.ActivityData.GetLastFinishedTaskIndex();
						_003ClastDoingIndex_003E5__2 = feiXuePreheatMainView.ActivityData.GetFirstDoingTaskIndex();
						if (lastFinishedTaskIndex >= 0 && !feiXuePreheatMainView.ActivityData.GetHasPlayFinishAnimation(lastFinishedTaskIndex))
						{
							feiXuePreheatMainView.ActivityData.SetHasPlayFinishAnimation(lastFinishedTaskIndex);
							val2 = feiXuePreheatMainView.PlayDoneAnimationByIndex(lastFinishedTaskIndex);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayQuestSequence_003Ed__29>(ref val, ref this);
								return;
							}
							goto IL_00c1;
						}
						goto IL_00c8;
					}
					goto end_IL_000e;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c1;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0156;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_00c1:
					val.GetResult();
					goto IL_00c8;
					IL_00c8:
					if (_003ClastDoingIndex_003E5__2 >= 0 && !feiXuePreheatMainView.ActivityData.GetHasPlaySearchInAnimation(_003ClastDoingIndex_003E5__2))
					{
						feiXuePreheatMainView.ActivityData.SetHasPlaySearchInAnimation(_003ClastDoingIndex_003E5__2);
						val2 = feiXuePreheatMainView.PlaySearchInAnimationByIndex(_003ClastDoingIndex_003E5__2);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayQuestSequence_003Ed__29>(ref val, ref this);
							return;
						}
						goto IL_0156;
					}
					goto IL_015d;
					IL_015d:
					if (_003ClastDoingIndex_003E5__2 >= 0)
					{
						feiXuePreheatMainView.PlaySearchingLoopAnimationByIndex(_003ClastDoingIndex_003E5__2);
					}
					if (feiXuePreheatMainView.ActivityData.IsAllTaskDone() && !feiXuePreheatMainView.ActivityData.GetHasPlayAllDoneAnimation())
					{
						feiXuePreheatMainView.ActivityData.SetHasPlayAllDoneAnimation();
						val2 = feiXuePreheatMainView.PlayAllDoneAnimation();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayQuestSequence_003Ed__29>(ref val, ref this);
							return;
						}
						break;
					}
					goto end_IL_000e;
					IL_0156:
					val.GetResult();
					goto IL_015d;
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
	private struct _003CPlaySearchInAnimationByIndex_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeiXuePreheatMainView _003C_003E4__this;

		public int index;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FeiXuePreheatMainView feiXuePreheatMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = feiXuePreheatMainView.PanelDayRightList[index].PlaySearchInSequence();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlaySearchInAnimationByIndex_003Ed__34>(ref val2, ref this);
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
	private struct _003CPlaySearchingLoopAnimationByIndex_003Ed__35 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeiXuePreheatMainView _003C_003E4__this;

		public int index;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FeiXuePreheatMainView feiXuePreheatMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = feiXuePreheatMainView.PanelDayRightList[index].PlaySearchingLoopSequence();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlaySearchingLoopAnimationByIndex_003Ed__35>(ref val2, ref this);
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

	private PopupCaptionItem? CaptionItem;

	private FeiXueGoBtnItem? BtnGo;

	private FeiXueCheckDetailItem? FeiXueCheckDetailItem;

	private FeiXueDayLeftPanel? PanelDay1L;

	private FeiXueDayLeftPanel? PanelDay2L;

	private FeiXueDayLeftPanel? PanelDay3L;

	private FeiXueDayLeftPanel? PanelDay4L;

	private FeiXueDayLeftPanel? PanelDay5L;

	private FeiXueDayLeftPanel? PanelDay6L;

	private FeiXueDayLeftPanel? PanelDay7L;

	private FeiXueDayRightPanel? PanelDay1R;

	private FeiXueDayRightPanel? PanelDay2R;

	private FeiXueDayRightPanel? PanelDay3R;

	private FeiXueDayRightPanel? PanelDay4R;

	private FeiXueDayRightPanel? PanelDay5R;

	private FeiXueDayRightPanel? PanelDay6R;

	private FeiXueDayRightPanel? PanelDay7R;

	private List<FeiXueDayLeftPanel> PanelDayLeftList = new List<FeiXueDayLeftPanel>();

	private List<UUISprite> PanelDayMiddleList = new List<UUISprite>();

	private List<FeiXueDayRightPanel> PanelDayRightList = new List<FeiXueDayRightPanel>();

	private ActivityFeiXuePreheatData? ActivityData;

	private LevelSequencePlayer? LevelSequencePlayer;

	private readonly List<string> SequenceTypeMapping = new List<string> { "Done_1", "Done_2", "Done_3", "Done_4", "Done_5", "Done_6", "Done_7" };

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUISprite)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUISprite)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUISprite)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(10, typeof(UUISprite)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIItem)),
			(13, typeof(UUISprite)),
			(14, typeof(UUIItem)),
			(15, typeof(UUIItem)),
			(16, typeof(UUISprite)),
			(17, typeof(UUIItem)),
			(18, typeof(UUIItem)),
			(19, typeof(UUISprite)),
			(20, typeof(UUIItem)),
			(21, typeof(UUIItem)),
			(22, typeof(UUITexture)),
			(23, typeof(UUIButtonComponent)),
			(24, typeof(UUIItem)),
			(25, typeof(UUIText)),
			(26, typeof(UUIItem)),
			(27, typeof(UUIItem)),
			(28, typeof(UUIItem)),
			(29, typeof(UUIButtonComponent)),
			(30, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(23, new Action(OnClickRewardButton)),
			(29, new Action(OnClickCheckDetailButton))
		};
	}

	protected override void OnBeforeShow()
	{
		UiViewSequence.HideSequenceName = "HideView_01";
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
		CaptionItem = new PopupCaptionItem(GetItem(0));
		CaptionItem.SetCloseCallBack(OnCloseButtonClicked);
		CaptionItem.SetHelpBtnActive(state: true);
		CaptionItem.SetHelpCallBack(OnBtnHelpBtn);
		ActivityData = OpenParam as ActivityFeiXuePreheatData;
		if (ActivityData != null)
		{
			RefreshTaskItemView();
			RefreshCompleteShow();
			LevelSequencePlayer = new LevelSequencePlayer(RootItem);
			EventSystem.Instance.Add<int>(EEventName.RefreshCommonActivityRedDot, OnRefreshCommonActivityRedDot);
		}
	}

	protected override void OnAfterPlayStartSequence()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		PlayQuestSequence();
	}

	[AsyncStateMachine(typeof(_003CPlayQuestSequence_003Ed__29))]
	private UniTask PlayQuestSequence()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayQuestSequence_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayQuestSequence_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnPlaySequenceEvent(string sequenceName, string eventName)
	{
	}

	[AsyncStateMachine(typeof(_003CPlayAllDoneAnimation_003Ed__31))]
	private UniTask PlayAllDoneAnimation()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayAllDoneAnimation_003Ed__31 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayAllDoneAnimation_003Ed__31>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private string GetSequenceTypeByIndex(int index)
	{
		if (index >= SequenceTypeMapping.Count)
		{
			return "Done_1";
		}
		return SequenceTypeMapping[index];
	}

	[AsyncStateMachine(typeof(_003CPlayDoneAnimationByIndex_003Ed__33))]
	private UniTask PlayDoneAnimationByIndex(int index)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayDoneAnimationByIndex_003Ed__33 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.index = index;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayDoneAnimationByIndex_003Ed__33>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlaySearchInAnimationByIndex_003Ed__34))]
	private UniTask PlaySearchInAnimationByIndex(int index)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlaySearchInAnimationByIndex_003Ed__34 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.index = index;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlaySearchInAnimationByIndex_003Ed__34>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlaySearchingLoopAnimationByIndex_003Ed__35))]
	private UniTask PlaySearchingLoopAnimationByIndex(int index)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlaySearchingLoopAnimationByIndex_003Ed__35 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.index = index;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlaySearchingLoopAnimationByIndex_003Ed__35>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.RefreshCommonActivityRedDot, (Delegate)new Action<int>(OnRefreshCommonActivityRedDot));
	}

	private void OnRefreshCommonActivityRedDot(int id)
	{
		if (ActivityData != null && id == ActivityData.Id)
		{
			RefreshTaskItemView();
			RefreshCompleteShow();
		}
	}

	private void RefreshTaskItemView()
	{
		List<FeiXuePreheatTaskData> taskDataList = ActivityData.GetTaskDataList();
		RefreshLeftShow(taskDataList);
		RefreshMiddleShow(taskDataList);
		RefreshRightShow(taskDataList);
	}

	private void RefreshLeftShow(List<FeiXuePreheatTaskData> dataList)
	{
		if (dataList.Count != PanelDayLeftList.Count)
		{
			return;
		}
		int lastFinishedTaskIndex = ActivityData.GetLastFinishedTaskIndex();
		bool flag = lastFinishedTaskIndex >= 0 && !ActivityData.GetHasPlayFinishAnimation(lastFinishedTaskIndex);
		if (ActivityData.IsAllTaskDone() && !flag)
		{
			foreach (FeiXueDayLeftPanel panelDayLeft in PanelDayLeftList)
			{
				panelDayLeft.SetAllFinishState();
			}
			return;
		}
		for (int i = 0; i < dataList.Count; i++)
		{
			FeiXuePreheatTaskData feiXuePreheatTaskData = dataList[i];
			if (i == lastFinishedTaskIndex && !ActivityData.GetHasPlayFinishAnimation(lastFinishedTaskIndex))
			{
				PanelDayLeftList[i].SetPanelItemActive(isFinish: false);
			}
			else
			{
				PanelDayLeftList[i].SetPanelItemActive(feiXuePreheatTaskData.IsUnclaimed || feiXuePreheatTaskData.IsFinished);
			}
		}
	}

	private void RefreshMiddleShow(List<FeiXuePreheatTaskData> dataList)
	{
		if (dataList.Count != PanelDayMiddleList.Count)
		{
			return;
		}
		int lastFinishedTaskIndex = ActivityData.GetLastFinishedTaskIndex();
		for (int i = 0; i < dataList.Count; i++)
		{
			FeiXuePreheatTaskData feiXuePreheatTaskData = dataList[i];
			if (i == lastFinishedTaskIndex && !ActivityData.GetHasPlayFinishAnimation(lastFinishedTaskIndex))
			{
				((UUIItem)PanelDayMiddleList[i]).SetUIActive(false);
			}
			else
			{
				((UUIItem)PanelDayMiddleList[i]).SetUIActive(feiXuePreheatTaskData.IsUnclaimed || feiXuePreheatTaskData.IsFinished);
			}
		}
	}

	private void RefreshRightShow(List<FeiXuePreheatTaskData> dataList)
	{
		if (dataList.Count != PanelDayRightList.Count)
		{
			return;
		}
		int lastFinishedTaskIndex = ActivityData.GetLastFinishedTaskIndex();
		int firstDoingTaskIndex = ActivityData.GetFirstDoingTaskIndex();
		for (int i = 0; i < dataList.Count; i++)
		{
			FeiXuePreheatTaskData feiXuePreheatTaskData = dataList[i];
			EFeiXueQuestState eFeiXueQuestState = (feiXuePreheatTaskData.IsDoing ? EFeiXueQuestState.IsDoing : ((feiXuePreheatTaskData.IsUnclaimed || feiXuePreheatTaskData.IsFinished) ? EFeiXueQuestState.Finish : EFeiXueQuestState.Lock));
			if (i == lastFinishedTaskIndex && !ActivityData.GetHasPlayFinishAnimation(lastFinishedTaskIndex))
			{
				eFeiXueQuestState--;
			}
			else if (i == firstDoingTaskIndex && !ActivityData.GetHasPlaySearchInAnimation(firstDoingTaskIndex))
			{
				eFeiXueQuestState--;
			}
			PanelDayRightList[i].SetPanelItemActive(eFeiXueQuestState);
		}
	}

	private void RefreshCompleteShow()
	{
		bool flag = ActivityData.IsAllTaskDone();
		GetItem(24).SetUIActive(ActivityData.IsExistClaimableTask());
		GetText(25).SetText($"{ActivityData.GetFinishedTaskNum()}/{ActivityData.GetTotalTaskNum()}", true);
		bool flag2 = flag && ActivityData.GetHasPlayAllDoneAnimation();
		if (flag2)
		{
			GetItem(26).SetUIActive(false);
		}
		else
		{
			GetItem(26).SetUIActive(true);
			FeiXuePreheatTaskData feiXuePreheatTaskData = (flag ? ActivityData.GetLastTaskData() : ActivityData.GetBtnGoShowTaskData());
			if (feiXuePreheatTaskData != null)
			{
				BtnGo.RefreshBtnView(feiXuePreheatTaskData, ActivityData);
			}
		}
		FeiXueCheckDetailItem?.SetUiActive(flag2);
		GetItem(30).SetUIActive(!flag2);
		GetItem(27).SetUIActive(flag2);
		GetItem(28).SetUIActive(!flag2);
	}

	private void OnClickRewardButton()
	{
		UiManager.Instance.OpenView(EUiViewName.FeiXuePreheatRewardView, ActivityData);
	}

	private void OnCloseButtonClicked()
	{
		CloseMe();
	}

	private void OnBtnHelpBtn()
	{
		int helpId = ActivityData.GetHelpId();
		HelpController.Instance.OpenHelpById(helpId);
	}

	private void OnClickCheckDetailButton()
	{
		UiViewSequence.HideSequenceName = "HideView_02";
		InfoDisplayController.Instance.OpenInfoDisplay(71600010);
	}
}
