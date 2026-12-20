using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Interaction;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.MingSu.View;

public class DarkCoastDeliveryMainView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private static class EComponent
	{
		public const int LevelTexture = 0;

		public const int GrayLine1 = 1;

		public const int LightLine1 = 2;

		public const int GrayLine2 = 3;

		public const int LightLine2 = 4;

		public const int GrayLine3 = 5;

		public const int LightLine3 = 6;

		public const int GrayLine4 = 7;

		public const int LightLine4 = 8;

		public const int GrayLine5 = 9;

		public const int LightLine5 = 10;

		public const int GrayLine6 = 11;

		public const int LightLine6 = 12;

		public const int DarkCoastDeliveryItem1 = 13;

		public const int DarkCoastDeliveryItem2 = 14;

		public const int DarkCoastDeliveryItem3 = 15;

		public const int DarkCoastDeliveryItem4 = 16;

		public const int DarkCoastDeliveryItem5 = 17;

		public const int TipPanelItem = 18;

		public const int RewardBtn = 19;

		public const int RewardProgressText = 20;

		public const int OwnCountText = 21;

		public const int SubmitBtn = 22;

		public const int CaptionItem = 23;

		public const int SubmitIconBtn = 24;

		public const int LevelUpRedDot = 25;

		public const int RewardRedDot = 26;

		public const int SubmitRootItem = 27;

		public const int SubmitDoneItem = 28;

		public const int SubLevelTexture = 29;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitLevelItem_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DarkCoastDeliveryLevelItem levelItem;

		public UUIItem item;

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
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = levelItem.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitLevelItem_003Ed__20>(ref val2, ref this);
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
	private struct _003CInitLevelItemList_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DarkCoastDeliveryMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DarkCoastDeliveryMainView darkCoastDeliveryMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<DarkCoastDeliveryLevelData> levelDataList = darkCoastDeliveryMainView.Data.GetLevelDataList();
					int num2 = Math.Min(levelDataList.Count, 5);
					List<UniTask> list = new List<UniTask>();
					for (int i = 0; i < num2; i++)
					{
						DarkCoastDeliveryLevelItem darkCoastDeliveryLevelItem = new DarkCoastDeliveryLevelItem(levelDataList[i]);
						darkCoastDeliveryLevelItem.SetClickToggleCallback(darkCoastDeliveryMainView.OnClickLevelItem);
						darkCoastDeliveryMainView.LevelItemList.Add(darkCoastDeliveryLevelItem);
						UUIItem item = darkCoastDeliveryMainView.GetItem(i + 13);
						list.Add(darkCoastDeliveryMainView.InitLevelItem(darkCoastDeliveryLevelItem, item));
						if (i == 0 || levelDataList[i].GetIsUnLock())
						{
							darkCoastDeliveryMainView.CurSelectLevelData = levelDataList[i];
							darkCoastDeliveryMainView.CurSelectLevelItem = darkCoastDeliveryLevelItem;
						}
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitLevelItemList_003Ed__19>(ref val2, ref this);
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
				darkCoastDeliveryMainView.CurSelectLevelItem?.SetSelect(state: true);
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
	private struct _003COnBeforeStartAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DarkCoastDeliveryMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DarkCoastDeliveryMainView darkCoastDeliveryMainView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c4;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_018c;
				}
				darkCoastDeliveryMainView.Data = darkCoastDeliveryMainView.OpenParam as DarkCoastDeliveryData;
				UniTask val2;
				if (darkCoastDeliveryMainView.Data != null)
				{
					darkCoastDeliveryMainView.PreLevel = darkCoastDeliveryMainView.Data.GetDragonPoolLevel();
					darkCoastDeliveryMainView.InitLineItemList();
					val2 = darkCoastDeliveryMainView.InitLevelItemList();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__17>(ref val, ref this);
						return;
					}
					goto IL_00c4;
				}
				Log.Instance.Error((ELogModule)60, (ELogAuthor)59, "DarkCoastDeliveryMainView无效输入！", default(ReadOnlySpan<(string, object)>));
				goto end_IL_000e;
				IL_018c:
				val.GetResult();
				goto end_IL_000e;
				IL_00c4:
				val.GetResult();
				darkCoastDeliveryMainView.CaptionItem = new PopupCaptionItem(darkCoastDeliveryMainView.GetItem(23));
				darkCoastDeliveryMainView.CaptionItem.SetCloseCallBack(darkCoastDeliveryMainView.OnClickCloseBtn);
				darkCoastDeliveryMainView.CaptionItem.SetHelpCallBack(darkCoastDeliveryMainView.OnClickHelpBtn);
				darkCoastDeliveryMainView.CaptionItem.SetHelpBtnActive(state: true);
				darkCoastDeliveryMainView.TipPanel = new DarkCoastDeliveryTipPanel();
				val2 = darkCoastDeliveryMainView.TipPanel.CreateThenShowByActorAsync(((UActorComponent)darkCoastDeliveryMainView.GetItem(18)).GetOwner());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__17>(ref val, ref this);
					return;
				}
				goto IL_018c;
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

	private const int LINE_START_INDEX = 1;

	private const int LINE_COUNT = 6;

	private const int ITEM_START_INDEX = 13;

	private const int ITEM_COUNT = 5;

	private const int LEVEL_ITEM_SHOW_DELAY = 300;

	private DarkCoastDeliveryData? Data;

	private DarkCoastDeliveryLevelData? CurSelectLevelData;

	private DarkCoastDeliveryLevelItem? CurSelectLevelItem;

	private List<UUIItem> GrayLineItemList = new List<UUIItem>();

	private List<UUIItem> LightLineItemList = new List<UUIItem>();

	private readonly List<DarkCoastDeliveryLevelItem> LevelItemList = new List<DarkCoastDeliveryLevelItem>();

	private PopupCaptionItem? CaptionItem;

	private DarkCoastDeliveryTipPanel? TipPanel;

	private int PreLevel;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(11, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(10, typeof(UUIItem)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIItem)),
			(14, typeof(UUIItem)),
			(15, typeof(UUIItem)),
			(16, typeof(UUIItem)),
			(17, typeof(UUIItem)),
			(18, typeof(UUIItem)),
			(19, typeof(UUIButtonComponent)),
			(20, typeof(UUIText)),
			(21, typeof(UUIText)),
			(22, typeof(UUIButtonComponent)),
			(23, typeof(UUIItem)),
			(24, typeof(UUIButtonComponent)),
			(25, typeof(UUIItem)),
			(26, typeof(UUIItem)),
			(27, typeof(UUIItem)),
			(28, typeof(UUIItem)),
			(29, typeof(UUITexture))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(19, new Action(OnClickRewardBtn)),
			(22, new Action(OnClickSubmitBtn)),
			(24, new Action(OnClickSubmitIconBtn))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__17))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitLineItemList()
	{
		GrayLineItemList = new List<UUIItem>();
		LightLineItemList = new List<UUIItem>();
		for (int i = 1; i < 13; i++)
		{
			if (i % 2 != 0)
			{
				GrayLineItemList.Add(GetItem(i));
			}
			else
			{
				LightLineItemList.Add(GetItem(i));
			}
		}
	}

	[AsyncStateMachine(typeof(_003CInitLevelItemList_003Ed__19))]
	private UniTask InitLevelItemList()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitLevelItemList_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitLevelItemList_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitLevelItem_003Ed__20))]
	private UniTask InitLevelItem(DarkCoastDeliveryLevelItem levelItem, UUIItem item)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitLevelItem_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.levelItem = levelItem;
		obj.item = item;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitLevelItem_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		MingSuModel.Instance.CurrentInteractCreatureDataLongId = InteractionModel.Instance.InteractCreatureDataLongId;
		RefreshUi();
		RefreshLineItemList();
		if (CurSelectLevelData != null)
		{
			TipPanel.RefreshUi(CurSelectLevelData);
		}
		RefreshLevelUpItemList();
	}

	private void RefreshUi()
	{
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		string curLevelTexturePath = Data.GetCurLevelTexturePath();
		SetTextureShowUntilLoaded(curLevelTexturePath, GetTexture(0));
		SetTextureShowUntilLoaded(curLevelTexturePath, GetTexture(29));
		int targetDragonPoolLevelById = MingSuModel.Instance.GetTargetDragonPoolLevelById(Data.DragonPoolId);
		int targetDragonPoolMaxLevelById = MingSuModel.Instance.GetTargetDragonPoolMaxLevelById(Data.DragonPoolId);
		if (targetDragonPoolLevelById >= targetDragonPoolMaxLevelById)
		{
			int targetDragonPoolLevelNeedCoreById = MingSuModel.Instance.GetTargetDragonPoolLevelNeedCoreById(Data.DragonPoolId, targetDragonPoolLevelById - 1);
			GetText(20).SetText(targetDragonPoolLevelNeedCoreById + "/" + targetDragonPoolLevelNeedCoreById, true);
			GetItem(27).SetUIActive(false);
			GetItem(28).SetUIActive(true);
		}
		else
		{
			int targetDragonPoolCoreCountById = MingSuModel.Instance.GetTargetDragonPoolCoreCountById(Data.DragonPoolId);
			int targetDragonPoolLevelNeedCoreById2 = MingSuModel.Instance.GetTargetDragonPoolLevelNeedCoreById(Data.DragonPoolId, targetDragonPoolLevelById);
			GetText(20).SetText(targetDragonPoolCoreCountById + "/" + targetDragonPoolLevelNeedCoreById2, true);
			GetItem(27).SetUIActive(true);
			GetItem(28).SetUIActive(false);
		}
		int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(Data.GetCoreId());
		UUIText text = GetText(21);
		text.SetText(itemCountByConfigId.ToString(), true);
		bool num = itemCountByConfigId <= 0 && targetDragonPoolLevelById < targetDragonPoolMaxLevelById;
		Nullable val = ((UUIItem)text).changeColor;
		((UUIItem)text).SetChangeColor(num, ref val);
		bool uIActive = MingSuModel.Instance.CheckUp(Data.DragonPoolId);
		GetItem(25).SetUIActive(uIActive);
		bool rewardRedDotState = Data.GetRewardRedDotState();
		UUIItem? item = GetItem(26);
		if (item != null)
		{
			item.SetUIActive(rewardRedDotState);
		}
	}

	private void RefreshLevelUpItemList()
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Expected Obj, but got Unknown
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected Obj, but got Unknown
		int dragonPoolLevel = Data.GetDragonPoolLevel();
		if (PreLevel >= dragonPoolLevel)
		{
			return;
		}
		int level = PreLevel + 1;
		int num = dragonPoolLevel - level + 1;
		if (num <= 0)
		{
			return;
		}
		if (num == 1)
		{
			TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				RefreshLevelItem(level);
			}), 300f, (Stat)null, (string)null, true, 1f);
		}
		else
		{
			TimerSystem.Instance.Loop((TTimerAction)((float _) =>
			{
				RefreshLevelItem(level);
				level++;
			}), 300f, num, 1f, (Stat)null, (string)null, true);
		}
		PreLevel = dragonPoolLevel;
	}

	private void RefreshLevelItem(int level)
	{
		DarkCoastDeliveryLevelItem selectItemByLevel = GetSelectItemByLevel(level);
		if (selectItemByLevel != null)
		{
			selectItemByLevel.RefreshUi();
			selectItemByLevel.PlaySequence(skipToLastFrame: false);
		}
	}

	private DarkCoastDeliveryLevelItem? GetSelectItemByLevel(int level)
	{
		for (int i = 0; i < LevelItemList.Count; i++)
		{
			DarkCoastDeliveryLevelItem darkCoastDeliveryLevelItem = LevelItemList[i];
			if (darkCoastDeliveryLevelItem.LevelData.Id == level)
			{
				return darkCoastDeliveryLevelItem;
			}
		}
		return null;
	}

	private void RefreshLineItemList()
	{
		int dragonPoolLevel = Data.GetDragonPoolLevel();
		for (int i = 0; i < LightLineItemList.Count; i++)
		{
			LightLineItemList[i].SetUIActive(dragonPoolLevel >= i);
			GrayLineItemList[i].SetUIActive(dragonPoolLevel < i);
		}
	}

	private void SelectLevelItem(DarkCoastDeliveryLevelData data, DarkCoastDeliveryLevelItem item)
	{
		if (CurSelectLevelData != data)
		{
			if (CurSelectLevelItem != null)
			{
				CurSelectLevelItem.SetSelect(state: false);
			}
			CurSelectLevelData = data;
			CurSelectLevelItem = item;
			CurSelectLevelItem.SetSelect(state: true);
			TipPanel.RefreshUi(data);
			TipPanel.SetUiActive(visibility: true);
			UiViewSequence.StopPrevSequence(needEvent: false);
			UiViewSequence.PlaySequence("Switch");
		}
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.UpdateDragonPoolView, (Action)OnRefreshDragonPoolData);
		EventSystem.Instance.Add<IActivityRewardViewData>(EEventName.RefreshCommonActivityRewardPopUpView, OnRefreshReward);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.UpdateDragonPoolView, (Action)OnRefreshDragonPoolData);
		EventSystem.Instance.Remove(EEventName.RefreshCommonActivityRewardPopUpView, (Delegate)new Action<IActivityRewardViewData>(OnRefreshReward));
	}

	private void OnClickCloseBtn()
	{
		CloseMe();
	}

	private void OnClickHelpBtn()
	{
		HelpController.Instance.OpenHelpById(113);
	}

	private void OnClickLevelItem(DarkCoastDeliveryLevelData data, DarkCoastDeliveryLevelItem item)
	{
		SelectLevelItem(data, item);
	}

	private void OnClickRewardBtn()
	{
		IActivityRewardViewData activityRewardViewData = Data.GetActivityRewardViewData();
		UiManager.Instance.OpenView(EUiViewName.ActivityRewardPopUpView, activityRewardViewData, (bool success, int viewId) =>
		{
			if (success)
			{
				AddChildViewById(viewId);
			}
		});
	}

	private void OnClickSubmitBtn()
	{
		if (InventoryModel.Instance.GetItemCountByConfigId(Data.GetCoreId()) <= 0)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("DarkCoastDelivery_Item_0");
			return;
		}
		PreLevel = Data.GetDragonPoolLevel();
		MingSuController.SendHandInMingSuRequest(Data.DragonPoolId);
	}

	private void OnClickSubmitIconBtn()
	{
		ItemController.Instance.OpenItemTipsByItemId(Data.GetCoreId());
	}

	private void OnRefreshDragonPoolData()
	{
		int curLevel = Data.GetDragonPoolLevel();
		if (curLevel > PreLevel)
		{
			DarkCoastDeliveryLevelUpViewData param = new DarkCoastDeliveryLevelUpViewData(PreLevel, curLevel);
			UiManager.Instance.OpenView(EUiViewName.DarkCoastDeliveryLevelUpView, param, (bool _, int __) =>
			{
				DarkCoastDeliveryLevelItem selectItemByLevel = GetSelectItemByLevel(curLevel);
				if (selectItemByLevel != null)
				{
					SelectLevelItem(selectItemByLevel.LevelData, selectItemByLevel);
				}
			});
		}
		else
		{
			UiViewSequence.PlaySequence("Sweep");
			RefreshUi();
		}
	}

	private void OnRefreshReward(IActivityRewardViewData data)
	{
		RefreshUi();
	}
}
