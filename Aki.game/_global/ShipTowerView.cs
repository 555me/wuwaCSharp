using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.AdventureGuide;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.ServerStorage;
using CSharpScript.Game.ServerStorage.Container;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ShipTowerView : UiViewBase
{
	private static class EChildType
	{
		public const int ItemCaption = 0;

		public const int BtnBuff = 1;

		public const int BtnEndlessRecord = 2;

		public const int TxtRewardProgress = 3;

		public const int TxtCountDownTime = 4;

		public const int BtnLastStage = 5;

		public const int BtnNextStage = 6;

		public const int ItemOneTimeStage1 = 7;

		public const int ItemOneTimeStage2 = 8;

		public const int ItemOneTimeStage3 = 9;

		public const int ItemOneTimeStage4 = 10;

		public const int ItemOneTimeStage5 = 11;

		public const int ItemOneTimeStage6 = 12;

		public const int ItemRefreshStage1 = 13;

		public const int ItemRefreshStage2 = 14;

		public const int ItemRefreshStage3 = 15;

		public const int ItemRefreshStage4 = 16;

		public const int ItemRefreshStage5 = 17;

		public const int ItemEndlessStage = 18;

		public const int TxtCurrentArea = 19;

		public const int ItemParallaxRoot = 20;

		public const int ScrollViewStage = 21;

		public const int BtnReward = 22;

		public const int ItemRewardRedDot = 23;

		public const int ItemCompassRoot = 24;

		public const int SpriteBigGear = 25;

		public const int SpriteGear = 26;

		public const int SpriteCompass = 27;

		public const int ItemBuffNew = 28;
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass47_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CAddHomeBtnExtraCallback_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass47_0 _003C_003E4__this;

			private Awaiter<bool> _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_007c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0081: Unknown result type (might be due to invalid IL or missing references)
				//IL_0088: Unknown result type (might be due to invalid IL or missing references)
				//IL_0044: Unknown result type (might be due to invalid IL or missing references)
				//IL_0049: Unknown result type (might be due to invalid IL or missing references)
				//IL_004c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0051: Unknown result type (might be due to invalid IL or missing references)
				//IL_0065: Unknown result type (might be due to invalid IL or missing references)
				//IL_0066: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass47_0 obj = _003C_003E4__this;
				try
				{
					Awaiter<bool> val;
					if (num == 0)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0097;
					}
					if (obj.isFromInstanceDungeon == true && ShipTowerModel.Instance.CheckInBattleShipTower())
					{
						TowerModel.Instance.CurrentTowerId = -1;
						val = InstanceDungeonEntranceController.Instance.LeaveInstanceDungeon().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CAddHomeBtnExtraCallback_003Eb__0_003Ed>(ref val, ref this);
							return;
						}
						goto IL_0097;
					}
					goto end_IL_000e;
					IL_0097:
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

		public bool? isFromInstanceDungeon;

		[AsyncStateMachine(typeof(_003C_003CAddHomeBtnExtraCallback_003Eb__0_003Ed))]
		internal UniTask _003CAddHomeBtnExtraCallback_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CAddHomeBtnExtraCallback_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CAddHomeBtnExtraCallback_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CAwaitNeedShowView_003Ed__64 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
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
						goto IL_00cc;
					}
					val = ShipTowerModel.Instance.CheckIsNeedShowSeasonReview().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CAwaitNeedShowView_003Ed__64>(ref val, ref this);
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
				val = ShipTowerModel.Instance.CheckShowGetBuff().GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CAwaitNeedShowView_003Ed__64>(ref val, ref this);
					return;
				}
				goto IL_00cc;
				IL_00cc:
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
	private struct _003CCheckNeedShowView_003Ed__63 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ShipTowerView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ShipTowerView shipTowerView = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					shipTowerView.SetShipTowerMaskLayer(isShow: true);
				}
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = shipTowerView.AwaitNeedShowView();
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCheckNeedShowView_003Ed__63>(ref val2, ref this);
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
				finally
				{
					if (num < 0)
					{
						shipTowerView.SetShipTowerMaskLayer(isShow: false);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCheckShowWelcomeView_003Ed__41 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ShipTowerView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ShipTowerView shipTowerView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0088;
				}
				ShipTowerViewParams? openParam = shipTowerView.OpenParam;
				if (openParam == null || openParam.IsFromInstanceDungeon != true)
				{
					UniTask val2 = ShipTowerModel.Instance.OpenWelcomeView();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCheckShowWelcomeView_003Ed__41>(ref val, ref this);
						return;
					}
					goto IL_0088;
				}
				goto end_IL_000e;
				IL_0088:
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
	private struct _003CInitStageItem_003Ed__70 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ShipTowerView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ShipTowerView shipTowerView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (ShipTowerModel.Instance.TowerStageDataList.Count == 0)
					{
						ShipTowerModel.Instance.CreateDefaultStageDataList();
					}
					IReadOnlyList<ShipTowerStageData> towerStageDataList = ShipTowerModel.Instance.TowerStageDataList;
					Dictionary<EShipTowerStageType, Func<ShipTowerStageItemBase>> stageTypeMap = GetStageTypeMap();
					int num2 = 7;
					List<UniTask> list = new List<UniTask>();
					for (int i = 0; i < towerStageDataList.Count; i++)
					{
						ShipTowerStageData shipTowerStageData = towerStageDataList[i];
						int name = num2 + i;
						UUIItem item = shipTowerView.GetItem(name);
						if (stageTypeMap.TryGetValue(shipTowerStageData.StageType, out var value))
						{
							ShipTowerStageItemBase shipTowerStageItemBase = value();
							list.Add(shipTowerStageItemBase.Init(item, shipTowerStageData.Id));
							shipTowerView.StageItemMap[shipTowerStageData.Id] = shipTowerStageItemBase;
							shipTowerView.StageItemList.Add(shipTowerStageItemBase);
						}
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitStageItem_003Ed__70>(ref val2, ref this);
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
	private struct _003CLoadCurveFloat_003Ed__43 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<UCurveFloat> _003C_003Et__builder;

		public string resId;

		private Awaiter<UCurveFloat> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UCurveFloat result;
			try
			{
				Awaiter<UCurveFloat> val;
				if (num != 0)
				{
					val = new LoadAsyncPromise<UCurveFloat>(UiResourceConfig.Instance.GetResourcePath(resId), (EResourceLoadPriority)100).Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UCurveFloat>, _003CLoadCurveFloat_003Ed__43>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = val.GetResult();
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
	private struct _003COnBeforeStartAsync_003Ed__44 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ShipTowerView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ShipTowerView shipTowerView = _003C_003E4__this;
			try
			{
				UniTask val3;
				Awaiter val;
				Awaiter<bool> val2;
				switch (num)
				{
				default:
					shipTowerView.InitDataParam();
					val3 = shipTowerView.CheckShowWelcomeView();
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__44>(ref val, ref this);
						return;
					}
					goto IL_007d;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_007d;
				case 1:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e4;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_00e4:
					val2.GetResult();
					shipTowerView.PopupCaption = new PopupCaptionItem(shipTowerView.GetItem(0));
					shipTowerView.PopupCaption.SetCloseCallBack(shipTowerView.CloseCallBack);
					shipTowerView.PopupCaption.SetHelpBtnActive(state: true);
					shipTowerView.PopupCaption.SetHelpCallBack(shipTowerView.OnHelpClick);
					val3 = shipTowerView.InitStageItem();
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__44>(ref val, ref this);
						return;
					}
					break;
					IL_007d:
					val.GetResult();
					val2 = ShipTowerModel.Instance.CheckInitProto().GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnBeforeStartAsync_003Ed__44>(ref val2, ref this);
						return;
					}
					goto IL_00e4;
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
	private struct _003COnCreateAsync_003Ed__42 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ShipTowerView _003C_003E4__this;

		private Awaiter<UCurveFloat> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ShipTowerView shipTowerView = _003C_003E4__this;
			try
			{
				Awaiter<UCurveFloat> val;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00de;
					}
					val = shipTowerView.LoadCurveFloat("Ani_SliderCurve_InOut").GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UCurveFloat>, _003COnCreateAsync_003Ed__42>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				UCurveFloat result = val.GetResult();
				shipTowerView.UiCureChangeArea = result;
				val = shipTowerView.LoadCurveFloat("Ani_SliderCurve_Flat").GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UCurveFloat>, _003COnCreateAsync_003Ed__42>(ref val, ref this);
					return;
				}
				goto IL_00de;
				IL_00de:
				result = val.GetResult();
				shipTowerView.UiCureFlipPage = result;
				shipTowerView.UiCureScrollTo = shipTowerView.UiCureChangeArea;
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

	private const string MASK_LAYER_TAG = "ShipTower.CheckNeedShowView";

	private PopupCaptionItem? PopupCaption;

	public UUIScrollViewWithScrollbarComponent UiScrollViewStage;

	private UUIItem UiItemParallaxRoot;

	private readonly List<IParallaxItem> ItemParallaxList = new List<IParallaxItem>();

	private float LastScrollValue = 0.001f;

	private float ScrollContentInitPosY;

	private float ScrollContentLastPosY;

	private IReadOnlyList<SlashTowerShowStage> ShowStageCfgList;

	private int TopStageIndex;

	private readonly Dictionary<int, ShipTowerStageItemBase> StageItemMap = new Dictionary<int, ShipTowerStageItemBase>();

	private readonly List<ShipTowerStageItemBase> StageItemList = new List<ShipTowerStageItemBase>();

	private TimerHandle? RefreshTimerHandle;

	public UCurveFloat? UiCureChangeArea;

	public float ChangeAreaScrollDuration;

	public UCurveFloat? UiCureFlipPage;

	public UCurveFloat? UiCureScrollTo;

	public float FlipPageDistanceThreshold;

	public float FlipPageScrollDuration;

	public float FlipPageIntervalDistance;

	private UUIItem UiCompassRoot;

	private UUISprite UiGear;

	private UUISprite UiBigGear;

	private UUISprite UiCompass;

	private float GearLength;

	private float BigGearLength;

	private float CompassStartAngle;

	private float CompassEndAngle;

	private FRotator RotationCompass = new FRotator(0f, 0f, 0f);

	private FRotator RotationGear = new FRotator(0f, 0f, 0f);

	private FRotator RotationBigGear = new FRotator(0f, 0f, 0f);

	private bool IsBindTweenerComplete;

	private bool IsTweenerComplete = true;

	private bool IsDragging;

	public new ShipTowerViewParams? OpenParam => base.OpenParam as ShipTowerViewParams;

	private static Dictionary<EShipTowerStageType, Func<ShipTowerStageItemBase>> GetStageTypeMap()
	{
		return new Dictionary<EShipTowerStageType, Func<ShipTowerStageItemBase>>
		{
			{
				EShipTowerStageType.OneTimeStage,
				() => new ShipTowerStageItemOneTime()
			},
			{
				EShipTowerStageType.RefreshStage,
				() => new ShipTowerStageItemRefresh()
			},
			{
				EShipTowerStageType.EndlessStage,
				() => new ShipTowerStageItemEndless()
			}
		};
	}

	public ShipTowerView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUIButtonComponent)),
			(3, typeof(UUIText)),
			(4, typeof(UUIText)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUIButtonComponent)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIItem)),
			(14, typeof(UUIItem)),
			(15, typeof(UUIItem)),
			(16, typeof(UUIItem)),
			(17, typeof(UUIItem)),
			(18, typeof(UUIItem)),
			(19, typeof(UUIText)),
			(20, typeof(UUIItem)),
			(21, typeof(UUIScrollViewWithScrollbarComponent)),
			(22, typeof(UUIButtonComponent)),
			(23, typeof(UUIItem)),
			(24, typeof(UUIItem)),
			(26, typeof(UUISprite)),
			(25, typeof(UUISprite)),
			(27, typeof(UUISprite)),
			(28, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(1, new Action(OnClickBtnBuff)),
			(2, new Action(OnClickBtnEndlessRecord)),
			(5, new Action(OnClickBtnLastStage)),
			(6, new Action(OnClickBtnNextStage)),
			(22, new Action(OnClickBtnReward))
		};
	}

	private void InitDataParam()
	{
		ShipTowerViewParams? openParam = OpenParam;
		if (openParam == null || openParam.IsOpenCover != true)
		{
			ShipTowerModel.Instance.ClearChallengeStageData();
		}
		Log.Instance.Info((ELogModule)260, (ELogAuthor)70, "", new ReadOnlySpan<(string, object)>(("DataParam", (object)OpenParam)));
	}

	[AsyncStateMachine(typeof(_003CCheckShowWelcomeView_003Ed__41))]
	private UniTask CheckShowWelcomeView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCheckShowWelcomeView_003Ed__41 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCheckShowWelcomeView_003Ed__41>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnCreateAsync_003Ed__42))]
	protected override UniTask OnCreateAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnCreateAsync_003Ed__42 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnCreateAsync_003Ed__42>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadCurveFloat_003Ed__43))]
	private UniTask<UCurveFloat> LoadCurveFloat(string resId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadCurveFloat_003Ed__43 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<UCurveFloat>.Create();
		obj.resId = resId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadCurveFloat_003Ed__43>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__44))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__44 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__44>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		UpdateRedPoint();
		UiCompassRoot = GetItem(24);
		UiGear = GetSprite(26);
		UiBigGear = GetSprite(25);
		UiCompass = GetSprite(27);
		UiScrollViewStage = GetScrollViewWithScrollbar(21);
		UpdateFlipPageValue();
		UpdateChangeAreaValue();
		UpdateGearValue();
		UpdateCompassValue();
		((UUIScrollViewComponent)UiScrollViewStage).ScrollToEaseType = (LTweenEase)28;
		((UUIScrollViewComponent)UiScrollViewStage).OnScrollValueChange.Bind((Action<FVector2D>)OnScrollValueChange);
		((UUIScrollViewComponent)UiScrollViewStage).OnPointerBeginDragCallBack.Bind((Func<ULGUIPointerEventData, bool>)OnPointerBeginDrag);
		((UUIScrollViewComponent)UiScrollViewStage).OnPointerEndDragCallBack.Bind((Func<ULGUIPointerEventData, bool>)OnPointerEndDrag);
		((UUIScrollViewComponent)UiScrollViewStage).bCallTweenerCompleteCallbackWhenKill = true;
		UUIItem val = ((UUIScrollViewComponent)UiScrollViewStage).ContentUIItem.Get();
		ScrollContentInitPosY = ((val != null) ? val.GetAnchorOffsetY() : 0f);
		ScrollContentLastPosY = ScrollContentInitPosY;
		UiItemParallaxRoot = GetItem(20);
		ShowStageCfgList = ShipTowerConfig.Instance.GetAllShowStageCfg();
		InitParallaxItem();
		UpdateTopStageIndex(ScrollContentInitPosY);
		CheckInitDataParam();
		InitCurStageItemPos();
		AddHomeBtnExtraCallback();
	}

	protected override void OnBeforeHide()
	{
		ShipTowerModel.Instance.IsOpenedViewByWorld = false;
	}

	private void AddHomeBtnExtraCallback()
	{
		_003C_003Ec__DisplayClass47_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass47_0();
		CS_0024_003C_003E8__locals2.isFromInstanceDungeon = OpenParam?.IsFromInstanceDungeon;
		UiBehaviourHomeBtn?.AddExtraAsyncCallback([AsyncStateMachine(typeof(_003C_003Ec__DisplayClass47_0._003C_003CAddHomeBtnExtraCallback_003Eb__0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass47_0._003C_003CAddHomeBtnExtraCallback_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = CS_0024_003C_003E8__locals2;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass47_0._003C_003CAddHomeBtnExtraCallback_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
	}

	public void InitCurStageItemPos()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		ShipTowerStageData focusingStageData = GetFocusingStageData();
		if (focusingStageData != null)
		{
			ScrollToTopByIndex(0, tween: false);
			UUIItem item = GetItem(7 + focusingStageData.OrderIndex - 1);
			float num = item.GetStretchTop() + item.GetHeight() / 2f;
			UUIItem val = ((ULGUIBehaviour)UiScrollViewStage).RootUIComp.Get();
			float num2 = ((val != null) ? val.GetHeight() : 0f);
			UUIItem val2 = ((UUIScrollViewComponent)UiScrollViewStage).ContentUIItem.Get();
			float val3 = ((val2 != null) ? val2.GetHeight() : 0f) - num2;
			float num3 = Math.Max(0f, Math.Min(val3, num - num2 / 2f));
			((UUIScrollViewComponent)UiScrollViewStage).SetScrollValue(new FVector2D(0f, num3));
		}
	}

	private ShipTowerStageData? GetFocusingStageData()
	{
		ShipTowerViewParams openParam = OpenParam;
		if (openParam != null && openParam.StageId.HasValue)
		{
			return ShipTowerModel.Instance.GetStageDataById(openParam.StageId.Value);
		}
		return ShipTowerModel.Instance.GetNextChallengeStageData();
	}

	private void InitParallaxItem()
	{
		UUIItem uiItemParallaxRoot = UiItemParallaxRoot;
		int num = uiItemParallaxRoot.UIChildren.Num();
		for (int i = 0; i < num; i++)
		{
			UUIItem val = uiItemParallaxRoot.UIChildren.Get(i);
			float valueByDisplayName = GetValueByDisplayName(val);
			float initPosY = ((val != null) ? val.GetAnchorOffsetY() : 0f);
			ItemParallaxList.Add(new ParallaxItem
			{
				Item = val,
				InitPosY = initPosY,
				ParallaxSub = valueByDisplayName
			});
		}
	}

	private float GetValueByDisplayName(UUIItem uiItem, int index = 1, float defaultValue = 1f)
	{
		string[] array = uiItem.GetDisplayName().Split('#');
		if (index >= array.Length)
		{
			return defaultValue;
		}
		if (!float.TryParse(array[index], out var result))
		{
			return defaultValue;
		}
		return result / 100f;
	}

	private void UpdateFlipPageValue()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		UUIItem val = ((ULGUIBehaviour)UiScrollViewStage).RootUIComp.Get();
		if (val != null)
		{
			FlipPageScrollDuration = GetValueByDisplayName(val, 1, 0.2f);
			FlipPageDistanceThreshold = GetValueByDisplayName(val, 2, 300f);
			FlipPageIntervalDistance = GetValueByDisplayName(val, 3, 2f);
		}
	}

	private void UpdateChangeAreaValue()
	{
		ChangeAreaScrollDuration = GetValueByDisplayName(UiCompassRoot);
	}

	private void UpdateGearValue()
	{
		GearLength = GetValueByDisplayName((UUIItem)(object)UiGear, 1, 300f);
		BigGearLength = GetValueByDisplayName((UUIItem)(object)UiBigGear, 1, 600f);
	}

	private void UpdateCompassValue()
	{
		CompassStartAngle = GetValueByDisplayName((UUIItem)(object)UiCompass, 1, -45f);
		CompassEndAngle = GetValueByDisplayName((UUIItem)(object)UiCompass, 2, 45f);
	}

	private void CheckInitDataParam()
	{
		int stageId = OpenParam?.StageId ?? ShipTowerModel.Instance.TowerStageDataList[0].Id;
		int? applyTeamEditStageId = OpenParam?.ApplyTeamEditStageId;
		bool? flag = OpenParam?.IsOpenStageDesc;
		bool? isOpenCover = OpenParam?.IsOpenCover;
		if (flag == true)
		{
			ShipTowerModel.Instance.OpenViewDesc(new ShipTowerDescViewParams
			{
				StageId = stageId,
				ApplyTeamEditStageId = applyTeamEditStageId,
				IsOpenCover = isOpenCover
			}, (bool _, int _) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				CheckNeedShowView();
			});
		}
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.ShipTowerRewardReceive, EventRewardReceive);
		EventSystem.Instance.Add<int>(EEventName.ShipTowerSureResetStage, EventShipTowerStageUpdate);
		EventSystem.Instance.Add<int>(EEventName.ShipTowerStageUpdate, EventShipTowerStageUpdate);
		EventSystem.Instance.Add<int>(EEventName.ShipTowerSureCoverChallenge, EventShipTowerStageUpdate);
		EventSystem.Instance.Add(EEventName.ShipTowerBuffNewUpdate, (Action)UpdateBuffNew);
		EventSystem.Instance.Add(EEventName.ShipTowerEndlessRecordUpdate, (Action)UpdateEndlessRecord);
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.OpenView, EventOpenView);
		RedDotController.Instance.BindRedDot(ERedDotName.ShipTowerReward, GetItem(23));
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.ShipTowerRewardReceive, (Delegate)new Action<int>(EventRewardReceive));
		EventSystem.Instance.Remove<int>(EEventName.ShipTowerSureResetStage, EventShipTowerStageUpdate);
		EventSystem.Instance.Remove<int>(EEventName.ShipTowerStageUpdate, EventShipTowerStageUpdate);
		EventSystem.Instance.Remove<int>(EEventName.ShipTowerSureCoverChallenge, EventShipTowerStageUpdate);
		EventSystem.Instance.Remove(EEventName.ShipTowerBuffNewUpdate, (Action)UpdateBuffNew);
		EventSystem.Instance.Remove(EEventName.ShipTowerEndlessRecordUpdate, (Action)UpdateEndlessRecord);
		EventSystem.Instance.Remove<EUiViewName, int>(EEventName.OpenView, EventOpenView);
		RedDotController.Instance.UnBindGivenUi(ERedDotName.ShipTowerReward, GetItem(23));
	}

	protected override void OnBeforeShow()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected Obj, but got Unknown
		UpdateData();
		int num = 500;
		RefreshTimerHandle = TimerSystem.Instance.Forever((TTimerAction)OnTimerRefresh, (float)num, 1f, (Stat)null, (string)null, true);
		ShipTowerModel.Instance.CloseWelcomeView();
		UpdateRedPoint();
	}

	private bool OnPointerBeginDrag(ULGUIPointerEventData? eventData)
	{
		IsDragging = true;
		return true;
	}

	private bool OnPointerEndDrag(ULGUIPointerEventData? eventData)
	{
		IsDragging = false;
		return true;
	}

	protected override void OnAfterPlayStartSequence()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		ShipTowerViewParams? openParam = OpenParam;
		if (openParam == null || openParam.IsOpenStageDesc != true)
		{
			CheckNeedShowView();
		}
	}

	[AsyncStateMachine(typeof(_003CCheckNeedShowView_003Ed__63))]
	private UniTask CheckNeedShowView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCheckNeedShowView_003Ed__63 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCheckNeedShowView_003Ed__63>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CAwaitNeedShowView_003Ed__64))]
	private UniTask AwaitNeedShowView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CAwaitNeedShowView_003Ed__64 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAwaitNeedShowView_003Ed__64>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void SetShipTowerMaskLayer(bool isShow)
	{
		UiLayer.Instance.SetShowMaskLayer("ShipTower.CheckNeedShowView", isShow);
	}

	private void EventOpenView(EUiViewName viewName, int _)
	{
		SetShipTowerMaskLayer(isShow: false);
	}

	protected override void OnAfterHide()
	{
		ClearTimer();
	}

	protected override void OnBeforeDestroy()
	{
		((FScriptDelegate)((UUIScrollViewComponent)UiScrollViewStage).OnScrollValueChange).Unbind();
		((FScriptDelegate)((UUIScrollViewComponent)UiScrollViewStage).OnPointerBeginDragCallBack).Unbind();
		((FScriptDelegate)((UUIScrollViewComponent)UiScrollViewStage).OnPointerEndDragCallBack).Unbind();
		UnBindTweenerComplete();
	}

	protected override void OnAfterDestroy()
	{
	}

	[AsyncStateMachine(typeof(_003CInitStageItem_003Ed__70))]
	private UniTask InitStageItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitStageItem_003Ed__70 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitStageItem_003Ed__70>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickBtnBuff()
	{
		ShipTowerModel.Instance.OpenViewBuff(new ShipTowerBuffViewParams
		{
			OperationType = EShipTowerBuffOperationType.Preview
		});
	}

	private void OnClickBtnReward()
	{
		ShipTowerModel.Instance.OpenViewReward();
	}

	private void OnClickBtnEndlessRecord()
	{
		ShipTowerModel.Instance.OpenViewRecord();
	}

	private void OnClickBtnLastStage()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		if (CurContentPosIsTop())
		{
			return;
		}
		for (int i = 0; i < ShowStageCfgList.Count; i++)
		{
			SlashTowerShowStage val = ShowStageCfgList[i];
			if (val.OutIndex + 1 < TopStageIndex)
			{
				ScrollToIndexOutUp(val.OutIndex);
				return;
			}
		}
		ScrollToIndexOutUp(0);
	}

	private void OnClickBtnNextStage()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		if (CurContentPosIsBottom())
		{
			return;
		}
		for (int i = 0; i < ShowStageCfgList.Count; i++)
		{
			SlashTowerShowStage val = ShowStageCfgList[i];
			if (val.OutIndex > TopStageIndex)
			{
				ScrollToIndexOutUp(val.OutIndex);
				return;
			}
		}
		SlashTowerShowStage val2 = ShowStageCfgList[ShowStageCfgList.Count - 1];
		ScrollToIndexOutUp(val2.OutIndex);
	}

	private bool CurContentPosIsTop()
	{
		return LastScrollValue <= 0.05f;
	}

	private bool CurContentPosIsBottom()
	{
		return LastScrollValue >= 0.95f;
	}

	private void ScrollToIndexOutUp(int index)
	{
		if (IsTweenerComplete)
		{
			if (ShipTowerModel.Instance.DebugParallaxSub)
			{
				UpdateChangeAreaValue();
			}
			((UUIScrollViewComponent)UiScrollViewStage).ScrollToDuration = ChangeAreaScrollDuration;
			UiCureScrollTo = UiCureChangeArea;
			ScrollToTopByIndex(index);
		}
	}

	public void ScrollToIndexFlipPage(int index, bool isUp = true)
	{
		((UUIScrollViewComponent)UiScrollViewStage).ScrollToDuration = FlipPageScrollDuration;
		UiCureScrollTo = UiCureFlipPage;
		if (isUp)
		{
			ScrollToTopByIndex(index);
		}
		else
		{
			ScrollToBottomByIndex(index);
		}
	}

	private int GetShipTowerStageItemIndex(int index)
	{
		int num = 7;
		int num2 = 18;
		return MathCommon.Clamp(num + index, num, num2);
	}

	private void ScrollToTopByIndex(int index, bool tween = true)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		int shipTowerStageItemIndex = GetShipTowerStageItemIndex(index);
		UUIItem item = GetItem(shipTowerStageItemIndex);
		UUIItem val = ((UUIScrollViewComponent)UiScrollViewStage).ContentUIItem.Get();
		FVector2D val2;
		if (val == null)
		{
			val2 = new FVector2D();
		}
		else
		{
			FVector relativeLocation = ((USceneComponent)val).RelativeLocation;
			val2 = new FVector2D(ref relativeLocation);
		}
		FVector2D val3 = val2;
		((UUIScrollViewComponent)UiScrollViewStage).StopMovement();
		UiScrollViewStage.ScrollToTop(ref val3, item, tween);
		if (((UUIScrollViewComponent)UiScrollViewStage).Tweener != null)
		{
			((UUIScrollViewComponent)UiScrollViewStage).Tweener.SetCurveFloat(UiCureScrollTo);
		}
		if (tween)
		{
			ScrollTweenerStart();
			BindTweenerComplete();
		}
	}

	private void ScrollToBottomByIndex(int index, bool tween = true)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		int shipTowerStageItemIndex = GetShipTowerStageItemIndex(index);
		UUIItem item = GetItem(shipTowerStageItemIndex);
		UUIItem val = ((UUIScrollViewComponent)UiScrollViewStage).ContentUIItem.Get();
		FVector2D val2;
		if (val == null)
		{
			val2 = new FVector2D();
		}
		else
		{
			FVector relativeLocation = ((USceneComponent)val).RelativeLocation;
			val2 = new FVector2D(ref relativeLocation);
		}
		FVector2D val3 = val2;
		((UUIScrollViewComponent)UiScrollViewStage).StopMovement();
		UiScrollViewStage.ScrollToBottom(ref val3, item, tween);
		if (((UUIScrollViewComponent)UiScrollViewStage).Tweener != null)
		{
			((UUIScrollViewComponent)UiScrollViewStage).Tweener.SetCurveFloat(UiCureScrollTo);
		}
		if (tween)
		{
			ScrollTweenerStart();
			BindTweenerComplete();
		}
	}

	public void ScrollTweenerStart()
	{
		IsTweenerComplete = false;
		((UUIScrollViewComponent)UiScrollViewStage).SetCanScroll(false);
		((UUIScrollViewComponent)UiScrollViewStage).SetRayCastTargetForScrollView(false);
		SetStageItemClickEnable(enable: false);
	}

	private void SetStageItemClickEnable(bool enable)
	{
		for (int i = 0; i < StageItemList.Count; i++)
		{
			StageItemList[i].SetClickEnable(enable);
		}
	}

	public void ScrollTweenerEnd()
	{
		IsTweenerComplete = true;
		((UUIScrollViewComponent)UiScrollViewStage).SetCanScroll(true);
		((UUIScrollViewComponent)UiScrollViewStage).SetRayCastTargetForScrollView(true);
		SetStageItemClickEnable(enable: true);
	}

	private void BindTweenerComplete()
	{
		if (!IsBindTweenerComplete && ((UUIScrollViewComponent)UiScrollViewStage).Tweener != null)
		{
			IsBindTweenerComplete = true;
			((UUIScrollViewComponent)UiScrollViewStage).Tweener.OnCompleteCallBack.Bind((Action)TweenerComplete);
		}
	}

	private void UnBindTweenerComplete()
	{
		IsBindTweenerComplete = false;
		ULTweener tweener = ((UUIScrollViewComponent)UiScrollViewStage).Tweener;
		if (tweener != null)
		{
			((FScriptDelegate)tweener.OnCompleteCallBack).Unbind();
		}
	}

	private void TweenerComplete()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		TimerSystem.Instance.Next((TTimerAction)((float delta) =>
		{
			if (!IsDestroyOrDestroying)
			{
				ScrollTweenerEnd();
			}
		}), (Stat)null, (string)null);
	}

	private void OnScrollValueChange(FVector2D inVector)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		float y = inVector.Y;
		if (y != LastScrollValue)
		{
			LastScrollValue = y;
			UUIItem val = ((UUIScrollViewComponent)UiScrollViewStage).ContentUIItem.Get();
			float num = ((val != null) ? val.GetAnchorOffsetY() : 0f);
			float addPosY = num - ScrollContentLastPosY;
			ScrollContentLastPosY = num;
			UpdateTopStageIndex(num);
			UpdateParallaxItemPos(num);
			UpdateGearScroll(addPosY);
			UpdateCompassPercent(y);
		}
	}

	private void UpdateParallaxItemPos(float posY)
	{
		bool debugParallaxSub = ShipTowerModel.Instance.DebugParallaxSub;
		for (int i = 0; i < ItemParallaxList.Count; i++)
		{
			IParallaxItem parallaxItem = ItemParallaxList[i];
			float num = (debugParallaxSub ? GetValueByDisplayName(parallaxItem.Item) : parallaxItem.ParallaxSub);
			float anchorOffsetY = parallaxItem.InitPosY + (posY - ScrollContentInitPosY) * num;
			parallaxItem.Item.SetAnchorOffsetY(anchorOffsetY);
		}
	}

	public void UpdateGearScroll(float addPosY)
	{
		if (ShipTowerModel.Instance.DebugParallaxSub)
		{
			UpdateGearValue();
		}
		float num = 360f;
		float num2 = addPosY / GearLength * num;
		float num3 = addPosY / BigGearLength * num;
		RotationGear.Yaw += num2;
		RotationBigGear.Yaw -= num3;
		((UUIItem)UiGear).SetUIRelativeRotation(ref RotationGear);
		((UUIItem)UiBigGear).SetUIRelativeRotation(ref RotationBigGear);
	}

	public void UpdateCompassPercent(float percent)
	{
		if (ShipTowerModel.Instance.DebugParallaxSub)
		{
			UpdateCompassValue();
		}
		float num = CompassEndAngle - CompassStartAngle;
		float yaw = percent * num + CompassStartAngle;
		RotationCompass.Yaw = yaw;
		((UUIItem)UiCompass).SetUIRelativeRotation(ref RotationCompass);
	}

	private void UpdateTopStageIndex(float posY)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		int num = TopStageIndex;
		for (int i = 7; i <= 18; i++)
		{
			UUIItem? item = GetItem(i);
			float height = item.GetHeight();
			float num2 = item.GetStretchTop() + height;
			num = i - 7 + 1;
			if (posY <= num2)
			{
				break;
			}
		}
		if (TopStageIndex == num)
		{
			return;
		}
		TopStageIndex = num;
		for (int j = 0; j < ShowStageCfgList.Count; j++)
		{
			SlashTowerShowStage val = ShowStageCfgList[j];
			if (val.OutIndex >= TopStageIndex)
			{
				GetText(19).ShowTextNew(val.Name);
				break;
			}
		}
	}

	public void CheckFlipPage(float addPosY)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		float scrollContentLastPosY = ScrollContentLastPosY;
		if (!IsTweenerComplete || LastScrollValue <= 0f || LastScrollValue >= 1f || IsDragging)
		{
			return;
		}
		if (ShipTowerModel.Instance.DebugParallaxSub)
		{
			UpdateFlipPageValue();
		}
		if (Math.Abs(addPosY) > FlipPageIntervalDistance)
		{
			return;
		}
		UUIItem val = ((ULGUIBehaviour)UiScrollViewStage).RootUIComp.Get();
		float num = ((val != null) ? val.GetHeight() : 0f);
		for (int i = 0; i < ShowStageCfgList.Count; i++)
		{
			Nullable val2 = ((i > 0) ? new Nullable(ShowStageCfgList[i - 1]) : ((Nullable)null));
			SlashTowerShowStage val3 = ShowStageCfgList[i];
			if (val2.HasValue)
			{
				SlashTowerShowStage value = val2.Value;
				if (value.OutIndex + 1 == val3.OutIndex)
				{
					value = val2.Value;
					int lastIndex = value.OutIndex - 1;
					value = val2.Value;
					FlipPageNearStage(lastIndex, value.OutIndex, num, addPosY > 0f);
					break;
				}
			}
			if (IsFlipPageUp(val3.OutIndex, scrollContentLastPosY))
			{
				break;
			}
			float downContentPosY = scrollContentLastPosY + num;
			if (IsFlipPageDown(val3.OutIndex - 1, downContentPosY))
			{
				break;
			}
		}
	}

	private void FlipPageNearStage(int lastIndex, int nextIndex, float scrollHeight, bool isToDown)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		float scrollContentLastPosY = ScrollContentLastPosY;
		float num = scrollContentLastPosY + scrollHeight;
		float stageItemPosY = GetStageItemPosY(lastIndex, isTop: false);
		float stageItemPosY2 = GetStageItemPosY(nextIndex);
		if (num < stageItemPosY + FlipPageDistanceThreshold * 0.5f)
		{
			return;
		}
		if (num < stageItemPosY2)
		{
			ScrollToIndexFlipPage(isToDown ? nextIndex : lastIndex, isToDown);
			return;
		}
		UUIItem val = ((UUIScrollViewComponent)UiScrollViewStage).ContentUIItem.Get();
		float num2 = ((val != null) ? val.GetHeight() : 0f);
		if (stageItemPosY2 + scrollHeight >= num2)
		{
			if (num2 - scrollHeight - scrollContentLastPosY < FlipPageDistanceThreshold * 0.5f)
			{
				ScrollToIndexFlipPage(nextIndex);
			}
			else
			{
				ScrollToIndexFlipPage(isToDown ? nextIndex : lastIndex, isToDown);
			}
		}
		else if (!(scrollContentLastPosY > stageItemPosY2 + FlipPageDistanceThreshold * 0.5f))
		{
			ScrollToIndexFlipPage(nextIndex);
		}
	}

	private bool IsFlipPageUp(int index, float contentPosY)
	{
		float stageItemPosY = GetStageItemPosY(index);
		float flipPageDistanceThreshold = FlipPageDistanceThreshold;
		float num = contentPosY - stageItemPosY;
		if (num > 0f - flipPageDistanceThreshold && num < flipPageDistanceThreshold)
		{
			if (num > (0f - flipPageDistanceThreshold) * 0.5f)
			{
				ScrollToIndexFlipPage(index);
				return true;
			}
			ScrollToIndexFlipPage(index - 1, isUp: false);
			return true;
		}
		return false;
	}

	private bool IsFlipPageDown(int index, float downContentPosY)
	{
		float stageItemPosY = GetStageItemPosY(index, isTop: false);
		float num = downContentPosY - stageItemPosY;
		if (num > 0f - FlipPageDistanceThreshold && num < FlipPageDistanceThreshold)
		{
			if (num < FlipPageDistanceThreshold * 0.5f)
			{
				ScrollToIndexFlipPage(index, isUp: false);
				return true;
			}
			ScrollToIndexFlipPage(index + 1);
			return true;
		}
		return false;
	}

	public float GetStageItemPosY(int index, bool isTop = true)
	{
		int shipTowerStageItemIndex = GetShipTowerStageItemIndex(index);
		UUIItem item = GetItem(shipTowerStageItemIndex);
		float stretchTop = item.GetStretchTop();
		if (!isTop)
		{
			return stretchTop + item.GetHeight();
		}
		return stretchTop;
	}

	private void UpdateData()
	{
		UpdateEndlessRecord();
		UpdateRewardProgress();
		UpdateBuffNew();
	}

	private void UpdateBuffNew()
	{
		bool uIActive = ShipTowerModel.Instance.IsExistFirstGetBuff();
		UUIItem? item = GetItem(28);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
	}

	private void UpdateEndlessRecord()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		bool uIActive = ShipTowerModel.Instance.IsEndlessRecordOpen();
		UUIButtonComponent? button = GetButton(2);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(uIActive);
			}
		}
	}

	private void UpdateRewardProgress()
	{
		string rewardProgressText = ShipTowerModel.Instance.GetRewardProgressText();
		string text = ShipTowerModel.Instance.GetCurrentStageSeasonName() + "(" + rewardProgressText + ")";
		GetText(3).SetText(text, true);
		UpdateRemainTime();
	}

	private void UpdateRemainTime()
	{
		string rewardCountDownDesc = ShipTowerModel.Instance.GetRewardCountDownDesc();
		UUIText? text = GetText(4);
		if (text != null)
		{
			text.SetText(rewardCountDownDesc, true);
		}
	}

	private void OnTimerRefresh(float delta)
	{
		UpdateRemainTime();
		if (ShipTowerModel.Instance.TimeIsOver())
		{
			ClearTimer();
			ShipTowerModel.Instance.CheckIsNeedShowConfirmSeasonUpdate();
		}
	}

	private void ClearTimer()
	{
		if (RefreshTimerHandle != null)
		{
			TimerSystem.Instance.Remove(RefreshTimerHandle);
			RefreshTimerHandle = null;
		}
	}

	private void CloseCallBack()
	{
		ShipTowerViewParams? openParam = OpenParam;
		if (openParam != null && openParam.IsFromInstanceDungeon == true)
		{
			ShipTowerModel.Instance.OpenConfirmBackWorld();
		}
		else
		{
			CloseMe();
		}
	}

	private void EventRewardReceive(int _)
	{
		UpdateRewardProgress();
	}

	private void EventShipTowerStageUpdate(int id)
	{
		if (StageItemMap.TryGetValue(id, out ShipTowerStageItemBase value))
		{
			value.UpdateData();
		}
	}

	private void OnHelpClick()
	{
		HelpController.Instance.OpenHelpById(201);
	}

	private void UpdateRedPoint()
	{
		if (ServerStorageModel.Instance.Get((EClientStorageSystemIdType)14) is ServerStorageNumber serverStorageNumber)
		{
			serverStorageNumber.Set(ShipTowerModel.Instance.CurSeason);
		}
		int valueOrDefault = (ActivityShipTowerController.Instance?.Data?.Id).GetValueOrDefault();
		if (valueOrDefault > 0)
		{
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, valueOrDefault);
		}
		EventSystem.Instance.Emit(EEventName.RedDotAdventurePeriodicityTabUpdate);
		bool valueOrDefault2 = ActivityShipTowerController.Instance?.Data?.RedPointShowState == true;
		AdventureGuideModel.Instance.ReportPeriodicActivityRedClear(EDungeonSubType.ShipTower, valueOrDefault2);
	}
}
