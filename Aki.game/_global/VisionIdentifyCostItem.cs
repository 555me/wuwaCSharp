using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Common.NumberSelect;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

internal class VisionIdentifyCostItem : UiPanelBase
{
	private enum EVisionIdentifyCostItemEnum
	{
		TitleText,
		MoneyItem,
		ConsumeItemParent,
		GreenItem,
		RedItem,
		RedText,
		GreenText,
		IdentifyTitleItem,
		NumSelectComponent,
		ConsumeTexture,
		ConsumeText,
		ConfirmButtonItem,
		ItemBase,
		ItemDownText
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRequestIdentify_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisionIdentifyCostItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisionIdentifyCostItem visionIdentifyCostItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UiLayer.Instance.SetShowMaskLayer("PhantomIdentify", show: true);
					UniTask val = PhantomBattleController.Instance.RequestPhantomIdentify(visionIdentifyCostItem.Data.GetIncrId(), visionIdentifyCostItem.CurrentConsumeSelectNum());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRequestIdentify_003Ed__13>(ref val2, ref this);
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
				UiLayer.Instance.SetShowMaskLayer("PhantomIdentify", show: false);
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

	private readonly UUIItem? SourceItem;

	private NumberSelectComponent? NumberSelect;

	private PhantomDataBase? Data;

	private ButtonItem? StrengthItem;

	private Action? OnChangeValueCall;

	private MediumItemGrid? ItemGridVariantSelect;

	public VisionIdentifyCostItem(UUIItem uiItem)
	{
		SourceItem = uiItem;
	}

