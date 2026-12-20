using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.AdventureGuide;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.ItemReward;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf.Collections;

[Model(0)]
public class ShipTowerModel : ModelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCheckInitProto_003Ed__64 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public ShipTowerModel _003C_003E4__this;

		public bool needInitAreaData;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ShipTowerModel shipTowerModel = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0079;
				}
				if (shipTowerModel.IsNeedRequestInitData())
				{
					UniTask val2 = ShipTowerController.Instance.SlashAndTowerInfoRequest();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCheckInitProto_003Ed__64>(ref val, ref this);
						return;
					}
					goto IL_0079;
				}
				result = false;
				goto end_IL_000e;
				IL_0079:
				val.GetResult();
				if (needInitAreaData)
				{
					shipTowerModel.InitData(force: true);
					shipTowerModel.ClearAreaList();
					shipTowerModel.GetAreaList();
				}
				result = true;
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
	private struct _003CCheckIsNeedShowSeasonReview_003Ed__121 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public ShipTowerModel _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_0200: Unknown result type (might be due to invalid IL or missing references)
			//IL_0205: Unknown result type (might be due to invalid IL or missing references)
			//IL_020c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0262: Unknown result type (might be due to invalid IL or missing references)
			//IL_0267: Unknown result type (might be due to invalid IL or missing references)
			//IL_026e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0229: Unknown result type (might be due to invalid IL or missing references)
			//IL_022e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0232: Unknown result type (might be due to invalid IL or missing references)
			//IL_0237: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_024b: Unknown result type (might be due to invalid IL or missing references)
			//IL_024c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ShipTowerModel shipTowerModel = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val2;
				Awaiter<bool> val;
				switch (num)
				{
				default:
					if (shipTowerModel.SeasonReviewViewPromise != null && !shipTowerModel.SeasonReviewViewPromise.IsFulfilled)
					{
						val = shipTowerModel.SeasonReviewViewPromise.Promise.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCheckIsNeedShowSeasonReview_003Ed__121>(ref val, ref this);
							return;
						}
						goto IL_009a;
					}
					if (shipTowerModel.TimeIsOver())
					{
						val = shipTowerModel.CheckInitProto(needInitAreaData: true).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCheckIsNeedShowSeasonReview_003Ed__121>(ref val, ref this);
							return;
						}
						goto IL_010a;
					}
					goto IL_0112;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009a;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_010a;
				case 2:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0180;
				case 3:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_021b;
				case 4:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0180:
					val2.GetResult();
					shipTowerModel.SeasonReviewViewPromise = new CustomPromise<bool>();
					shipTowerModel.OpenViewReview(new ShipTowerReviewViewParams
					{
						SeasonId = shipTowerModel.CurSeason,
						Promise = shipTowerModel.SeasonReviewViewPromise
					});
					shipTowerModel.IsNeedShowSeasonReview = false;
					shipTowerModel.CheckOldSeasonData();
					val = shipTowerModel.CheckInitProto(needInitAreaData: true).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCheckIsNeedShowSeasonReview_003Ed__121>(ref val, ref this);
						return;
					}
					goto IL_021b;
					IL_010a:
					val.GetResult();
					goto IL_0112;
					IL_0112:
					if (shipTowerModel.IsNeedShowSeasonReview)
					{
						UniTask val3 = ShipTowerController.Instance.SlashAndTowerReviewRequest();
						val2 = val3.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__2 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCheckIsNeedShowSeasonReview_003Ed__121>(ref val2, ref this);
							return;
						}
						goto IL_0180;
					}
					result = false;
					goto end_IL_000e;
					IL_009a:
					val.GetResult();
					result = true;
					goto end_IL_000e;
					IL_021b:
					val.GetResult();
					val = shipTowerModel.SeasonReviewViewPromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCheckIsNeedShowSeasonReview_003Ed__121>(ref val, ref this);
						return;
					}
					break;
				}
				val.GetResult();
				result = true;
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
	private struct _003CCheckShowGetBuff_003Ed__133 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public ShipTowerModel _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ShipTowerModel shipTowerModel = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008a;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_014b;
				}
				if (shipTowerModel.GetBuffViewPromise != null && !shipTowerModel.GetBuffViewPromise.IsFulfilled)
				{
					val = shipTowerModel.GetBuffViewPromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCheckShowGetBuff_003Ed__133>(ref val, ref this);
						return;
					}
					goto IL_008a;
				}
				if (shipTowerModel.GetBuffIdList.Count > 0)
				{
					shipTowerModel.GetBuffViewPromise = new CustomPromise<bool>();
					UiManager.Instance.OpenView(EUiViewName.ShipTowerGetBuffView, new ShipTowerGetBuffViewParams
					{
						ItemDataList = shipTowerModel.GetShowGetBuffDataList(),
						Promise = shipTowerModel.GetBuffViewPromise
					});
					shipTowerModel.GetBuffIdList.Clear();
					val = shipTowerModel.GetBuffViewPromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCheckShowGetBuff_003Ed__133>(ref val, ref this);
						return;
					}
					goto IL_014b;
				}
				result = false;
				goto end_IL_000e;
				IL_014b:
				val.GetResult();
				result = true;
				goto end_IL_000e;
				IL_008a:
				val.GetResult();
				result = true;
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
	private struct _003COpenWelcomeView_003Ed__136 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ShipTowerModel _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ShipTowerModel shipTowerModel = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0089;
				}
				if (num != 1)
				{
					if (shipTowerModel.WelcomeViewPromise != null && !shipTowerModel.WelcomeViewPromise.IsFulfilled)
					{
						val = shipTowerModel.WelcomeViewPromise.Promise.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COpenWelcomeView_003Ed__136>(ref val, ref this);
							return;
						}
						goto IL_0089;
					}
					shipTowerModel.WelcomeViewPromise = new CustomPromise<bool>();
					UiManager.Instance.OpenView(EUiViewName.ShipTowerWelcomeView, new ShipTowerWelcomeViewParams
					{
						Promise = shipTowerModel.WelcomeViewPromise
					});
					val = shipTowerModel.WelcomeViewPromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COpenWelcomeView_003Ed__136>(ref val, ref this);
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
				goto end_IL_000e;
				IL_0089:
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
	private struct _003CReceiveAward_003Ed__149 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ShipTowerModel _003C_003E4__this;

		public int id;

		public int[] ids;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ShipTowerModel shipTowerModel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					shipTowerModel.ReceivingAwardId = id;
					UniTask val = ShipTowerController.Instance.SlashAndTowerScoreRewardRequest(id, ids);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CReceiveAward_003Ed__149>(ref val2, ref this);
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
	private struct _003CRequestRecord_003Ed__153 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = ShipTowerController.Instance.EndLessHistoryRequest();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRequestRecord_003Ed__153>(ref val2, ref this);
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

	private bool IsInitData;

	private readonly List<ShipTowerStageData> StageDataList = new List<ShipTowerStageData>();

	private readonly Dictionary<int, ShipTowerStageData> StageDataMap = new Dictionary<int, ShipTowerStageData>();

	public bool DebugParallaxSub;

	private readonly List<ShipTowerBuffQuality> BuffQualityList = new List<ShipTowerBuffQuality>();

	private readonly Dictionary<int, ShipTowerBuffQuality> BuffQualityMap = new Dictionary<int, ShipTowerBuffQuality>();

	private readonly Dictionary<int, ShipTowerBuffData> BuffDataMap = new Dictionary<int, ShipTowerBuffData>();

	private readonly List<ShipTowerTeamTab> TeamTabList = new List<ShipTowerTeamTab>();

	private readonly Dictionary<int, ShipTowerRoleData> OtherTeamRoleMap = new Dictionary<int, ShipTowerRoleData>();

	private readonly Dictionary<int, ShipTowerRoleData> AllTeamRoleMap = new Dictionary<int, ShipTowerRoleData>();

	private int Season;

	private long SeasonEndTime;

	private bool IsHaveRecord;

	private bool IsNeedShowSeasonReview;

	private readonly List<ShipTowerAreaItemData> AreaList = new List<ShipTowerAreaItemData>();

	private readonly HashSet<int> ReceivedAwardScoreIdSet = new HashSet<int>();

	private int ReceivingAwardId;

	public List<ShipTowerAreaItemData> RecordList = new List<ShipTowerAreaItemData>();

	private int RewardCanReceiveNum;

	private int RewardTotalNum;

	public ShipTowerStageData? ChallengeStageData;

	public readonly List<int> ChallengeBuffIdList = new List<int>();

	public readonly List<ShipTowerReviewItemData> ReviewList = new List<ShipTowerReviewItemData>();

	public readonly List<int> ReviewProgressList = new List<int>();

	private readonly List<int> GetBuffIdList = new List<int>();

	public readonly List<int> ShowBuffIdList = new List<int>();

	private CustomPromise<bool>? WelcomeViewPromise;

	private CustomPromise<bool>? SeasonReviewViewPromise;

	private CustomPromise<bool>? GetBuffViewPromise;

	public ShipTowerBuffData? CurSelectBuffData;

	public readonly HashSet<int> PlayerGetBuffSet = new HashSet<int>();

	public bool IsShowLeftTeamPanel;

	public bool IsOpenedSeasonUpdate;

	public bool IsOpenedViewByWorld;

	private static ShipTowerModel? _Instance;

	public int CurSeason => Season;

	public Nullable CurSeasonCfg
	{
		get
		{
			if (CurSeason == 0)
			{
				return null;
			}
			return ShipTowerConfig.Instance.GetSeasonCfgById(CurSeason);
		}
	}

	public long CurSeasonEndTime => SeasonEndTime;

	public bool CurIsHaveRecord => IsHaveRecord;

	public IReadOnlyList<ShipTowerStageData> TowerStageDataList => StageDataList;

	public IReadOnlyDictionary<int, ShipTowerStageData> TowerStageDataMap => StageDataMap;

	public int GetRewardTotalNum => RewardTotalNum;

	public bool IsRewardAllReceived => ReceivedAwardScoreIdSet.Count == RewardTotalNum;

	public static ShipTowerModel Instance => _Instance;

	protected override bool OnInit()
	{
		UiManager.Instance.AddOpenViewCheckFunction(EUiViewName.ShipTowerView, CheckCanOpen, "ShipTowerModel.CheckCanOpen");
		return true;
	}

	protected override bool OnClear()
	{
		UiManager.Instance.RemoveOpenViewCheckFunction(EUiViewName.ShipTowerView, CheckCanOpen);
		StageDataList.Clear();
		StageDataMap.Clear();
		BuffQualityList.Clear();
		BuffQualityMap.Clear();
		return true;
	}

	protected override bool OnLeaveLevel()
	{
		return true;
	}

	public void InitData(bool force = false)
	{
		if (!IsInitData || force)
		{
			IsInitData = true;
			InitAreaList();
			InitPlayerGetBuffList();
		}
	}

	private void InitPlayerGetBuffList()
	{
		HashSet<int> player = LocalStorage.GetPlayer<HashSet<int>>(ELocalStoragePlayerKey.ShipTowerGetBuffSet);
		if (player == null)
		{
			return;
		}
		foreach (int item in player)
		{
			PlayerGetBuffSet.Add(item);
		}
	}

	public void AddPlayerGetBuff(int buffId)
	{
		PlayerGetBuffSet.Add(buffId);
		LocalStorage.SetPlayer(ELocalStoragePlayerKey.ShipTowerGetBuffSet, PlayerGetBuffSet);
		EventSystem.Instance.Emit(EEventName.ShipTowerBuffNewUpdate);
	}

	private void InitBuffQualityList()
	{
		AddBuffQualityListBySeason(0);
	}

	private void AddBuffQualityListBySeason(int season)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<SlashBuffToItem>? obj = ShipTowerConfig.Instance.GetBuffCfgBySeason(season) ?? new List<SlashBuffToItem>();
		int curSeason = CurSeason;
		List<SlashBuffToItem> list = new List<SlashBuffToItem>();
		foreach (SlashBuffToItem item in obj)
		{
			SlashBuffToItem current = item;
			if (season != 0)
			{
				list.Add(current);
				continue;
			}
			bool flag = curSeason >= current.StartSeason;
			bool flag2 = current.EndSeason == -1 || curSeason <= current.EndSeason;
			if (flag & flag2)
			{
				list.Add(current);
			}
		}
		foreach (SlashBuffToItem item2 in list)
		{
			AddBuffData(item2);
		}
		UpdateBuffQualityList();
	}

	public void CheckOldSeasonBuffQualityList()
	{
		foreach (ShipTowerBuffQuality buffQuality in BuffQualityList)
		{
			bool flag = false;
			foreach (ShipTowerBuffData buff in buffQuality.BuffList)
			{
				if (IsOldSeasonByBuffData(buff))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				continue;
			}
			List<ShipTowerBuffData> list = new List<ShipTowerBuffData>();
			foreach (ShipTowerBuffData buff2 in buffQuality.BuffList)
			{
				if (!IsOldSeasonByBuffData(buff2))
				{
					list.Add(buff2);
				}
			}
			buffQuality.BuffList.Clear();
			buffQuality.BuffList.AddRange(list);
			if (buffQuality.BuffList.Count == 0)
			{
				BuffQualityMap.Remove(buffQuality.Quality);
			}
		}
	}

	private bool IsOldSeasonByBuffData(ShipTowerBuffData buffData)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		if (buffData.Season == 0)
		{
			Nullable buffCfgByItemId = ShipTowerConfig.Instance.GetBuffCfgByItemId(buffData.ItemId);
			if (!buffCfgByItemId.HasValue)
			{
				return true;
			}
			int curSeason = CurSeason;
			SlashBuffToItem value = buffCfgByItemId.Value;
			bool flag = curSeason >= value.StartSeason;
			value = buffCfgByItemId.Value;
			int num;
			if (value.EndSeason != -1)
			{
				int curSeason2 = CurSeason;
				value = buffCfgByItemId.Value;
				num = ((curSeason2 <= value.EndSeason) ? 1 : 0);
			}
			else
			{
				num = 1;
			}
			bool flag2 = (byte)num != 0;
			if (flag)
			{
				return !flag2;
			}
			return true;
		}
		return IsOldSeason(buffData.Season);
	}

	public List<SlashAndTowerCfg> GetZeroSeasonInstConfig()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<SlashAndTowerCfg> stageCfgBySeason = ShipTowerConfig.Instance.GetStageCfgBySeason(0);
		if (stageCfgBySeason == null)
		{
			return new List<SlashAndTowerCfg>();
		}
		Dictionary<int, List<SlashAndTowerCfg>> dictionary = new Dictionary<int, List<SlashAndTowerCfg>>();
		foreach (SlashAndTowerCfg item in stageCfgBySeason)
		{
			SlashAndTowerCfg current = item;
			if (!dictionary.ContainsKey(current.OrderIndex))
			{
				dictionary[current.OrderIndex] = new List<SlashAndTowerCfg>();
			}
			dictionary[current.OrderIndex].Add(current);
		}
		List<SlashAndTowerCfg> list = new List<SlashAndTowerCfg>();
		foreach (KeyValuePair<int, List<SlashAndTowerCfg>> item2 in dictionary)
		{
			List<SlashAndTowerCfg> value = item2.Value;
			if (value.Count == 1)
			{
				list.Add(value[0]);
				continue;
			}
			Nullable val = null;
			int num = 0;
			foreach (SlashAndTowerCfg item3 in value)
			{
				SlashAndTowerCfg current2 = item3;
				if (num <= current2.SeasonVersion && CurSeason >= current2.SeasonVersion)
				{
					num = current2.SeasonVersion;
					val = current2;
				}
			}
			if (val.HasValue)
			{
				list.Add(val.Value);
			}
		}
		list.Sort((SlashAndTowerCfg a, SlashAndTowerCfg b) => a.OrderIndex - b.OrderIndex);
		return list;
	}

	public bool IsOldSeason(int season)
	{
		if (season == 0)
		{
			return false;
		}
		if (season == CurSeason)
		{
			return false;
		}
		return true;
	}

	private void AddBuffData(SlashBuffToItem cfg)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if (!BuffDataMap.ContainsKey(cfg.Id))
		{
			ShipTowerBuffData shipTowerBuffData = new ShipTowerBuffData();
			shipTowerBuffData.Init(cfg);
			BuffDataMap[cfg.Id] = shipTowerBuffData;
			if (BuffQualityMap.ContainsKey(shipTowerBuffData.Quality))
			{
				BuffQualityMap[shipTowerBuffData.Quality].BuffList.Add(shipTowerBuffData);
				return;
			}
			ShipTowerBuffQuality value = new ShipTowerBuffQuality
			{
				Quality = shipTowerBuffData.Quality,
				Title = shipTowerBuffData.GetQualityTitle(),
				BuffList = new List<ShipTowerBuffData> { shipTowerBuffData }
			};
			BuffQualityMap[shipTowerBuffData.Quality] = value;
		}
	}

	private void UpdateBuffQualityList()
	{
		BuffQualityList.Clear();
		BuffQualityList.AddRange(BuffQualityMap.Values);
		BuffQualityList.Sort((ShipTowerBuffQuality a, ShipTowerBuffQuality b) => b.Quality - a.Quality);
	}

	[AsyncStateMachine(typeof(_003CCheckInitProto_003Ed__64))]
	public UniTask<bool> CheckInitProto(bool needInitAreaData = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCheckInitProto_003Ed__64 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.needInitAreaData = needInitAreaData;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCheckInitProto_003Ed__64>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private bool IsNeedRequestInitData()
	{
		if (!IsOpen())
		{
			return false;
		}
		if (TowerStageDataList.Count == 0 || !TowerStageDataList[0].IsHaveProtoData)
		{
			return true;
		}
		if (TimeIsOver())
		{
			return true;
		}
		if (UiManager.Instance.IsViewOpen(EUiViewName.ShipTowerReviewView))
		{
			return true;
		}
		return false;
	}

	private void InitAreaList()
	{
		AreaList.Clear();
		AreaList.Add(CreateAreaDataById(0));
	}

	public void CreateDefaultStageDataList()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (TowerStageDataList.Count > 0)
		{
			return;
		}
		int[] array = new int[2] { 0, 1 };
		foreach (int season in array)
		{
			IReadOnlyList<SlashAndTowerCfg> stageCfgBySeason = ShipTowerConfig.Instance.GetStageCfgBySeason(season);
			if (stageCfgBySeason == null)
			{
				continue;
			}
			foreach (SlashAndTowerCfg item in stageCfgBySeason)
			{
				CreateStageDataByCfg(item);
			}
		}
	}

	private ShipTowerStageData? CreateStageDataById(int id)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		Nullable stageCfgById = ShipTowerConfig.Instance.GetStageCfgById(id);
		if (!stageCfgById.HasValue)
		{
			Log.Instance.Error((ELogModule)263, (ELogAuthor)70, "CreateStageDataById", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			return null;
		}
		return CreateStageDataByCfg(stageCfgById.Value);
	}

	private ShipTowerStageData CreateStageDataByCfg(SlashAndTowerCfg cfg)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		if (StageDataMap.ContainsKey(cfg.Id))
		{
			ShipTowerStageData shipTowerStageData = StageDataMap[cfg.Id];
			if (!StageDataList.Contains(shipTowerStageData))
			{
				StageDataList.Add(shipTowerStageData);
			}
			return shipTowerStageData;
		}
		ShipTowerStageData shipTowerStageData2 = new ShipTowerStageData();
		shipTowerStageData2.Init(cfg);
		shipTowerStageData2.SetOrderIndex(StageDataList.Count + 1);
		StageDataList.Add(shipTowerStageData2);
		StageDataMap[cfg.Id] = shipTowerStageData2;
		return shipTowerStageData2;
	}

	public ShipTowerStageData? GetStageDataById(int id)
	{
		if (!StageDataMap.TryGetValue(id, out ShipTowerStageData value))
		{
			return null;
		}
		return value;
	}

	public ShipTowerStageData? GetEndlessStageData()
	{
		foreach (ShipTowerStageData stageData in StageDataList)
		{
			if (stageData.IsEndLess)
			{
				return stageData;
			}
		}
		if (StageDataList.Count <= 0)
		{
			return null;
		}
		return StageDataList[0];
	}

	public List<ShipTowerBuffQuality> GetBuffQualityList(bool isSortData = false)
	{
		if (isSortData)
		{
			BuffQualityListSortData();
		}
		return BuffQualityList;
	}

	private void BuffQualityListSortData()
	{
		foreach (ShipTowerBuffQuality buffQuality in BuffQualityList)
		{
			buffQuality.BuffList.Sort((ShipTowerBuffData a, ShipTowerBuffData b) => a.Id - b.Id);
		}
	}

	public ShipTowerBuffData? GetBuffDataByBuffId(int buffId)
	{
		if (!BuffDataMap.TryGetValue(buffId, out ShipTowerBuffData value))
		{
			return null;
		}
		return value;
	}

	public void SelectDefaultBuff(int? stageId = null)
	{
		foreach (ShipTowerBuffQuality buffQuality in GetBuffQualityList(isSortData: true))
		{
			foreach (ShipTowerBuffData buff in buffQuality.BuffList)
			{
				if (buff.IsCanUse(stageId))
				{
					buff.SetSelected(isSelected: true);
					return;
				}
			}
		}
		List<ShipTowerBuffQuality> buffQualityList = GetBuffQualityList();
		if (buffQualityList.Count > 0 && buffQualityList[0].BuffList.Count > 0)
		{
			buffQualityList[0].BuffList[0].SetSelected(isSelected: true);
		}
	}

	public int GetRecommendLevelByInstId(int instId)
	{
		return InstanceDungeonConfig.Instance.GetRecommendLevel(instId, WorldLevelModel.Instance.CurWorldLevel);
	}

	public List<ShipTowerTeamTab> GetTeamTabList()
	{
		if (TeamTabList.Count > 0)
		{
			return TeamTabList;
		}
		TeamTabList.Add(new ShipTowerTeamTab
		{
			TabType = EShipTowerTeamTabType.RoleList,
			Title = "GhostShipRoleList_Text"
		});
		TeamTabList.Add(new ShipTowerTeamTab
		{
			TabType = EShipTowerTeamTabType.UseTeam,
			Title = "GhostShipPreTeam_Text"
		});
		return TeamTabList;
	}

	public bool IsOtherTeamRoleData(int roleId)
	{
		return OtherTeamRoleMap.ContainsKey(roleId);
	}

	public ShipTowerRoleData? GetOtherTeamRoleData(int roleId)
	{
		if (!OtherTeamRoleMap.TryGetValue(roleId, out ShipTowerRoleData value))
		{
			return null;
		}
		return value;
	}

	public void AddOtherTeamRoleData(ShipTowerRoleData roleData)
	{
		OtherTeamRoleMap[roleData.RoleIdEdit] = roleData;
	}

	public ShipTowerRoleData? GetAllTeamRoleData(int roleId)
	{
		if (!AllTeamRoleMap.TryGetValue(roleId, out ShipTowerRoleData value))
		{
			return null;
		}
		return value;
	}

	public void AddAllTeamRoleData(ShipTowerRoleData roleData)
	{
		AllTeamRoleMap[roleData.RoleIdEdit] = roleData;
	}

	public void ClearAllTeamRoleData()
	{
		AllTeamRoleMap.Clear();
	}

	public void ClearOtherTeamRoleData()
	{
		OtherTeamRoleMap.Clear();
	}

	public ShipTowerStageData GetNextChallengeStageData(ShipTowerStageData? ignoreData = null)
	{
		foreach (ShipTowerStageData stageData in StageDataList)
		{
			if (!stageData.IsPassed() && stageData.IsUnLocked() && stageData != ignoreData)
			{
				return stageData;
			}
		}
		return StageDataList[StageDataList.Count - 1];
	}

	public void OpenViewMain(ShipTowerViewParams? param = null)
	{
		UiManager.Instance.OpenView(EUiViewName.ShipTowerView, param);
	}

	public void AddNormalStackChildView(bool success, int viewId)
	{
		if (success)
		{
			UiModel.Instance.NormalStack.Peek()?.AddChildViewById(viewId);
		}
	}

	public void OpenViewDesc(ShipTowerDescViewParams param, TOpenViewCallBack? finishCallback = null)
	{
		UiManager.Instance.OpenView(EUiViewName.ShipTowerDescView, param, (bool success, int viewId) =>
		{
			AddNormalStackChildView(success, viewId);
			finishCallback?.Invoke(success, viewId);
		});
	}

	public void OpenViewBuff(ShipTowerBuffViewParams param)
	{
		UiManager.Instance.OpenView(EUiViewName.ShipTowerBuffView, param, AddNormalStackChildView);
	}

	public void OpenViewCover(ShipTowerCoverViewParams param)
	{
		UiManager.Instance.OpenView(EUiViewName.ShipTowerCoverView, param, AddNormalStackChildView);
	}

	public void OpenViewReset(ShipTowerResetViewParams param)
	{
		UiManager.Instance.OpenView(EUiViewName.ShipTowerResetView, param, AddNormalStackChildView);
	}

	public void OpenViewReward(ShipTowerRewardViewParams? param = null)
	{
		UiManager.Instance.OpenView(EUiViewName.ShipTowerRewardView, param, AddNormalStackChildView);
	}

	public void OpenViewPassBuffShow(ShipTowerPassBuffShowViewParams param)
	{
		UiManager.Instance.OpenView(EUiViewName.ShipTowerPassBuffShowView, param, AddNormalStackChildView);
	}

	public void OpenViewTeamRecommend(ShipTowerTeamRecommendViewParams param)
	{
		UiManager.Instance.OpenView(EUiViewName.ShipTowerTeamRecommendView, param, AddNormalStackChildView);
	}

	public void OpenViewMonsterDesc(ShipTowerMonsterDescViewParams param)
	{
		UiManager.Instance.OpenView(EUiViewName.ShipTowerMonsterDescView, param, AddNormalStackChildView);
	}

	public void OpenViewRecord(ShipTowerRecordViewParams? param = null)
	{
		UiManager.Instance.OpenView(EUiViewName.ShipTowerRecordView, param, AddNormalStackChildView);
	}

	public void OpenViewReview(ShipTowerReviewViewParams? param = null)
	{
		UiManager.Instance.OpenView(EUiViewName.ShipTowerReviewView, param, AddNormalStackChildView);
	}

	private bool CheckErrorCode(TErrorCode? response, EResponseMessageId msgId, bool isShowTip = true)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Expected I4, but got Unknown
		if (response == null)
		{
			return true;
		}
		if ((int)response.ErrorCode != 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("ErrorCode", response.ErrorCode);
			buffer[1] = ("MsgId", msgId);
			instance.Info((ELogModule)263, (ELogAuthor)70, "CheckErrorCode", (ReadOnlySpan<(string, object)>)buffer);
			if (isShowTip)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(response.ErrorCode, (int)msgId);
			}
			return true;
		}
		return false;
	}

	public void UpdateSeasonNotify(SlashAndTowerOverNotify notify)
	{
		OpenConfirmSeasonUpdate();
	}

	public void UpdateResultNotify(SlashAndTowerResultNotify notify)
	{
		ShipTowerStageData stageDataById = GetStageDataById(notify.LevelsId);
		if (stageDataById == null)
		{
			LeaveBattle();
		}
		else if (!CheckIsNeedShowConfirmSeasonUpdate())
		{
			stageDataById.ProtoTeamEditFromResult(notify);
			int newChallengeScore = stageDataById.NewChallengeScore;
			bool isNewRecord = stageDataById.IsNewRecord(newChallengeScore);
			string titleA = "GhostShipMonsterScore_Text";
			string titleB = "GhostShipTimeScore_Text";
			List<ShipTowerFightFinishItemData> areaList = new List<ShipTowerFightFinishItemData>
			{
				new ShipTowerFightFinishItemData
				{
					TotalTitle = stageDataById.TeamDataList[0].AreaName,
					TitleA = titleA,
					TitleB = titleB,
					ScoreA = notify.FirstKillMonsterScore,
					ScoreB = notify.FirstRoundScore,
					RoleList = MakeRoleList(stageDataById.TeamDataList[0]),
					BuffId = (stageDataById.TeamDataList[0].BuffDataEdit?.Id ?? 0)
				},
				new ShipTowerFightFinishItemData
				{
					TotalTitle = stageDataById.TeamDataList[1].AreaName,
					TitleA = titleA,
					TitleB = titleB,
					ScoreA = notify.SecondKillMonsterScore,
					ScoreB = notify.SecondRoundScore,
					RoleList = MakeRoleList(stageDataById.TeamDataList[1]),
					BuffId = (stageDataById.TeamDataList[1].BuffDataEdit?.Id ?? 0)
				}
			};
			UiManager.Instance.OpenView(EUiViewName.ShipTowerFightFinishView, new ShipTowerFightFinishViewParams
			{
				TotalScore = newChallengeScore,
				GradeResId = GetStageGradeResIdByStageId(stageDataById.Id, newChallengeScore),
				IsNewRecord = isNewRecord,
				ButtonList = GetFightFinishButtonList(stageDataById, newChallengeScore),
				AreaList = areaList,
				IsEndless = stageDataById.IsEndLess
			});
		}
		static List<ShipTowerMediumItemData> MakeRoleList(ShipTowerTeamData teamData)
		{
			List<ShipTowerMediumItemData> list = new List<ShipTowerMediumItemData>();
			foreach (ShipTowerRoleData role in teamData.RoleList)
			{
				list.Add(new ShipTowerMediumItemData
				{
					Id = role.RoleIdEdit,
					Count = (RoleModel.Instance.GetRoleDataById(role.RoleIdEdit)?.GetLevelData().GetLevel() ?? 0),
					SkillBranchId = role.SkillBranchIdEdit
				});
			}
			return list;
		}
	}

	private List<IRewardExploreConfirmButton> GetFightFinishButtonList(ShipTowerStageData stageData, int newScore)
	{
		List<IRewardExploreConfirmButton> list = new List<IRewardExploreConfirmButton>
		{
			new RewardExploreConfirmButtonData
			{
				ButtonTextId = "ConfirmBox_252_ButtonText_0",
				DescriptionTextId = null,
				IsTimeDownCloseView = true,
				IsClickedCloseView = true,
				OnClickedCallback = (int _) =>
				{
					OpenViewMain(new ShipTowerViewParams
					{
						StageId = stageData.Id,
						IsFromInstanceDungeon = true
					});
				}
			},
			new RewardExploreConfirmButtonData
			{
				ButtonTextId = "Text_ButtonTextConfirmResult_Text",
				DescriptionTextId = null,
				IsTimeDownCloseView = true,
				IsClickedCloseView = true,
				OnClickedCallback = null
			}
		};
		if (stageData.IsNeedSureScore)
		{
			list[0] = null;
			list[1].OnClickedCallback = (int _) =>
			{
				stageData.SureResultFromInstance();
			};
		}
		else if (stageData.IsEndLess)
		{
			list[1].ButtonTextId = "Text_ButtonTextRetry_Text";
			list[1].OnClickedCallback = (int _) =>
			{
				stageData.GotoDescFromInstance();
			};
			stageData.SaveLastData();
		}
		else if (!stageData.CheckPass(newScore))
		{
			list[1].ButtonTextId = "Text_ButtonTextRetry_Text";
			list[1].DescriptionTextId = "Text_NotFinished_Text";
			list[1].OnClickedCallback = (int _) =>
			{
				stageData.GotoDescFromInstance();
			};
			stageData.SaveLastData();
		}
		else
		{
			ShipTowerStageData nextStageData = GetNextChallengeStageData(stageData);
			string multiTextByKey = TextConfig.Instance.GetMultiTextByKey(nextStageData.TitleKey);
			list[1].ButtonTextId = "Text_ButtonTextContinue_Text";
			list[1].DescriptionTextId = "Text_ButtonTextGoOnTower_Text";
			IRewardExploreConfirmButton rewardExploreConfirmButton = list[1];
			int num = 2;
			List<object> list2 = new List<object>(num);
			CollectionsMarshal.SetCount(list2, num);
			Span<object> span = CollectionsMarshal.AsSpan(list2);
			int num2 = 0;
			span[num2] = multiTextByKey;
			num2++;
			span[num2] = nextStageData.OrderIndex;
			rewardExploreConfirmButton.DescriptionArgs = list2;
			list[1].OnClickedCallback = (int _) =>
			{
				stageData.GotoNextDescFromInstance(nextStageData);
			};
			stageData.SaveLastData();
		}
		return list;
	}

	public void UpdateLevelPlayNotify(SlashAndTowerLevelPlayNotify notify)
	{
		foreach (SlashLevelPlayInfo slashLevelPlayInfo in notify.SlashLevelPlayInfos)
		{
			ShipTowerStageData stageDataById = GetStageDataById(slashLevelPlayInfo.Id);
			stageDataById?.ProtoNotifyUpdateData(slashLevelPlayInfo);
			if (stageDataById != null && stageDataById.IsEndLess && !IsOldSeason(stageDataById.BelongToSeason) && stageDataById.IsTeamSetRoleFinish())
			{
				IsHaveRecord = true;
				EventSystem.Instance.Emit(EEventName.ShipTowerEndlessRecordUpdate);
			}
		}
		UpdateAreaListState();
	}

	public void SlashAndTowerInfoResponse(SlashAndTowerInfoResponse? response)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (CheckErrorCode((response != null) ? new TErrorCode
		{
			ErrorCode = response.ErrorCode
		} : null, (EResponseMessageId)25770, isShowTip: false))
		{
			return;
		}
		StageDataMap.Clear();
		StageDataList.Clear();
		if (((response != null) ? response.SlashLevelPlayInfos : null) != null)
		{
			foreach (SlashLevelPlayInfo slashLevelPlayInfo in response.SlashLevelPlayInfos)
			{
				CreateStageDataById(slashLevelPlayInfo.Id);
			}
		}
		Season = ((StageDataList.Count > 0) ? new int?(StageDataList[StageDataList.Count - 1].BelongToSeason) : ((int?)null)) ?? 1;
		InitBuffQualityList();
		SeasonEndTime = MathUtils.Instance.LongToNumber((response != null) ? response.SeasonEndTime : 0);
		IsHaveRecord = response != null && response.ExistEndlessRecord;
		IsNeedShowSeasonReview = response != null && response.UpdateSeason;
		CheckOldSeasonBuffQualityList();
		AddBuffQualityListBySeason(CurSeason);
		if (((response != null) ? response.SlashLevelPlayInfos : null) != null)
		{
			foreach (SlashLevelPlayInfo slashLevelPlayInfo2 in response.SlashLevelPlayInfos)
			{
				GetStageDataById(slashLevelPlayInfo2.Id)?.ProtoNotifyInitData(slashLevelPlayInfo2);
			}
		}
		ReceivedAwardScoreIdSet.Clear();
		if (((response != null) ? response.ReceivedAward : null) != null)
		{
			foreach (int item in response.ReceivedAward)
			{
				ReceivedAwardScoreIdSet.Add(item);
			}
		}
		SetChallengeBuffIdList((((response != null) ? response.BuffCache : null) != null) ? new List<int>((IEnumerable<int>)response.BuffCache) : new List<int>());
		ActivityShipTowerData? activityShipTowerData = ActivityShipTowerController.Instance?.Data;
		if (activityShipTowerData != null && activityShipTowerData.RedPointShowState)
		{
			AdventureGuideModel.Instance.ReportPeriodicActivityRedAppear(EDungeonSubType.ShipTower);
		}
	}

	public void SlashAndTowerScoreRewardResponse(SlashAndTowerScoreRewardResponse? response)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (CheckErrorCode((response != null) ? new TErrorCode
		{
			ErrorCode = response.ErrorCode
		} : null, (EResponseMessageId)26298))
		{
			return;
		}
		if (((response != null) ? response.RewardIds : null) != null)
		{
			foreach (int rewardId in response.RewardIds)
			{
				ReceivedAwardScoreIdSet.Add(rewardId);
			}
		}
		UpdateAreaListState();
		EventSystem.Instance.Emit(EEventName.ShipTowerRewardReceive, ReceivingAwardId);
	}

	public void EndLessHistoryResponse(EndLessHistoryResponse? response)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (!CheckErrorCode((response != null) ? new TErrorCode
		{
			ErrorCode = response.ErrorCode
		} : null, (EResponseMessageId)15777))
		{
			RecordList.Clear();
			AddRecord("GhostShipCycle_Text1", (response != null) ? response.NowSeasonRecord : null);
			AddRecord("GhostShipCycle_Text2", (response != null) ? response.HistoryRecord : null);
		}
	}

	private void AddRecord(string name, EndlessBattleRecord? protoInfo)
	{
		ShipTowerAreaItemData data;
		if (protoInfo != null && (protoInfo == null || protoInfo.Id != 0))
		{
			string text = "GhostShipRecordTime_Text";
			double timeStampSecond = MathUtils.Instance.LongToNumber(protoInfo.SaveTime);
			data = new ShipTowerAreaItemData
			{
				Id = 0,
				Name = name,
				Desc = TextConfig.Instance.GetMultiTextByKey(text, text),
				TimeContent = TimeUtil.Instance.DateFormat4String(timeStampSecond),
				RecordList = new List<ShipTowerRecordItemData>()
			};
			functionAddTeam("GhostShipTeamName_Text1", protoInfo.FirstRecord);
			functionAddTeam("GhostShipTeamName_Text2", protoInfo.SecondRecord);
			RecordList.Add(data);
		}
		void functionAddTeam(string teamTitle, HalfEndlessBattleRecord? teamInfo)
		{
			if (teamInfo != null)
			{
				BattleFormation battleFormation = teamInfo.BattleFormation;
				RepeatedField<int> val = ((battleFormation != null) ? battleFormation.SelectRoles : null);
				List<int> list = ((val != null) ? new List<int>((IEnumerable<int>)val) : new List<int>());
				List<int> list2 = new List<int>((IEnumerable<int>)teamInfo.RoleLevels);
				BattleFormation battleFormation2 = teamInfo.BattleFormation;
				RepeatedField<int> val2 = ((battleFormation2 != null) ? battleFormation2.SkillBranchIds : null);
				List<ShipTowerMediumItemData> list3 = new List<ShipTowerMediumItemData>();
				for (int i = 0; i < list.Count; i++)
				{
					int id = list[i];
					int count = ((i < list2.Count) ? list2[i] : 0);
					int skillBranchId = ((val2 != null && i < val2.Count) ? val2[i] : 0);
					list3.Add(new ShipTowerMediumItemData
					{
						Id = id,
						Count = count,
						SkillBranchId = skillBranchId
					});
				}
				ShipTowerRecordItemData shipTowerRecordItemData = new ShipTowerRecordItemData
				{
					Title = TextConfig.Instance.GetMultiTextByKey(teamTitle, teamTitle),
					Score = teamInfo.MaxScore,
					Wave = teamInfo.MaxRound,
					TeamList = list3
				};
				BattleFormation battleFormation3 = teamInfo.BattleFormation;
				shipTowerRecordItemData.BuffId = ((battleFormation3 != null) ? battleFormation3.BuffSelect : 0);
				ShipTowerRecordItemData item = shipTowerRecordItemData;
				data.RecordList.Add(item);
			}
		}
	}

	public void SlashAndTowerSaveRecordResponse(int id, SlashAndTowerSaveRecordResponse? response)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (!CheckErrorCode((response != null) ? new TErrorCode
		{
			ErrorCode = response.ErrorCode
		} : null, (EResponseMessageId)21377))
		{
			GetStageDataById(id)?.CoverChallenge();
			UpdateAreaListState();
			SetChallengeStageDataNull();
			ScrollingTipsController.Instance.ShowTipsByTextId("GhostShipRecordSuccess_Text");
			EventSystem.Instance.Emit(EEventName.ShipTowerSureCoverChallenge, id);
		}
	}

	public void SlashAndTowerResetResponse(int id, SlashAndTowerResetResponse? response)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (!CheckErrorCode((response != null) ? new TErrorCode
		{
			ErrorCode = response.ErrorCode
		} : null, (EResponseMessageId)21104))
		{
			GetStageDataById(id)?.ResetStage();
			UpdateAreaListState();
			EventSystem.Instance.Emit(EEventName.ShipTowerSureResetStage, id);
			ScrollingTipsController.Instance.ShowTipsByTextId("GhostShipRecordReset_Text");
		}
	}

	public void SlashAndTowerRecommendResponse(int id, SlashAndTowerRecommendResponse? response)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (!CheckErrorCode((response != null) ? new TErrorCode
		{
			ErrorCode = response.ErrorCode
		} : null, (EResponseMessageId)18221))
		{
			GetStageDataById(id)?.ProtoUpdateTeamRecommendList(response);
		}
	}

	public void SlashAndTowerReviewResponse(LstBattleRecordResponse? response)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (CheckErrorCode((response != null) ? new TErrorCode
		{
			ErrorCode = response.ErrorCode
		} : null, (EResponseMessageId)27057))
		{
			return;
		}
		ReviewList.Clear();
		if (((response != null) ? response.LstLevelInfos : null) != null)
		{
			foreach (LstLevelInfo lstLevelInfo in response.LstLevelInfos)
			{
				int levelId = lstLevelInfo.LevelId;
				int score = lstLevelInfo.Score;
				ReviewList.Add(new ShipTowerReviewItemData
				{
					Title = GetStageNameById(levelId),
					Score = score,
					Grade = GetStageGradeResIdByStageId(levelId, score),
					StageId = levelId,
					IsQuickPass = lstLevelInfo.EasyPassFlag
				});
			}
		}
		ReviewProgressList.Clear();
		ReviewProgressList.Add((response != null) ? response.LastCanRewardCount : 0);
		ReviewProgressList.Add((response != null) ? response.LastTotalRewardCount : 0);
	}

	public bool CheckCanOpen(EUiViewName name, object ob)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		if (OnlineModel.Instance.GetIsTeamModel())
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("ErrorCode_600064_Text");
			return false;
		}
		bool flag = IsOpen();
		if (!flag)
		{
			Nullable functionCondition = FunctionConfig.Instance.GetFunctionCondition(10081);
			int? num;
			if (!functionCondition.HasValue)
			{
				num = null;
			}
			else
			{
				FunctionCondition valueOrDefault = functionCondition.GetValueOrDefault();
				num = valueOrDefault.OpenConditionId;
			}
			int? num2 = num;
			if (num2.HasValue)
			{
				Nullable conditionGroupConfig = ConditionConfig.Instance.GetConditionGroupConfig(num2.Value);
				object obj;
				ConditionGroup val;
				if (!conditionGroupConfig.HasValue)
				{
					obj = null;
				}
				else
				{
					val = conditionGroupConfig.GetValueOrDefault();
					obj = val.HintText;
				}
				if (obj != null)
				{
					ScrollingTipsController instance = ScrollingTipsController.Instance;
					val = conditionGroupConfig.Value;
					instance.ShowTipsByTextId(val.HintText);
				}
			}
		}
		return flag;
	}

	public bool CheckInBattleShipTower()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (!GameModeController.Instance.IsInInstance())
		{
			return false;
		}
		int instanceId = CreatureModel.Instance.GetInstanceId();
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceId);
		if (config.HasValue)
		{
			InstanceDungeon value = config.Value;
			if (value.InstSubType == 27)
			{
				return true;
			}
		}
		return false;
	}

	public bool IsOpen()
	{
		return FunctionModel.Instance.IsOpen(10081);
	}

	public void StartChallenge(ShipTowerStageData stageData)
	{
		ChallengeStageData = stageData;
		List<int> list = new List<int>();
		foreach (ShipTowerTeamData teamData in stageData.TeamDataList)
		{
			list.Add(teamData.BuffDataEdit?.Id ?? 0);
		}
		SetChallengeBuffIdList(list);
		ShipTowerController.Instance.RequestChallenge(stageData);
	}

	private void SetChallengeBuffIdList(List<int> buffIdList)
	{
		ChallengeBuffIdList.Clear();
		ChallengeBuffIdList.AddRange(buffIdList);
	}

	public void AgainChallenge()
	{
		if (!CheckIsNeedShowConfirmSeasonUpdate() && CheckChallengeStageData() && !SceneTeamModel.Instance.IsAllNormalRoleDid())
		{
			UiTimeDilation.Instance.DeleteWaitSetTimeDilationTag("ShipTower");
			int instanceId = CreatureModel.Instance.GetInstanceId();
			ShipTowerStageData? challengeStageData = ChallengeStageData;
			bool isFromLast = challengeStageData != null && challengeStageData.TeamDataList[1].InstId == instanceId;
			ShipTowerController.Instance.RequestChallenge(ChallengeStageData, isFromLast, isAgain: true);
		}
	}

	public void OpenViewMainFromFight()
	{
		if (CheckChallengeStageData())
		{
			UiTimeDilation.Instance.DeleteWaitSetTimeDilationTag("ShipTower");
			int id = ChallengeStageData.Id;
			OpenViewMain(new ShipTowerViewParams
			{
				StageId = id,
				IsFromInstanceDungeon = true
			});
		}
	}

	private bool CheckChallengeStageData()
	{
		if (ChallengeStageData != null)
		{
			return true;
		}
		int instanceId = CreatureModel.Instance.GetInstanceId();
		foreach (ShipTowerStageData stageData in StageDataList)
		{
			if (stageData.InstIds.Contains(instanceId))
			{
				ChallengeStageData = stageData;
				return true;
			}
		}
		return false;
	}

	public void ClearChallengeStageData()
	{
		if (ChallengeStageData != null)
		{
			ChallengeStageData.UpdateToEdit();
			SetChallengeStageDataNull();
		}
	}

	public void SetChallengeStageDataNull()
	{
		ChallengeStageData = null;
	}

	[AsyncStateMachine(typeof(_003CCheckIsNeedShowSeasonReview_003Ed__121))]
	public UniTask<bool> CheckIsNeedShowSeasonReview()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCheckIsNeedShowSeasonReview_003Ed__121 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCheckIsNeedShowSeasonReview_003Ed__121>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void CheckOldSeasonData()
	{
		List<ShipTowerStageData> list = new List<ShipTowerStageData>();
		foreach (ShipTowerStageData stageData in StageDataList)
		{
			if (stageData.IsOldSeasonData())
			{
				list.Add(stageData);
			}
		}
		if (list.Count <= 0)
		{
			return;
		}
		foreach (ShipTowerStageData item in list)
		{
			item.ResetStage();
			EventSystem.Instance.Emit(EEventName.ShipTowerStageUpdate, item.Id);
		}
		UpdateAreaListState();
	}

	public string GetStageGradeResId(string charStr)
	{
		ShipTowerDefine.shipTowerScoreGradeMap.TryGetValue(charStr, out ShipTowerScoreGrade value);
		if (value == null)
		{
			return ShipTowerDefine.shipTowerScoreGradeMap["D"].ResId;
		}
		return value.ResId;
	}

	public string GetShareStageGradeResId(string charStr)
	{
		ShipTowerDefine.shipTowerScoreGradeMap.TryGetValue(charStr, out ShipTowerScoreGrade value);
		if (value == null)
		{
			return ShipTowerDefine.shipTowerScoreGradeMap["D"].BigResId;
		}
		return value.BigResId;
	}

	public string? GetStageGradeResIdByStageId(int stageId, int score)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		ShipTowerStageData stageDataById = GetStageDataById(stageId);
		if (stageDataById != null)
		{
			return stageDataById.GetStageGradeResIdByScore(score);
		}
		Nullable stageCfgById = ShipTowerConfig.Instance.GetStageCfgById(stageId);
		if (stageCfgById.HasValue)
		{
			SlashAndTowerCfg value = stageCfgById.Value;
			int[] targetList = value.TargetScore();
			value = stageCfgById.Value;
			return GetStageGradeResIdByScore(score, targetList, value.ScoreStage());
		}
		return null;
	}

	public string? GetStageGradeResIdByScore(int score, int[] targetList, string[] stageList)
	{
		for (int num = targetList.Length - 1; num >= 0; num--)
		{
			if (score >= targetList[num])
			{
				return GetStageGradeResId(stageList[num]);
			}
		}
		return null;
	}

	public string? GetShareStageGradeResIdByScore(int score, int[] targetList, string[] stageList)
	{
		for (int num = targetList.Length - 1; num >= 0; num--)
		{
			if (score >= targetList[num])
			{
				return GetShareStageGradeResId(stageList[num]);
			}
		}
		return null;
	}

	public string GetStageNameById(int stageId)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		ShipTowerStageData stageDataById = GetStageDataById(stageId);
		string text = null;
		if (stageDataById != null)
		{
			text = stageDataById.TitleKey;
		}
		Nullable stageCfgById = ShipTowerConfig.Instance.GetStageCfgById(stageId);
		if (stageCfgById.HasValue)
		{
			SlashAndTowerCfg value = stageCfgById.Value;
			text = value.Title;
		}
		if (text != null)
		{
			return TextConfig.Instance.GetMultiTextByKey(text, text);
		}
		return "";
	}

	public int GetStageOrderIndexById(int stageId)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		ShipTowerStageData stageDataById = GetStageDataById(stageId);
		int result = 0;
		if (stageDataById != null)
		{
			result = stageDataById.OrderIndex;
		}
		Nullable stageCfgById = ShipTowerConfig.Instance.GetStageCfgById(stageId);
		if (stageCfgById.HasValue)
		{
			SlashAndTowerCfg value = stageCfgById.Value;
			result = value.OrderIndex;
		}
		return result;
	}

	public bool GetStageIsEndlessById(int stageId)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		ShipTowerStageData stageDataById = GetStageDataById(stageId);
		if (stageDataById != null)
		{
			return stageDataById.IsEndLess;
		}
		Nullable stageCfgById = ShipTowerConfig.Instance.GetStageCfgById(stageId);
		if (stageCfgById.HasValue)
		{
			SlashAndTowerCfg value = stageCfgById.Value;
			return value.EndLess;
		}
		return false;
	}

	public IBattleUiHoverTipsD GetInTheBattleBuffInfo()
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		ShipTowerStageData? obj = (CheckChallengeStageData() ? ChallengeStageData : StageDataList[0]);
		int instId = CreatureModel.Instance.GetInstanceId();
		int index = obj?.TeamDataList.FindIndex((ShipTowerTeamData data) => data.InstId == instId) ?? 0;
		int id = ChallengeBuffIdList[index];
		Nullable buffCfgById = ShipTowerConfig.Instance.GetBuffCfgById(id);
		int num;
		if (buffCfgById.HasValue)
		{
			SlashBuffToItem value = buffCfgById.Value;
			num = value.ItemId;
		}
		else
		{
			num = 0;
			using Dictionary<int, ShipTowerBuffData>.Enumerator enumerator = BuffDataMap.GetEnumerator();
			if (enumerator.MoveNext())
			{
				num = enumerator.Current.Value.ItemId;
			}
		}
		Nullable itemConfig = InventoryConfig.Instance.GetItemConfig(num);
		ItemInfo value2 = itemConfig.Value;
		string name = value2.Name;
		value2 = itemConfig.Value;
		string obtainedShowDescription = value2.ObtainedShowDescription;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(25, 1);
		defaultInterpolatedStringHandler.AppendLiteral("GhostShipItemQuality_Text");
		value2 = itemConfig.Value;
		defaultInterpolatedStringHandler.AppendFormatted(value2.QualityId);
		string subTitleKey = defaultInterpolatedStringHandler.ToStringAndClear();
		return new BattleUiHoverTipsD
		{
			TitleKey = name,
			SubTitleKey = subTitleKey,
			ItemInfo = new PropSmallItemGrid
			{
				ItemConfigId = num,
				Data = null
			},
			DescInfoList = new List<IBattleUiHoverTipsDescInfo>
			{
				new BattleUiHoverTipsDescInfo
				{
					DescKey = obtainedShowDescription,
					DescUseChangeColor = true
				}
			},
			DescTitleKey = "GhostShipSkillTitle_Text"
		};
	}

	public void AddShowBuffId(int buffId, bool isShowTips = true)
	{
		GetBuffIdList.Add(buffId);
		if (isShowTips)
		{
			ShowBuffIdList.Add(buffId);
			if (!UiManager.Instance.IsViewOpen(EUiViewName.ShipTowerShowBuffView))
			{
				UiManager.Instance.OpenView(EUiViewName.ShipTowerShowBuffView);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CCheckShowGetBuff_003Ed__133))]
	public UniTask<bool> CheckShowGetBuff()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCheckShowGetBuff_003Ed__133 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCheckShowGetBuff_003Ed__133>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void ClearGetBuffIdList()
	{
		GetBuffIdList.Clear();
	}

	private List<TItem> GetShowGetBuffDataList()
	{
		List<TItem> list = new List<TItem>();
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (int getBuffId in GetBuffIdList)
		{
			ShipTowerBuffData buffDataByBuffId = GetBuffDataByBuffId(getBuffId);
			if (buffDataByBuffId != null)
			{
				if (dictionary.TryGetValue(buffDataByBuffId.ItemId, out var value))
				{
					TItem value2 = list[value];
					value2.Count++;
					list[value] = value2;
				}
				else
				{
					dictionary[buffDataByBuffId.ItemId] = list.Count;
					list.Add(new TItem(new InventoryDefine.GetItemData(buffDataByBuffId.ItemId, 0), 0));
				}
			}
		}
		return list;
	}

	[AsyncStateMachine(typeof(_003COpenWelcomeView_003Ed__136))]
	public UniTask OpenWelcomeView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COpenWelcomeView_003Ed__136 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenWelcomeView_003Ed__136>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void CloseWelcomeView()
	{
		UiManager.Instance.CloseView(EUiViewName.ShipTowerWelcomeView);
	}

	public bool CheckIsNeedShowConfirmSeasonUpdate(Action? confirmCallback = null)
	{
		if (IsShowConfirmSeasonUpdate())
		{
			OpenConfirmSeasonUpdate(confirmCallback);
			return true;
		}
		return false;
	}

	private bool IsShowConfirmSeasonUpdate()
	{
		if (IsNeedShowSeasonReview)
		{
			return true;
		}
		if (TimeIsOver())
		{
			return true;
		}
		return false;
	}

	private void OpenConfirmSeasonUpdate(Action? confirmCallback = null)
	{
		if (!IsOpenedSeasonUpdate)
		{
			IsOpenedSeasonUpdate = true;
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.ShipTowerSeasonUpdate);
			Action value = () =>
			{
				(confirmCallback ?? new Action(ConfirmSeasonUpdateCallback))?.Invoke();
				IsOpenedSeasonUpdate = false;
			};
			confirmBoxDataNew.FunctionMap[1] = value;
			confirmBoxDataNew.FunctionMap[2] = value;
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
	}

	public void OpenConfirmBackWorld()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.ShipTowerFromViewLeaveInst);
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			LeaveBattle();
		};
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void ConfirmSeasonUpdateCallback()
	{
		if (!LeaveBattle())
		{
			CloseMainView();
		}
	}

	public bool LeaveBattle()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (!CheckInBattleShipTower())
		{
			return false;
		}
		UiTimeDilation.Instance.DeleteWaitSetTimeDilationTag("ShipTower");
		TowerModel.Instance.CurrentTowerId = -1;
		UniTaskExtensions.Forget<bool>(InstanceDungeonEntranceController.Instance.LeaveInstanceDungeon());
		return true;
	}

	public bool IsExistFirstGetBuff()
	{
		foreach (ShipTowerBuffQuality buffQuality in BuffQualityList)
		{
			foreach (ShipTowerBuffData buff in buffQuality.BuffList)
			{
				if (buff.IsFirstGet())
				{
					return true;
				}
			}
		}
		return false;
	}

	public void CloseMainView()
	{
		UiManager.Instance.CloseView(EUiViewName.ShipTowerView);
	}

	public double GetRemainTime()
	{
		if (CurSeasonEndTime <= 0)
		{
			return 0.0;
		}
		return (double)CurSeasonEndTime - TimeUtil.Instance.GetServerTime();
	}

	public bool TimeIsOver()
	{
		return GetRemainTime() <= 0.0;
	}

	public string GetRewardCountDownDesc()
	{
		double remainTime = GetRemainTime();
		ICountDown remainTimeDataFormat = TimeUtil.Instance.GetRemainTimeDataFormat3(remainTime);
		if (remainTimeDataFormat.CountDownText == null)
		{
			return "";
		}
		string key = "GhostShipTimeLimit_Text";
		return TextConfig.Instance.GetMultiText(key, remainTimeDataFormat.CountDownText);
	}

	[AsyncStateMachine(typeof(_003CReceiveAward_003Ed__149))]
	public UniTask ReceiveAward(int id, int[] ids)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CReceiveAward_003Ed__149 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.id = id;
		obj.ids = ids;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CReceiveAward_003Ed__149>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public bool IsCanReceiveAward()
	{
		return RewardCanReceiveNum > 0;
	}

	public bool IsEndlessRecordOpen()
	{
		return CurIsHaveRecord;
	}

	public bool IsCanUseRole(int roleId)
	{
		if (RoleModel.Instance.GetRoleInstanceById(roleId) == null)
		{
			return false;
		}
		return true;
	}

	[AsyncStateMachine(typeof(_003CRequestRecord_003Ed__153))]
	public UniTask RequestRecord()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestRecord_003Ed__153 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestRecord_003Ed__153>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public ICountDown GetSeasonCountDownData()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		double num = GetRemainTime();
		if (num <= 1.0)
		{
			num = 1.0;
		}
		ETimeType value = (ETimeType)((num >= 86400.0) ? 3 : ((!(num >= 3600.0)) ? 1 : 2));
		ETimeType value2 = (ETimeType)((num >= 86400.0) ? 2 : ((num >= 3600.0) ? 1 : 0));
		return TimeUtil.Instance.GetCountDownDataFormat2(num, value, value2);
	}

	public string GetStageAreaName(int? stageId = null)
	{
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		ShipTowerStageData shipTowerStageData;
		if (!stageId.HasValue)
		{
			shipTowerStageData = GetCurrentStage();
		}
		else
		{
			shipTowerStageData = GetStageDataById(stageId.Value);
			if (shipTowerStageData == null)
			{
				shipTowerStageData = ((StageDataList.Count > 0) ? StageDataList[0] : null);
			}
		}
		int num = -1;
		for (int i = 0; i < StageDataList.Count; i++)
		{
			if (StageDataList[i].Id == shipTowerStageData?.Id)
			{
				num = i;
				break;
			}
		}
		IReadOnlyList<SlashTowerShowStage> allShowStageCfg = ShipTowerConfig.Instance.GetAllShowStageCfg();
		if (allShowStageCfg != null)
		{
			foreach (SlashTowerShowStage item in allShowStageCfg)
			{
				SlashTowerShowStage current = item;
				if (current.OutIndex >= num)
				{
					return TextConfig.Instance.GetMultiTextByKey(current.Name, current.Name);
				}
			}
		}
		return "";
	}

	public string GetCurrentStageSeasonName()
	{
		ShipTowerStageData? currentStage = GetCurrentStage();
		if ((currentStage != null && currentStage.BelongToSeason == 0) || !IsOpen())
		{
			string text = "GhostShipProgressName_Text1";
			return TextConfig.Instance.GetMultiTextByKey(text, text);
		}
		string text2 = "GhostShipProgressName_Text2";
		return TextConfig.Instance.GetMultiTextByKey(text2, text2);
	}

	public string GetCurrentStageSeasonName2()
	{
		ShipTowerStageData? currentStage = GetCurrentStage();
		if (currentStage != null && currentStage.BelongToSeason == 0)
		{
			string text = "GhostShipLevelStage_Text1";
			return TextConfig.Instance.GetMultiTextByKey(text, text);
		}
		string text2 = "GhostShipLevelStage_Text4";
		return TextConfig.Instance.GetMultiTextByKey(text2, text2);
	}

	public ShipTowerStageData? GetCurrentStage()
	{
		for (int num = StageDataList.Count - 1; num >= 0; num--)
		{
			ShipTowerStageData shipTowerStageData = StageDataList[num];
			if (shipTowerStageData.IsUnLocked())
			{
				return shipTowerStageData;
			}
		}
		if (StageDataList.Count <= 0)
		{
			return null;
		}
		return StageDataList[0];
	}

	public bool IsPassZeroSeason()
	{
		if (!IsOpen())
		{
			return false;
		}
		ShipTowerStageData? currentStage = GetCurrentStage();
		if (currentStage == null)
		{
			return true;
		}
		return currentStage.BelongToSeason != 0;
	}

	public List<FormationData> GetPlayerTeamList()
	{
		List<FormationData> list = new List<FormationData>();
		int maxFormationId = FormationConfig.Instance.GetMaxFormationId();
		for (int i = 1; i <= maxFormationId; i++)
		{
			FormationData formationData = FormationModel.Instance.GetFormationData(i);
			if (formationData != null)
			{
				list.Add(formationData);
			}
			else
			{
				list.Add(new FormationData(i));
			}
		}
		return list;
	}

	public void UpdateToEdit()
	{
		StageDataList.ForEach((ShipTowerStageData stageData) =>
		{
			stageData.UpdateToEdit();
		});
	}

	public List<ShipTowerAreaItemData> GetAreaList()
	{
		if (AreaList.Count >= 2)
		{
			return AreaList;
		}
		if (AreaList.Count == 0)
		{
			InitAreaList();
		}
		int areaId = Math.Max(CurSeason, 1);
		AreaList.Add(CreateAreaDataById(areaId));
		AreaList.Add(CreateAreaDataById(areaId, isEndless: true));
		UpdateAreaListState();
		return AreaList;
	}

	public ShipTowerAreaItemData CreateAreaDataById(int areaId, bool isEndless = false)
	{
		List<ShipTowerRewardItemData> rewardListByAreaId = GetRewardListByAreaId(areaId, isEndless);
		string name = "GhostShipLevelStage_Text1";
		if (areaId != 0)
		{
			name = (isEndless ? "GhostShipLevelStage_Text3" : "GhostShipLevelStage_Text2");
		}
		return new ShipTowerAreaItemData
		{
			Id = areaId,
			Index = AreaList.Count,
			Name = name,
			Desc = "",
			RewardList = rewardListByAreaId,
			IsEndless = isEndless,
			MaxScore = ((rewardListByAreaId.Count > 0) ? new int?(rewardListByAreaId[rewardListByAreaId.Count - 1].TotalScore) : ((int?)null)).GetValueOrDefault()
		};
	}

	public List<ShipTowerRewardItemData> GetRewardListByAreaId(int areaId, bool isEndless = false)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		List<ShipTowerRewardItemData> list = new List<ShipTowerRewardItemData>();
		IReadOnlyList<SlashAndTowerReward> challengeRewardCfgBySeason = ShipTowerConfig.Instance.GetChallengeRewardCfgBySeason(areaId);
		if (challengeRewardCfgBySeason != null)
		{
			foreach (SlashAndTowerReward item in challengeRewardCfgBySeason)
			{
				SlashAndTowerReward current = item;
				if (isEndless != current.EndLessReward)
				{
					continue;
				}
				List<TItem> list2 = new List<TItem>();
				Nullable dropPackage = RewardConfig.Instance.GetDropPackage(current.RewardId);
				object obj;
				DropPackage val;
				if (!dropPackage.HasValue)
				{
					obj = null;
				}
				else
				{
					val = dropPackage.GetValueOrDefault();
					obj = val.DropPreview();
				}
				if (obj != null)
				{
					val = dropPackage.Value;
					foreach (KeyValuePair<int, int> item2 in val.DropPreview())
					{
						InventoryDefine.GetItemData itemData = new InventoryDefine.GetItemData(item2.Key, 0);
						list2.Add(new TItem
						{
							ItemData = itemData,
							Count = item2.Value
						});
					}
				}
				list.Add(new ShipTowerRewardItemData
				{
					Id = current.Id,
					TitleKey = current.Desc,
					TotalScore = current.SumScore,
					RewardList = list2,
					IsReceive = false,
					IsProgress = false,
					IsCompleted = false
				});
			}
		}
		return list;
	}

	public void ClearAreaList()
	{
		for (int num = AreaList.Count - 1; num >= 0; num--)
		{
			if (AreaList[num].Id != 0)
			{
				AreaList.RemoveAt(num);
			}
		}
	}

	private void UpdateAreaListState()
	{
		RewardCanReceiveNum = 0;
		RewardTotalNum = 0;
		foreach (ShipTowerAreaItemData area in AreaList)
		{
			int id = area.Id;
			bool? isEndless = area.IsEndless;
			int num = 0;
			foreach (ShipTowerStageData towerStageData in TowerStageDataList)
			{
				if (towerStageData.BelongToSeason == id && towerStageData.IsEndLess == isEndless)
				{
					num += towerStageData.CurrentScore;
				}
			}
			area.Desc = $"<color=#fee488ff>{num}</color>/{area.MaxScore}";
			bool value = true;
			bool value2 = false;
			foreach (ShipTowerRewardItemData reward in area.RewardList)
			{
				bool flag = ReceivedAwardScoreIdSet.Contains(reward.Id);
				reward.IsReceive = !flag && num >= reward.TotalScore;
				reward.IsProgress = !flag && num < reward.TotalScore;
				reward.IsCompleted = flag;
				if (!reward.IsCompleted)
				{
					value = false;
				}
				if (reward.IsReceive)
				{
					value2 = true;
					RewardCanReceiveNum++;
				}
				RewardTotalNum++;
			}
			area.IsFinish = value;
			area.IsRedPoint = value2;
			area.RewardList.Sort((ShipTowerRewardItemData a, ShipTowerRewardItemData b) =>
			{
				if (a.IsReceive != b.IsReceive)
				{
					if (!a.IsReceive)
					{
						return 1;
					}
					return -1;
				}
				return (a.IsProgress != b.IsProgress) ? ((!a.IsProgress) ? 1 : (-1)) : (a.Id - b.Id);
			});
		}
		AreaList.Sort((ShipTowerAreaItemData a, ShipTowerAreaItemData b) => (a.IsFinish != b.IsFinish) ? ((a.IsFinish == true) ? 1 : (-1)) : (a.Index.Value - b.Index.Value));
		EventSystem.Instance.Emit(EEventName.RedDotUpdateShipTowerReward);
		ActivityShipTowerController.RefreshActivityRedDot();
	}

	public string GetRewardProgressText(bool useColor = true)
	{
		var (value, value2) = GetRewardProgressNumData();
		if (!useColor)
		{
			return $"{value}/{value2}";
		}
		return $"<color=#fadf85>{value}</color>/{value2}";
	}

	public (int, int) GetRewardProgressNumData()
	{
		int num = 0;
		int num2 = 0;
		bool flag = IsPassZeroSeason();
		List<ShipTowerAreaItemData> areaList = GetAreaList();
		List<ShipTowerAreaItemData> list = new List<ShipTowerAreaItemData>();
		foreach (ShipTowerAreaItemData item in areaList)
		{
			bool flag2 = item.Id == 0;
			if (flag ? (!flag2) : flag2)
			{
				list.Add(item);
			}
		}
		foreach (ShipTowerAreaItemData item2 in list)
		{
			int num3 = 0;
			foreach (ShipTowerRewardItemData reward in item2.RewardList)
			{
				if (reward.IsCompleted)
				{
					num3++;
				}
			}
			num += num3;
			num2 += item2.RewardList.Count;
		}
		return (num, num2);
	}

	public (int, int) GetEndlessRewardProgressNumData()
	{
		int num = 0;
		int num2 = 0;
		List<ShipTowerAreaItemData> list = new List<ShipTowerAreaItemData>();
		foreach (ShipTowerAreaItemData area in AreaList)
		{
			if (area.Id != 0)
			{
				list.Add(area);
			}
		}
		foreach (ShipTowerAreaItemData item in list)
		{
			num += item.RewardList.FindAll((ShipTowerRewardItemData item) => item.IsCompleted).Count;
			num2 += item.RewardList.Count;
		}
		return (num, num2);
	}

	public bool CheckIsScoreBattle()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (CurSeasonCfg.HasValue)
		{
			SlashAndTowerSeason value = CurSeasonCfg.Value;
			if (value.IsOpenHot)
			{
				ShipTowerStageData challengeStageData = ChallengeStageData;
				if (challengeStageData == null)
				{
					return false;
				}
				return challengeStageData.StageType != EShipTowerStageType.OneTimeStage;
			}
		}
		return false;
	}

	public ShipTowerTeamData? GetCurrentStageTeamData()
	{
		return GetCurrentStage()?.GetCurrentTeamData();
	}

	public List<int>? GetRewardIdsByDifficulties(bool isCanReceive)
	{
		if (RewardCanReceiveNum <= 0)
		{
			return null;
		}
		List<int> list = new List<int>();
		foreach (ShipTowerAreaItemData area in AreaList)
		{
			foreach (ShipTowerRewardItemData reward in area.RewardList)
			{
				int id = area.Id;
				bool? isEndless = area.IsEndless;
				int num = 0;
				foreach (ShipTowerStageData towerStageData in TowerStageDataList)
				{
					bool flag = towerStageData.BelongToSeason == id;
					bool flag2 = towerStageData.IsEndLess == (isEndless == true);
					if (flag & flag2)
					{
						num += towerStageData.CurrentScore;
					}
				}
				if (isCanReceive)
				{
					if (!ReceivedAwardScoreIdSet.Contains(reward.Id) && num >= reward.TotalScore)
					{
						list.Add(reward.Id);
					}
				}
				else if (ReceivedAwardScoreIdSet.Contains(reward.Id))
				{
					list.Add(reward.Id);
				}
			}
		}
		return list;
	}

	public static ShipTowerModel GetOrCreateInstance()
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
		_Instance = new ShipTowerModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ShipTowerModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
