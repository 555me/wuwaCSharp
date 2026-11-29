using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.ItemReward;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;

namespace CSharpScript.Game.Module.MingSu;

[Controller(0)]
public class MingSuController : UiControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSendDarkCoastDeliveryRequestAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Expected Obj, but got Unknown
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					DarkCoastInfoRequest val = DarkCoastInfoRequest.Create();
					val.DragonPoolId = 3;
					val2 = Net.Instance.CallAsync((ERequestMessageId)20529, (IMessage)(object)val, UiDefine.UI_REQUEST_TIMEOUT).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CSendDarkCoastDeliveryRequestAsync_003Ed__8>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				DarkCoastInfoResponse val3 = (DarkCoastInfoResponse)val2.GetResult();
				if (val3 == null)
				{
					result = false;
				}
				else if ((int)val3.ErrorCode == 0)
				{
					MingSuModel.Instance.RefreshDragonPoolDropItems(val3.DragonPoolConf);
					MingSuModel.Instance.RefreshDarkCoastGuardInfo(3, ToIntArray((ICollection<int>)val3.GuardIds), ToIntArray((ICollection<int>)val3.TreasureBoxDone));
					MingSuModel.Instance.RefreshDragonPoolLevelGains(3, val3.LevelGains);
					result = true;
				}
				else
				{
					result = false;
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

	private static MingSuController? _Instance;

	public static MingSuController Instance => _Instance;

	protected override bool OnInit()
	{
		return true;
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.OnAntiqueShopUpgradeSequenceFinished, (Action)OnAntiqueShopUpgradeSequenceFinished);
		EventSystem.Instance.Add(EEventName.OnAntiqueShopLevelMaxSequenceFinished, (Action)OnAntiqueShopLevelMaxSequenceFinished);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnAntiqueShopUpgradeSequenceFinished, (Action)OnAntiqueShopUpgradeSequenceFinished);
		EventSystem.Instance.Remove(EEventName.OnAntiqueShopLevelMaxSequenceFinished, (Action)OnAntiqueShopLevelMaxSequenceFinished);
	}

	private static void OnAntiqueShopUpgradeSequenceFinished()
	{
		Log.Instance.Info((ELogModule)60, (ELogAuthor)59, "[CollectionItemDisplay]当提交物品等级提升时,开始打开结算界面", new ReadOnlySpan<(string, object)>(("CurrentDragonPoolId", (object)MingSuModel.Instance.GetCurrentDragonPoolId())));
		switch (MingSuModel.Instance.GetCurrentDragonPoolId())
		{
		case 1:
			ItemRewardController.Instance.OpenCompositeRewardView(2006);
			break;
		case 4:
		case 5:
			ItemRewardController.Instance.OpenCompositeRewardView(2008);
			break;
		case 2:
			ItemRewardController.Instance.OpenCompositeRewardView(2007);
			break;
		case 6:
			ItemRewardController.Instance.OpenCompositeRewardView(2009);
			break;
		case 7:
			ItemRewardController.Instance.OpenCompositeRewardView(2010);
			break;
		case 8:
			ItemRewardController.Instance.OpenCompositeRewardView(2011);
			break;
		case 3:
			break;
		}
	}

	private static void OnAntiqueShopLevelMaxSequenceFinished()
	{
		Log.Instance.Info((ELogModule)60, (ELogAuthor)59, "[CollectionItemDisplay]当提交物品等级升至满级时,开始打开结算界面", new ReadOnlySpan<(string, object)>(("CurrentDragonPoolId", (object)MingSuModel.Instance.GetCurrentDragonPoolId())));
		switch (MingSuModel.Instance.GetCurrentDragonPoolId())
		{
		case 1:
			ItemRewardController.Instance.OpenCompositeRewardView(2006);
			break;
		case 4:
		case 5:
			ItemRewardController.Instance.OpenCompositeRewardView(2008);
			break;
		case 2:
			ItemRewardController.Instance.OpenCompositeRewardView(2007);
			break;
		case 6:
			ItemRewardController.Instance.OpenCompositeRewardView(2009);
			break;
		case 7:
			ItemRewardController.Instance.OpenCompositeRewardView(2010);
			break;
		case 8:
			ItemRewardController.Instance.OpenCompositeRewardView(2011);
			break;
		case 3:
			break;
		}
	}

	public static bool OpenView(int dragonPoolId, TOpenViewCallBack? finishCallback = null)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		Nullable dragonPoolConfigById = CollectItemConfig.Instance.GetDragonPoolConfigById(dragonPoolId);
		if (!dragonPoolConfigById.HasValue)
		{
			return false;
		}
		MingSuModel mingSuModel = MingSuModel.Instance;
		mingSuModel.SetCurrentDragonPoolId(dragonPoolId);
		MingSuModel mingSuModel2 = mingSuModel;
		DragonPool value = dragonPoolConfigById.Value;
		mingSuModel2.SetCollectItemConfigId(value.CoreId);
		if (dragonPoolId == 3)
		{
			SendOpenDarkCoastDeliveryRequest(dragonPoolId, () =>
			{
				UiManager.Instance.OpenView(EUiViewName.DarkCoastDeliveryMainView, mingSuModel.GetDragonPoolInstanceById(dragonPoolId), finishCallback);
			});
		}
		else
		{
			SendOpenDragonPoolRequest(dragonPoolId, () =>
			{
				switch (dragonPoolId)
				{
				case 1:
					UiManager.Instance.OpenView(EUiViewName.MingSuView, null, finishCallback);
					break;
				case 2:
					UiManager.Instance.OpenView(EUiViewName.CollectItemView, null, finishCallback);
					break;
				case 4:
					UiManager.Instance.OpenView(EUiViewName.PupuVillageItemView, null, finishCallback);
					break;
				case 5:
					UiManager.Instance.OpenView(EUiViewName.PupuVillageItemViewQIQIU, null, finishCallback);
					break;
				case 6:
					UiManager.Instance.OpenView(EUiViewName.LaHaiLuoCollectView, null, finishCallback);
					break;
				case 7:
					UiManager.Instance.OpenView(EUiViewName.RiLingCollectView, null, finishCallback);
					break;
				case 8:
					UiManager.Instance.OpenView(EUiViewName.MengZhouCollectView, null, finishCallback);
					break;
				case 3:
					break;
				}
			});
		}
		return true;
	}

	public static void SendOpenDragonPoolRequest(int dragonPoolId, Action? onResponse = null)
	{
		DragonPoolConfRequest val = DragonPoolConfRequest.Create();
		val.DragonPoolId = dragonPoolId;
		Net.Instance.Call((ERequestMessageId)16391, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			DragonPoolConfResponse val2 = (DragonPoolConfResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode == 0)
				{
					MingSuModel.Instance.RefreshDragonPoolDropItems(val2.DragonPoolConf);
					onResponse?.Invoke();
				}
				else
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 16770);
				}
			}
		}), 0);
	}

	public static void SendOpenDarkCoastDeliveryRequest(int dragonPoolId, Action? onResponse = null)
	{
		DarkCoastInfoRequest val = DarkCoastInfoRequest.Create();
		val.DragonPoolId = dragonPoolId;
		Net.Instance.Call((ERequestMessageId)20529, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			DarkCoastInfoResponse val2 = (DarkCoastInfoResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode == 0)
				{
					MingSuModel.Instance.RefreshDragonPoolDropItems(val2.DragonPoolConf);
					MingSuModel.Instance.RefreshDarkCoastGuardInfo(dragonPoolId, ToIntArray((ICollection<int>)val2.GuardIds), ToIntArray((ICollection<int>)val2.TreasureBoxDone));
					MingSuModel.Instance.RefreshDragonPoolLevelGains(dragonPoolId, val2.LevelGains);
					onResponse?.Invoke();
				}
				else
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 21349);
				}
			}
		}), 0);
	}

	[AsyncStateMachine(typeof(_003CSendDarkCoastDeliveryRequestAsync_003Ed__8))]
	public static UniTask<bool> SendDarkCoastDeliveryRequestAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CSendDarkCoastDeliveryRequestAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSendDarkCoastDeliveryRequestAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public static void SendHandInMingSuRequest(int dragonPoolId)
	{
		Log.Instance.Info((ELogModule)60, (ELogAuthor)59, "HandInMingSuRequest", new ReadOnlySpan<(string, object)>(("dragonPoolId", (object)dragonPoolId)));
		HandInMingSuRequest val = HandInMingSuRequest.Create();
		val.DragonPoolId = dragonPoolId;
		val.InteractEntityId = MingSuModel.Instance.CurrentInteractCreatureDataLongId.Value;
		Net.Instance.Call((ERequestMessageId)15590, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0228: Unknown result type (might be due to invalid IL or missing references)
			HandInMingSuResponse val2 = (HandInMingSuResponse)msg;
			if (val2 != null)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer = default;
				buffer[0] = ("dragonPoolId", dragonPoolId);
				buffer[1] = ("提交数量", val2.InjectedCoreItemCount);
				buffer[2] = ("提交后的等级", val2.Level);
				buffer[3] = ("提交后已领取的等级", val2.LevelGains);
				instance.Info((ELogModule)60, (ELogAuthor)59, "[CollectionItemDisplay]HandInMingSuResponse", (ReadOnlySpan<(string, object)>)buffer);
				if ((int)val2.ErrorCode == 0)
				{
					MingSuInstance dragonPoolInstanceById = MingSuModel.Instance.GetDragonPoolInstanceById(val2.DragonPoolId);
					if (dragonPoolInstanceById != null)
					{
						int level = val2.Level;
						int dragonPoolLevel = dragonPoolInstanceById.GetDragonPoolLevel();
						int dragonPoolMaxLevel = dragonPoolInstanceById.GetDragonPoolMaxLevel();
						Log instance2 = Log.Instance;
						_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
						buffer2[0] = ("dragonPoolId", dragonPoolId);
						buffer2[1] = ("currentLevel", dragonPoolLevel);
						buffer2[2] = ("newLevel", level);
						buffer2[3] = ("maxLevel", dragonPoolMaxLevel);
						instance2.Info((ELogModule)60, (ELogAuthor)59, "[CollectionItemDisplay]广播等级提升事件", (ReadOnlySpan<(string, object)>)buffer2);
						if (level >= dragonPoolMaxLevel)
						{
							EventSystem.Instance.Emit(EEventName.OnSubmitItemLevelMax);
						}
						else if (dragonPoolLevel < level)
						{
							EventSystem.Instance.Emit(EEventName.OnSubmitItemLevelUp);
						}
						else
						{
							EventSystem.Instance.Emit(EEventName.OnSubmitItemSuccess);
						}
					}
					MingSuModel.Instance.RefreshDragonPoolActiveStatus(val2.DragonPoolId, val2.LevelGains);
					MingSuModel.Instance.RefreshDragonPoolLevel(val2.DragonPoolId, val2.Level);
					MingSuModel.Instance.RefreshDragonPoolHadCoreCount(val2.DragonPoolId, val2.InjectedCoreItemCount);
					EventSystem.Instance.Emit(EEventName.UpdateDragonPoolView);
				}
				else
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 29624);
					ItemRewardController.Instance.Close();
				}
			}
		}), 0);
	}

	public static void SendMingSuHandRewardRequest(int dragonPoolId)
	{
		MingSuHandRewardRequest val = MingSuHandRewardRequest.Create();
		val.DragonPoolId = dragonPoolId;
		val.InteractEntityId = MingSuModel.Instance.CurrentInteractCreatureDataLongId.Value;
		Net.Instance.Call((ERequestMessageId)24571, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			MingSuHandRewardResponse val2 = (MingSuHandRewardResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode == 0)
				{
					MingSuModel.Instance.RefreshDragonPoolLevelGains(dragonPoolId, val2.LevelGains);
					IActivityRewardViewData activityRewardViewData = (MingSuModel.Instance.GetDragonPoolInstanceById(dragonPoolId) as DarkCoastDeliveryData).GetActivityRewardViewData();
					EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRewardPopUpView, activityRewardViewData);
				}
				else
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 23523);
				}
			}
		}), 0);
	}

	private static int[] ToIntArray(ICollection<int> source)
	{
		int[] array = new int[source.Count];
		source.CopyTo(array, 0);
		return array;
	}

	public static MingSuController GetOrCreateInstance()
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
		_Instance = new MingSuController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MingSuController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
