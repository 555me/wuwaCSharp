using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.ItemReward;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using Google.Protobuf.Collections;

[Controller(0)]
public class MotorcycleDiyController : ControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateMotorOutlookPresetRequestAsync_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<ErrorCode> _003C_003Et__builder;

		public List<int> stickerIds;

		public List<int> decorateIds;

		public int frameId;

		public string name;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Expected Obj, but got Unknown
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ErrorCode result;
			try
			{
				Awaiter<IMessage> val3;
				if (num != 0)
				{
					MotorOutlookCreatePresetRequest val = MotorOutlookCreatePresetRequest.Create();
					MotorOutlookEquippedPb val2 = MotorOutlookEquippedPb.Create();
					val2.StickerEquipped.AddRange((IEnumerable<int>)stickerIds);
					val2.DecorationsEquipped.AddRange((IEnumerable<int>)decorateIds);
					val2.FrameEquipped = frameId;
					val.Preset = val2;
					val.Name = name;
					val3 = Net.Instance.CallAsync((ERequestMessageId)19105, (IMessage)(object)val, 0).GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CCreateMotorOutlookPresetRequestAsync_003Ed__16>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				MotorOutlookCreatePresetResponse val4 = (MotorOutlookCreatePresetResponse)val3.GetResult();
				if (val4 == null)
				{
					result = (ErrorCode)3;
				}
				else if ((int)val4.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val4.ErrorCode, 28517);
					result = val4.ErrorCode;
				}
				else
				{
					MotorcycleDiyModel.Instance.UpdateCustomPresetInfo(val4.MotorOutlookPreset);
					result = val4.ErrorCode;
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
	private struct _003CEditMotorOutlookPresetRequestAsync_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<ErrorCode> _003C_003Et__builder;

		public IEnumerable<int> stickerIds;

		public IEnumerable<int> decorateIds;

		public int frameId;

		public int presetId;

		public string name;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Expected Obj, but got Unknown
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ErrorCode result;
			try
			{
				Awaiter<IMessage> val4;
				if (num != 0)
				{
					MotorOutlookEditPresetRequest val = MotorOutlookEditPresetRequest.Create();
					MotorOutlookEquippedPb val2 = MotorOutlookEquippedPb.Create();
					val2.StickerEquipped.AddRange(stickerIds);
					val2.DecorationsEquipped.AddRange(decorateIds);
					val2.FrameEquipped = frameId;
					MotorOutlookPresetPlanPb val3 = MotorOutlookPresetPlanPb.Create();
					val3.Id = presetId;
					val3.Preset = val2;
					val3.Name = name;
					val.PresetPlan = val3;
					val4 = Net.Instance.CallAsync((ERequestMessageId)17383, (IMessage)(object)val, 0).GetAwaiter();
					if (!val4.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val4;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CEditMotorOutlookPresetRequestAsync_003Ed__18>(ref val4, ref this);
						return;
					}
				}
				else
				{
					val4 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				MotorOutlookEditPresetResponse val5 = (MotorOutlookEditPresetResponse)val4.GetResult();
				if (val5 == null)
				{
					result = (ErrorCode)3;
				}
				else if ((int)val5.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val5.ErrorCode, 22763);
					result = val5.ErrorCode;
				}
				else
				{
					MotorcycleDiyModel.Instance.UpdateCustomPresetInfo(val5.MotorOutlookPreset);
					result = val5.ErrorCode;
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
	private struct _003COpenMotorcycleScenePopupView_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		private Awaiter<int?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool hasValue;
			try
			{
				Awaiter<int?> val;
				if (num != 0)
				{
					val = UiManager.Instance.OpenViewAsync(EUiViewName.MotorcycleScenePopupView).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003COpenMotorcycleScenePopupView_003Ed__29>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				hasValue = val.GetResult().HasValue;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(hasValue);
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
	private struct _003COpenRootView_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		private Awaiter<int?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool hasValue;
			try
			{
				Awaiter<int?> val;
				if (num != 0)
				{
					val = UiManager.Instance.OpenViewAsync(EUiViewName.MotorcycleDiyRootView).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003COpenRootView_003Ed__24>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				hasValue = val.GetResult().HasValue;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(hasValue);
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

	private static MotorcycleDiyController? _Instance;

	public static MotorcycleDiyController Instance => _Instance;

	protected override bool OnInit()
	{
		OnRegisterNetEvent();
		return true;
	}

	protected override bool OnClear()
	{
		OnUnRegisterNetEvent();
		return true;
	}

	protected void OnRegisterNetEvent()
	{
		EventSystem.Instance.Add<EFunctionType, bool>(EEventName.OnFunctionOpenSet, OnFunctionOpenSet);
		EventSystem.Instance.Add<EFunctionType, bool>(EEventName.OnFunctionOpenUpdate, OnFunctionOpenUpdate);
		EventSystem.Instance.Add<IReadOnlyList<IProto_NormalItem>>(EEventName.OnAddCommonItemList, OnAddCommonItemList);
		Net.Instance.Register((ENotifyMessageId)19827, (Action<IMessage, CallbackStatus>)OnMotorOutlookRegionInfoNotify);
		Net.Instance.Register((ENotifyMessageId)26068, (Action<IMessage, CallbackStatus>)OnMotorOutlookAddNotify);
		Net.Instance.Register((ENotifyMessageId)29319, (Action<IMessage, CallbackStatus>)OnMotorOutlookOwnedChangeNotify);
		Net.Instance.Register((ENotifyMessageId)15946, (Action<IMessage, CallbackStatus>)OnMotorOutlookEquippedChangeNotify);
		Net.Instance.Register((ENotifyMessageId)20243, (Action<IMessage, CallbackStatus>)OnMotorOutlookFullChangeNotify);
	}

	protected void OnUnRegisterNetEvent()
	{
		EventSystem.Instance.Remove(EEventName.OnFunctionOpenSet, (Delegate)new Action<EFunctionType, bool>(OnFunctionOpenSet));
		EventSystem.Instance.Remove(EEventName.OnFunctionOpenUpdate, (Delegate)new Action<EFunctionType, bool>(OnFunctionOpenUpdate));
		EventSystem.Instance.Remove<IReadOnlyList<IProto_NormalItem>>(EEventName.OnAddCommonItemList, OnAddCommonItemList);
		Net.Instance.UnRegister((ENotifyMessageId)19827);
		Net.Instance.UnRegister((ENotifyMessageId)26068);
		Net.Instance.UnRegister((ENotifyMessageId)29319);
		Net.Instance.UnRegister((ENotifyMessageId)15946);
		Net.Instance.UnRegister((ENotifyMessageId)20243);
	}

	private void OnFunctionOpenSet(EFunctionType functionType, bool isOpen)
	{
		if (isOpen && functionType == EFunctionType.MotorDevelop)
		{
			MotorDiyInfoRequest();
		}
	}

	private void OnFunctionOpenUpdate(EFunctionType functionType, bool isOpen)
	{
		if (isOpen && functionType == EFunctionType.MotorDevelop)
		{
			MotorDiyInfoRequest();
		}
	}

	private void OnAddCommonItemList(IReadOnlyList<IProto_NormalItem> normalItemList)
	{
		foreach (IProto_NormalItem normalItem in normalItemList)
		{
			if (MotorcycleDiyModel.Instance.IsSceneItemId(normalItem.Id))
			{
				EventSystem.Instance.Emit(EEventName.MotorDiySceneItemUpdate);
				EventSystem.Instance.Emit(EEventName.VehicleRedDotChanged);
				break;
			}
		}
	}

	private void OnMotorOutlookRegionInfoNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		MotorOutlookRegionInfoNotify val = (MotorOutlookRegionInfoNotify)msg;
		if (val != null)
		{
			MotorcycleDiyModel.Instance.UpdateMotorCanUseOutlookInfo(val);
		}
	}

	private void OnMotorOutlookAddNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		MotorOutlookAddNotify val = (MotorOutlookAddNotify)msg;
		if (val != null)
		{
			MotorcycleDiyModel.Instance.AddMotorOutlookInfo(val);
			EventSystem.Instance.Emit(EEventName.MotorDiyInfoUpdate);
			EventSystem.Instance.Emit(EEventName.VehicleRedDotChanged);
		}
	}

	private void OnMotorOutlookOwnedChangeNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		MotorOutlookOwnedChangeNotify val = (MotorOutlookOwnedChangeNotify)msg;
		if (val != null)
		{
			MotorcycleDiyModel.Instance.UpdateMotorOutlookOwnedChange(val);
			EventSystem.Instance.Emit(EEventName.MotorDiyInfoUpdate);
			EventSystem.Instance.Emit(EEventName.VehicleRedDotChanged);
		}
	}

	private void OnMotorOutlookEquippedChangeNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		MotorOutlookEquippedChangeNotify val = (MotorOutlookEquippedChangeNotify)msg;
		if (val != null)
		{
			MotorcycleDiyModel.Instance.UpdateMotorOutlookEquippedChange(val);
			EventSystem.Instance.Emit(EEventName.MotorDiyInfoUpdate);
			EventSystem.Instance.Emit(EEventName.VehicleRedDotChanged);
		}
	}

	private void OnMotorOutlookFullChangeNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		MotorOutlookFullChangeNotify val = (MotorOutlookFullChangeNotify)msg;
		if (val != null)
		{
			MotorcycleDiyModel.Instance.UpdateMotorOutlookFullChange(val);
			EventSystem.Instance.Emit(EEventName.MotorDiyInfoUpdate);
			EventSystem.Instance.Emit(EEventName.VehicleRedDotChanged);
			EventSystem.Instance.Emit(EEventName.MotorDiyFullOutlookUpdate);
		}
	}

	public void MotorDiyInfoRequest()
	{
		MotorOutlookInfoRequest val = MotorOutlookInfoRequest.Create();
		Net.Instance.Call((ERequestMessageId)25912, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			MotorOutlookInfoResponse val2 = (MotorOutlookInfoResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode == 0)
				{
					MotorcycleDiyModel.Instance.UpdateMotorOutlookInfo(val2);
				}
				else
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 27615);
				}
			}
		}), 0);
	}

	public void EquipMotorSkinRequest(int skinId, Action? callBack = null)
	{
		MotorUseSkinRequest val = MotorUseSkinRequest.Create();
		val.SkinId = skinId;
		Net.Instance.Call((ERequestMessageId)27613, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			MotorUseSkinResponse val2 = (MotorUseSkinResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode == 0)
				{
					callBack?.Invoke();
				}
				else
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 28912);
				}
			}
		}), 0);
	}

	public void EquipMotorOutLookRequest(List<int> stickerIds, List<int> decorateIds, int frameId, Action? callBack = null)
	{
		MotorChangeOutlookRequest val = MotorChangeOutlookRequest.Create();
		val.StickerEquipped.AddRange((IEnumerable<int>)stickerIds);
		val.DecorationsEquipped.AddRange((IEnumerable<int>)decorateIds);
		val.FrameEquipped = frameId;
		Net.Instance.Call((ERequestMessageId)15839, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			MotorChangeOutlookResponse val2 = (MotorChangeOutlookResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode == 0)
				{
					callBack?.Invoke();
				}
				else
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 29607);
				}
			}
		}), 0);
	}

	public void CreateMotorOutlookPresetRequest(List<int> stickerIds, List<int> decorateIds, int frameId, string name, Action<List<MotorOutlookPresetPlanPb>>? callBack = null)
	{
		MotorOutlookCreatePresetRequest val = MotorOutlookCreatePresetRequest.Create();
		MotorOutlookEquippedPb val2 = MotorOutlookEquippedPb.Create();
		val2.StickerEquipped.AddRange((IEnumerable<int>)stickerIds);
		val2.DecorationsEquipped.AddRange((IEnumerable<int>)decorateIds);
		val2.FrameEquipped = frameId;
		val.Preset = val2;
		val.Name = name;
		Net.Instance.Call((ERequestMessageId)19105, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			MotorOutlookCreatePresetResponse val3 = (MotorOutlookCreatePresetResponse)msg;
			if (val3 != null)
			{
				if ((int)val3.ErrorCode == 0)
				{
					MotorOutlookPlayerPresetPb motorOutlookPreset = val3.MotorOutlookPreset;
					RepeatedField<MotorOutlookPresetPlanPb> plan = motorOutlookPreset.Plan;
					MotorcycleDiyModel.Instance.UpdateCustomPresetInfo(motorOutlookPreset);
					callBack?.Invoke((plan != null) ? new List<MotorOutlookPresetPlanPb>((IEnumerable<MotorOutlookPresetPlanPb>)plan) : new List<MotorOutlookPresetPlanPb>());
				}
				else
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 28517);
				}
			}
		}), 0);
	}

	[AsyncStateMachine(typeof(_003CCreateMotorOutlookPresetRequestAsync_003Ed__16))]
	public UniTask<ErrorCode> CreateMotorOutlookPresetRequestAsync(List<int> stickerIds, List<int> decorateIds, int frameId, string name)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateMotorOutlookPresetRequestAsync_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<ErrorCode>.Create();
		obj.stickerIds = stickerIds;
		obj.decorateIds = decorateIds;
		obj.frameId = frameId;
		obj.name = name;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateMotorOutlookPresetRequestAsync_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void DeleteMotorOutlookPresetRequest(int presetId, Action? callBack = null)
	{
		MotorOutlookDeletePresetRequest val = MotorOutlookDeletePresetRequest.Create();
		val.Id = presetId;
		Net.Instance.Call((ERequestMessageId)26081, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			MotorOutlookDeletePresetResponse val2 = (MotorOutlookDeletePresetResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode == 0)
				{
					MotorcycleDiyModel.Instance.RemoveSingleCustomPresetInfo(presetId);
					callBack?.Invoke();
				}
				else
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 15677);
				}
			}
		}), 0);
	}

	[AsyncStateMachine(typeof(_003CEditMotorOutlookPresetRequestAsync_003Ed__18))]
	public UniTask<ErrorCode> EditMotorOutlookPresetRequestAsync(int presetId, IEnumerable<int> stickerIds, IEnumerable<int> decorateIds, int frameId, string name)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		_003CEditMotorOutlookPresetRequestAsync_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<ErrorCode>.Create();
		obj.presetId = presetId;
		obj.stickerIds = stickerIds;
		obj.decorateIds = decorateIds;
		obj.frameId = frameId;
		obj.name = name;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CEditMotorOutlookPresetRequestAsync_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void EditMotorOutlookPresetRequest(int presetId, List<int> stickerIds, List<int> decorateIds, int frameId, string name, Action? callBack = null)
	{
		MotorOutlookEditPresetRequest val = MotorOutlookEditPresetRequest.Create();
		MotorOutlookEquippedPb val2 = MotorOutlookEquippedPb.Create();
		val2.StickerEquipped.AddRange((IEnumerable<int>)stickerIds);
		val2.DecorationsEquipped.AddRange((IEnumerable<int>)decorateIds);
		val2.FrameEquipped = frameId;
		MotorOutlookPresetPlanPb val3 = MotorOutlookPresetPlanPb.Create();
		val3.Id = presetId;
		val3.Preset = val2;
		val3.Name = name;
		val.PresetPlan = val3;
		Net.Instance.Call((ERequestMessageId)17383, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			MotorOutlookEditPresetResponse val4 = (MotorOutlookEditPresetResponse)msg;
			if (val4 != null)
			{
				if ((int)val4.ErrorCode == 0)
				{
					MotorcycleDiyModel.Instance.UpdateCustomPresetInfo(val4.MotorOutlookPreset);
					callBack?.Invoke();
				}
				else
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val4.ErrorCode, 22763);
				}
			}
		}), 0);
	}

	public void EquipMotorStickerRequest(List<int> stickerIds, Action? callBack = null)
	{
		int equippedFrameId = MotorcycleDiyModel.Instance.GetEquippedFrameId();
		List<int> equippedDecorationIdList = MotorcycleDiyModel.Instance.GetEquippedDecorationIdList();
		EquipMotorOutLookRequest(stickerIds, equippedDecorationIdList, equippedFrameId, callBack);
	}

	public void EquipMotorFrameRequest(int frameId, Action? callBack = null)
	{
		List<int> equippedStickerIdList = MotorcycleDiyModel.Instance.GetEquippedStickerIdList();
		List<int> equippedDecorationIdList = MotorcycleDiyModel.Instance.GetEquippedDecorationIdList();
		EquipMotorOutLookRequest(equippedStickerIdList, equippedDecorationIdList, frameId, callBack);
	}

	public void EquipMotorDecorationRequest(List<int> decorateIds, Action? callBack = null)
	{
		List<int> equippedStickerIdList = MotorcycleDiyModel.Instance.GetEquippedStickerIdList();
		int equippedFrameId = MotorcycleDiyModel.Instance.GetEquippedFrameId();
		EquipMotorOutLookRequest(equippedStickerIdList, decorateIds, equippedFrameId, callBack);
	}

	public void UseMotorSceneRequest(int sceneId, Action? callBack = null)
	{
		MotorUseSceneRequest val = MotorUseSceneRequest.Create();
		val.SceneId = sceneId;
		Net.Instance.Call((ERequestMessageId)19879, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			MotorUseSceneResponse val2 = (MotorUseSceneResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode == 0)
				{
					int currentSceneId = ((val2.SceneInUse > 0) ? val2.SceneInUse : sceneId);
					MotorcycleDiyModel.Instance.SetCurrentSceneId(currentSceneId);
					callBack?.Invoke();
				}
				else
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 22555);
				}
			}
		}), 0);
	}

	[AsyncStateMachine(typeof(_003COpenRootView_003Ed__24))]
	public UniTask<bool> OpenRootView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003COpenRootView_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenRootView_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void OpenTargetViewByReward(List<RewardItemData> motorItemDataList, int jumpDiyType = 0)
	{
		if (motorItemDataList.Count == 0)
		{
			return;
		}
		int motorSkinId = 0;
		foreach (RewardItemData motorItemData in motorItemDataList)
		{
			if (InventoryConfig.Instance.GetItemDataTypeByConfigId(motorItemData.ConfigId) == InventoryDefine.EItemDataType.MotorSkinItem)
			{
				motorSkinId = motorItemData.ConfigId;
				break;
			}
		}
		if (motorSkinId == 0)
		{
			OpenRootViewByReward(motorItemDataList, jumpDiyType);
			return;
		}
		if (MotorcycleDiyModel.Instance.IsEquipFrameLockedByPlayer())
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("MotorSkin_Tips03");
			return;
		}
		EquipMotorSkinRequest(motorSkinId, () =>
		{
			UiManager.Instance.OpenView(EUiViewName.MotorcycleDiySkinView, null, (bool success, int _) =>
			{
				if (success)
				{
					CloseDiyRootViewIfSkinNotEditable();
				}
			});
			MotorcycleDiyModel.Instance.CheckRedDotForAnyItem(motorSkinId);
		});
	}

	public void CloseDiyRootViewIfSkinNotEditable()
	{
		if (!MotorcycleDiyModel.Instance.IsEquippedSkinEditable() && !UiModel.Instance.InNormalQueue && UiManager.Instance.GetViewByName(EUiViewName.MotorcycleDiyRootView) != null)
		{
			MotorcycleDiyModel.Instance.ResetSelectedItemInfo();
			UiManager.Instance.CloseView(EUiViewName.MotorcycleDiyRootView);
		}
	}

	public void OpenRootViewByReward(List<RewardItemData> motorItemDataList, int jumpDiyType = 0)
	{
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		int equippedFrameId = MotorcycleDiyModel.Instance.GetEquippedFrameId();
		int num = equippedFrameId;
		EUiTabViewName openTabView = EUiTabViewName.MotorcycleDiyFrameTabView;
		switch (jumpDiyType)
		{
		case 1:
			openTabView = EUiTabViewName.MotorcycleDiyFrameTabView;
			break;
		case 2:
			openTabView = EUiTabViewName.MotorcycleDiyStickerTabView;
			break;
		case 3:
			openTabView = EUiTabViewName.MotorcycleDiyDecorationTabView;
			break;
		}
		foreach (RewardItemData motorItemData in motorItemDataList)
		{
			switch (InventoryConfig.Instance.GetItemDataTypeByConfigId(motorItemData.ConfigId))
			{
			case InventoryDefine.EItemDataType.MotorFrameItem:
				num = motorItemData.ConfigId;
				break;
			case InventoryDefine.EItemDataType.MotorStickerItem:
				list.Add(motorItemData.ConfigId);
				break;
			case InventoryDefine.EItemDataType.MotorDecorationItem:
				list2.Add(motorItemData.ConfigId);
				break;
			}
		}
		if (equippedFrameId != num && MotorcycleDiyModel.Instance.IsEquipFrameLockedByPlayer())
		{
			MotorcycleDiyModel.Instance.ResetSelectedItemInfo();
			ScrollingTipsController.Instance.ShowTipsByTextId("MotorDIYWarning02");
			return;
		}
		equippedFrameId = num;
		List<int> list3 = new List<int> { 0, 0, 0 };
		foreach (int item in list)
		{
			Nullable motorStickerConfig = MotorDiyConfig.Instance.GetMotorStickerConfig(item);
			if (motorStickerConfig.HasValue)
			{
				MotorSticker value = motorStickerConfig.Value;
				int partId = value.PartId;
				int num2 = Array.IndexOf(MotorcycleDiyDefine.MOTORCYCLE_DIY_STICKER_PART, partId);
				if (num2 != -1)
				{
					list3[num2] = item;
				}
			}
		}
		List<int> defaultDecorationIdList = MotorcycleDiyModel.Instance.GetDefaultDecorationIdList();
		foreach (int item2 in list2)
		{
			Nullable motorDecorationConfig = MotorDiyConfig.Instance.GetMotorDecorationConfig(item2);
			if (motorDecorationConfig.HasValue)
			{
				MotorDecorations value2 = motorDecorationConfig.Value;
				int partId2 = value2.PartId;
				int num3 = Array.IndexOf(MotorcycleDiyDefine.MOTORCYCLE_DIY_DECORATION_PART, partId2);
				if (num3 != -1)
				{
					defaultDecorationIdList[num3] = item2;
				}
			}
		}
		EquipMotorOutLookRequest(list3, defaultDecorationIdList, equippedFrameId, () =>
		{
			MotorcycleDiyModel.Instance.ResetSelectedItemInfo();
			IOpenMotorcycleDiyRootViewData param = new OpenMotorcycleDiyRootViewData
			{
				OpenTabView = openTabView
			};
			UiManager.Instance.OpenView(EUiViewName.MotorcycleDiyRootView, param);
		});
	}

	public void OpenMotorGeneralPreviewView(int previewId)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		Nullable motorGeneralPreviewConfig = MotorDiyConfig.Instance.GetMotorGeneralPreviewConfig(previewId);
		if (!motorGeneralPreviewConfig.HasValue)
		{
			return;
		}
		EUiViewName? eUiViewName = null;
		MotorGeneralPreview value = motorGeneralPreviewConfig.Value;
		if (value.GetStickerArray() != null)
		{
			value = motorGeneralPreviewConfig.Value;
			if (value.GetStickerArray().Length != 0)
			{
				eUiViewName = EUiViewName.MotorcycleDiyStickerPreviewView;
				goto IL_0090;
			}
		}
		value = motorGeneralPreviewConfig.Value;
		if (value.GetDecorationsArray() != null)
		{
			value = motorGeneralPreviewConfig.Value;
			if (value.GetDecorationsArray().Length != 0)
			{
				goto IL_0084;
			}
		}
		value = motorGeneralPreviewConfig.Value;
		if (value.Frame > 0)
		{
			goto IL_0084;
		}
		goto IL_0090;
		IL_0090:
		if (eUiViewName.HasValue)
		{
			UiManager.Instance.OpenView(eUiViewName.Value, previewId);
		}
		return;
		IL_0084:
		eUiViewName = EUiViewName.MotorcycleDiyDecorationPreviewView;
		goto IL_0090;
	}

	[AsyncStateMachine(typeof(_003COpenMotorcycleScenePopupView_003Ed__29))]
	public UniTask<bool> OpenMotorcycleScenePopupView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003COpenMotorcycleScenePopupView_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenMotorcycleScenePopupView_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public static MotorcycleDiyController GetOrCreateInstance()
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
		_Instance = new MotorcycleDiyController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MotorcycleDiyController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
