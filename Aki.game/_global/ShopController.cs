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
public class ShopController : UiControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSendShopInfoRequest_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public string version;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected Obj, but got Unknown
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Invalid comparison between Unknown and I4
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					ShopInfoRequest val = ShopInfoRequest.Create();
					val.VersionStr = version;
					val2 = Net.Instance.CallAsync((ERequestMessageId)20590, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CSendShopInfoRequest_003Ed__7>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				ShopInfoResponse val3 = (ShopInfoResponse)val2.GetResult();
				if (val3 == null)
				{
					result = false;
				}
				else
				{
					if ((int)val3.ErrorCode == 0)
					{
						ShopModel.Instance.VersionId = val3.VersionStr;
						ShopModel.Instance.UpdateShopListData((IEnumerable<ShopInfo>)val3.ShopList);
						EventSystem.Instance.Emit(EEventName.OnShopInfoResponded);
					}
					else
					{
						ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 29662);
					}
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
	private struct _003CSendShopUpdateRequestAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int shopId;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Expected Obj, but got Unknown
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					ShopUpdateRequest val = ShopUpdateRequest.Create();
					val.ShopId = shopId;
					val2 = Net.Instance.CallAsync((ERequestMessageId)25672, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CSendShopUpdateRequestAsync_003Ed__8>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				ShopUpdateResponse val3 = (ShopUpdateResponse)val2.GetResult();
				if (val3 != null)
				{
					if ((int)val3.ErrorCode == 0)
					{
						ShopModel.Instance.UpdateShopData(val3.Info);
					}
					else
					{
						ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 22625);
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

	public readonly Action<IMessage?, CallbackStatus?> OnShopInfoUpdateNotify = (IMessage? msg, CallbackStatus? _) =>
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		ShopInfoUpdateNotify val = (ShopInfoUpdateNotify)msg;
		ShopModel.Instance.UpdateShopData(val.ShopInfo);
	};

	private static ShopController? _Instance;

	public static ShopController Instance => _Instance;

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.CrossDay, (Action)OnCrossDay);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.CrossDay, (Action)OnCrossDay);
	}

	private void OnCrossDay()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.ContinueWith<bool>(SendShopInfoRequest(ShopModel.Instance.VersionId), (Action<bool>)((bool success) =>
		{
			if (success)
			{
				EventSystem.Instance.Emit(EEventName.ShopUpdate, ShopModel.Instance.OpenItemInfo?.ShopId);
			}
		}));
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)19519, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			ShopInfoNotify val = (ShopInfoNotify)msg;
			Log.Instance.Info((ELogModule)67, (ELogAuthor)19, "Receive ShopInfoNotify", default(ReadOnlySpan<(string, object)>));
			ShopModel.Instance.VersionId = val.VersionStr;
			ShopModel.Instance.UpdateShopListData((IEnumerable<ShopInfo>)val.ShopList);
		}));
		Net.Instance.Register((ENotifyMessageId)29568, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			ShopUnlockNotify val = (ShopUnlockNotify)msg;
			Log.Instance.Info((ELogModule)67, (ELogAuthor)19, "Receive ShopUnlockNotify", new ReadOnlySpan<(string, object)>(("unlockList", (object)val.UnlockList)));
			OnShopUnlockNotify(val);
		}));
		Net.Instance.Register((ENotifyMessageId)16552, OnShopInfoUpdateNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)19519);
		Net.Instance.UnRegister((ENotifyMessageId)29568);
		Net.Instance.UnRegister((ENotifyMessageId)16552);
	}

	public bool OpenShop(int shopId, string? uiCameraName = null, Action<bool, int>? finishCallback = null)
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		if (ShopModel.Instance.IsOpen(shopId))
		{
			if (!UiManager.Instance.IsViewShow(EUiViewName.ShopView))
			{
				ShopOpenParam param = new ShopOpenParam
				{
					ShopId = shopId,
					UiCameraName = uiCameraName
				};
				UiManager.Instance.OpenView(EUiViewName.ShopView, param, (bool success, int viewId) =>
				{
					finishCallback?.Invoke(success, viewId);
				});
				return true;
			}
		}
		else if (GlobalData.World != null)
		{
			ShopConfig instance = ShopConfig.Instance;
			ShopInfo value = ShopModel.Instance.GetShopConfig(shopId).Value;
			string shopName = instance.GetShopName(value.ShopName);
			if (shopName != null)
			{
				ScrollingTipsController.Instance.ShowTipsById("ShopNotOpenTip", shopName);
			}
		}
		return false;
	}

	public void SendShopBuyRequest(int shopId, int itemId, int moneyId, int count, Action? callback = null)
	{
		ShopBuyRequest val = ShopBuyRequest.Create();
		val.VersionStr = ShopModel.Instance.VersionId;
		val.ShopId = shopId;
		val.Id = itemId;
		val.MoneyId = moneyId;
		val.Num = count;
		val.InteractEntityId = ShopModel.Instance.CurrentInteractCreatureDataLongId.GetValueOrDefault();
		Net.Instance.Call((ERequestMessageId)20138, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			ShopBuyResponse val2 = (ShopBuyResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode == 0)
				{
					ShopModel.Instance.UpdateItemData(val2);
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer = default;
					buffer[0] = ("id", val2.Id);
					buffer[1] = ("buyCount", val2.BoughtCount);
					buffer[2] = ("response", val2);
					instance.Info((ELogModule)67, (ELogAuthor)28, "购买物品成功", (ReadOnlySpan<(string, object)>)buffer);
					EventSystem.Instance.Emit(EEventName.BoughtItem, shopId, itemId);
					if (callback != null)
					{
						callback();
					}
				}
				else
				{
					string textByErrorId = ErrorCodeConfig.Instance.GetTextByErrorId(val2.ErrorCode);
					ScrollingTipsController.Instance.ShowTipsByText(textByErrorId);
					EventSystem.Instance.Emit(EEventName.BoughtItem, 0, 0);
				}
			}
		}), 0);
	}

	[AsyncStateMachine(typeof(_003CSendShopInfoRequest_003Ed__7))]
	public UniTask<bool> SendShopInfoRequest(string version)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CSendShopInfoRequest_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.version = version;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSendShopInfoRequest_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CSendShopUpdateRequestAsync_003Ed__8))]
	public UniTask SendShopUpdateRequestAsync(int shopId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CSendShopUpdateRequestAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.shopId = shopId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSendShopUpdateRequestAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SendShopUpdateRequest(int shopId)
	{
		ShopUpdateRequest val = ShopUpdateRequest.Create();
		val.ShopId = shopId;
		Net.Instance.Call((ERequestMessageId)25672, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			ShopUpdateResponse val2 = (ShopUpdateResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode == 0)
				{
					ShopModel.Instance.UpdateShopData(val2.Info);
				}
				else
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 22625);
				}
			}
		}), 0);
	}

	public void OnShopUnlockNotify(ShopUnlockNotify notify)
	{
		foreach (UnlockInfo unlock in notify.UnlockList)
		{
			if (ShopModel.Instance.GetShopInfo(unlock.ShopId) != null)
			{
				ShopItemInfoNew shopItem = ShopModel.Instance.GetShopItem(unlock.ShopId, unlock.Id);
				if (shopItem != null)
				{
					shopItem.Lock = false;
					EventSystem.Instance.Emit(EEventName.OnGoodUnlock);
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("id", unlock.Id);
					buffer[1] = ("buyCount", unlock.ShopId);
					instance.Info((ELogModule)67, (ELogAuthor)28, "新商品解锁", (ReadOnlySpan<(string, object)>)buffer);
					EventSystem.Instance.Emit(EEventName.ShopUpdate, (int?)unlock.ShopId);
				}
			}
		}
	}

	public static ShopController GetOrCreateInstance()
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
		_Instance = new ShopController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ShopController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
