using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;

[Controller(0)]
public class CalabashController : UiControllerBase
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass4_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003COnVisionRefineSubNeedAck_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass4_0 _003C_003E4__this;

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
				_003C_003Ec__DisplayClass4_0 obj = _003C_003E4__this;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = Instance.RequestPhantomVicePolishAckRequest(obj.uid.Value, ack: false);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003COnVisionRefineSubNeedAck_003Eb__0_003Ed>(ref val2, ref this);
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
		private struct _003C_003COnVisionRefineSubNeedAck_003Eb__1_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass4_0 _003C_003E4__this;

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
				_003C_003Ec__DisplayClass4_0 obj = _003C_003E4__this;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = Instance.RequestPhantomVicePolishAckRequest(obj.uid.Value, ack: true);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003COnVisionRefineSubNeedAck_003Eb__1_003Ed>(ref val2, ref this);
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

		public int? uid;

		[AsyncStateMachine(typeof(_003C_003COnVisionRefineSubNeedAck_003Eb__0_003Ed))]
		internal UniTask _003COnVisionRefineSubNeedAck_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003COnVisionRefineSubNeedAck_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003COnVisionRefineSubNeedAck_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}

		[AsyncStateMachine(typeof(_003C_003COnVisionRefineSubNeedAck_003Eb__1_003Ed))]
		internal UniTask _003COnVisionRefineSubNeedAck_003Eb__1()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003COnVisionRefineSubNeedAck_003Eb__1_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003COnVisionRefineSubNeedAck_003Eb__1_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRequestPhantomBatchPolishRequest_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CalabashController _003C_003E4__this;

		public ISelectedData[] dataList;

		public int propItemId;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Expected Obj, but got Unknown
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Invalid comparison between Unknown and I4
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CalabashController calabashController = _003C_003E4__this;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					PhantomBatchPolishRequest val = PhantomBatchPolishRequest.Create();
					val.StackEntries.AddRange((IEnumerable<PhantomStackConsumeEntry>)calabashController.BuildPhantomStackConsumeEntries(dataList));
					val.PhantomMainPropItemId = propItemId;
					val2 = Net.Instance.CallAsync((ERequestMessageId)20797, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestPhantomBatchPolishRequest_003Ed__24>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				PhantomBatchPolishResponse val3 = (PhantomBatchPolishResponse)val2.GetResult();
				if (val3 != null)
				{
					if ((int)val3.ErrorCode != 0)
					{
						if ((int)val3.ErrorCode == 200712)
						{
							ErrorCodeController.Instance.OpenErrorCodeScrollingTipsView(val3.ErrorCode, Array.Empty<string>());
						}
						else
						{
							ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 28353);
						}
					}
					else
					{
						InventoryController.Instance.ApplyPhantomStackSplitAndMerge((IReadOnlyList<PhantomStackSplitInfo>?)val3.StackSplitInfos, (IReadOnlyList<PhantomStackMergeInfo>?)val3.StackMergeInfos, "PhantomBatchPolish");
						IEnumerator<PhantomItem> enumerator = val3.UpdateInfos.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								PhantomItem current = enumerator.Current;
								InventoryModel.Instance.UpdatePhantomItemData(current, "PhantomBatchPolish");
								PhantomBattleModel.Instance.UpdatePhantomBattleData(current);
							}
						}
						finally
						{
							if (num < 0)
							{
								enumerator?.Dispose();
							}
						}
						EventSystem.Instance.Emit<PhantomBatchPolishResponse>(EEventName.OnVisionRefineBatchMainResult, val3);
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
	private struct _003CRequestPhantomVicePolishAckRequest_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int incId;

		public bool ack;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Expected Obj, but got Unknown
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					PhantomVicePolishAckRequest val = PhantomVicePolishAckRequest.Create();
					val.IncrId = incId;
					val.Ack = ack;
					val2 = Net.Instance.CallAsync((ERequestMessageId)19970, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestPhantomVicePolishAckRequest_003Ed__26>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				PhantomVicePolishAckResponse val3 = (PhantomVicePolishAckResponse)val2.GetResult();
				if (val3 != null && val3.UpdateInfo != null)
				{
					if ((int)val3.ErrorCode != 0)
					{
						ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 22960);
					}
					else
					{
						InventoryModel.Instance.UpdatePhantomItemData(val3.UpdateInfo, "PhantomVicePolishAck");
						PhantomBattleModel.Instance.UpdatePhantomBattleData(val3.UpdateInfo);
						EventSystem.Instance.Emit<PhantomVicePolishAckResponse, bool>(EEventName.OnVisionRefineSubResult, val3, ack);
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
	private struct _003CRequestPhantomVicePolishRequest_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int incId;

		public int[] propLockIndexList;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Expected Obj, but got Unknown
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					PhantomVicePolishRequest val = PhantomVicePolishRequest.Create();
					val.IncrId = incId;
					val.LockPropIndex.AddRange((IEnumerable<int>)propLockIndexList);
					val2 = Net.Instance.CallAsync((ERequestMessageId)21516, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestPhantomVicePolishRequest_003Ed__25>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				PhantomVicePolishResponse val3 = (PhantomVicePolishResponse)val2.GetResult();
				if (val3 != null)
				{
					if ((int)val3.ErrorCode != 0)
					{
						ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 23904);
					}
					else
					{
						EventSystem.Instance.Emit<PhantomVicePolishResponse>(EEventName.OnVisionRefineSubPreviewResult, val3);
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

	private readonly Action OnShowUnlockItemView = () =>
	{
		if (CalabashModel.Instance.CalabashUnlockTipsList.Count != 0)
		{
			Instance.DoShowUnlockItemView();
		}
	};

	private static CalabashController? _Instance;

	public static CalabashController Instance => _Instance;

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.ActiveBattleView, OnShowUnlockItemView);
		EventSystem.Instance.Add(EEventName.OnVisionRefineSubNeedAck, (Action)OnVisionRefineSubNeedAck);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.ActiveBattleView, OnShowUnlockItemView);
		EventSystem.Instance.Remove(EEventName.OnVisionRefineSubNeedAck, (Action)OnVisionRefineSubNeedAck);
	}

	public void OpenCalabashUpgradeSuccessView(ICalabashUpgradeSuccessViedData data)
	{
		UiManager.Instance.OpenView(EUiViewName.CalabashUpgradeSuccessView, data);
	}

	private void OnVisionRefineSubNeedAck()
	{
		_003C_003Ec__DisplayClass4_0 CS_0024_003C_003E8__locals8 = new _003C_003Ec__DisplayClass4_0();
		Dictionary<int, PhantomBattleData> phantomBattleDataMap = PhantomBattleModel.Instance.GetPhantomBattleDataMap();
		if (phantomBattleDataMap == null)
		{
			return;
		}
		CS_0024_003C_003E8__locals8.uid = null;
		List<PhantomPropInfo> list = null;
		List<int> list2 = null;
		foreach (KeyValuePair<int, PhantomBattleData> item in phantomBattleDataMap)
		{
			List<PhantomPropInfo> unAckSubProp = item.Value.GetUnAckSubProp();
			if (unAckSubProp.Count > 0)
			{
				CS_0024_003C_003E8__locals8.uid = item.Key;
				list = unAckSubProp;
				list2 = item.Value.GetLockSubPropIndices();
				break;
			}
		}
		if (CS_0024_003C_003E8__locals8.uid.HasValue && list != null && list2 != null)
		{
			VisionRefineBatchResultViewData visionRefineBatchResultViewData = new VisionRefineBatchResultViewData();
			HashSet<int> lockSet = new HashSet<int>(list2);
			visionRefineBatchResultViewData.LeftAttrList = BuildRefineSubVerticalLeftDataByUid(CS_0024_003C_003E8__locals8.uid, lockSet, null);
			visionRefineBatchResultViewData.RightAttrList = BuildRefineSubVerticalRightDataByUid(CS_0024_003C_003E8__locals8.uid, list, lockSet, null);
			visionRefineBatchResultViewData.OnClickCancel = [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass4_0._003C_003COnVisionRefineSubNeedAck_003Eb__0_003Ed))] () =>
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_0031: Unknown result type (might be due to invalid IL or missing references)
				_003C_003Ec__DisplayClass4_0._003C_003COnVisionRefineSubNeedAck_003Eb__0_003Ed obj = default;
				obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
				obj._003C_003E4__this = CS_0024_003C_003E8__locals8;
				obj._003C_003E1__state = -1;
				obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass4_0._003C_003COnVisionRefineSubNeedAck_003Eb__0_003Ed>(ref obj);
				return obj._003C_003Et__builder.Task;
			};
			visionRefineBatchResultViewData.OnClickConfirm = [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass4_0._003C_003COnVisionRefineSubNeedAck_003Eb__1_003Ed))] () =>
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_0031: Unknown result type (might be due to invalid IL or missing references)
				_003C_003Ec__DisplayClass4_0._003C_003COnVisionRefineSubNeedAck_003Eb__1_003Ed obj = default;
				obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
				obj._003C_003E4__this = CS_0024_003C_003E8__locals8;
				obj._003C_003E1__state = -1;
				obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass4_0._003C_003COnVisionRefineSubNeedAck_003Eb__1_003Ed>(ref obj);
				return obj._003C_003Et__builder.Task;
			};
			visionRefineBatchResultViewData.UniqueId = CS_0024_003C_003E8__locals8.uid;
			visionRefineBatchResultViewData.ConfirmTipTextId = "Text_UnconfirmedResultTips_Text";
			UiManager.Instance.OpenView(EUiViewName.VisionRefineSubResultView, visionRefineBatchResultViewData);
		}
	}

	public VisionRefineAttributeItemData[] BuildRefineSubVerticalLeftDataByUid(int? uid, HashSet<int> lockSet, List<AttrRecommendInfo>? recommendList)
	{
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		List<VisionRefineAttributeItemData> list = new List<VisionRefineAttributeItemData>();
		for (int i = 0; i < 5; i++)
		{
			VisionRefineAttributeItemData visionRefineAttributeItemData = new VisionRefineAttributeItemData();
			if (uid.HasValue)
			{
				List<VisionSubPropData> list2 = PhantomBattleModel.Instance.GetPhantomDataBase(uid.Value)?.GetEquipmentViewPreviewData();
				if (list2 != null && list2.Count > i)
				{
					visionRefineAttributeItemData.NameTextId = list2[i].GetSubPropName();
					visionRefineAttributeItemData.NumberText = list2[i].GetAttributeValueString();
					visionRefineAttributeItemData.IsChosen = lockSet.Contains(i);
					visionRefineAttributeItemData.CanInteractive = false;
					int phantomPropId = list2[i].PhantomSubProp.PhantomPropId;
					PhantomSubProperty subConfig = PhantomBattleConfig.Instance.GetPhantomSubPropertyById(phantomPropId);
					visionRefineAttributeItemData.IsRecommend = recommendList?.Exists((AttrRecommendInfo value) => value.GetAttrId() == subConfig.PropId && value.GetAddType() == subConfig.AddType) ?? false;
				}
				else
				{
					visionRefineAttributeItemData.NameTextId = "Text_VisionRefineSubAttriLocked_Text";
					visionRefineAttributeItemData.CanInteractive = false;
				}
			}
			else
			{
				visionRefineAttributeItemData.NameTextId = "ErrorCode_200347_Text";
				visionRefineAttributeItemData.CanInteractive = false;
			}
			list.Add(visionRefineAttributeItemData);
		}
		return list.ToArray();
	}

	public VisionRefineAttributeItemData[] BuildRefineSubVerticalRightDataByUid(int? uid, List<PhantomPropInfo> unAckInfo, HashSet<int> lockSet, List<AttrRecommendInfo>? recommendList)
	{
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		List<VisionRefineAttributeItemData> list = new List<VisionRefineAttributeItemData>();
		for (int i = 0; i < 5; i++)
		{
			VisionRefineAttributeItemData visionRefineAttributeItemData = new VisionRefineAttributeItemData();
			if (uid.HasValue)
			{
				PhantomDataBase? phantomDataBase = PhantomBattleModel.Instance.GetPhantomDataBase(uid.Value);
				bool flag = lockSet.Contains(i);
				List<VisionSubPropData> list2 = phantomDataBase?.GetEquipmentViewPreviewData();
				if (list2 != null && list2.Count > i && unAckInfo.Count > i)
				{
					VisionSubPropData visionSubPropData = list2[i];
					int phantomPropId = unAckInfo[i].PhantomPropId;
					PhantomSubProperty subConfig = PhantomBattleConfig.Instance.GetPhantomSubPropertyById(phantomPropId);
					visionRefineAttributeItemData.NameTextId = visionSubPropData.GetSubPropNameByPropId(phantomPropId);
					visionRefineAttributeItemData.NumberText = visionSubPropData.GetAttributeValueStringByPropId(phantomPropId, unAckInfo[i].Value);
					visionRefineAttributeItemData.ForceCheckboxActive = false;
					visionRefineAttributeItemData.HasNewIcon = !flag;
					visionRefineAttributeItemData.IsChosen = flag;
					visionRefineAttributeItemData.CanInteractive = false;
					visionRefineAttributeItemData.IsRecommend = recommendList?.Exists((AttrRecommendInfo value) => value.GetAttrId() == subConfig.PropId && value.GetAddType() == subConfig.AddType) ?? false;
				}
				else
				{
					visionRefineAttributeItemData.NameTextId = "Text_VisionRefineSubAttriLocked_Text";
					visionRefineAttributeItemData.CanInteractive = false;
				}
			}
			else
			{
				visionRefineAttributeItemData.NameTextId = "ErrorCode_200347_Text";
				visionRefineAttributeItemData.CanInteractive = false;
			}
			list.Add(visionRefineAttributeItemData);
		}
		return list.ToArray();
	}

	private void DoShowUnlockItemView()
	{
		if (!UiManager.Instance.IsViewShow(EUiViewName.CalabashUnlockItemView) && UiManager.Instance.IsViewShow(EUiViewName.BattleView) && !SundryModel.Instance.IsBlockTips)
		{
			List<VisionUnlockQualityData> calabashUnlockTipsList = CalabashModel.Instance.CalabashUnlockTipsList;
			object param = null;
			if (calabashUnlockTipsList.Count > 0)
			{
				param = calabashUnlockTipsList[0];
				calabashUnlockTipsList.RemoveAt(0);
			}
			UiManager.Instance.OpenView(EUiViewName.CalabashUnlockItemView, param);
		}
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)26231, (Action<IMessage, CallbackStatus>)CalabashMsgNotify);
		Net.Instance.Register((ENotifyMessageId)19232, (Action<IMessage, CallbackStatus>)CalabashExpAddNotify);
		Net.Instance.Register((ENotifyMessageId)19704, (Action<IMessage, CallbackStatus>)CalabashDevelopRewardUnlockNotify);
		Net.Instance.Register((ENotifyMessageId)29235, (Action<IMessage, CallbackStatus>)CalabashLevelsRewardNotify);
		Net.Instance.Register((ENotifyMessageId)17696, (Action<IMessage, CallbackStatus>)PhantomDirectRefiningWeeklyResetNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)26231);
		Net.Instance.UnRegister((ENotifyMessageId)19232);
		Net.Instance.UnRegister((ENotifyMessageId)19704);
		Net.Instance.UnRegister((ENotifyMessageId)29235);
		Net.Instance.UnRegister((ENotifyMessageId)17696);
	}

	private static void CalabashMsgNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		CalabashMsgNotify val = (CalabashMsgNotify)msg;
		Log.Instance.Info((ELogModule)161, (ELogAuthor)10, "服务端推送吸收器信息", default(ReadOnlySpan<(string, object)>));
		if (CalabashModel.Instance.CalabashInstance != null)
		{
			int currentExp = CalabashModel.Instance.GetCurrentExp();
			if (CalabashModel.Instance.GetCalabashLevel() != val.CalabashMsg.Level)
			{
				CalabashUpgradeSuccessViedData data = new CalabashUpgradeSuccessViedData
				{
					AddExp = false,
					PreLevel = CalabashModel.Instance.GetCalabashLevel(),
					PreExp = currentExp,
					CurLevel = val.CalabashMsg.Level,
					CurExp = currentExp
				};
				Instance.OpenCalabashUpgradeSuccessView(data);
			}
		}
		CalabashModel.Instance.SetCalabashInstanceBaseInfo(val.CalabashMsg);
		CalabashModel.Instance.SetCalabashInstanceConfigInfo(val.CalabashCfg);
		CalabashModel.Instance.UpdateCalabashDevelopRewardData();
	}

	private static void CalabashExpAddNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		CalabashExpAddNotify val = (CalabashExpAddNotify)msg;
		Log.Instance.Info((ELogModule)161, (ELogAuthor)10, "服务端推送吸收器经验变化信息", default(ReadOnlySpan<(string, object)>));
		int curLevel = val.CurLevel;
		int curExp = val.CurExp;
		int currentExp = CalabashModel.Instance.GetCurrentExp();
		int calabashLevel = CalabashModel.Instance.GetCalabashLevel();
		CalabashUpgradeSuccessViedData data = new CalabashUpgradeSuccessViedData
		{
			AddExp = true,
			PreLevel = calabashLevel,
			PreExp = currentExp,
			CurLevel = curLevel,
			CurExp = curExp
		};
		CalabashModel.Instance.SetCurrentExp(curExp);
		CalabashModel.Instance.SetCalabashLevel(curLevel);
		CalabashModel.Instance.SetCalabashInstanceConfigInfo(val.CalabashCfg);
		CalabashModel.Instance.UpdateCalabashDevelopRewardData();
		Instance.OpenCalabashUpgradeSuccessView(data);
		if (calabashLevel < curLevel)
		{
			EventSystem.Instance.Emit(EEventName.RedDotRefreshCalabash);
		}
	}

	private static void CalabashDevelopRewardUnlockNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		CalabashDevelopRewardUnlockNotify val = (CalabashDevelopRewardUnlockNotify)msg;
		Log.Instance.Info((ELogModule)161, (ELogAuthor)10, "服务端更新的葫芦经验图谱信息", default(ReadOnlySpan<(string, object)>));
		CalabashModel.Instance.SetUnlockCalabashDevelopReward(val.UnlockedDevelopReward);
		CalabashModel.Instance.UpdateCalabashDevelopRewardData();
	}

	private static void CalabashLevelsRewardNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		CalabashLevelsRewardNotify val = (CalabashLevelsRewardNotify)msg;
		Log.Instance.Info((ELogModule)161, (ELogAuthor)10, "服务端更新的葫芦已获得奖励等级列表数据", default(ReadOnlySpan<(string, object)>));
		CalabashModel.Instance.SetCalabashLevelsReward(new List<int>((IEnumerable<int>)val.RewardedLevels));
	}

	public static void PhantomDirectRefiningWeeklyResetNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		PhantomDirectRefiningWeeklyResetNotify val = (PhantomDirectRefiningWeeklyResetNotify)msg;
		Log.Instance.Info((ELogModule)161, (ELogAuthor)5, "服务端更新定向融合次数", default(ReadOnlySpan<(string, object)>));
		CalabashModel.Instance.DirectionalFusionTime = val.DirectRefineWeekTimes;
		if (UiManager.Instance.IsViewOpen(EUiViewName.CalabashRootView) && (UiManager.Instance.GetViewByName(EUiViewName.CalabashRootView) as CalabashRootView).GetIsVisionRecoveryTabViewOpen())
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.PhantomDirectRefiningWeeklyConfirm);
			confirmBoxDataNew.FunctionMap.Add(1, () =>
			{
				EventSystem.Instance.Emit(EEventName.PhantomDirectRefiningWeeklyReset);
			});
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
	}

	public void RequestMultiCalabashLevelReward(int[] levels)
	{
		Log.Instance.Info((ELogModule)161, (ELogAuthor)10, "请求领取幻象等级奖励", default(ReadOnlySpan<(string, object)>));
		MulCalabashLevelRewardRequest val = MulCalabashLevelRewardRequest.Create();
		val.Level.AddRange((IEnumerable<int>)levels);
		Net.Instance.Call((ERequestMessageId)24758, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			MulCalabashLevelRewardResponse val2 = (MulCalabashLevelRewardResponse)msg;
			if (val2 != null && (int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 25936);
			}
		}), 0);
	}

	private List<PhantomStackConsumeEntry> BuildPhantomStackConsumeEntries(ISelectedData[] dataList)
	{
		List<PhantomStackConsumeEntry> list = new List<PhantomStackConsumeEntry>();
		foreach (ISelectedData selectedData in dataList)
		{
			PhantomStackConsumeEntry val = PhantomStackConsumeEntry.Create();
			val.IncrId = selectedData.IncId;
			val.Count = PhantomStackUtil.GetUnitCount(selectedData);
			list.Add(val);
		}
		return list;
	}

	public void RequestPhantomRefiningRequest(ISelectedData[] dataList)
	{
		PhantomRefiningRequest val = PhantomRefiningRequest.Create();
		val.StackEntries.AddRange((IEnumerable<PhantomStackConsumeEntry>)BuildPhantomStackConsumeEntries(dataList));
		Net.Instance.Call((ERequestMessageId)18241, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			PhantomRefiningResponse val2 = (PhantomRefiningResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 23831);
				}
				else
				{
					EventSystem.Instance.Emit<OneOf<PhantomBatchDirectRefiningResponse, PhantomRefiningResponse>>(EEventName.OnVisionRecoveryResult, new OneOf<PhantomBatchDirectRefiningResponse, PhantomRefiningResponse>(val2));
				}
			}
		}), 0);
	}

	public void PhantomBatchDirectRefiningRequest(ISelectedData[] dataList)
	{
		PhantomBatchDirectRefiningRequest val = PhantomBatchDirectRefiningRequest.Create();
		val.StackEntries.AddRange((IEnumerable<PhantomStackConsumeEntry>)BuildPhantomStackConsumeEntries(dataList));
		val.TargetFetterGroupId = CalabashModel.Instance.DirectionalFusionTargetFetterGroup;
		Net.Instance.Call((ERequestMessageId)21585, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			PhantomBatchDirectRefiningResponse val2 = (PhantomBatchDirectRefiningResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 25536);
				}
				else
				{
					CalabashModel.Instance.DirectionalFusionTime = val2.DirectRefineWeekTimes;
					EventSystem.Instance.Emit<OneOf<PhantomBatchDirectRefiningResponse, PhantomBatchRefiningResponse>>(EEventName.OnVisionRecoveryBatchResult, new OneOf<PhantomBatchDirectRefiningResponse, PhantomBatchRefiningResponse>(val2));
				}
			}
		}), 0);
	}

	public void RequestBatchRefiningRequest(ISelectedData[] dataList)
	{
		PhantomBatchRefiningRequest val = PhantomBatchRefiningRequest.Create();
		val.StackEntries.AddRange((IEnumerable<PhantomStackConsumeEntry>)BuildPhantomStackConsumeEntries(dataList));
		Net.Instance.Call((ERequestMessageId)27681, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			PhantomBatchRefiningResponse val2 = (PhantomBatchRefiningResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 25267);
				}
				else
				{
					EventSystem.Instance.Emit<OneOf<PhantomBatchDirectRefiningResponse, PhantomBatchRefiningResponse>>(EEventName.OnVisionRecoveryBatchResult, new OneOf<PhantomBatchDirectRefiningResponse, PhantomBatchRefiningResponse>(val2));
				}
			}
		}), 0);
	}

	public void JumpToCalabashCollectTabView(int monsterId)
	{
		CalabashCollectViewData param = new CalabashCollectViewData
		{
			MonsterId = monsterId
		};
		Instance.JumpToCalabashRootView(EUiTabViewName.CalabashCollectTabView, param);
	}

	public void JumpToCalabashCollectTabViewOnlyShow(int monsterId, bool onlyShow)
	{
		CalabashCollectViewData param = new CalabashCollectViewData
		{
			MonsterId = monsterId,
			OnlyShow = onlyShow
		};
		Instance.JumpToCalabashRootView(EUiTabViewName.CalabashCollectTabView, param);
	}

	public void JumpToCalabashRootView(EUiTabViewName tabViewName, object? param = null)
	{
		EFunctionType functionId = EFunctionType.Calabash;
		if (tabViewName == EUiTabViewName.VisionRecoveryTabView)
		{
			functionId = EFunctionType.VisionRecovery;
		}
		else if (tabViewName == EUiTabViewName.VisionRefineTabView)
		{
			functionId = EFunctionType.VisionRefine;
		}
		if (!FunctionModel.Instance.IsOpen((int)functionId))
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Text_UnlockNotice_Text");
			return;
		}
		CalabashRootViewData param2 = new CalabashRootViewData
		{
			TabViewName = tabViewName,
			Param = param
		};
		UiManager.Instance.OpenView(EUiViewName.CalabashRootView, param2);
	}

	public void RequestPhantomPolishRequest(int incId, int propItemId)
	{
		PhantomPolishRequest val = PhantomPolishRequest.Create();
		val.IncrId = incId;
		val.PhantomMainPropItemId = propItemId;
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("id", incId);
		buffer[1] = ("propItemId", propItemId);
		instance.Info((ELogModule)161, (ELogAuthor)76, "RequestPhantomPolishRequest", (ReadOnlySpan<(string, object)>)buffer);
		Net.Instance.Call((ERequestMessageId)29975, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Invalid comparison between Unknown and I4
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			PhantomPolishResponse val2 = (PhantomPolishResponse)msg;
			if (val2 != null && val2.UpdateInfo != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					if ((int)val2.ErrorCode == 200712)
					{
						ErrorCodeController.Instance.OpenErrorCodeScrollingTipsView(val2.ErrorCode, Array.Empty<string>());
					}
					else
					{
						ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 19231);
					}
				}
				else
				{
					if (val2.StackSplitInfo != null || val2.StackMergeInfos != null)
					{
						InventoryController.Instance.ApplyPhantomStackSplitAndMerge((val2.StackSplitInfo == null) ? null : new PhantomStackSplitInfo[1] { val2.StackSplitInfo }, (val2.StackMergeInfos == null) ? null : new PhantomStackMergeInfo[1] { val2.StackMergeInfos }, "PhantomPolish");
					}
					InventoryModel.Instance.UpdatePhantomItemData(val2.UpdateInfo, "PhantomPolish");
					PhantomBattleModel.Instance.UpdatePhantomBattleData(val2.UpdateInfo);
					EventSystem.Instance.Emit<PhantomPolishResponse>(EEventName.OnVisionRefineResult, val2);
				}
			}
		}), 0);
	}

	[AsyncStateMachine(typeof(_003CRequestPhantomBatchPolishRequest_003Ed__24))]
	public UniTask RequestPhantomBatchPolishRequest(ISelectedData[] dataList, int propItemId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestPhantomBatchPolishRequest_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.dataList = dataList;
		obj.propItemId = propItemId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestPhantomBatchPolishRequest_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestPhantomVicePolishRequest_003Ed__25))]
	public UniTask RequestPhantomVicePolishRequest(int incId, int[] propLockIndexList)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestPhantomVicePolishRequest_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.incId = incId;
		obj.propLockIndexList = propLockIndexList;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestPhantomVicePolishRequest_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestPhantomVicePolishAckRequest_003Ed__26))]
	public UniTask RequestPhantomVicePolishAckRequest(int incId, bool ack)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestPhantomVicePolishAckRequest_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.incId = incId;
		obj.ack = ack;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestPhantomVicePolishAckRequest_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public static CalabashController GetOrCreateInstance()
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
		_Instance = new CalabashController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static CalabashController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
