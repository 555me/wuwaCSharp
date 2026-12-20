using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;
using CSharpScript.Game.Module.Activity.ActivityContent.WheelTower.View.Season;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;

[Controller(0)]
public class WheelTowerController : ActivityControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnOpenSubView_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public EUiViewName viewName;

		private Awaiter<int?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<int?> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009a;
				}
				if (WheelTowerModel.Instance.ActivityData == null)
				{
					result = false;
				}
				else
				{
					if (viewName == EUiViewName.WheelTowerMainView)
					{
						val = UiManager.Instance.OpenViewAsync(EUiViewName.WheelTowerMainView).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003COnOpenSubView_003Ed__13>(ref val, ref this);
							return;
						}
						goto IL_009a;
					}
					result = false;
				}
				goto end_IL_0007;
				IL_009a:
				result = val.GetResult() > 0;
				end_IL_0007:;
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
	private struct _003CRequestLastCycleReviewInfo_003Ed__40 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<NewTowerCycleRecordPb> _003C_003Et__builder;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Expected Obj, but got Unknown
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Expected Obj, but got Unknown
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			NewTowerCycleRecordPb result;
			try
			{
				Awaiter<IMessage> val;
				if (num != 0)
				{
					val = Net.Instance.CallAsync((ERequestMessageId)25342, (IMessage)new NewTowerLastCycleInfoRequest(), 0).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestLastCycleReviewInfo_003Ed__40>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				NewTowerLastCycleInfoResponse val2 = (NewTowerLastCycleInfoResponse)val.GetResult();
				if (val2 == null)
				{
					Log.Instance.Error((ELogModule)315, (ELogAuthor)72, "请求上期回顾信息，返回为空！", default(ReadOnlySpan<(string, object)>));
					result = null;
				}
				else
				{
					result = ((val2 != null && (int)val2.ErrorCode == 0) ? val2.NewTowerCycleRecordPb : null);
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
	private struct _003CRequestMedalInfo_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Expected Obj, but got Unknown
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Expected Obj, but got Unknown
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val;
				if (num != 0)
				{
					val = Net.Instance.CallAsync((ERequestMessageId)20015, (IMessage)new NewTowerMedalInfoRequest(), 0).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestMedalInfo_003Ed__36>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				NewTowerMedalInfoResponse val2 = (NewTowerMedalInfoResponse)val.GetResult();
				if (val2 == null)
				{
					Log.Instance.Error((ELogModule)315, (ELogAuthor)98, "请求赛季徽章信息，服务器返回为空！", default(ReadOnlySpan<(string, object)>));
				}
				else
				{
					WheelTowerModel.Instance.ActivityData?.ParseMedalInfos((IEnumerable<NewTowerMedalInfo>?)val2.NewTowerMedalInfos);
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
	private struct _003CRequestRecommendInfo_003Ed__39 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Expected Obj, but got Unknown
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected Obj, but got Unknown
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0086;
				}
				if (!WheelTowerModel.Instance.ActivityData.IsRequestedRecommendLineUp)
				{
					val = Net.Instance.CallAsync((ERequestMessageId)28236, (IMessage)new NewTowerRecommendRequest(), 0).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestRecommendInfo_003Ed__39>(ref val, ref this);
						return;
					}
					goto IL_0086;
				}
				goto end_IL_0007;
				IL_0086:
				NewTowerRecommendResponse val2 = (NewTowerRecommendResponse)val.GetResult();
				if (val2 == null)
				{
					Log.Instance.Error((ELogModule)315, (ELogAuthor)72, "请求推荐阵容，返回为空！", default(ReadOnlySpan<(string, object)>));
				}
				else
				{
					if ((int)val2.ErrorCode != 0)
					{
						ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, (EResponseMessageId)24075);
					}
					if (val2.NewTowerRecommendData != null)
					{
						WheelTowerModel.Instance.ActivityData.UpdateRecommendLineUp((IList<NewTowerRecommendLevel>)val2.NewTowerRecommendData.RecommendLevels);
					}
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRequestResetLevelRecord_003Ed__38 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int levelId;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Expected Obj, but got Unknown
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Expected Obj, but got Unknown
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val;
				if (num != 0)
				{
					val = Net.Instance.CallAsync((ERequestMessageId)26015, (IMessage)new NewTowerClearRecordRequest
					{
						LevelId = levelId
					}, 0).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestResetLevelRecord_003Ed__38>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				NewTowerClearRecordResponse val2 = (NewTowerClearRecordResponse)val.GetResult();
				if (val2 == null)
				{
					Log.Instance.Error((ELogModule)315, (ELogAuthor)91, "重置关卡请求异常，服务器返回为空！", default(ReadOnlySpan<(string, object)>));
				}
				else if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, (EResponseMessageId)26372);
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
	private struct _003CRequestRoleEnergyUpdate_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Expected Obj, but got Unknown
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Expected Obj, but got Unknown
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					NewTowerRoleEnergyRequest val = new NewTowerRoleEnergyRequest
					{
						CycleId = WheelTowerModel.Instance.ActivityData.CycleId
					};
					val2 = Net.Instance.CallAsync((ERequestMessageId)25179, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestRoleEnergyUpdate_003Ed__32>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				NewTowerRoleEnergyResponse val3 = (NewTowerRoleEnergyResponse)val2.GetResult();
				if (val3 == null || (int)val3.ErrorCode != 0)
				{
					if (val3 != null)
					{
						ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, (EResponseMessageId)18418);
					}
				}
				else
				{
					WheelTowerModel.Instance.ActivityData.OnRoleEnergyUpdateNotify((IList<RecordRoleEnergy>)val3.RecordRoleEnergys);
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
	private struct _003CRequestSeasonScoreReceive_003Ed__37 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private List<int> _003CcanReceiveScoreList_003E5__2;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Expected Obj, but got Unknown
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Expected Obj, but got Unknown
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d0;
				}
				_003CcanReceiveScoreList_003E5__2 = WheelTowerModel.Instance.ActivityData.GetCanReceiveSeasonScoreRewardIds();
				if (_003CcanReceiveScoreList_003E5__2.Count != 0)
				{
					NewTowerSeasonScoreRewardRequest val2 = new NewTowerSeasonScoreRewardRequest();
					val2.Indexs.Add((IEnumerable<int>)_003CcanReceiveScoreList_003E5__2);
					val = Net.Instance.CallAsync((ERequestMessageId)25773, (IMessage)(object)val2, 0).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestSeasonScoreReceive_003Ed__37>(ref val, ref this);
						return;
					}
					goto IL_00d0;
				}
				Log.Instance.Error((ELogModule)315, (ELogAuthor)91, "没有可领取的赛季进度奖励，但意外点击到了领取赛季进度奖励按钮！", default(ReadOnlySpan<(string, object)>));
				goto end_IL_0007;
				IL_00d0:
				NewTowerSeasonScoreRewardResponse val3 = (NewTowerSeasonScoreRewardResponse)val.GetResult();
				if (val3 == null)
				{
					Log.Instance.Error((ELogModule)315, (ELogAuthor)91, "领取赛季进度奖励请求异常，服务器返回为空！", default(ReadOnlySpan<(string, object)>));
				}
				else
				{
					if ((int)val3.ErrorCode != 0)
					{
						ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, (EResponseMessageId)20070);
					}
					WheelTowerModel.Instance.ActivityData.OnSeasonScoreClaim(_003CcanReceiveScoreList_003E5__2);
				}
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CcanReceiveScoreList_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CcanReceiveScoreList_003E5__2 = null;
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
	private struct _003CRequestSeasonTaskProgress_003Ed__35 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Expected Obj, but got Unknown
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Expected Obj, but got Unknown
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val;
				if (num != 0)
				{
					val = Net.Instance.CallAsync((ERequestMessageId)29384, (IMessage)new NewTowerSeasonTaskDataUpdateRequest(), 0).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestSeasonTaskProgress_003Ed__35>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				NewTowerSeasonTaskDataUpdateResponse val2 = (NewTowerSeasonTaskDataUpdateResponse)val.GetResult();
				if (val2 == null)
				{
					Log.Instance.Error((ELogModule)315, (ELogAuthor)72, "请求赛季进度，服务器返回为空！", default(ReadOnlySpan<(string, object)>));
				}
				else
				{
					WheelTowerModel.Instance.ActivityData.UpdateSeasonTaskList((IList<ActivityTask>)val2.SeasonTasks);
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
	private struct _003CRequestSeasonTaskReceive_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private List<int> _003CcanReceiveTaskList_003E5__2;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Expected Obj, but got Unknown
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Expected Obj, but got Unknown
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d0;
				}
				_003CcanReceiveTaskList_003E5__2 = WheelTowerModel.Instance.ActivityData.GetCanReceiveSeasonRewardIds();
				if (_003CcanReceiveTaskList_003E5__2.Count != 0)
				{
					NewTowerSeasonRewardRequest val2 = new NewTowerSeasonRewardRequest();
					val2.Indexs.Add((IEnumerable<int>)_003CcanReceiveTaskList_003E5__2);
					val = Net.Instance.CallAsync((ERequestMessageId)18579, (IMessage)(object)val2, 0).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestSeasonTaskReceive_003Ed__34>(ref val, ref this);
						return;
					}
					goto IL_00d0;
				}
				Log.Instance.Error((ELogModule)315, (ELogAuthor)72, "没有可领取的赛季奖励，但意外点击到了领取赛季奖励按钮！", default(ReadOnlySpan<(string, object)>));
				goto end_IL_0007;
				IL_00d0:
				NewTowerSeasonRewardResponse val3 = (NewTowerSeasonRewardResponse)val.GetResult();
				if (val3 == null)
				{
					Log.Instance.Error((ELogModule)315, (ELogAuthor)72, "领取赛季奖励请求异常，服务器返回为空！", default(ReadOnlySpan<(string, object)>));
				}
				else if ((int)val3.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, (EResponseMessageId)18717);
				}
				else
				{
					WheelTowerModel.Instance.ActivityData.OnSeasonTaskClaim(_003CcanReceiveTaskList_003E5__2);
				}
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CcanReceiveTaskList_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CcanReceiveTaskList_003E5__2 = null;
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
	private struct _003CRequestTaskReceive_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public bool isEndless;

		private List<int> _003CcanReceiveTaskList_003E5__2;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Expected Obj, but got Unknown
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Expected Obj, but got Unknown
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00dc;
				}
				_003CcanReceiveTaskList_003E5__2 = WheelTowerModel.Instance.ActivityData.GetCanReceiveRewardId((!isEndless) ? EFilterMode.Normal : EFilterMode.Endless);
				if (_003CcanReceiveTaskList_003E5__2.Count != 0)
				{
					NewTowerRewardRequest val2 = new NewTowerRewardRequest();
					val2.Indexs.Add((IEnumerable<int>)_003CcanReceiveTaskList_003E5__2);
					val = Net.Instance.CallAsync((ERequestMessageId)21587, (IMessage)(object)val2, 0).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestTaskReceive_003Ed__33>(ref val, ref this);
						return;
					}
					goto IL_00dc;
				}
				Log.Instance.Error((ELogModule)315, (ELogAuthor)91, "没有可领取的奖励，但意外点击到了领取奖励按钮！", default(ReadOnlySpan<(string, object)>));
				goto end_IL_0007;
				IL_00dc:
				NewTowerRewardResponse val3 = (NewTowerRewardResponse)val.GetResult();
				if (val3 == null)
				{
					Log.Instance.Error((ELogModule)315, (ELogAuthor)91, "领取奖励请求异常，服务器返回为空！", default(ReadOnlySpan<(string, object)>));
				}
				else if ((int)val3.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, (EResponseMessageId)19288);
				}
				else
				{
					WheelTowerModel.Instance.ActivityData.OnTaskClaim(_003CcanReceiveTaskList_003E5__2);
				}
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CcanReceiveTaskList_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CcanReceiveTaskList_003E5__2 = null;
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
	private struct _003CTryOverrideLevelRecord_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public Action finishCallback;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Expected Obj, but got Unknown
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Expected Obj, but got Unknown
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					NewTowerUpdateRecordRequest val = new NewTowerUpdateRecordRequest
					{
						LevelId = WheelTowerModel.Instance.GetCurrentLevelRecord().LevelId
					};
					val2 = Net.Instance.CallAsync((ERequestMessageId)18770, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CTryOverrideLevelRecord_003Ed__29>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				NewTowerUpdateRecordResponse val3 = (NewTowerUpdateRecordResponse)val2.GetResult();
				if (val3 != null)
				{
					if ((int)val3.ErrorCode != 0)
					{
						ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, (EResponseMessageId)21480);
					}
					else
					{
						finishCallback();
					}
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

	private const string TAG_WAIT = "WheelTower";

	private TimerHandle? SettlementTimerHandle;

	private bool IsEndingChallenge;

	[StaticVariableRuleIgnore]
	private static readonly EUiViewName[] WheelTowerViewNameList;

	private static WheelTowerController? _Instance;

	public bool IsShowOldView { get; set; }

	public static WheelTowerController Instance => _Instance;

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		if (!IsShowOldView)
		{
			return "UiView_MowingTowerActivityMain32";
		}
		return "UiItem_WheelTowerActivity";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		if (!IsShowOldView)
		{
			return new WheelTowerNewSubView();
		}
		return new WheelTowerSubView();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		return new WheelTowerData();
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	[AsyncStateMachine(typeof(_003COnOpenSubView_003Ed__13))]
	protected override UniTask<bool> OnOpenSubView(EUiViewName viewName, int activityId = 0)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnOpenSubView_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.viewName = viewName;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnOpenSubView_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Add(EEventName.WheelTowerCycleChange, (Action)OnWheelTowerCycleChange);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Remove(EEventName.WheelTowerCycleChange, (Action)OnWheelTowerCycleChange);
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)22826, (Action<IMessage, CallbackStatus>)OnNewTowerResultNotify);
		Net.Instance.Register((ENotifyMessageId)29296, (Action<IMessage, CallbackStatus>)OnNewTowerLevelUnlockNotify);
		Net.Instance.Register((ENotifyMessageId)17959, (Action<IMessage, CallbackStatus>)OnNewTowerTaskDataUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)20617, (Action<IMessage, CallbackStatus>)OnNewTowerUpdateRecordNotify);
		Net.Instance.Register((ENotifyMessageId)23907, (Action<IMessage, CallbackStatus>)OnNewTowerRoundUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)23954, (Action<IMessage, CallbackStatus>)OnNewTowerSeasonTaskDataUpdateNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)22826);
		Net.Instance.UnRegister((ENotifyMessageId)29296);
		Net.Instance.UnRegister((ENotifyMessageId)17959);
		Net.Instance.UnRegister((ENotifyMessageId)20617);
		Net.Instance.UnRegister((ENotifyMessageId)23907);
		Net.Instance.UnRegister((ENotifyMessageId)23954);
	}

	private void OnWheelTowerCycleChange()
	{
		if (WheelTowerModel.Instance.CheckInInstanceDungeon())
		{
			ShowWheelTowerCycleChangeConfirmBox(() =>
			{
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				InstanceDungeonEntranceController.Instance.LeaveInstanceDungeonRequest((LeaveInstWay)0);
			});
			return;
		}
		EUiViewName[] wheelTowerViewNameList = WheelTowerViewNameList;
		foreach (EUiViewName viewName in wheelTowerViewNameList)
		{
			if (UiManager.Instance.IsViewOpen(viewName))
			{
				ShowWheelTowerCycleChangeConfirmBox(() =>
				{
					UiManager.Instance.ResetToBattleView();
				});
				break;
			}
		}
	}

	public void ShowWheelTowerCycleChangeConfirmBox(Action confirmCallback)
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.ActivityEnd);
		confirmBoxDataNew.FunctionMap[1] = confirmCallback;
		confirmBoxDataNew.FunctionMap[0] = confirmCallback;
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void OnWorldDone()
	{
		if (WheelTowerModel.Instance.CheckInInstanceDungeon())
		{
			SetBanTimeStop(ban: true);
		}
	}

	public void SetBanTimeStop(bool ban)
	{
		WheelTowerModel instance = WheelTowerModel.Instance;
		if (instance.IsTimeStopBanned != ban)
		{
			instance.IsTimeStopBanned = ban;
			if (ban)
			{
				UiTimeDilation.Instance.AddWaitSetTimeDilationTag("WheelTower");
			}
			else
			{
				UiTimeDilation.Instance.DeleteWaitSetTimeDilationTag("WheelTower");
			}
		}
	}

	private void OnNewTowerSeasonTaskDataUpdateNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		NewTowerSeasonTaskDataUpdateNotify val = (NewTowerSeasonTaskDataUpdateNotify)msg;
		WheelTowerData activityData = WheelTowerModel.Instance.ActivityData;
		activityData?.UpdateSeasonTaskList((IList<ActivityTask>)val.SeasonTasks);
		activityData?.UpdateSeasonTaskList((IList<ActivityTask>)val.Adds);
		activityData?.RemoveSeasonTaskList((IList<int>)val.Removes);
		if (activityData != null)
		{
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, activityData.Id);
		}
	}

	private void OnNewTowerRoundUpdateNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		NewTowerRoundUpdateNotify val = (NewTowerRoundUpdateNotify)msg;
		WheelTowerModel instance = WheelTowerModel.Instance;
		if (instance.EndlessMode && instance.CachedRoundInProgress != val.Round)
		{
			instance.CachedRoundInProgress = val.Round;
			UiManager.Instance.OpenView(EUiViewName.WheelTowerRoundTipsView, val.Round);
		}
	}

	private void OnNewTowerTaskDataUpdateNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		NewTowerTaskDataUpdateNotify val = (NewTowerTaskDataUpdateNotify)msg;
		WheelTowerModel.Instance.ActivityData?.OnTaskUpdateNotify((IList<ActivityTask>)val.ActivityTasks);
	}

	private void OnNewTowerUpdateRecordNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		NewTowerUpdateRecordNotify val = (NewTowerUpdateRecordNotify)msg;
		if (val.Record != null)
		{
			WheelTowerModel.Instance.ActivityData?.OnLevelRecordUpdateNotify(val.Record);
		}
	}

	private void OnNewTowerLevelUnlockNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		NewTowerLevelUnlockNotify val = (NewTowerLevelUnlockNotify)msg;
		if (val.Record == null)
		{
			return;
		}
		Nullable levelConfigById = WheelTowerConfig.Instance.GetLevelConfigById(val.Record.LevelId);
		if (!levelConfigById.HasValue)
		{
			return;
		}
		NewTowerLevel value = levelConfigById.Value;
		if (value.Diff > 0)
		{
			if (WheelTowerModel.Instance.BlockEndlessUnlockTips)
			{
				WheelTowerModel.Instance.SetIsEndlessUnlockedInInstance(value: true);
			}
			else
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("WheelTower_EndlessModeUnlockTips");
			}
		}
	}

	private void OnNewTowerResultNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected Obj, but got Unknown
		//IL_0361: Unknown result type (might be due to invalid IL or missing references)
		//IL_0366: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0712: Expected Obj, but got Unknown
		//IL_0724: Unknown result type (might be due to invalid IL or missing references)
		NewTowerResultNotify val = (NewTowerResultNotify)msg;
		WheelTowerModel model = WheelTowerModel.Instance;
		int selectedRound = model.SelectedRound;
		bool flag = model.IsRoundChallenged(selectedRound, model.EndlessMode);
		int count = model.GetRoundBossInfo(selectedRound, model.EndlessMode).Count;
		bool isEndlessUnlockedInInstance = model.GetIsEndlessUnlockedInInstance();
		NewTowerWave value;
		if (!isEndlessUnlockedInInstance)
		{
			if (!flag)
			{
				model.ActivityData?.OnAddNewRecord(val);
				model.ApplyPendingAssistanceBurn();
			}
			else
			{
				int bossRound = 0;
				int num = 0;
				MonsterInfoPreview bossInfoByRound = model.GetBossInfoByRound(selectedRound, model.EndlessMode);
				if (bossInfoByRound != null)
				{
					bossRound = bossInfoByRound.Round;
					Nullable waveConfigById = WheelTowerConfig.Instance.GetWaveConfigById(bossInfoByRound.WaveConfigId);
					if (waveConfigById.HasValue)
					{
						value = waveConfigById.Value;
						num = value.Wave;
					}
				}
				int num2 = num % count;
				num = ((num2 != 0) ? num2 : count);
				int bossRound2 = 0;
				int num3 = 0;
				foreach (MonsterInfoPreview monsterInfoPreview in val.MonsterInfoPreviews)
				{
					bossRound2 = monsterInfoPreview.Round;
					Nullable waveConfigById2 = WheelTowerConfig.Instance.GetWaveConfigById(monsterInfoPreview.WaveConfigId);
					if (waveConfigById2.HasValue)
					{
						value = waveConfigById2.Value;
						num3 = value.Wave;
					}
				}
				num2 = num3 % count;
				num3 = ((num2 != 0) ? num2 : count);
				TeamChallengeInfo teamChallengeInfo = val.TeamChallengeInfo;
				if (teamChallengeInfo != null)
				{
					List<int> list = new List<int>();
					foreach (RoleSaveInfo roleSaveInfo in teamChallengeInfo.RoleSaveInfos)
					{
						list.Add(roleSaveInfo.RoleId);
					}
					List<int> roundSelectBuffList = model.GetRoundSelectBuffList(selectedRound);
					int buffId = ((roundSelectBuffList.Count > 0) ? roundSelectBuffList[0] : 0);
					int buffId2 = ((teamChallengeInfo.BuffIds.Count > 0) ? teamChallengeInfo.BuffIds[0] : 0);
					WheelTowerCoverRecordViewData recordPopupData = new WheelTowerCoverRecordViewData
					{
						BeforeData = new WheelTowerCoverRecordData
						{
							TotalScore = model.GetRoundTotalScore(selectedRound),
							TeamScore = val.BeforeTeamScore,
							BossRound = bossRound,
							BossWave = num,
							NeedChallengeBossWaveNum = count,
							AddTeamScore = 0,
							TeamRoleIdList = model.GetRoundSelectRoleIdList(selectedRound),
							BuffId = buffId
						},
						AfterData = new WheelTowerCoverRecordData
						{
							TotalScore = val.AfterLevelScore,
							TeamScore = val.AfterTeamScore,
							BossRound = bossRound2,
							BossWave = num3,
							NeedChallengeBossWaveNum = count,
							AddTeamScore = val.AfterTeamScore - val.BeforeTeamScore,
							TeamRoleIdList = list,
							BuffId = buffId2
						},
						IsEndless = model.EndlessMode,
						TeamNum = selectedRound + 1
					};
					model.SetRecordPopupData(recordPopupData);
				}
			}
		}
		List<IBossItemData> list2 = new List<IBossItemData>();
		for (int i = 0; i < val.MonsterInfoPreviews.Count; i++)
		{
			MonsterInfoPreview val2 = val.MonsterInfoPreviews[i];
			Nullable waveConfigById3 = WheelTowerConfig.Instance.GetWaveConfigById(val2.WaveConfigId);
			if (waveConfigById3.HasValue)
			{
				value = waveConfigById3.Value;
				if (value.IsShowInView)
				{
					float value2 = ((list2.Count == 0) ? ((float)model.GetRecordPrevBossHpPercentage(selectedRound - 1, val2.WaveConfigId, val2.Round)) : 100f);
					list2.Add(new BossItemData
					{
						BossInfo = new BossInfo
						{
							WaveConfigId = val2.WaveConfigId,
							Round = val2.Round,
							HpPercentage = model.GetBossHpPercentage(val2)
						},
						StartPercent = value2,
						ShowBossRound = model.EndlessMode
					});
				}
			}
		}
		TeamChallengeInfo teamChallengeInfo2 = val.TeamChallengeInfo;
		if (teamChallengeInfo2 == null)
		{
			SetBanTimeStop(ban: false);
			model.CachedRoundInProgress = -1;
			return;
		}
		List<RoleDataWithBranch> list3 = new List<RoleDataWithBranch>();
		foreach (RoleSaveInfo roleSaveInfo2 in teamChallengeInfo2.RoleSaveInfos)
		{
			list3.Add(new RoleDataWithBranch(roleSaveInfo2.RoleId, roleSaveInfo2.SkillBranchId));
		}
		List<int> list4 = new List<int>();
		foreach (int completedSeasonTaskId in val.CompletedSeasonTaskIds)
		{
			list4.Add(completedSeasonTaskId);
		}
		WheelTowerSettlementViewData param = new WheelTowerSettlementViewData
		{
			EndlessMode = model.EndlessMode,
			TotalRound = model.GetLastChallengeRound() + 1,
			CurrentRound = model.SelectedRound + 1,
			CurrentScore = val.AfterTeamScore,
			TotalScore = val.AfterLevelScore,
			BossInfoList = list2,
			MaxBossWaveNum = count,
			RoleList = list3,
			FinishedSeasonTaskIds = list4
		};
		param.LeftButtonData = new WheelTowerSettlementViewButtonData
		{
			Name = "WheelTower_Result_Back",
			OnClick = () =>
			{
				UiManager.Instance.OpenView(EUiViewName.WheelTowerPrepareView);
			}
		};
		WheelTowerSettlementViewButtonData wheelTowerSettlementViewButtonData = new WheelTowerSettlementViewButtonData
		{
			Name = "WheelTower_Result_Retry",
			OnClick = RequestSelectedRoundChallenge,
			ConfirmBoxId = EConfirmBoxConfigId.WheelTowerInstanceRetryConfirm
		};
		WheelTowerSettlementViewButtonData rightButtonData = new WheelTowerSettlementViewButtonData
		{
			Name = "WheelTower_Result_Next",
			OnClick = () =>
			{
				int round = model.SelectedRound + 1;
				model.UpdateSelectRound(round);
				UiManager.Instance.OpenView(EUiViewName.WheelTowerPrepareView);
			}
		};
		WheelTowerSettlementViewButtonData rightButtonData2 = new WheelTowerSettlementViewButtonData
		{
			Name = "WheelTower_Result_Endless",
			OnClick = () =>
			{
				model.SetEndlessMode(endless: true);
				UiManager.Instance.OpenView(EUiViewName.WheelTowerModeDetailView);
			}
		};
		if (model.EndlessMode)
		{
			param.CenterButtonData = wheelTowerSettlementViewButtonData;
			param.RightButtonData = rightButtonData;
		}
		else if (isEndlessUnlockedInInstance)
		{
			param.CenterButtonData = wheelTowerSettlementViewButtonData;
			param.RightButtonData = rightButtonData2;
			param.ShowEndlessUnlockTips = true;
		}
		else
		{
			MonsterInfoPreview lastMonsterInfoPreview = teamChallengeInfo2.LastMonsterInfoPreview;
			if (lastMonsterInfoPreview != null && (model.GetBossHpPercentage(lastMonsterInfoPreview) <= 0.0 || model.IsLastRoundCheckLimit(val.LevelId, selectedRound)))
			{
				param.RightButtonData = wheelTowerSettlementViewButtonData;
			}
			else
			{
				param.CenterButtonData = wheelTowerSettlementViewButtonData;
				param.RightButtonData = rightButtonData;
			}
		}
		if (IsEndingChallenge)
		{
			SetBanTimeStop(ban: false);
		}
		else
		{
			SettlementTimerHandle = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float num4) =>
			{
				SettlementTimerHandle = null;
				UiManager.Instance.OpenView(EUiViewName.WheelTowerSettlementView, param);
				SetBanTimeStop(ban: false);
			}), 0.5f * (float)TimeUtil.Instance.InverseMillisecond, (Stat)null, (string)null, true, 1f);
		}
		model.CachedRoundInProgress = -1;
		UniTaskExtensions.Forget(RequestMedalInfo());
	}

	public void TryOpenOverridePopupView(Action? confirmCallback = null)
	{
		IWheelTowerCoverRecordViewData recordPopupData = WheelTowerModel.Instance.GetRecordPopupData();
		if (recordPopupData == null)
		{
			return;
		}
		WheelTowerModel.Instance.DeleteRecordPopupData();
		recordPopupData.OnClickConfirm = () =>
		{
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			UniTaskExtensions.Forget(TryOverrideLevelRecord(() =>
			{
				confirmCallback?.Invoke();
			}));
		};
		UiManager.Instance.OpenView(EUiViewName.WheelTowerCoverRecordPopupView, recordPopupData);
	}

	[AsyncStateMachine(typeof(_003CTryOverrideLevelRecord_003Ed__29))]
	public UniTask TryOverrideLevelRecord(Action finishCallback)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CTryOverrideLevelRecord_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.finishCallback = finishCallback;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTryOverrideLevelRecord_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RequestSelectedRoundChallenge()
	{
		NewTowerClimbingLevelRecord currentLevelRecord = WheelTowerModel.Instance.GetCurrentLevelRecord();
		RequestChallenge(currentLevelRecord.LevelId, WheelTowerModel.Instance.SelectedRound, new List<int> { WheelTowerModel.Instance.SelectedBuff }, new List<int>(WheelTowerModel.Instance.SelectedRoleList));
	}

	public void RequestChallenge(int levelId, int round, IList<int> buffIdList, IList<int> roleIdList)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected Obj, but got Unknown
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Expected Obj, but got Unknown
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Expected Obj, but got Unknown
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		NewTowerCycleStartParam val = new NewTowerCycleStartParam
		{
			LevelId = levelId,
			Index = round
		};
		val.BuffIds.Add((IEnumerable<int>)buffIdList);
		WheelTowerModel instance = WheelTowerModel.Instance;
		int buffId = 0;
		foreach (int buffId2 in buffIdList)
		{
			if (instance.IsSpecialBuff(buffId2))
			{
				buffId = buffId2;
				break;
			}
		}
		val.BurnRoleIds.Add((IEnumerable<int>)instance.PromoteTmpAssistanceBurnToPending(buffId));
		foreach (int roleId in roleIdList)
		{
			RoleSaveInfo val2 = new RoleSaveInfo();
			if (instance.IsTemplateRole(roleId))
			{
				val2.RoleId = roleId;
				val2.SkillBranchId = RoleModel.Instance.GetRoleSkillBranchIdInGamePlay(roleId, ESkillBranchCacheType.WheeTowerLoading);
			}
			else
			{
				IRoleInfo roleInfo = instance.GetRoleInfo(roleId);
				val2.RoleId = roleId;
				val2.WeaponIncId = roleInfo.Weapon;
				val2.PhantomIncId.Add((IEnumerable<int>)roleInfo.Phantom);
				val2.SkillBranchId = RoleModel.Instance.GetRoleSkillBranchIdInGamePlay(roleId, ESkillBranchCacheType.WheeTowerLoading);
			}
			val.RoleSaveInfos.Add(val2);
		}
		NewTowerClimbingCtx newTowerClimbingCtx = new NewTowerClimbingCtx
		{
			Param = val
		};
		InstanceDungeonModel.Instance.InstanceEnterContentText.NewTowerClimbingCtx = newTowerClimbingCtx;
		Nullable levelConfigById = WheelTowerConfig.Instance.GetLevelConfigById(levelId);
		if (levelConfigById.HasValue)
		{
			InstanceDungeonController instance2 = InstanceDungeonController.Instance;
			NewTowerLevel value = levelConfigById.Value;
			instance2.PrewarTeamFightRequest(value.InstId, new List<int>(roleIdList));
		}
		WheelTowerModel.Instance.BlockEndlessUnlockTips = true;
		WheelTowerModel.Instance.DeleteRecordPopupData();
	}

	[AsyncStateMachine(typeof(_003CRequestRoleEnergyUpdate_003Ed__32))]
	public UniTask RequestRoleEnergyUpdate()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestRoleEnergyUpdate_003Ed__32 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestRoleEnergyUpdate_003Ed__32>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestTaskReceive_003Ed__33))]
	public UniTask RequestTaskReceive(bool isEndless)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestTaskReceive_003Ed__33 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.isEndless = isEndless;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestTaskReceive_003Ed__33>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestSeasonTaskReceive_003Ed__34))]
	public UniTask RequestSeasonTaskReceive()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestSeasonTaskReceive_003Ed__34 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestSeasonTaskReceive_003Ed__34>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestSeasonTaskProgress_003Ed__35))]
	public UniTask RequestSeasonTaskProgress()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestSeasonTaskProgress_003Ed__35 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestSeasonTaskProgress_003Ed__35>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestMedalInfo_003Ed__36))]
	public UniTask RequestMedalInfo()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestMedalInfo_003Ed__36 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestMedalInfo_003Ed__36>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestSeasonScoreReceive_003Ed__37))]
	public UniTask RequestSeasonScoreReceive()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestSeasonScoreReceive_003Ed__37 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestSeasonScoreReceive_003Ed__37>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestResetLevelRecord_003Ed__38))]
	public UniTask RequestResetLevelRecord(int levelId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestResetLevelRecord_003Ed__38 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.levelId = levelId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestResetLevelRecord_003Ed__38>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestRecommendInfo_003Ed__39))]
	public UniTask RequestRecommendInfo()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestRecommendInfo_003Ed__39 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestRecommendInfo_003Ed__39>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestLastCycleReviewInfo_003Ed__40))]
	public UniTask<NewTowerCycleRecordPb?> RequestLastCycleReviewInfo()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestLastCycleReviewInfo_003Ed__40 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<NewTowerCycleRecordPb>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestLastCycleReviewInfo_003Ed__40>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RequestEndChallenge(Action callback)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected Obj, but got Unknown
		if (SettlementTimerHandle != null)
		{
			SettlementTimerHandle.Remove();
			SettlementTimerHandle = null;
			SetBanTimeStop(ban: false);
		}
		CloseSettlementViewIfExist();
		IsEndingChallenge = true;
		Net.Instance.Call((ERequestMessageId)16261, (IMessage)new NewTowerCycleStartRequest(), (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			NewTowerCycleStartResponse val = (NewTowerCycleStartResponse)msg;
			if (val == null)
			{
				IsEndingChallenge = false;
			}
			else if ((int)val.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val.ErrorCode, (EResponseMessageId)27537);
				IsEndingChallenge = false;
			}
			else
			{
				IsEndingChallenge = false;
				callback();
			}
		}), 0);
	}

	private static void CloseSettlementViewIfExist()
	{
		EUiViewName wheelTowerSettlementView = EUiViewName.WheelTowerSettlementView;
		if (UiManager.Instance.GetViewByName(wheelTowerSettlementView) != null && !UiManager.Instance.IsViewDestroying(wheelTowerSettlementView))
		{
			UiManager.Instance.CloseView(wheelTowerSettlementView);
		}
	}

	public void OpenSeasonMedalView(int seasonId = 0, bool autoShare = false)
	{
		bool hideAllSeasonBtn = UiManager.Instance.GetViewByName(EUiViewName.WheelTowerSeasonMedalView) != null;
		int seasonId2 = ((seasonId != 0) ? seasonId : (WheelTowerModel.Instance.ActivityData?.SeasonId ?? 0));
		WheelTowerSeasonMedalViewData param = new WheelTowerSeasonMedalViewData
		{
			SeasonId = seasonId2,
			HideAllSeasonBtn = hideAllSeasonBtn,
			AutoShare = autoShare
		};
		UiManager.Instance.OpenView(EUiViewName.WheelTowerSeasonMedalView, param);
	}

	public static WheelTowerController GetOrCreateInstance()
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
		_Instance = new WheelTowerController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static WheelTowerController()
	{
		WheelTowerViewNameList = new EUiViewName[20]
		{
			EUiViewName.WheelTowerModeSelectView,
			EUiViewName.WheelTowerRoundSelectView,
			EUiViewName.WheelTowerBuffSelectView,
			EUiViewName.WheelTowerMainView,
			EUiViewName.WheelTowerModeDetailView,
			EUiViewName.WheelTowerPrepareView,
			EUiViewName.WheelTowerEnhanceRoleView,
			EUiViewName.WheelTowerRecordView,
			EUiViewName.WheelTowerScoreLevelRuleView,
			EUiViewName.WheelTowerRecommendView,
			EUiViewName.WheelTowerBossBuffTip,
			EUiViewName.WheelTowerSettlementView,
			EUiViewName.WheelTowerBossHandBookView,
			EUiViewName.WheelTowerLimitRewardView,
			EUiViewName.WheelTowerSeasonRewardView,
			EUiViewName.WheelTowerCoverRecordPopupView,
			EUiViewName.WheelTowerMedalDetailView,
			EUiViewName.WheelTowerSeasonMedalView,
			EUiViewName.WheelTowerSeasonOverviewView,
			EUiViewName.WheelTowerSeasonReviewView
		};
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