	public void Init()
	{
		SetRootActor(((UActorComponent)SourceItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIText)),
			(6, typeof(UUIText)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUITexture)),
			(10, typeof(UUIText)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIText))
		};
	}

	protected override void OnStart()
	{
		NumberSelect = new NumberSelectComponent(GetItem(8));
		StrengthItem = new ButtonItem(GetItem(11));
		StrengthItem.SetFunction(OnClickStrengthButton);
		ItemGridVariantSelect = new MediumItemGrid();
		ItemGridVariantSelect.Initialize(((UActorComponent)GetItem(12)).GetOwner());
		ItemGridVariantSelect.BindOnExtendToggleStateChanged(OnClickedRewardItem);
	}

	private void OnClickedRewardItem(MediumItemGridExtendCallback callbackParameter)
	{
		ItemGridVariantSelect?.SetSelected(bSelected: false, bForce: true);
		int currentIdentifyCostId = Data.GetCurrentIdentifyCostId();
		List<ItemDataBase> itemDataBaseByConfigId = InventoryModel.Instance.GetItemDataBaseByConfigId(currentIdentifyCostId);
		int num = 0;
		if (itemDataBaseByConfigId.Count > 0)
		{
			num = itemDataBaseByConfigId[0].GetUniqueId();
		}
		if (num != 0 && num > 0)
		{
			ItemController.Instance.OpenItemTipsByItemUid(num, currentIdentifyCostId);
		}
		else
		{
			ItemController.Instance.OpenItemTipsByItemId(currentIdentifyCostId);
		}
	}

	private void OnClickStrengthButton(int _)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		if (!GetRedItemEnoughItemState(Data))
		{
			GenericPromptController.Instance.ShowPromptByCode("LevelUpMaterialShort");
		}
		else if (!Data.GetIfHaveEnoughIdentifyGold(CurrentConsumeSelectNum()))
		{
			GenericPromptController.Instance.ShowPromptByCode("IdentifyNotEnoughMoney");
		}
		else
		{
			UniTaskExtensions.Forget(RequestIdentify());
		}
	}

	[AsyncStateMachine(typeof(_003CRequestIdentify_003Ed__13))]
	private UniTask RequestIdentify()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestIdentify_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestIdentify_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private TableTextArgNew GetExchangeTableText(int selectValue)
	{
		return new TableTextArgNew(TextConfig.Instance.GetTextContentIdById("IdentifyCount"), new _003C_003Ez__ReadOnlySingleElementList<object>(selectValue));
	}

	private void RefreshStrengthButton()
	{
	}

	private void ValueChangeFunction(int selectValue)
	{
		RefreshView();
		OnChangeValueCall?.Invoke();
	}

	private void RefreshItemShow(PhantomDataBase data)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		int currentIdentifyCostId = data.GetCurrentIdentifyCostId();
		Nullable itemConfig = InventoryConfig.Instance.GetItemConfig(currentIdentifyCostId);
		if (itemConfig.HasValue)
		{
			PropMediumItemGrid propMediumItemGrid = new PropMediumItemGrid
			{
				ItemConfigId = currentIdentifyCostId
			};
			ItemInfo value = itemConfig.Value;
			propMediumItemGrid.StarLevel = value.QualityId;
			PropMediumItemGrid propMediumItemGrid2 = propMediumItemGrid;
			int currentIdentifyCostValue = data.GetCurrentIdentifyCostValue();
			List<ItemDataBase> itemDataBaseByConfigId = InventoryModel.Instance.GetItemDataBaseByConfigId(currentIdentifyCostId);
			int num = 0;
			if (itemDataBaseByConfigId.Count > 0)
			{
				num = itemDataBaseByConfigId[0].GetCount();
			}
			int num2 = 0;
			if (CurrentConsumeSelectNum() > 0)
			{
				num2 = currentIdentifyCostValue * CurrentConsumeSelectNum();
			}
			if (num >= currentIdentifyCostValue)
			{
				propMediumItemGrid2.BottomText = StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("Text_CollectProgress_Text", (string)null), new string[2]
				{
					num.ToString(),
					num2.ToString()
				});
			}
			else
			{
				propMediumItemGrid2.BottomText = StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("Text_ItemCostNotEnough_Text", (string)null), new string[2]
				{
					num.ToString(),
					num2.ToString()
				});
			}
			ItemGridVariantSelect.Apply(propMediumItemGrid2);
		}
	}

	private void RefreshNumSelectComponent(PhantomDataBase data)
	{
		int currentCanIdentifyCount = data.GetCurrentCanIdentifyCount();
		INumberSelectData data2 = new INumberSelectData
		{
			MaxNumber = currentCanIdentifyCount,
			GetExchangeTableText = GetExchangeTableText,
			ValueChangeFunction = ValueChangeFunction
		};
		NumberSelect.SetMinValue(0);
		NumberSelect.Init(data2);
		NumberSelect.SetAddReduceButtonActive(state: true);
		NumberSelect.SetMinTextShowState(state: true);
		NumberSelect.SetAddReduceButtonInteractive(currentCanIdentifyCount > 1);
		NumberSelect.SetReduceButtonInteractive(CurrentConsumeSelectNum() > 1);
	}

	private void RefreshConsume(PhantomDataBase data)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		int identifyCostItemId = data.GetIdentifyCostItemId();
		SetItemIcon(GetTexture(9), identifyCostItemId);
		UUIText text = GetText(10);
		if (text != null)
		{
			text.SetText((data.GetIdentifyCostItemValue() * CurrentConsumeSelectNum()).ToString(), true);
			bool flag = !data.GetIfHaveEnoughIdentifyGold(CurrentConsumeSelectNum());
			Nullable val = ((UUIItem)text).changeColor;
			((UUIItem)text).SetChangeColor(flag, ref val);
		}
	}

	private void RefreshGreenItem(PhantomDataBase data)
	{
		bool ifNeedShowGreenItem = GetIfNeedShowGreenItem(data);
		GetItem(3).SetUIActive(ifNeedShowGreenItem);
	}

	private bool GetIfNeedShowGreenItem(PhantomDataBase data)
	{
		List<VisionSubPropData> levelSubPropData = data.GetLevelSubPropData(data.GetPhantomLevel());
		bool result = true;
		foreach (VisionSubPropData item in levelSubPropData)
		{
			if (item.SlotState != EVisionSlotState.UnlockAndHaveProp)
			{
				result = false;
				break;
			}
		}
		return result;
	}

	private void RefreshRedItem(PhantomDataBase data)
	{
		bool redItemShowState = GetRedItemShowState(data);
		GetItem(4).SetUIActive(redItemShowState);
		if (redItemShowState)
		{
			if (!data.GetIfHaveEnoughIdentifyConsumeItem(CurrentConsumeSelectNum()))
			{
				GetText(5).SetText(ConfigMultiTextLang.GetLocalTextNew("IdentifyNotEnough", (string)null), true);
			}
			else
			{
				LguiUtil.Instance.SetLocalText(GetText(5), "IdentifyNeedLevelText", new _003C_003Ez__ReadOnlySingleElementList<object>(data.GetNextIdentifyLevel()));
			}
		}
	}

	private bool GetRedItemEnoughItemState(PhantomDataBase data)
	{
		return data.GetIfHaveEnoughIdentifyConsumeItem(CurrentConsumeSelectNum());
	}

	private bool GetRedItemShowState(PhantomDataBase data)
	{
		bool ifHaveEnoughIdentifyConsumeItem = data.GetIfHaveEnoughIdentifyConsumeItem(CurrentConsumeSelectNum());
		bool ifHaveUnIdentifySubProp = data.GetIfHaveUnIdentifySubProp();
		if (GetIfNeedShowGreenItem(data))
		{
			return false;
		}
		if (ifHaveUnIdentifySubProp)
		{
			return !ifHaveEnoughIdentifyConsumeItem;
		}
		return true;
	}

	private void RefreshItemShowState(PhantomDataBase data)
	{
		bool ifNeedShowGreenItem = GetIfNeedShowGreenItem(data);
		bool redItemShowState = GetRedItemShowState(data);
		bool flag = ifNeedShowGreenItem | redItemShowState;
		GetItem(7).SetUIActive(!flag);
		GetItem(11).SetUIActive(!flag);
		if (redItemShowState)
		{
			bool ifHaveEnoughIdentifyConsumeItem = data.GetIfHaveEnoughIdentifyConsumeItem(CurrentConsumeSelectNum());
			GetItem(2).SetUIActive(!ifHaveEnoughIdentifyConsumeItem);
		}
		if (ifNeedShowGreenItem)
		{
			GetItem(2).SetUIActive(false);
		}
		if (!redItemShowState && !ifNeedShowGreenItem)
		{
			GetItem(2).SetUIActive(true);
		}
	}

	public int CurrentConsumeSelectNum()
	{
		return NumberSelect.GetSelectNumber();
	}

	public void Update(PhantomDataBase data)
	{
		Data = data;
		RefreshNumSelectComponent(Data);
		RefreshView();
	}

	public void SetOnChangeValueCallBack(Action call)
	{
		OnChangeValueCall = call;
	}

	private void RefreshNumberSelectIdentifyText(PhantomDataBase data)
	{
		if (!data.GetIfHaveEnoughIdentifyConsumeItem(CurrentConsumeSelectNum()) && CurrentConsumeSelectNum() == 1)
		{
			string numberSelectTipsText = StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew(TextConfig.Instance.GetTextContentIdById("IdentifyCount"), (string)null), new string[1] { "0" });
			NumberSelect.SetNumberSelectTipsText(numberSelectTipsText);
		}
	}

	private void RefreshView()
	{
		RefreshConsume(Data);
		RefreshRedItem(Data);
		RefreshGreenItem(Data);
		RefreshItemShowState(Data);
		RefreshItemShow(Data);
		RefreshStrengthButton();
		RefreshNumberSelectIdentifyText(Data);
	}
}
