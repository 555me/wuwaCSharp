using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.RecallQuest;
using CSharpScript.Game.Module.RecallQuest.Model;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using Google.Protobuf.Collections;

[Controller(0)]
public class InventoryController : UiControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPhantomFuncValueBatchRequest_003Ed__55 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int[] uniqueIdList;

		public PhantomBatchOper operate;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Expected Obj, but got Unknown
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Invalid comparison between Unknown and I4
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					PhantomBatchOperRequest val = PhantomBatchOperRequest.Create();
					val.IncrId.AddRange((IEnumerable<int>)uniqueIdList);
					val.Oper = operate;
					val2 = Net.Instance.CallAsync((ERequestMessageId)22129, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CPhantomFuncValueBatchRequest_003Ed__55>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				PhantomBatchOperResponse val3 = (PhantomBatchOperResponse)val2.GetResult();
				if (val3 == null)
				{
					result = false;
				}
				else if ((int)val3.ErrCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrCode, 24903);
					result = false;
				}
				else
				{
					InventoryDefine.EItemDataFunctionValue functionValue = InventoryDefine.EItemDataFunctionValue.Default;
					if ((int)operate == 0)
					{
						functionValue = InventoryDefine.EItemDataFunctionValue.Lock;
					}
					else if ((int)operate == 1)
					{
						functionValue = InventoryDefine.EItemDataFunctionValue.Deprecate;
					}
					int[] array = uniqueIdList;
					foreach (int uniqueId in array)
					{
						InventoryModel.Instance.GetAttributeItemData(uniqueId)?.SetFunctionValue((int)functionValue);
					}
					EventSystem.Instance.Emit(EEventName.OnItemFuncValueBatchChange, (IReadOnlyList<int>)uniqueIdList);
					result = true;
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
	private struct _003CPhantomManageConfigRequestAsync_003Ed__57 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Expected Obj, but got Unknown
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					PhantomSettingRequest val = PhantomSettingRequest.Create();
					val2 = Net.Instance.CallAsync((ERequestMessageId)20830, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CPhantomManageConfigRequestAsync_003Ed__57>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				PhantomSettingResponse val3 = (PhantomSettingResponse)val2.GetResult();
				if (val3 != null)
				{
					InventoryModel.Instance.InitPhantomManageConfig(val3);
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
	private struct _003CPhantomManageConfigUpdateRequest_003Ed__58 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<ErrorCode> _003C_003Et__builder;

		public PhantomSettingType type;

		public OnePhantomSetting setting;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Expected Obj, but got Unknown
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ErrorCode result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					PhantomSettingUpdateRequest val = PhantomSettingUpdateRequest.Create();
					val.SettingType = type;
					val.Setting = setting;
					val2 = Net.Instance.CallAsync((ERequestMessageId)20880, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CPhantomManageConfigUpdateRequest_003Ed__58>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				PhantomSettingUpdateResponse val3 = (PhantomSettingUpdateResponse)val2.GetResult();
				if (val3 == null)
				{
					result = (ErrorCode)3;
				}
				else if ((int)val3.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 15484);
					result = val3.ErrorCode;
				}
				else
				{
					InventoryModel.Instance.UpdatePhantomManageConfig(type, val3);
					result = val3.ErrorCode;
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
	private struct _003CPhantomSettingBatchUpdateRequestAsync_003Ed__59 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public PhantomSettingInfo[] settings;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Expected Obj, but got Unknown
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					PhantomSettingBatchUpdateRequest val = PhantomSettingBatchUpdateRequest.Create();
					val.Settings.AddRange((IEnumerable<PhantomSettingInfo>)settings);
					val2 = Net.Instance.CallAsync((ERequestMessageId)15903, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CPhantomSettingBatchUpdateRequestAsync_003Ed__59>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				PhantomSettingBatchUpdateResponse val3 = (PhantomSettingBatchUpdateResponse)val2.GetResult();
				if (val3 == null)
				{
					result = false;
				}
				else if ((int)val3.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 16205);
					result = false;
				}
				else
				{
					InventoryModel.Instance.CoverAllPhantomManageConfig(settings);
					result = true;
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
	private struct _003CShowPhantomDiscardFusionTip_003Ed__68 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public InventoryController _003C_003E4__this;

		public int[] discardList;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			InventoryController inventoryController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a3;
				}
				if (num != 1)
				{
					InventoryController inventoryController2 = _003C_003E4__this;
					int[] discardList = this.discardList;
					if (inventoryController.IsPhantomDiscardFuseLoginNotShow)
					{
						val = inventoryController.PhantomFuncValueBatchRequest(discardList, (PhantomBatchOper)1).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CShowPhantomDiscardFusionTip_003Ed__68>(ref val, ref this);
							return;
						}
						goto IL_00a3;
					}
					CustomPromise<bool> promise = new CustomPromise<bool>();
					ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.PhantomDiscardFusionConfirm);
					bool tmpSelect = false;
					confirmBoxDataNew.FunctionMap.Add(2, () =>
					{
						//IL_000d: Unknown result type (might be due to invalid IL or missing references)
						//IL_0031: Unknown result type (might be due to invalid IL or missing references)
						UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith<bool>(inventoryController2.PhantomFuncValueBatchRequest(discardList, (PhantomBatchOper)1), (Action<bool>)((bool value) =>
						{
							promise.SetResult(value);
							inventoryController2.IsPhantomDiscardFuseLoginNotShow = tmpSelect;
							CalabashController.Instance.JumpToCalabashRootView(EUiTabViewName.VisionRecoveryTabView);
						})));
					});
					confirmBoxDataNew.HasToggle = true;
					confirmBoxDataNew.ToggleTextKey = "ConfirmBox_363_Desc";
					confirmBoxDataNew.SetToggleFunction((bool isSelectOn) =>
					{
						tmpSelect = isSelectOn;
					});
					ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
					val = promise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CShowPhantomDiscardFusionTip_003Ed__68>(ref val, ref this);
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
				goto end_IL_000e;
				IL_00a3:
				if (!val.GetResult())
				{
					result = false;
				}
				else
				{
					CalabashController.Instance.JumpToCalabashRootView(EUiTabViewName.VisionRecoveryTabView);
					result = true;
				}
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

	private const int VISION_CATCH_REASON = 19000;

	private const int GACHA_REASON = 14000;

	private bool IsPhantomFullViewShow = true;

	private bool IsPhantomFullViewLoginNotShow;

	private bool IsPhantomDiscardFuseLoginNotShow;

	private bool InvalidItemRemoveRequestLock;

	private static InventoryController? _Instance;

	public static InventoryController Instance => _Instance;

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add<EOperationType, EOperationType>(EEventName.ShowTypeChange, ShowTypeChange);
		EventSystem.Instance.Add(EEventName.OnLoadingNetDataDone, (Action)OnDataDone);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.ShowTypeChange, (Delegate)new Action<EOperationType, EOperationType>(ShowTypeChange));
		EventSystem.Instance.Remove(EEventName.OnLoadingNetDataDone, (Action)OnDataDone);
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)24142, (Action<IMessage, CallbackStatus>)NormalItemUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)19931, (Action<IMessage, CallbackStatus>)NormalItemRemoveNotify);
		Net.Instance.Register((ENotifyMessageId)20615, (Action<IMessage, CallbackStatus>)NormalItemAddNotify);
		Net.Instance.Register((ENotifyMessageId)20631, (Action<IMessage, CallbackStatus>)ValidTimeItemUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)23889, (Action<IMessage, CallbackStatus>)ValidTimeItemRemoveNotify);
		Net.Instance.Register((ENotifyMessageId)24895, (Action<IMessage, CallbackStatus>)ValidTimeItemAddNotify);
		Net.Instance.Register((ENotifyMessageId)26478, (Action<IMessage, CallbackStatus>)WeaponItemAddNotify);
		Net.Instance.Register((ENotifyMessageId)19768, (Action<IMessage, CallbackStatus>)WeaponItemRemoveNotify);
		Net.Instance.Register((ENotifyMessageId)19009, (Action<IMessage, CallbackStatus>)PhantomItemAddNotify);
		Net.Instance.Register((ENotifyMessageId)23961, (Action<IMessage, CallbackStatus>)PhantomItemRemoveNotify);
		Net.Instance.Register((ENotifyMessageId)25010, (Action<IMessage, CallbackStatus>)ItemFuncValueUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)23188, (Action<IMessage, CallbackStatus>)InventoryTabOpenNotify);
		Net.Instance.Register((ENotifyMessageId)16099, (Action<IMessage, CallbackStatus>)InventoryFullNotify);
		Net.Instance.Register((ENotifyMessageId)29200, (Action<IMessage, CallbackStatus>)InventoryBanItemUseNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)24142);
		Net.Instance.UnRegister((ENotifyMessageId)19931);
		Net.Instance.UnRegister((ENotifyMessageId)20615);
		Net.Instance.UnRegister((ENotifyMessageId)20631);
		Net.Instance.UnRegister((ENotifyMessageId)23889);
		Net.Instance.UnRegister((ENotifyMessageId)24895);
		Net.Instance.UnRegister((ENotifyMessageId)26478);
		Net.Instance.UnRegister((ENotifyMessageId)19768);
		Net.Instance.UnRegister((ENotifyMessageId)19009);
		Net.Instance.UnRegister((ENotifyMessageId)23961);
		Net.Instance.UnRegister((ENotifyMessageId)25010);
		Net.Instance.UnRegister((ENotifyMessageId)23188);
		Net.Instance.UnRegister((ENotifyMessageId)16099);
		Net.Instance.UnRegister((ENotifyMessageId)29200);
	}

	protected override void OnAddOpenViewCheckFunction()
	{
		UiManager.Instance.AddOpenViewCheckFunction(EUiViewName.InventoryView, CanOpenView, "InventoryController.CanOpenView");
	}

	protected override void OnRemoveOpenViewCheckFunction()
	{
		UiManager.Instance.RemoveOpenViewCheckFunction(EUiViewName.InventoryView, CanOpenView);
	}

	private void OnDataDone()
	{
		NormalItemRequest();
		WeaponItemRequest();
		PhantomItemRequest();
		ValidTimeItemRequest();
	}

	private void ShowTypeChange(EOperationType last, EOperationType now)
	{
		if (UiManager.Instance.IsViewShow(EUiViewName.InventoryView))
		{
			UiManager.Instance.CloseView(EUiViewName.InventoryView);
			UiManager.Instance.OpenView(EUiViewName.InventoryView);
		}
	}

	public void ItemLockRequest(int uniqueId, bool bLock)
	{
		if (uniqueId <= 0)
		{
			return;
		}
		AttributeItemData attributeItemData = InventoryModel.Instance.GetAttributeItemData(uniqueId);
		if (attributeItemData == null || !attributeItemData.CanLock())
		{
			return;
		}
		ItemLockRequest val = ItemLockRequest.Create();
		val.IncrId = attributeItemData.GetUniqueId();
		val.Oper = (bLock ? 1 : 2);
		InventoryModel.Instance.SetCurrentLockItemUniqueId(uniqueId);
		bool isDeprecate = attributeItemData.GetIsDeprecated();
		Net.Instance.Call((ERequestMessageId)15008, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			ItemLockResponse val2 = (ItemLockResponse)msg;
			if ((int)val2.ErrCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrCode, 21764);
			}
			else
			{
				if (!bLock)
				{
					ScrollingTipsController.Instance.ShowTipsById("ItemUnlockSuccess");
				}
				else if (isDeprecate)
				{
					ScrollingTipsController.Instance.ShowTipsById("EchoAbandonToLock");
				}
				else
				{
					ScrollingTipsController.Instance.ShowTipsById("ItemLockSuccess");
				}
				EventSystem.Instance.Emit(EEventName.OnItemLock, uniqueId, bLock);
			}
		}), 0);
	}

	public void ItemDeprecateRequest(int uniqueId, bool isDeprecate)
	{
		if (uniqueId <= 0)
		{
			return;
		}
		AttributeItemData attributeItemData = InventoryModel.Instance.GetAttributeItemData(uniqueId);
		if (attributeItemData == null || !attributeItemData.CanDeprecate())
		{
			return;
		}
		ItemDisuseRequest val = ItemDisuseRequest.Create();
		val.IncrId = uniqueId;
		val.Oper = (isDeprecate ? 1 : 2);
		bool isLock = attributeItemData.GetIsLock();
		Net.Instance.Call((ERequestMessageId)29617, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			ItemDisuseResponse val2 = (ItemDisuseResponse)msg;
			if ((int)val2.ErrCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrCode, 20832);
			}
			else if (!isDeprecate)
			{
				ScrollingTipsController.Instance.ShowTipsById("EchoAbandonRelease");
			}
			else if (isLock)
			{
				ScrollingTipsController.Instance.ShowTipsById("EchoLockToAbandon");
			}
			else
			{
				ScrollingTipsController.Instance.ShowTipsById("EchoAbandonSuccess");
			}
		}), 0);
	}

	public void RequestItemUse(int configId, int count)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		ItemInfo itemConfig = InventoryConfig.Instance.GetItemConfig(configId).Value;
		int restrictConditionGroupId = itemConfig.RestrictConditionGroupId;
		if (restrictConditionGroupId > 0 && LevelGeneralController.Instance.CheckCondition(restrictConditionGroupId.ToString(), null, false))
		{
			string conditionGroupHintText = LevelGeneralCommons.GetConditionGroupHintText(restrictConditionGroupId);
			if (conditionGroupHintText != null)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId(conditionGroupHintText);
			}
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("configId", configId);
			buffer[1] = ("conditionGroupId", restrictConditionGroupId);
			buffer[2] = ("conditionIds", LevelGeneralCommons.GetReachedConditionIds(restrictConditionGroupId));
			instance.Info((ELogModule)53, (ELogAuthor)80, "[InventoryController.RequestItemUse] 道具使用被限制条件拦截", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		if (itemConfig.SpecialItem && itemConfig.Parameters().TryGetValue(21, out var value))
		{
			EntityHandle? getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
			CharacterSkillComponent obj = ((getCurrentEntity != null) ? ((Entity)getCurrentEntity.Entity).GetComponent<CharacterSkillComponent>() : null);
			if (obj != null && obj.IsSkillInCd(value))
			{
				return;
			}
		}
		if (itemConfig.SpecialItem && !SpecialItemController.Instance.AllowReqUseSpecialItem(configId))
		{
			Log.Instance.Warn((ELogModule)53, (ELogAuthor)40, "试图请求使用的特殊道具被禁用", new ReadOnlySpan<(string, object)>(("configId", (object)configId)));
			EventSystem.Instance.Emit(EEventName.OnSpecialItemNotAllow);
		}
		else if (RecallQuestModel.Instance.IsInRecallInstance())
		{
			RecallQuestController.Instance.RequestItemUse(configId, count, onResponse);
		}
		else
		{
			StartRequestItemUse(configId, count, onResponse);
		}
		void onResponse(Nullable errorCode)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			if (errorCode != (Nullable)0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(errorCode.Value, 25131);
			}
			else if (itemConfig.SpecialItem && itemConfig.Parameters().Count == 0)
			{
				EventSystem.Instance.Emit(EEventName.OnSpecialItemUse, configId, count);
			}
			else
			{
				EventSystem.Instance.Emit(EEventName.OnItemUse, configId, count);
				Dictionary<int, int> dictionary = itemConfig.Parameters();
				if (dictionary.Count > 0)
				{
					using (Dictionary<int, int>.Enumerator enumerator = dictionary.GetEnumerator())
					{
						if (enumerator.MoveNext())
						{
							KeyValuePair<int, int> current = enumerator.Current;
							ItemUseLogic.ParametersItemUse(configId, count, current.Key, current.Value);
						}
					}
				}
			}
		}
	}

	private static void StartRequestItemUse(int configId, int count, Action<Nullable> callBack)
	{
		ItemUseRequest val = ItemUseRequest.Create();
		val.ItemId = configId;
		val.Count = count;
		Net.Instance.Call((ERequestMessageId)15964, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)responseItemUse, 0);
		void responseItemUse(IMessage? msg, CallbackStatus? _)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			ItemUseResponse val2 = (ItemUseResponse)msg;
			callBack((val2 != null) ? new Nullable(val2.ErrCode) : ((Nullable)null));
		}
	}

	private static void InventoryBanItemUseNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		BanItemUseNotify val = (BanItemUseNotify)msg;
		Log.Instance.Info((ELogModule)53, (ELogAuthor)109, "收到道具使用封禁通知", new ReadOnlySpan<(string, object)>(("notify", (object)val)));
		long banEndTime = val.BanEndTime;
		double serverTime = TimeUtil.Instance.GetServerTime();
		ICountDown remainTimeDataFormat = TimeUtil.Instance.GetRemainTimeDataFormat8((double)banEndTime - serverTime);
		ScrollingTipsController.Instance.ShowTipsByTextId("Text_BanItemTextTime_Text", remainTimeDataFormat.CountDownText);
	}

	public void NormalItemRequest()
	{
		NormalItemRequest val = NormalItemRequest.Create();
		Net.Instance.Call((ERequestMessageId)18882, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)NormalItemResponse, 0);
	}

	private static void NormalItemResponse(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		NormalItemResponse val = (NormalItemResponse)msg;
		InventoryModel instance = InventoryModel.Instance;
		instance.ClearCommonItemData();
		RepeatedField<NormalItem> normalItemList = val.NormalItemList;
		if (normalItemList == null || normalItemList.Count == 0)
		{
			return;
		}
		foreach (NormalItem item in normalItemList)
		{
			int id = item.Id;
			int count = item.Count;
			long expireTime = item.ExpireTime;
			instance.NewCommonItemData(id, count, 0, expireTime);
			EventSystem.Instance.Emit<IProto_NormalItem>(EEventName.OnResponseCommonItem, (IProto_NormalItem)(object)item);
		}
		instance.RefreshItemRedDotSet();
		EventSystem.Instance.Emit(EEventName.OnResponseCommonItemFinished);
	}

	private static void NormalItemUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		NormalItemUpdateNotify val = (NormalItemUpdateNotify)msg;
		RepeatedField<NormalItem> normalItemList = val.NormalItemList;
		if (normalItemList == null || normalItemList.Count == 0)
		{
			return;
		}
		InventoryModel instance = InventoryModel.Instance;
		bool flag = !val.NoTips;
		foreach (NormalItem item in normalItemList)
		{
			int id = item.Id;
			int count = item.Count;
			CommonItemData commonItemData = instance.GetCommonItemData(id);
			if (commonItemData != null)
			{
				int count2 = commonItemData.GetCount();
				commonItemData.SetCount(count);
				if ((count > count2) & flag)
				{
					instance.TryAddRedDotCommonItem(id);
				}
				else
				{
					instance.RemoveRedDotCommonItem(id);
				}
				EventSystem.Instance.Emit<IProto_NormalItem, int, int>(EEventName.OnCommonItemCountRefresh, (IProto_NormalItem)(object)item, count, count2);
				EventSystem.Instance.Emit(EEventName.OnCommonItemCountAnyChange, id, count);
				if (instance.IsNewCommonItem(id))
				{
					EventSystem.Instance.Emit(EEventName.OnGetNewItem, id);
				}
			}
		}
		if (flag)
		{
			ItemHintController.Instance.AddCommonItemList((IReadOnlyList<NormalItem>)normalItemList);
		}
		EventSystem.Instance.Emit(EEventName.OnAddCommonItemList, (IReadOnlyList<IProto_NormalItem>)normalItemList);
		EventSystem.Instance.Emit(EEventName.RedDotRefreshItemData);
	}

	private static void NormalItemRemoveNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		RepeatedField<int> normalItemIdList = ((NormalItemRemoveNotify)msg).NormalItemIdList;
		if (normalItemIdList == null || normalItemIdList.Count == 0)
		{
			return;
		}
		List<InventoryDefine.IGetItemData> list = new List<InventoryDefine.IGetItemData>();
		foreach (int item2 in normalItemIdList)
		{
			InventoryDefine.GetItemData item = new InventoryDefine.GetItemData(item2, 0);
			list.Add(item);
		}
		InventoryModel.Instance.RemoveCommonItemDataAndSaveNewList(list);
		EventSystem.Instance.Emit(EEventName.OnRemoveCommonItem, (IReadOnlyList<int>)normalItemIdList);
		foreach (int item3 in normalItemIdList)
		{
			EventSystem.Instance.Emit(EEventName.OnCommonItemCountAnyChange, item3, 0);
		}
	}

	private static void NormalItemAddNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		NormalItemAddNotify val = (NormalItemAddNotify)msg;
		RepeatedField<NormalItem> normalItemList = val.NormalItemList;
		if (normalItemList == null || normalItemList.Count == 0)
		{
			return;
		}
		InventoryModel instance = InventoryModel.Instance;
		bool flag = !val.NoTips;
		bool flag2 = val.Reason != 14000;
		foreach (NormalItem item in normalItemList)
		{
			int id = item.Id;
			int count = item.Count;
			long expireTime = item.ExpireTime;
			instance.NewCommonItemData(id, count, 0, expireTime);
			if (flag)
			{
				instance.TryAddNewCommonItem(id);
				instance.TryAddRedDotCommonItem(id);
			}
			else
			{
				instance.RemoveRedDotCommonItem(id);
			}
			EventSystem.Instance.Emit<IProto_NormalItem, bool>(EEventName.OnAddCommonItem, (IProto_NormalItem)(object)item, flag2);
			EventSystem.Instance.Emit(EEventName.OnCommonItemCountAnyChange, id, count);
		}
		if (flag & flag2)
		{
			ItemHintController.Instance.AddCommonItemList((IReadOnlyList<NormalItem>)normalItemList);
		}
		EventSystem.Instance.Emit(EEventName.OnAddCommonItemList, (IReadOnlyList<IProto_NormalItem>)normalItemList);
		EventSystem.Instance.Emit(EEventName.OnAddCommonItemNotify, (IReadOnlyList<IProto_NormalItem>)normalItemList);
		instance.SaveNewCommonItemConfigIdList();
		instance.SaveRedDotCommonItemConfigIdList();
		EventSystem.Instance.Emit(EEventName.RedDotRefreshItemData);
	}

	public void ValidTimeItemRequest()
	{
		ValidTimeItemRequest val = ValidTimeItemRequest.Create();
		Net.Instance.Call((ERequestMessageId)17800, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)ValidTimeItemResponse, 0);
	}

	private static void ValidTimeItemResponse(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		ValidTimeItemResponse val = (ValidTimeItemResponse)msg;
		if (val == null)
		{
			return;
		}
		RepeatedField<ValidTimeItem> itemList = val.ItemList;
		if (itemList == null || itemList.Count == 0)
		{
			return;
		}
		foreach (ValidTimeItem item in itemList)
		{
			int id = item.Id;
			int count = item.Count;
			int incrId = item.IncrId;
			long value = MathUtils.Instance.LongToBigInt(item.ExpireTime);
			InventoryModel.Instance.NewCommonItemData(id, count, incrId, value);
			EventSystem.Instance.Emit<IProto_NormalItem>(EEventName.OnResponseCommonItem, (IProto_NormalItem)(object)item);
		}
	}

	private static void ValidTimeItemUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		RepeatedField<ValidTimeItem> itemList = ((ValidTimeItemUpdateNotify)msg).ItemList;
		if (itemList == null || itemList.Count == 0)
		{
			return;
		}
		InventoryModel instance = InventoryModel.Instance;
		foreach (ValidTimeItem item in itemList)
		{
			int id = item.Id;
			int count = item.Count;
			int incrId = item.IncrId;
			long endTime = MathUtils.Instance.LongToBigInt(item.ExpireTime);
			CommonItemData commonItemData = instance.GetCommonItemData(id, incrId);
			if (commonItemData != null)
			{
				commonItemData.SetCount(count);
				commonItemData.SetEndTime(endTime);
				EventSystem.Instance.Emit(EEventName.OnCommonItemCountAnyChange, id, count);
				if (InventoryModel.Instance.IsNewCommonItem(id))
				{
					EventSystem.Instance.Emit(EEventName.OnGetNewItem, id);
				}
			}
		}
		ItemHintController.Instance.AddCommonItemList((IReadOnlyList<ValidTimeItem>)itemList);
		EventSystem.Instance.Emit(EEventName.OnAddCommonItemList, (IReadOnlyList<IProto_NormalItem>)itemList);
		EventSystem.Instance.Emit(EEventName.RedDotRefreshItemData);
	}

	private static void ValidTimeItemRemoveNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		RepeatedField<RemoveValidTimeItem> itemList = ((ValidTimeItemRemoveNotify)msg).ItemList;
		if (itemList == null || itemList.Count == 0)
		{
			return;
		}
		List<InventoryDefine.IGetItemData> list = new List<InventoryDefine.IGetItemData>();
		List<int> list2 = new List<int>();
		foreach (RemoveValidTimeItem item2 in itemList)
		{
			InventoryDefine.GetItemData item = new InventoryDefine.GetItemData(item2.ItemId, item2.IncrId);
			list.Add(item);
			list2.Add(item2.ItemId);
		}
		InventoryModel.Instance.RemoveCommonItemDataAndSaveNewList(list);
		EventSystem.Instance.Emit(EEventName.OnRemoveCommonItem, (IReadOnlyList<int>)list2);
		foreach (RemoveValidTimeItem item3 in itemList)
		{
			EventSystem.Instance.Emit(EEventName.OnCommonItemCountAnyChange, item3.ItemId, 0);
		}
	}

	private static void ValidTimeItemAddNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		RepeatedField<ValidTimeItem> itemList = ((ValidTimeItemAddNotify)msg).ItemList;
		if (itemList == null || itemList.Count == 0)
		{
			return;
		}
		InventoryModel instance = InventoryModel.Instance;
		foreach (ValidTimeItem item in itemList)
		{
			int id = item.Id;
			int count = item.Count;
			int incrId = item.IncrId;
			long value = MathUtils.Instance.LongToBigInt(item.ExpireTime);
			instance.NewCommonItemData(id, count, incrId, value);
			instance.TryAddNewCommonItem(id);
			instance.TryAddRedDotCommonItem(id);
			EventSystem.Instance.Emit(EEventName.OnCommonItemCountAnyChange, id, count);
		}
		ItemHintController.Instance.AddCommonItemList((IReadOnlyList<ValidTimeItem>)itemList);
		EventSystem.Instance.Emit(EEventName.OnAddCommonItemList, (IReadOnlyList<IProto_NormalItem>)itemList);
		EventSystem.Instance.Emit(EEventName.OnAddCommonItemNotify, (IReadOnlyList<IProto_NormalItem>)itemList);
		instance.SaveNewCommonItemConfigIdList();
		instance.SaveRedDotCommonItemConfigIdList();
		EventSystem.Instance.Emit(EEventName.RedDotRefreshItemData);
	}

	public void WeaponItemRequest()
	{
		WeaponItemRequest val = WeaponItemRequest.Create();
		Net.Instance.Call((ERequestMessageId)25867, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)WeaponItemResponse, 0);
	}

	private static void WeaponItemResponse(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		WeaponItemResponse val = (WeaponItemResponse)msg;
		InventoryModel instance = InventoryModel.Instance;
		instance.ClearWeaponItemData();
		RepeatedField<WeaponItem> weaponItemList = val.WeaponItemList;
		if (weaponItemList == null || weaponItemList.Count == 0)
		{
			return;
		}
		foreach (WeaponItem item in weaponItemList)
		{
			int id = item.Id;
			int incrId = item.IncrId;
			int funcValue = item.FuncValue;
			instance.NewWeaponItemData(id, incrId, funcValue);
			EventSystem.Instance.Emit<WeaponItem>(EEventName.OnResponseWeaponItem, item);
		}
		EventSystem.Instance.Emit(EEventName.OnResponseWeaponAll);
	}

	private static void WeaponItemAddNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		WeaponItemAddNotify val = (WeaponItemAddNotify)msg;
		InventoryModel instance = InventoryModel.Instance;
		RepeatedField<WeaponItem> weaponItemList = val.WeaponItemList;
		if (weaponItemList == null || weaponItemList.Count == 0)
		{
			return;
		}
		bool p = val.Reason != 14000;
		foreach (WeaponItem item in weaponItemList)
		{
			int id = item.Id;
			int incrId = item.IncrId;
			int funcValue = item.FuncValue;
			instance.NewWeaponItemData(id, incrId, funcValue);
			instance.TryAddNewAttributeItem(incrId);
			instance.TryAddRedDotAttributeItem(incrId);
			EventSystem.Instance.Emit<WeaponItem, bool, bool>(EEventName.OnAddWeaponItem, item, val.AddFromRole, p);
		}
		EventSystem.Instance.Emit(EEventName.OnAddWeaponItemList, (IReadOnlyList<WeaponItem>)weaponItemList, val.AddFromRole, p);
		instance.SaveNewAttributeItemUniqueIdList();
		instance.SaveRedDotAttributeItemUniqueIdList();
		EventSystem.Instance.Emit(EEventName.RedDotRefreshItemData);
	}

	private static void WeaponItemRemoveNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		RepeatedField<int> weaponItemIncrIdList = ((WeaponItemRemoveNotify)msg).WeaponItemIncrIdList;
		if (weaponItemIncrIdList != null && weaponItemIncrIdList.Count != 0)
		{
			InventoryModel.Instance.RemoveWeaponItemDataAndSaveNewList((IReadOnlyList<int>)weaponItemIncrIdList);
			EventSystem.Instance.Emit(EEventName.OnRemoveWeaponItem, (IReadOnlyList<int>)weaponItemIncrIdList);
		}
	}

	public void PhantomItemRequest()
	{
		PhantomItemRequest val = PhantomItemRequest.Create();
		Net.Instance.Call((ERequestMessageId)15670, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)PhantomItemResponse, 0);
	}

	private static void PhantomItemResponse(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		PhantomItemResponse val = (PhantomItemResponse)msg;
		CalabashModel.Instance.DirectionalFusionTime = val.DirectRefineWeekTimes;
		PhantomBattleModel.Instance.SetMaxCost(val.TotalCost);
		RepeatedField<int> val2 = ((val != null) ? val.UnlockSkins : null);
		if (val2 != null)
		{
			int[] array = new int[val2.Count];
			val2.CopyTo(array, 0);
			PhantomBattleModel.Instance.SetUnlockSkinList(array);
		}
		InventoryModel instance = InventoryModel.Instance;
		instance.ClearPhantomItemData();
		RepeatedField<PhantomItem> phantomItemList = val.PhantomItemList;
		if (phantomItemList == null || phantomItemList.Count == 0)
		{
			return;
		}
		List<string> list = new List<string>();
		foreach (PhantomItem item in phantomItemList)
		{
			int id = item.Id;
			int incrId = item.IncrId;
			int funcValue = item.FuncValue;
			instance.NewPhantomItemData(id, incrId, funcValue, item.StackCount, item.AddTime);
			if (item.StackCount > 1)
			{
				list.Add($"{incrId}:{item.StackCount}");
			}
			EventSystem.Instance.Emit<PhantomItem>(EEventName.OnResponsePhantomItem, item);
		}
		EventSystem.Instance.Emit<PhantomItemResponse>(EEventName.OnEquipPhantomItem, val);
	}

	private static void PhantomItemAddNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected Obj, but got Unknown
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Expected Obj, but got Unknown
		PhantomItemAddNotify val = (PhantomItemAddNotify)msg;
		RepeatedField<PhantomItem> phantomItemList = val.PhantomItemList;
		if (phantomItemList == null || phantomItemList.Count == 0)
		{
			return;
		}
		InventoryModel instance = InventoryModel.Instance;
		foreach (PhantomItem item in phantomItemList)
		{
			int id = item.Id;
			int incrId = item.IncrId;
			int funcValue = item.FuncValue;
			PhantomItemData phantomItemData = instance.GetPhantomItemData(incrId);
			bool flag = true;
			if (phantomItemData != null)
			{
				if (item.StackCount > 0)
				{
					int stackCount = phantomItemData.GetStackCount();
					flag = item.StackCount > stackCount;
					instance.UpdatePhantomItemData(item, "ItemAddNotify");
				}
				else
				{
					flag = false;
					Log instance2 = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("incrId", incrId);
					buffer[1] = ("oldCount", phantomItemData.GetStackCount());
					instance2.Error((ELogModule)61, (ELogAuthor)96, "[声骸堆叠] 入库通知携带已存在编号且数量缺失，忽略该条", (ReadOnlySpan<(string, object)>)buffer);
				}
			}
			else
			{
				instance.NewPhantomItemData(id, incrId, funcValue, item.StackCount, item.AddTime);
			}
			if (flag)
			{
				instance.TryAddNewAttributeItem(incrId);
				instance.TryAddRedDotAttributeItem(incrId);
			}
			EventSystem.Instance.Emit<PhantomItem>(EEventName.OnAddPhantomItem, item);
		}
		if (val.Reason == 19000)
		{
			TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
			{
				EventSystem.Instance.Emit(EEventName.OnAddPhantomItemList, (IReadOnlyList<PhantomItem>)phantomItemList, p2: true);
			}), (float)CalabashConfig.Instance.DelayTime, (Stat)null, (string)null, true, 1f);
		}
		else
		{
			EventSystem.Instance.Emit(EEventName.OnAddPhantomItemList, (IReadOnlyList<PhantomItem>)phantomItemList, p2: false);
		}
		instance.SaveNewAttributeItemUniqueIdList();
		instance.SaveRedDotAttributeItemUniqueIdList();
		EventSystem.Instance.Emit(EEventName.RedDotRefreshItemData);
	}

	private static void PhantomItemRemoveNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		RepeatedField<int> phantomItemIncrIdList = ((PhantomItemRemoveNotify)msg).PhantomItemIncrIdList;
		if (phantomItemIncrIdList != null && phantomItemIncrIdList.Count != 0)
		{
			InventoryModel.Instance.RemovePhantomItemDataAndNotify((IReadOnlyList<int>)phantomItemIncrIdList, "ItemRemoveNotify");
		}
	}

	public void ApplyPhantomStackSplitAndMerge(IReadOnlyList<PhantomStackSplitInfo>? splitInfos, IReadOnlyList<PhantomStackMergeInfo>? mergeInfos, string reason = "")
	{
		InventoryModel instance = InventoryModel.Instance;
		List<PhantomItem> list = new List<PhantomItem>();
		if (splitInfos != null)
		{
			foreach (PhantomStackSplitInfo splitInfo in splitInfos)
			{
				PhantomItem operateItem = splitInfo.OperateItem;
				if (operateItem != null && operateItem.IncrId > 0)
				{
					instance.UpdatePhantomItemData(operateItem, "StackSplitOperate");
				}
				PhantomItem remainderItem = splitInfo.RemainderItem;
				if (remainderItem != null && remainderItem.IncrId > 0)
				{
					instance.NewPhantomItemData(remainderItem.Id, remainderItem.IncrId, remainderItem.FuncValue, remainderItem.StackCount, remainderItem.AddTime);
					EventSystem.Instance.Emit<PhantomItem>(EEventName.OnAddPhantomItem, remainderItem);
					list.Add(remainderItem);
				}
			}
		}
		if (mergeInfos != null)
		{
			foreach (PhantomStackMergeInfo mergeInfo in mergeInfos)
			{
				int mergedIncrId = mergeInfo.MergedIncrId;
				PhantomItem val = mergeInfo.RepresentativeItem;
				if (val != null && val.IncrId <= 0)
				{
					val = null;
				}
				if (val != null)
				{
					instance.UpdatePhantomItemData(val, "StackMergeRepresentative");
				}
				if (mergedIncrId > 0)
				{
					if (val != null)
					{
						EventSystem.Instance.Emit(EEventName.OnPhantomStackMerge, mergedIncrId, val.IncrId);
					}
					instance.RemovePhantomItemDataAndNotify(new int[1] { mergedIncrId }, "StackMerge");
				}
			}
		}
		if (list.Count > 0)
		{
			EventSystem.Instance.Emit(EEventName.OnAddPhantomItemList, (IReadOnlyList<PhantomItem>)list, false);
		}
	}

	public void InitCalabashSkinItemData(int[] skinIdList)
	{
		InventoryModel instance = InventoryModel.Instance;
		foreach (int configId in skinIdList)
		{
			instance.NewCalabashSkinItemData(configId);
		}
		instance.RefreshItemRedDotSet();
		EventSystem.Instance.Emit(EEventName.OnResponseCommonItemFinished);
	}

	public void AddCalabashSkinItemData(int[] skinIdList)
	{
		InventoryModel instance = InventoryModel.Instance;
		foreach (int num in skinIdList)
		{
			instance.NewCalabashSkinItemData(num);
			instance.TryAddNewCommonItem(num);
			instance.TryAddRedDotCommonItem(num);
			EventSystem.Instance.Emit(EEventName.OnCommonItemCountAnyChange, num, 1);
		}
		instance.SaveNewCommonItemConfigIdList();
		instance.SaveRedDotCommonItemConfigIdList();
		EventSystem.Instance.Emit(EEventName.RedDotRefreshItemData);
	}

	public void InitOrnamentItemData(int[] ornamentIdList)
	{
		InventoryModel instance = InventoryModel.Instance;
		foreach (int configId in ornamentIdList)
		{
			instance.NewOrnamentItemData(configId);
		}
		instance.RefreshItemRedDotSet();
	}

	public void AddOrnamentItemData(int[] ornamentIdList)
	{
		InventoryModel instance = InventoryModel.Instance;
		foreach (int num in ornamentIdList)
		{
			instance.NewOrnamentItemData(num);
			instance.TryAddNewCommonItem(num);
			instance.TryAddRedDotCommonItem(num);
			EventSystem.Instance.Emit(EEventName.OnCommonItemCountAnyChange, num, 1);
		}
		instance.SaveNewCommonItemConfigIdList();
		instance.SaveRedDotCommonItemConfigIdList();
		EventSystem.Instance.Emit(EEventName.RedDotRefreshItemData);
	}

	private static void ItemFuncValueUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		ItemFuncValueUpdateNotify val = (ItemFuncValueUpdateNotify)msg;
		int incrId = val.IncrId;
		AttributeItemData attributeItemData = InventoryModel.Instance.GetAttributeItemData(incrId);
		if (attributeItemData != null)
		{
			int funcValue = val.FuncValue;
			attributeItemData.SetFunctionValue(funcValue);
			EventSystem.Instance.Emit(EEventName.OnItemFuncValueChange, incrId);
		}
	}

	private static void InventoryTabOpenNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		ItemPkgOpenNotify val = (ItemPkgOpenNotify)msg;
		InventoryModel.Instance.SetInventoryTabOpenIdList(new List<int>((IEnumerable<int>)val.OpenPkg));
	}

	private static void InventoryFullNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		_ = (ItemPkgFullNotify)msg;
	}

	private static bool CanOpenView(EUiViewName viewName, object param)
	{
		if (SceneTeamModel.Instance.IsPhantomTeam || SceneTeamModel.Instance.HasPhantomRole())
		{
			ScrollingTipsController.Instance.ShowTipsById("PhantomFormationEnterInventoryTip");
			return false;
		}
		return FunctionModel.Instance.IsOpen(10002);
	}

	public void TryOpenPhantomFullConfirmBox(Action? cancelFunc = null)
	{
		if (!IsPhantomFullViewShow)
		{
			IsPhantomFullViewShow = true;
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.PhantomCapacityMax);
			confirmBoxDataNew.FunctionMap.Add(1, cancelFunc);
			confirmBoxDataNew.FunctionMap.Add(2, () =>
			{
				CalabashController.Instance.JumpToCalabashRootView(EUiTabViewName.VisionRecoveryTabView);
			});
			confirmBoxDataNew.SetCloseFunction(() =>
			{
				IsPhantomFullViewShow = false;
			});
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
	}

	public void ItemDestructPreviewRequest(DecomposeItemInfo[] itemList)
	{
		ItemDecomposePreviewRequest val = ItemDecomposePreviewRequest.Create();
		val.ItemList.AddRange((IEnumerable<DecomposeItemInfo>)itemList);
		Net.Instance.Call((ERequestMessageId)17218, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			ItemDecomposePreviewResponse val2 = (ItemDecomposePreviewResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 16781);
				}
				else
				{
					List<TItem> list = new List<TItem>();
					DecomposeItemInfo[] array = itemList;
					foreach (DecomposeItemInfo val3 in array)
					{
						TItem item = new TItem(new InventoryDefine.GetItemData(val3.ItemId, val3.IncrId), val3.Count);
						list.Add(item);
					}
					List<TItem> list2 = new List<TItem>();
					foreach (KeyValuePair<int, int> item3 in val2.ItemMap)
					{
						TItem item2 = new TItem(new InventoryDefine.GetItemData(item3.Key, 0), item3.Value);
						list2.Add(item2);
					}
					list2.Sort((TItem a, TItem b) => a.ItemData.ItemId - b.ItemData.ItemId);
					ItemViewDefine.DestroyPreviewData param = new ItemViewDefine.DestroyPreviewData
					{
						OriginList = list,
						ResultList = list2
					};
					UiManager.Instance.OpenView(EUiViewName.DestroyPreviewView, param);
				}
			}
		}), 0);
	}

	public void ItemDestructRequest(DecomposeItemInfo[] itemList)
	{
		ItemDecomposeRequest val = ItemDecomposeRequest.Create();
		val.ItemList.AddRange((IEnumerable<DecomposeItemInfo>)itemList);
		Net.Instance.Call((ERequestMessageId)28360, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			ItemDecomposeResponse val2 = (ItemDecomposeResponse)msg;
			if (val2 != null && (int)val2.ErrCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrCode, 22876);
			}
		}), 0);
	}

	public void InvalidItemRemoveRequest()
	{
		if (InvalidItemRemoveRequestLock)
		{
			return;
		}
		InvalidItemRemoveRequestLock = true;
		InvalidItemRequest val = InvalidItemRequest.Create();
		Net.Instance.Call((ERequestMessageId)17067, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			InvalidItemResponse val2 = (InvalidItemResponse)msg;
			InvalidItemRemoveRequestLock = false;
			if (val2 != null && (val2.HasInvalidItem || val2.HasExpireConvertItem) && UiManager.Instance.IsViewOpen(EUiViewName.InventoryView))
			{
				InvalidItemCheckRequest();
			}
		}), 0);
	}

	public void InvalidItemCheckRequest()
	{
		ShowInvalidItemRequest val = ShowInvalidItemRequest.Create();
		Net.Instance.Call((ERequestMessageId)21005, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			ShowInvalidItemResponse val2 = (ShowInvalidItemResponse)msg;
			if (val2 != null)
			{
				PhraseInvalidItem(val2);
				PhraseExpireConvertItem(val2);
			}
		}), 0);
	}

	private void PhraseExpireConvertItem(ShowInvalidItemResponse response)
	{
		if (response.ExpireConvertItemInfoList == null || response.ExpireConvertItemInfoList.Count == 0)
		{
			return;
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		Dictionary<int, int> dictionary2 = new Dictionary<int, int>();
		foreach (ExpireConvertItemInfo expireConvertItemInfo in response.ExpireConvertItemInfoList)
		{
			if (!dictionary.TryGetValue(expireConvertItemInfo.ItemId, out var value))
			{
				value = 0;
			}
			dictionary[expireConvertItemInfo.ItemId] = value + expireConvertItemInfo.ItemCount;
			if (expireConvertItemInfo.ExpireConvertTargetItemInfos == null)
			{
				continue;
			}
			foreach (ExpireConvertTargetItemInfo expireConvertTargetItemInfo in expireConvertItemInfo.ExpireConvertTargetItemInfos)
			{
				if (!dictionary2.TryGetValue(expireConvertTargetItemInfo.ItemId, out var value2))
				{
					value2 = 0;
				}
				dictionary2[expireConvertTargetItemInfo.ItemId] = value2 + expireConvertTargetItemInfo.ItemCount;
			}
		}
		List<TItem> list = new List<TItem>();
		foreach (KeyValuePair<int, int> item3 in dictionary)
		{
			TItem item = new TItem(new InventoryDefine.GetItemData(item3.Key, 0), item3.Value);
			list.Add(item);
		}
		List<TItem> list2 = new List<TItem>();
		foreach (KeyValuePair<int, int> item4 in dictionary2)
		{
			TItem item2 = new TItem(new InventoryDefine.GetItemData(item4.Key, 0), item4.Value);
			list2.Add(item2);
		}
		list.Sort(CompareExpireConvertItem);
		list2.Sort(CompareExpireConvertItem);
		EventSystem.Instance.Emit(EEventName.NotifyExpireConvertItem, (IReadOnlyList<TItem>)list, (IReadOnlyList<TItem>)list2);
		static int CompareExpireConvertItem(TItem a, TItem b)
		{
			int qualityId = InventoryConfig.Instance.GetItemConfigData(a.ItemData.ItemId).QualityId;
			int qualityId2 = InventoryConfig.Instance.GetItemConfigData(b.ItemData.ItemId).QualityId;
			int num = qualityId2.CompareTo(qualityId);
			if (num == 0)
			{
				return a.ItemData.ItemId.CompareTo(b.ItemData.ItemId);
			}
			return num;
		}
	}

	private void PhraseInvalidItem(ShowInvalidItemResponse response)
	{
		if (response.InvalidItemList == null || response.InvalidItemList.Count == 0)
		{
			return;
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (InvalidItem invalidItem in response.InvalidItemList)
		{
			if (dictionary.TryGetValue(invalidItem.ItemId, out var value))
			{
				dictionary[invalidItem.ItemId] = value + invalidItem.Count;
			}
			else
			{
				dictionary.Add(invalidItem.ItemId, invalidItem.Count);
			}
		}
		List<TItem> list = new List<TItem>();
		foreach (KeyValuePair<int, int> item2 in dictionary)
		{
			TItem item = new TItem(new InventoryDefine.GetItemData(item2.Key, 0), item2.Value);
			list.Add(item);
		}
		list.Sort((TItem a, TItem b) => a.ItemData.ItemId - b.ItemData.ItemId);
		Dictionary<int, int> dictionary2 = new Dictionary<int, int>();
		foreach (TItem item3 in list)
		{
			dictionary2[item3.ItemData.ItemId] = item3.Count;
		}
		EventSystem.Instance.Emit(EEventName.NotifyInvalidItem, dictionary2);
	}

	public bool TryUseItem(int itemId, int num = 1)
	{
		ItemUseLogicBase itemUseLogicBase = ItemUseLogicModel.Instance.Resolve(itemId);
		if (itemUseLogicBase != null && itemUseLogicBase.CheckUseCondition(itemId, num))
		{
			itemUseLogicBase.OnUse(itemId, num);
			return true;
		}
		return ItemUseLogic.TryUseParameterItem(itemId, num);
	}

	public bool TryUseGiftItemWithSelectedItem(int giftItemId, int itemId, int num = 1)
	{
		return ItemUseLogic.TryUseGiftItemWithSelectedItem(giftItemId, itemId, num);
	}

	[AsyncStateMachine(typeof(_003CPhantomFuncValueBatchRequest_003Ed__55))]
	public UniTask<bool> PhantomFuncValueBatchRequest(int[] uniqueIdList, PhantomBatchOper operate)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPhantomFuncValueBatchRequest_003Ed__55 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.uniqueIdList = uniqueIdList;
		obj.operate = operate;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPhantomFuncValueBatchRequest_003Ed__55>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void PhantomManageConfigRequest(Action? callback = null)
	{
		PhantomSettingRequest val = PhantomSettingRequest.Create();
		Net.Instance.Call((ERequestMessageId)20830, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			PhantomSettingResponse val2 = (PhantomSettingResponse)msg;
			if (val2 != null)
			{
				InventoryModel.Instance.InitPhantomManageConfig(val2);
				if (callback != null)
				{
					callback();
				}
			}
		}), 0);
	}

	[AsyncStateMachine(typeof(_003CPhantomManageConfigRequestAsync_003Ed__57))]
	public UniTask PhantomManageConfigRequestAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CPhantomManageConfigRequestAsync_003Ed__57 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPhantomManageConfigRequestAsync_003Ed__57>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPhantomManageConfigUpdateRequest_003Ed__58))]
	public UniTask<ErrorCode> PhantomManageConfigUpdateRequest(PhantomSettingType type, OnePhantomSetting? setting)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPhantomManageConfigUpdateRequest_003Ed__58 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<ErrorCode>.Create();
		obj.type = type;
		obj.setting = setting;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPhantomManageConfigUpdateRequest_003Ed__58>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPhantomSettingBatchUpdateRequestAsync_003Ed__59))]
	public UniTask<bool> PhantomSettingBatchUpdateRequestAsync(PhantomSettingInfo[] settings)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPhantomSettingBatchUpdateRequestAsync_003Ed__59 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.settings = settings;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPhantomSettingBatchUpdateRequestAsync_003Ed__59>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void OpenManageConfigView()
	{
		if (FunctionModel.Instance.IsOpen(10096))
		{
			CalabashRootViewData param = new CalabashRootViewData
			{
				TabViewName = EUiTabViewName.PhantomManageConfigView,
				Param = null
			};
			UiManager.Instance.OpenView(EUiViewName.CalabashRootView, param);
		}
	}

	public void OpenManageConfigNewView()
	{
		if (!FunctionModel.Instance.IsOpen(10096))
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("GenericPrompt_FunctionDisable_TipsText");
			return;
		}
		CalabashRootViewData param = new CalabashRootViewData
		{
			TabViewName = EUiTabViewName.PhantomManageConfigNewView,
			Param = null
		};
		UiManager.Instance.OpenView(EUiViewName.CalabashRootView, param);
	}

	private int GetDeprecatedPhantomCount()
	{
		List<PhantomItemData> phantomItemDataList = InventoryModel.Instance.GetPhantomItemDataList();
		int num = 0;
		foreach (PhantomItemData item in phantomItemDataList)
		{
			if (item.GetIsDeprecated())
			{
				num++;
			}
		}
		return num;
	}

	private int GetTotalPhantomCount()
	{
		return InventoryModel.Instance.GetPhantomItemDataList().Count;
	}

	public bool CheckAndShowPhantomTips()
	{
		if (IsPhantomFullViewLoginNotShow)
		{
			return false;
		}
		if (UiManager.Instance.IsViewOpen(EUiViewName.PhantomSmartDiscardPopupView))
		{
			return false;
		}
		if (ConfirmBoxController.Instance.CheckIsConfirmBoxOpen())
		{
			return false;
		}
		int deprecatedPhantomCount = GetDeprecatedPhantomCount();
		int totalPhantomCount = GetTotalPhantomCount();
		if (totalPhantomCount >= InventoryConfig.Instance.GetPhantomDiscardThreshold())
		{
			ShowPhantomFusionOrDiscardTip(totalPhantomCount, deprecatedPhantomCount);
			return true;
		}
		return false;
	}

	private void ShowPhantomFusionOrDiscardTip(int totalCount, int deprecatedCount)
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.PhantomFusionOrDiscardConfirm);
		confirmBoxDataNew.SetTextArgs(totalCount.ToString(), deprecatedCount.ToString());
		confirmBoxDataNew.IsEscViewTriggerCallBack = false;
		confirmBoxDataNew.FunctionMap.Add(1, OnClickPhantomFusionTip);
		confirmBoxDataNew.FunctionMap.Add(2, OnClickPhantomDiscardTip);
		confirmBoxDataNew.HasToggle = true;
		confirmBoxDataNew.ToggleTextKey = "ConfirmBox_363_Desc";
		confirmBoxDataNew.SetToggleFunction((bool isSelectOn) =>
		{
			IsPhantomFullViewLoginNotShow = isSelectOn;
		});
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void OnClickPhantomFusionTip()
	{
		CalabashController.Instance.JumpToCalabashRootView(EUiTabViewName.VisionRecoveryTabView);
	}

	private void OnClickPhantomDiscardTip()
	{
		UiManager.Instance.OpenView(EUiViewName.PhantomSmartDiscardPopupView, null, (bool success, int viewId) =>
		{
			UiViewBase uiViewBase = null;
			if (UiManager.Instance.IsViewOpen(EUiViewName.PhantomManageView))
			{
				uiViewBase = UiManager.Instance.GetViewByName(EUiViewName.PhantomManageView);
			}
			else if (UiManager.Instance.IsViewOpen(EUiViewName.InventoryView))
			{
				uiViewBase = UiManager.Instance.GetViewByName(EUiViewName.InventoryView);
			}
			uiViewBase?.AddChildViewById(viewId);
		});
	}

	[AsyncStateMachine(typeof(_003CShowPhantomDiscardFusionTip_003Ed__68))]
	public UniTask<bool> ShowPhantomDiscardFusionTip(int[] discardList)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CShowPhantomDiscardFusionTip_003Ed__68 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.discardList = discardList;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowPhantomDiscardFusionTip_003Ed__68>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public static InventoryController GetOrCreateInstance()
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
		_Instance = new InventoryController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static InventoryController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
