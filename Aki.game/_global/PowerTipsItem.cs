using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.PayShop;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class PowerTipsItem : UiPanelBase, IItemTipsUiProxy
{
	private enum EComponent
	{
		BgItem,
		TitleText,
		ShopItemPanel,
		DetailText,
		TimeText,
		BackBtn,
		WindowNameText,
		PowerDesc,
		BgDesc
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnCreateAsync_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PowerTipsItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Expected Obj, but got Unknown
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					PowerTipsItem powerTipsItem = _003C_003E4__this;
					UniTaskCompletionSource tcs = new UniTaskCompletionSource();
					LguiPrefabManager.Instance.LoadPrefabByResourceIdAsync("UiItem_ShopItem", null, (AActor? item, string _2, ELguiLoadResultType _3) =>
					{
						powerTipsItem.ShowItem = new PayShopItem();
						powerTipsItem.ShowItem.CreateThenShowByActor(item);
						tcs.TrySetResult();
					}, "js_undefined", (EResourceLoadPriority)100);
					UniTask task = tcs.Task;
					val = task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnCreateAsync_003Ed__19>(ref val, ref this);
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
	private struct _003CPlayCloseSequence_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PowerTipsItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PowerTipsItem powerTipsItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CustomPromise<bool> stopPromise = new CustomPromise<bool>();
					UniTask val = powerTipsItem.LevelSequencePlayer.PlaySequenceAsync("Close", stopPromise);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayCloseSequence_003Ed__18>(ref val2, ref this);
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

	private const int GAP = 1000;

	private PayShopItem? ShowItem;

	private TimerHandle? TimeHandle;

	private TipsOverPowerData? CurrentData;

	private PowerData? CurrentPowerData;

	private ItemConfig? CurrentDataItemConfig;

	private Action? BackBtnCallBack;

	private LevelSequencePlayer? LevelSequencePlayer;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText)),
			(4, typeof(UUIText)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUIText)),
			(7, typeof(UUIText)),
			(8, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (5, new Action(ClickBackBtn)) };
	}

	public void SetBackBackCallBack(Action callBack)
	{
		BackBtnCallBack = callBack;
	}

	private void ClickBackBtn()
	{
		BackBtnCallBack?.Invoke();
	}

	protected override void OnStart()
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(6), "Energy_Title");
		LguiUtil.Instance.SetLocalTextNew(GetText(7), "Energy_Text");
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		UUIItem item = GetItem(2);
		ShowItem.GetOriginalItem().SetUIParent(item, false);
		AddEventListener();
	}

	private void AddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnPowerChanged, (Action)OnPowerChanged);
	}

	private void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnPowerChanged, (Action)OnPowerChanged);
	}

	private void OnPowerChanged()
	{
		RefreshTitle();
		RefreshRecoveryText();
	}

	protected override void OnBeforeShow()
	{
		PlayStartSequence();
	}

	public void PlayStartSequence()
	{
		LevelSequencePlayer?.PlaySequencePurely("Start");
	}

	[AsyncStateMachine(typeof(_003CPlayCloseSequence_003Ed__18))]
	public UniTask PlayCloseSequence()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayCloseSequence_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayCloseSequence_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnCreateAsync_003Ed__19))]
	protected override UniTask OnCreateAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnCreateAsync_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnCreateAsync_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Refresh(ItemTipsData data)
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Expected Obj, but got Unknown
		CurrentData = data as TipsOverPowerData;
		CurrentDataItemConfig = InventoryConfig.Instance.GetItemConfigData(CurrentData.ConfigId);
		CurrentPowerData = PowerModel.Instance.GetPowerDataById(CurrentData.ConfigId);
		ShowItem.HideExchangePopViewElement();
		PayShopGoods data2 = ConvertToPayShopGoods(CurrentData);
		ShowItem.Refresh(data2, isSelected: false, 0);
		TimeHandle = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)((float _) =>
		{
			OnTimer();
		}), 1000f, 1f, (Stat)null, (string)null, true);
		RefreshView();
	}

	private void RefreshView()
	{
		RefreshTitle();
		RefreshDesc();
		RefreshBgDesc();
		RefreshRecoveryText();
	}

	private void RefreshRecoveryText()
	{
		switch (CurrentPowerData.GetPowerRecoveryMode())
		{
		case EPowerRecoveryMode.Full:
			LguiUtil.Instance.SetLocalTextNew(GetText(4), "PowerMax");
			break;
		case EPowerRecoveryMode.Stop:
			LguiUtil.Instance.SetLocalTextNew(GetText(4), "PowerStopRecovery");
			break;
		default:
			LguiUtil.Instance.SetLocalTextNew(GetText(4), "PowerNextRecovery", new _003C_003Ez__ReadOnlySingleElementList<object>(CurrentPowerData.GetNextTimerRecoverText()));
			break;
		}
	}

	private void RefreshTitle()
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(1), "Energy_Number", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
		{
			CurrentPowerData.GetCurrentPower(),
			CurrentPowerData.GetPowerLimit()
		}));
	}

	private void RefreshDesc()
	{
		string attributesDescription = CurrentDataItemConfig.AttributesDescription;
		GetText(3).ShowTextNew(attributesDescription);
	}

	private void RefreshBgDesc()
	{
		string bgDescription = CurrentDataItemConfig.BgDescription;
		if (bgDescription != null && bgDescription.Length > 0)
		{
			GetText(8).ShowTextNew(bgDescription);
		}
	}

	private void RefreshTime()
	{
		RefreshRecoveryText();
	}

	private void OnTimer()
	{
		RefreshTime();
	}

	protected override void OnBeforeDestroy()
	{
		RemoveEventListener();
		if (TimeHandle != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(TimeHandle);
			TimeHandle = null;
		}
	}

	public override void SetActive(bool visibility)
	{
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetUIActive(visibility);
		}
	}

	private PayShopGoods ConvertToPayShopGoods(TipsOverPowerData data)
	{
		PayShopGoodsData payShopGoodsData = new PayShopGoodsData();
		payShopGoodsData.PhraseFromTempData(data.ConfigId, 0);
		PayShopGoods payShopGoods = new PayShopGoods(PayShopDefine.EPayShopTabType.None);
		payShopGoods.SetGoodsData(payShopGoodsData);
		return payShopGoods;
	}
}
