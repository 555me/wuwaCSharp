using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Core.Framework;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;

namespace CSharpScript.Game.Module.CiacconaGal;

[TickController(0)]
public class CiacconaGalController : ControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExitAvg_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CiacconaGalController _003C_003E4__this;

		private int _003CchapterId_003E5__2;

		private int _003CsubEndingId_003E5__3;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0195: Unknown result type (might be due to invalid IL or missing references)
			//IL_019a: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0200: Unknown result type (might be due to invalid IL or missing references)
			//IL_0205: Unknown result type (might be due to invalid IL or missing references)
			//IL_020d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CiacconaGalController ciacconaGalController = _003C_003E4__this;
			try
			{
				UniTask val3;
				Awaiter val2;
				Awaiter<bool> val;
				CiacconaGalSubEndingData? subEndingDataById2;
				switch (num)
				{
				default:
				{
					_003CchapterId_003E5__2 = ciacconaGalController.GalPlayer.CurHandlingChapterId;
					int curHandlingStepId = ciacconaGalController.GalPlayer.CurHandlingStepId;
					CiacconaGalStepData stepDataById = CiacconaGalModel.Instance.GetStepDataById(curHandlingStepId);
					_003CsubEndingId_003E5__3 = stepDataById.SubEndingId;
					CiacconaGalSubEndingData subEndingDataById = CiacconaGalModel.Instance.GetSubEndingDataById(_003CsubEndingId_003E5__3);
					if (!subEndingDataById.IsFinished || subEndingDataById.IsFaked)
					{
						int id = CiacconaGalModel.Instance.ActivityData.Id;
						val3 = ciacconaGalController.RequestFinishChapterSubEnding(id, _003CchapterId_003E5__2, _003CsubEndingId_003E5__3);
						val2 = val3.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExitAvg_003Ed__24>(ref val2, ref this);
							return;
						}
						goto IL_00f6;
					}
					ciacconaGalController.OpenChapterViewById(_003CchapterId_003E5__2, EUiViewName.CiacconaGalView);
					break;
				}
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f6;
				case 1:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01b1;
				case 2:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_021c;
					}
					IL_00f6:
					val2.GetResult();
					subEndingDataById2 = CiacconaGalModel.Instance.GetSubEndingDataById(_003CsubEndingId_003E5__3);
					if (subEndingDataById2 != null && subEndingDataById2.ShouldExitOnFirstFinish)
					{
						val3 = UniTask.WhenAll((IEnumerable<UniTask>)new List<UniTask>
						{
							UniTask<bool>.op_Implicit(UiManager.Instance.CloseViewAsync(EUiViewName.CiacconaGalChapterView)),
							UniTask<bool>.op_Implicit(UiManager.Instance.CloseViewAsync(EUiViewName.CiacconaGalChapterEntryView))
						});
						val2 = val3.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExitAvg_003Ed__24>(ref val2, ref this);
							return;
						}
						goto IL_01b1;
					}
					ciacconaGalController.OpenChapterViewById(_003CchapterId_003E5__2, EUiViewName.CiacconaGalView);
					break;
					IL_01b1:
					val2.GetResult();
					val = UiManager.Instance.CloseViewAsync(EUiViewName.CiacconaGalView).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CExitAvg_003Ed__24>(ref val, ref this);
						return;
					}
					goto IL_021c;
					IL_021c:
					val.GetResult();
					break;
				}
				EventSystem.Instance.Emit(EEventName.NotifyBtCiacconaChapterFinish, _003CchapterId_003E5__2, _003CsubEndingId_003E5__3);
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
	private struct _003COpenChapterEntryViewAsync_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int activityId;

		public CiacconaGalController _003C_003E4__this;

		public ECiacconaEntryType from;

		private Awaiter<int?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CiacconaGalController ciacconaGalController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<int?> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0094;
				}
				CiacconaGalActivityData activityDataById = CiacconaGalModel.Instance.GetActivityDataById(activityId);
				if (activityDataById != null)
				{
					val = UiManager.Instance.OpenViewAsync(EUiViewName.CiacconaGalChapterEntryView, activityDataById).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003COpenChapterEntryViewAsync_003Ed__22>(ref val, ref this);
						return;
					}
					goto IL_0094;
				}
				result = false;
				goto end_IL_000e;
				IL_0094:
				int? result2 = val.GetResult();
				ciacconaGalController.ReportEnterChapterEntryView(from);
				result = result2.HasValue;
				end_IL_000e:;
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
	private struct _003COpenChapterViewAsync_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int chapterId;

		public CiacconaGalController _003C_003E4__this;

		private Awaiter<int?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CiacconaGalController ciacconaGalController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<int?> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a5;
				}
				CiacconaGalChapterData chapterDataById = CiacconaGalModel.Instance.GetChapterDataById(chapterId);
				if (chapterDataById != null)
				{
					ciacconaGalController.GalPlayer.CurHandlingChapterId = chapterId;
					val = UiManager.Instance.OpenViewAsync(EUiViewName.CiacconaGalChapterView, chapterDataById).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003COpenChapterViewAsync_003Ed__18>(ref val, ref this);
						return;
					}
					goto IL_00a5;
				}
				result = false;
				goto end_IL_000e;
				IL_00a5:
				result = val.GetResult().HasValue;
				end_IL_000e:;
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
	private struct _003CRequestFinishChapterSubEnding_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int activityId;

		public int chapterId;

		public int subEndingId;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Expected Obj, but got Unknown
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					AddChapterResultRequest val = AddChapterResultRequest.Create();
					val.ActivityId = activityId;
					val.ChapterId = chapterId;
					val.ResultId = subEndingId;
					val2 = Net.Instance.CallAsync((ERequestMessageId)28807, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestFinishChapterSubEnding_003Ed__30>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				AddChapterResultResponse val3 = (AddChapterResultResponse)val2.GetResult();
				if (val3 != null && (int)val3.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 19681);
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
	private struct _003CRequestGetActivityEndingReward_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int activityId;

		public int endingId;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Expected Obj, but got Unknown
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					ActivityResultRewardRequest val = ActivityResultRewardRequest.Create();
					val.ActivityId = activityId;
					val.ResultId = endingId;
					val2 = Net.Instance.CallAsync((ERequestMessageId)19569, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestGetActivityEndingReward_003Ed__33>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				ActivityResultRewardResponse val3 = (ActivityResultRewardResponse)val2.GetResult();
				if (val3 != null && (int)val3.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 18003);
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
	private struct _003CRequestGetActivityProgressReward_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int activityId;

		public int rewardId;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Expected Obj, but got Unknown
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					ScheduleRewardRequest val = ScheduleRewardRequest.Create();
					val.ActivityId = activityId;
					val.RewardId = rewardId;
					val2 = Net.Instance.CallAsync((ERequestMessageId)15291, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestGetActivityProgressReward_003Ed__34>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				ScheduleRewardResponse val3 = (ScheduleRewardResponse)val2.GetResult();
				if (val3 != null && (int)val3.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 24763);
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
	private struct _003CRequestGetSubEndingReward_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int activityId;

		public int chapterId;

		public int subEndingId;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Expected Obj, but got Unknown
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					ChapterResultRewardRequest val = ChapterResultRewardRequest.Create();
					val.ActivityId = activityId;
					val.ChapterId = chapterId;
					val.ResultId = subEndingId;
					val2 = Net.Instance.CallAsync((ERequestMessageId)24597, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestGetSubEndingReward_003Ed__32>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				ChapterResultRewardResponse val3 = (ChapterResultRewardResponse)val2.GetResult();
				if (val3 != null && (int)val3.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 15304);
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
	private struct _003CRequestUnlockChoice_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int choiceId;

		public int activityId;

		public int chapterId;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Expected Obj, but got Unknown
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e2;
				}
				CiacconaGalChoiceData choiceDataById = CiacconaGalModel.Instance.GetChoiceDataById(choiceId);
				if (choiceDataById != null && choiceDataById.NeedInspiration && CiacconaGalModel.Instance.GetActivityDataById(activityId).InspirationCount >= choiceDataById.RequiredInspiration)
				{
					InspirationUnlockChoiceRequest val2 = InspirationUnlockChoiceRequest.Create();
					val2.ActivityId = activityId;
					val2.ChapterId = chapterId;
					val2.ChoiceId = choiceId;
					val = Net.Instance.CallAsync((ERequestMessageId)19608, (IMessage)(object)val2, 0).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestUnlockChoice_003Ed__31>(ref val, ref this);
						return;
					}
					goto IL_00e2;
				}
				goto end_IL_0007;
				IL_00e2:
				InspirationUnlockChoiceResponse val3 = (InspirationUnlockChoiceResponse)val.GetResult();
				if (val3 != null && (int)val3.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 23610);
				}
				end_IL_0007:;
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

	private CiacconaGalPlayer? InternalGalPlayer;

	private bool IsViewReady;

	private List<Action<int>> AvgDataUpdateDelegates = new List<Action<int>>();

	private static CiacconaGalController? _Instance;

	protected override bool IsTickEvenPausedInternal => true;

	public CiacconaGalPlayer? GalPlayer => InternalGalPlayer;

	public static CiacconaGalController Instance => _Instance;

	protected override bool OnInit()
	{
		InternalGalPlayer = CiacconaGalPlayer.Instance;
		AddNetListeners();
		return true;
	}

	protected override bool OnClear()
	{
		AvgDataUpdateDelegates = new List<Action<int>>();
		InternalGalPlayer.Release();
		RemoveNetListeners();
		return true;
	}

	protected override void OnTick(float delta)
	{
		TickAvg(delta);
		TickDataUpdate(delta);
	}

	private void TickAvg(float delta)
	{
		if (IsViewReady)
		{
			if (CiacconaGalModel.Instance.IsCurStepDataListDirty)
			{
				NotifyDataUpdate();
			}
			if (InternalGalPlayer.StatePendingToSwitch != ECiacconaGalPlayerState.Initializing)
			{
				InternalGalPlayer.SwitchState();
			}
		}
	}

	private void TickDataUpdate(float delta)
	{
		if (CiacconaGalModel.Instance.DataUpdateMask != 0)
		{
			NotifyActivityDataUpdate(CiacconaGalModel.Instance.DataUpdateMask);
			CiacconaGalModel.Instance.DataUpdateMask = 0;
		}
	}

	private void AddNetListeners()
	{
		Net.Instance.Register((ENotifyMessageId)25234, (Action<IMessage, CallbackStatus>)OnProtoChapterUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)20356, (Action<IMessage, CallbackStatus>)OnInspirationDataUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)18703, (Action<IMessage, CallbackStatus>)OnProgressRewardUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)22938, (Action<IMessage, CallbackStatus>)OnActivityResultUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)17332, (Action<IMessage, CallbackStatus>)OnActivityStateUpdateNotify);
	}

	private void RemoveNetListeners()
	{
		Net.Instance.UnRegister((ENotifyMessageId)25234);
		Net.Instance.UnRegister((ENotifyMessageId)20356);
		Net.Instance.UnRegister((ENotifyMessageId)18703);
		Net.Instance.UnRegister((ENotifyMessageId)22938);
		Net.Instance.UnRegister((ENotifyMessageId)17332);
	}

	private void NotifyActivityDataUpdate(int mask)
	{
		if ((mask & 1) != 0)
		{
			EventSystem.Instance.Emit(EEventName.OnCiacconaChapterDataUpdate);
		}
		if ((mask & 2) != 0)
		{
			EventSystem.Instance.Emit(EEventName.OnCiacconaInspirationDataUpdate);
		}
		if ((mask & 4) != 0)
		{
			EventSystem.Instance.Emit(EEventName.OnCiacconaRewardDataUpdate);
		}
		if ((mask & 8) != 0)
		{
			EventSystem.Instance.Emit(EEventName.OnCiacconaEndingDataUpdate);
		}
		if ((mask & 0x10) != 0)
		{
			EventSystem.Instance.Emit(EEventName.OnCiacconaActivityStateUpdate);
		}
		CiacconaGalActivityData activityData = CiacconaGalModel.Instance.ActivityData;
		if (activityData != null)
		{
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, activityData.Id);
		}
	}

	public void OpenGalViewByChapterId(int chapterId, EUiViewName? lastView = null)
	{
		CiacconaGalChapterData chapterDataById = CiacconaGalModel.Instance.GetChapterDataById(chapterId);
		if (chapterDataById != null)
		{
			int stepId = chapterDataById.StepIds[0];
			GalPlayer.CurHandlingChapterId = chapterId;
			OpenGalViewByStepId(stepId, chapterId, lastView);
		}
	}

	public void OpenGalViewByStepId(int stepId, int? chapterId = null, EUiViewName? lastView = null)
	{
		bool flag = InitGalData(stepId);
		if (chapterId.HasValue)
		{
			GalPlayer.CurHandlingChapterId = chapterId.Value;
		}
		if (!flag)
		{
			return;
		}
		UiManager.Instance.OpenView(EUiViewName.CiacconaGalView, null, (bool _, int _) =>
		{
			if (lastView.HasValue)
			{
				UiManager.Instance.CloseView(lastView.Value);
			}
		});
	}

	public void OpenChapterViewById(int chapterId, EUiViewName? lastView = null)
	{
		CiacconaGalChapterData chapterDataById = CiacconaGalModel.Instance.GetChapterDataById(chapterId);
		if (chapterDataById == null)
		{
			return;
		}
		GalPlayer.CurHandlingChapterId = chapterId;
		UiManager.Instance.OpenView(EUiViewName.CiacconaGalChapterView, chapterDataById, (bool _, int _) =>
		{
			if (lastView.HasValue)
			{
				UiManager.Instance.CloseView(lastView.Value);
			}
		});
	}

	[AsyncStateMachine(typeof(_003COpenChapterViewAsync_003Ed__18))]
	public UniTask<bool> OpenChapterViewAsync(int chapterId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COpenChapterViewAsync_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.chapterId = chapterId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenChapterViewAsync_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void OpenEndingView()
	{
		UiManager.Instance.OpenView(EUiViewName.CiacconaGalEndingView);
	}

	public void OpenEndingDetailView(int endingId, string? labelTextId = null)
	{
		CiacconaGalEndingData endingDataById = CiacconaGalModel.Instance.GetEndingDataById(endingId);
		if (endingDataById != null && endingDataById.IsFinished)
		{
			CiacconaEndingViewParam param = new CiacconaEndingViewParam
			{
				EndingData = endingDataById,
				LabelTextId = labelTextId
			};
			UiManager.Instance.OpenView(EUiViewName.CiacconaGalEndingDetailView, param);
		}
	}

	public void OpenChapterEntryView(int activityId, ECiacconaEntryType from = ECiacconaEntryType.None)
	{
		CiacconaGalActivityData activityDataById = CiacconaGalModel.Instance.GetActivityDataById(activityId);
		if (activityDataById != null)
		{
			UiManager.Instance.OpenView(EUiViewName.CiacconaGalChapterEntryView, activityDataById);
			ReportEnterChapterEntryView(from);
		}
	}

	[AsyncStateMachine(typeof(_003COpenChapterEntryViewAsync_003Ed__22))]
	public UniTask<bool> OpenChapterEntryViewAsync(int activityId, ECiacconaEntryType from = ECiacconaEntryType.None)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003COpenChapterEntryViewAsync_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.activityId = activityId;
		obj.from = from;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenChapterEntryViewAsync_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void OpenRewardViewByActivityId(int activityId)
	{
		CiacconaGalActivityData activityDataById = CiacconaGalModel.Instance.GetActivityDataById(activityId);
		if (activityDataById != null && activityDataById.IsInRewardTime)
		{
			UiManager.Instance.OpenView(EUiViewName.CiacconaActivityRewardView, activityDataById);
		}
	}

	[AsyncStateMachine(typeof(_003CExitAvg_003Ed__24))]
	public UniTask ExitAvg()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CExitAvg_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExitAvg_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void AddOnStepDataUpdate(Action<int> @delegate)
	{
		AvgDataUpdateDelegates.Add(@delegate);
	}

	public void RemoveOnStepDataUpdate(Action<int> @delegate)
	{
		int num = AvgDataUpdateDelegates.IndexOf(@delegate);
		if (num != -1)
		{
			AvgDataUpdateDelegates.RemoveAt(num);
		}
	}

	public void SetGalViewReady(bool isReady)
	{
		IsViewReady = isReady;
		if (!isReady)
		{
			InternalGalPlayer.Reset();
		}
	}

	private void NotifyDataUpdate()
	{
		foreach (Action<int> avgDataUpdateDelegate in AvgDataUpdateDelegates)
		{
			avgDataUpdateDelegate(GalPlayer.CurHandlingStepId);
		}
		CiacconaGalModel.Instance.IsCurStepDataListDirty = false;
	}

	private bool InitGalData(int targetStepId)
	{
		if (CiacconaGalModel.Instance.GetStepDataById(targetStepId) == null)
		{
			return false;
		}
		CiacconaGalModel.Instance.ClearCurStepData();
		List<CiacconaGalChapterData> allChapterData = CiacconaGalModel.Instance.GetAllChapterData();
		if (allChapterData == null)
		{
			return false;
		}
		CiacconaGalChapterData ciacconaGalChapterData = allChapterData.Find((CiacconaGalChapterData data) => Array.IndexOf(data.StepIds, targetStepId) >= 0);
		if (ciacconaGalChapterData == null)
		{
			return false;
		}
		int[] stepIds = ciacconaGalChapterData.StepIds;
		foreach (int num2 in stepIds)
		{
			if (num2 == targetStepId)
			{
				break;
			}
			CiacconaGalStepData stepDataById = CiacconaGalModel.Instance.GetStepDataById(num2);
			if (stepDataById.Type == ECiacconaGalStepType.Choice)
			{
				stepDataById.ChosenId = stepDataById.ChoiceIds[0];
			}
			CiacconaGalModel.Instance.PushCurStepData(stepDataById);
		}
		InternalGalPlayer.TryContinue(targetStepId);
		return true;
	}

	[AsyncStateMachine(typeof(_003CRequestFinishChapterSubEnding_003Ed__30))]
	public UniTask RequestFinishChapterSubEnding(int activityId, int chapterId, int subEndingId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestFinishChapterSubEnding_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.activityId = activityId;
		obj.chapterId = chapterId;
		obj.subEndingId = subEndingId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestFinishChapterSubEnding_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestUnlockChoice_003Ed__31))]
	public UniTask RequestUnlockChoice(int activityId, int chapterId, int choiceId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestUnlockChoice_003Ed__31 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.activityId = activityId;
		obj.chapterId = chapterId;
		obj.choiceId = choiceId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestUnlockChoice_003Ed__31>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestGetSubEndingReward_003Ed__32))]
	public UniTask RequestGetSubEndingReward(int activityId, int chapterId, int subEndingId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestGetSubEndingReward_003Ed__32 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.activityId = activityId;
		obj.chapterId = chapterId;
		obj.subEndingId = subEndingId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestGetSubEndingReward_003Ed__32>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestGetActivityEndingReward_003Ed__33))]
	public UniTask RequestGetActivityEndingReward(int activityId, int endingId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestGetActivityEndingReward_003Ed__33 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.activityId = activityId;
		obj.endingId = endingId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestGetActivityEndingReward_003Ed__33>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestGetActivityProgressReward_003Ed__34))]
	public UniTask RequestGetActivityProgressReward(int activityId, int rewardId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestGetActivityProgressReward_003Ed__34 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.activityId = activityId;
		obj.rewardId = rewardId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestGetActivityProgressReward_003Ed__34>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnProtoChapterUpdateNotify(IMessage? __msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		ChapterUpdateNotify val = (ChapterUpdateNotify)__msg;
		CiacconaGalModel.Instance.UpdateAllChapterData((IReadOnlyList<CiacconaChapterPbData>)val.ChapterDatas);
	}

	private void OnInspirationDataUpdateNotify(IMessage? __msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		InspirationUpdateNotify val = (InspirationUpdateNotify)__msg;
		CiacconaGalModel.Instance.UpdateInspirationData(val.InspirationData);
	}

	private void OnProgressRewardUpdateNotify(IMessage? __msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		ScheduleRewardUpdateNotify val = (ScheduleRewardUpdateNotify)__msg;
		CiacconaGalModel.Instance.UpdateProgressRewardData((IReadOnlyList<CiacconaScheduleRewardPbData>)val.ScheduleRewardDatas);
	}

	private void OnActivityResultUpdateNotify(IMessage? __msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		ActivityResultUpdateNotify val = (ActivityResultUpdateNotify)__msg;
		CiacconaGalModel.Instance.UpdateAllEndingData((IReadOnlyList<CiacconaActivityResultPbData>)val.ActivityResultDatas);
	}

	private void OnActivityStateUpdateNotify(IMessage? __msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		CiacconaActivityStateUnlockUpdateNotify data = (CiacconaActivityStateUnlockUpdateNotify)__msg;
		CiacconaGalModel.Instance.UpdateActivityState(data);
	}

	public void ReportEnterChapterEntryView(ECiacconaEntryType from)
	{
		if (from != ECiacconaEntryType.None)
		{
			CiacconaEnterMainViewLogEvent logData = new CiacconaEnterMainViewLogEvent((int)from);
			LogReportController.Instance.LogReport(logData);
		}
	}

	public static CiacconaGalController GetOrCreateInstance()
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
		_Instance = new CiacconaGalController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static CiacconaGalController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
