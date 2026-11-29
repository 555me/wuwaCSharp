using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ItemGridConsumeComponent : UiPanelBase
{
	private enum EComponent
	{
		AddMaterialText,
		PanelButton,
		DropDownItem,
		AutoButton,
		LoopItem,
		ScrollView,
		CostRootItem,
		ConsumeTexture,
		ConsumeText,
		ConditionText,
		MaterialRootItem,
		StrengthItem,
		MaxItem,
		LockItem,
		TopButtons,
		AutoButtonText,
		LockText,
		LockTipButton,
		SettingButton,
		SettingButtonRedDotItem,
		MaxItemText
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ItemGridConsumeComponent _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ItemGridConsumeComponent itemGridConsumeComponent = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = itemGridConsumeComponent.CreateByActorAsync(((UActorComponent)itemGridConsumeComponent.SourceItem).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__19>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ItemGridConsumeComponent _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ItemGridConsumeComponent itemGridConsumeComponent = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					itemGridConsumeComponent.CommonDropDown = new CommonDropDown<TableTextArgNew, QualityInfo>(itemGridConsumeComponent.GetItem(2), itemGridConsumeComponent.CreateDropDownItem, itemGridConsumeComponent.CreateTitleItem);
					UniTask val = itemGridConsumeComponent.CommonDropDown.Init();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__23>(ref val2, ref this);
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

	protected ButtonItem? StrengthItem;

	protected GenericScrollViewNew<ConsumeMediumItemGrid, TCommonMultipleConsumeData>? ScrollView;

	protected List<TCommonMultipleConsumeData> ConsumeList = new List<TCommonMultipleConsumeData>();

	private int CurrentDropDownSelectIndex = 3;

	protected int MaxCount;

	protected bool EnoughMoney = true;

	protected int CurrentCostCount;

	protected string SelectTextId = "AutoSelect";

	protected ERedDotName? SettingRedDotName;

	private CommonDropDown<TableTextArgNew, QualityInfo>? CommonDropDown;

	private Action<int>? DropDownCall;

	private EItemGridConsumeLocalDropDown? CurrentDropDownKey;

	private readonly UUIItem? SourceItem;

	private Action? SettingBtnClickCallBack;

	protected CommonMultipleConsumeFunction ConsumeFunction;

	public EUiViewName? BelongView;

	public bool NeedSettingComponent;

	public ItemGridConsumeComponent(UUIItem uiItem, CommonMultipleConsumeFunction consumeFunction, EUiViewName? belongView = null, bool needSettingComponent = false)
	{
		SourceItem = uiItem;
		ConsumeFunction = consumeFunction;
		BelongView = belongView;
		NeedSettingComponent = needSettingComponent;
	}

	[AsyncStateMachine(typeof(_003CInit_003Ed__19))]
	public UniTask Init()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(7, typeof(UUITexture)),
			(1, typeof(UUIItem)),
			(8, typeof(UUIText)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIScrollViewWithScrollbarComponent)),
			(3, typeof(UUIButtonComponent)),
			(0, typeof(UUIText)),
			(2, typeof(UUIItem)),
			(9, typeof(UUIText)),
			(6, typeof(UUIItem)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIItem)),
			(15, typeof(UUIText)),
			(20, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (3, new Action(AutoClick)) };
		if (NeedSettingComponent)
		{
			ComponentRegisterInfos.Add((18, typeof(UUIButtonComponent)));
			ComponentRegisterInfos.Add((19, typeof(UUIItem)));
			BtnBindInfo.Add((18, new Action(OnSettingBtnClick)));
		}
	}

	private OneTextDropDownItem CreateDropDownItem(UUIItem uiItem, QualityInfo data)
	{
		return new OneTextDropDownItem(uiItem);
	}

	private OneTextTitleItem CreateTitleItem(UUIItem uiItem)
	{
		return new OneTextTitleItem(uiItem);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__23))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void InitFilter(EItemGridConsumeLocalDropDown dropDownKey, Action<int> onSelectCall)
	{
		DropDownCall = onSelectCall;
		CurrentDropDownKey = dropDownKey;
		if ((LocalStorage.GetPlayer<Dictionary<int, int>>(ELocalStoragePlayerKey.ItemGridDropDown) ?? new Dictionary<int, int>()).TryGetValue((int)dropDownKey, out var value))
		{
			CurrentDropDownSelectIndex = value;
		}
		IReadOnlyList<QualityInfo> configList = ConfigQualityInfoAll.GetConfigList(true);
		CommonDropDown.SetOnSelectCall(OnDropDownSelectCall);
		CommonDropDown.SetShowType(ECommonDropDownShowType.Up);
		CommonDropDown.InitScroll(configList, GetDropDownTextId, CurrentDropDownSelectIndex);
		DropDownCall(CurrentDropDownSelectIndex);
		GetItem(2).SetUIActive(true);
	}

	private TableTextArgNew GetDropDownTextId(QualityInfo data)
	{
		return new TableTextArgNew(data.ConsumeFilterText);
	}

	public bool HasSelect()
	{
		return GetSelectedGridCount() > 0;
	}

	public int GetSelectedGridCount()
	{
		int num = 0;
		if (ConsumeList == null || ConsumeList.Count == 0)
		{
			return num;
		}
		using (List<TCommonMultipleConsumeData>.Enumerator enumerator = ConsumeList.GetEnumerator())
		{
			while (enumerator.MoveNext() && enumerator.Current.ItemData.ItemId != 0)
			{
				num++;
			}
		}
		return num;
	}

	private void RefreshAutoSelectText()
	{
		if (HasSelect())
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(15), "DeleteSelect");
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(15), SelectTextId);
		}
	}

	public void UpdateAutoSelectTextByTextId(string textId)
	{
		SelectTextId = textId;
		RefreshAutoSelectText();
	}

	private void AutoClick()
	{
		if (!HasSelect())
		{
			if (ConsumeFunction.AutoFunction != null)
			{
				ConsumeFunction.AutoFunction(CurrentDropDownSelectIndex);
			}
		}
		else
		{
			ConsumeFunction.DeleteSelectFunction?.Invoke();
		}
	}

	private void OnSettingBtnClick()
	{
		SettingBtnClickCallBack?.Invoke();
	}

	protected override void OnStart()
	{
		StrengthItem = new ButtonItem(GetItem(11));
		StrengthItem.SetFunction((int dataId) =>
		{
			ConsumeFunction.StrengthFunction?.Invoke(dataId);
		});
		UUIScrollViewWithScrollbarComponent scrollViewWithScrollbar = GetScrollViewWithScrollbar(5);
		ScrollView = new GenericScrollViewNew<ConsumeMediumItemGrid, TCommonMultipleConsumeData>(scrollViewWithScrollbar, InitItem);
		GetItem(2).SetUIActive(false);
		MaxCount = WeaponConfig.Instance.GetMaterialItemMaxCount();
		SetSettingButtonVisible(bVisible: false);
	}

	private void OnDropDownSelectCall(int index, QualityInfo data)
	{
		CurrentDropDownSelectIndex = index;
		Dictionary<int, int> dictionary = LocalStorage.GetPlayer<Dictionary<int, int>>(ELocalStoragePlayerKey.ItemGridDropDown) ?? new Dictionary<int, int>();
		dictionary[(int)CurrentDropDownKey.Value] = index;
		LocalStorage.SetPlayer(ELocalStoragePlayerKey.ItemGridDropDown, dictionary);
		DropDownCall?.Invoke(index);
	}

	public int GetCurrentDropDownSelectIndex()
	{
		return CurrentDropDownSelectIndex;
	}

	private ConsumeMediumItemGrid InitItem()
	{
		ConsumeMediumItemGrid consumeMediumItemGrid = new ConsumeMediumItemGrid();
		BindItemEvents(consumeMediumItemGrid);
		return consumeMediumItemGrid;
	}

	private void BindItemEvents(ConsumeMediumItemGrid propItem)
	{
		propItem.BindReduceLongPress((bool isShortPress, MediumItemGrid mediumItemGrid, object data) =>
		{
			if (data != null)
			{
				TCommonMultipleConsumeData tCommonMultipleConsumeData = (TCommonMultipleConsumeData)data;
				ConsumeFunction.ReduceItemFunction?.Invoke(tCommonMultipleConsumeData.ItemData.IncId, tCommonMultipleConsumeData.ItemData.ItemId);
			}
		});
		propItem.BindOnExtendToggleClicked((MediumItemGridExtendCallback callbackParameter) =>
		{
			TCommonMultipleConsumeData tCommonMultipleConsumeData = (TCommonMultipleConsumeData)callbackParameter.Data;
			ConsumeFunction.MaterialItemFunction?.Invoke(tCommonMultipleConsumeData.ItemData.IncId, tCommonMultipleConsumeData.ItemData.ItemId);
		});
		propItem.BindEmptySlotButtonCallback((MediumItemGridButtonCallback callbackParameter) =>
		{
			ConsumeFunction.ItemClickFunction?.Invoke();
		});
		propItem.BindOnCanExecuteChange((object? _1, bool _2, EToggleState _3) => false);
	}

	protected override void OnBeforeDestroy()
	{
		if (StrengthItem != null)
		{
			StrengthItem.Destroy();
			StrengthItem = null;
		}
		CommonDropDown?.Destroy();
		if (SettingRedDotName.HasValue)
		{
			RedDotController.Instance.UnBindGivenUi(SettingRedDotName.Value, GetItem(19));
		}
	}

	public void UpdateComponent(int moneyId, int costCount, List<TCommonMultipleConsumeData> consumeList)
	{
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		ConsumeList = consumeList;
		ScrollView.RefreshByData(ConsumeList);
		int selectedGridCount = GetSelectedGridCount();
		LguiUtil.Instance.SetLocalText(GetText(0), "WeaponMaterialLengthText", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { selectedGridCount, MaxCount }));
		UUIText text = GetText(8);
		int playerMoney = PlayerInfoModel.Instance.GetPlayerMoney(moneyId);
		CurrentCostCount = costCount;
		text.SetText(costCount.ToString(), true);
		EnoughMoney = playerMoney >= costCount;
		bool flag = playerMoney < costCount;
		Nullable val = ((UUIItem)text).changeColor;
		((UUIItem)text).SetChangeColor(flag, ref val);
		RefreshAutoSelectText();
	}

	public void SetMaxState(bool inMax)
	{
		SetCostRootItemState(!inMax);
		SetStrengthItemEnable(!inMax);
		SetMaxItemEnable(inMax);
		SetMaterialRootItemEnable(!inMax);
	}

	public void SetCostRootItemState(bool state)
	{
		GetItem(6).SetUIActive(state);
	}

	public void SetStrengthItemText(string text)
	{
		StrengthItem.SetLocalTextNew(text);
	}

	public void SetStrengthItemEnable(bool state)
	{
		StrengthItem.SetEnableClick(state);
		StrengthItem.SetActive(state);
	}

	public void SetMaxItemEnable(bool state)
	{
		GetItem(12).SetUIActive(state);
	}

	public void SetMaterialRootItemEnable(bool state)
	{
		GetItem(10).SetUIActive(state);
	}

	public void SetConsumeListEnable(bool state)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(5);
		if (scrollViewWithScrollbar != null)
		{
			((ULGUIBehaviour)scrollViewWithScrollbar).RootUIComp.Get().SetUIActive(state);
		}
	}

	public bool GetEnoughMoney()
	{
		return EnoughMoney;
	}

	public void SetMaxCount(int count)
	{
		MaxCount = count;
	}

	public int GetMaxCount()
	{
		return MaxCount;
	}

	public void RefreshConditionText(string str)
	{
		GetText(9).ShowTextNew(str);
	}

	public void SetConsumeTexture(int itemId)
	{
		SetItemIcon(GetTexture(7), itemId);
	}

	public void SetSettingButtonVisible(bool bVisible)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if (NeedSettingComponent)
		{
			UUIButtonComponent? button = GetButton(18);
			if (button != null)
			{
				((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(bVisible);
			}
		}
	}

	public void SetSettingButtonClickCallBack(Action callBack)
	{
		SettingBtnClickCallBack = callBack;
	}

	public void BindSettingButtonRedDot(ERedDotName name)
	{
		if (NeedSettingComponent)
		{
			SettingRedDotName = name;
			RedDotController.Instance.BindRedDot(name, GetItem(19));
		}
	}

	public void SetMaxItemText(string text)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(20), text);
	}

	public int GetCurrentCostCount()
	{
		return CurrentCostCount;
	}
}
