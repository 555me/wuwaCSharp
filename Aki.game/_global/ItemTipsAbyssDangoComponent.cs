using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ItemTipsAbyssDangoComponent : TipsBaseSubComponent
{
	private enum EComponent
	{
		LockItem,
		BaseAttributeLayout,
		BaseAttributeItem,
		TagPropVertical,
		TagPropItem,
		DescItem,
		DescText,
		ConfirmBtnItem,
		InActiveRedItem,
		PluginIconItem,
		TextName,
		IconQuality,
		IconMain,
		NiagaraQuality,
		TextPluginType
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ItemTipsAbyssDangoComponent _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ItemTipsAbyssDangoComponent itemTipsAbyssDangoComponent = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					itemTipsAbyssDangoComponent.InActiveRedItem = new InActiveRedItem();
					list.Add(itemTipsAbyssDangoComponent.InActiveRedItem.CreateThenShowByActorAsync(((UActorComponent)itemTipsAbyssDangoComponent.GetItem(8)).GetOwner()));
					itemTipsAbyssDangoComponent.ConfirmBtnItem = new ButtonItem();
					list.Add(itemTipsAbyssDangoComponent.ConfirmBtnItem.CreateThenShowByActorAsync(((UActorComponent)itemTipsAbyssDangoComponent.GetItem(7)).GetOwner()));
					itemTipsAbyssDangoComponent.ConfirmBtnItem.SetFunction(itemTipsAbyssDangoComponent.OnConfirmBtnClick);
					itemTipsAbyssDangoComponent.PluginIconItem = new MediumItemGridDangoPluginIconComponent();
					list.Add(itemTipsAbyssDangoComponent.PluginIconItem.CreateThenShowByActorAsync(((UActorComponent)itemTipsAbyssDangoComponent.GetItem(9)).GetOwner()));
					itemTipsAbyssDangoComponent.TipsLockButton = new TipsLockButton(itemTipsAbyssDangoComponent.GetItem(0));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val2, ref this);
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

	private TipsAbyssDangoData? CurrentData;

	private InActiveRedItem? InActiveRedItem;

	private ButtonItem? ConfirmBtnItem;

	private MediumItemGridDangoPluginIconComponent? PluginIconItem;

	private GenericLayout<DangoAbyssTipsAttributeItem, AttrListScrollData>? AttributeScroller;

	private TipsLockButton? TipsLockButton;

	private GenericLayout<DangoAbyssTagItem, DangoAbyssDefine.DangoAbyssTagData>? TagScroller;

	private DangoAbyssDefine.EAbyssItemTipsState StateConfirm;

	private readonly Func<DangoAbyssTagItem> CreateTagItem = () => new DangoAbyssTagItem
	{
		GetValueByTips = true
	};

	private readonly Func<DangoAbyssTipsAttributeItem> CreateItem = () => new DangoAbyssTipsAttributeItem();

	public ItemTipsAbyssDangoComponent(UUIItem rootUiItem)
		: base(rootUiItem)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		CreateThenShowByResourceIdAsync("UiItem_TipsChipInfo", rootUiItem);
	}

	protected override void OnRegisterComponent()
	{
		int num = 15;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUITexture));
		num2++;
		span[num2] = (12, typeof(UUITexture));
		num2++;
		span[num2] = (13, typeof(UUINiagara));
		num2++;
		span[num2] = (14, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnBeforeShow()
	{
		EventSystem.Instance.Add<int>(EEventName.OnItemFuncValueChange, RefreshFuncState);
	}

	protected override void OnBeforeHide()
	{
		EventSystem.Instance.Remove<int>(EEventName.OnItemFuncValueChange, RefreshFuncState);
	}

	private void RefreshFuncState(int _)
	{
		RefreshView(CurrentData);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__14))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		UUIVerticalLayout? verticalLayout = GetVerticalLayout(1);
		Func<DangoAbyssTipsAttributeItem> createItem = CreateItem;
		AActor owner = ((UActorComponent)GetItem(2)).GetOwner();
		AttributeScroller = new GenericLayout<DangoAbyssTipsAttributeItem, AttrListScrollData>((UUILayoutBase)(object)verticalLayout, createItem, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
		UUIVerticalLayout? verticalLayout2 = GetVerticalLayout(3);
		Func<DangoAbyssTagItem> createTagItem = CreateTagItem;
		AActor owner2 = ((UActorComponent)GetItem(4)).GetOwner();
		TagScroller = new GenericLayout<DangoAbyssTagItem, DangoAbyssDefine.DangoAbyssTagData>((UUILayoutBase)(object)verticalLayout2, createTagItem, (AUIBaseActor?)(object)((owner2 is AUIBaseActor) ? owner2 : null));
	}

	public override void Refresh(ItemTipsData sourceData)
	{
		TipsAbyssDangoData data = (TipsAbyssDangoData)sourceData;
		Action action = () =>
		{
			RefreshView(data);
		};
		if (InAsyncLoading())
		{
			OperationMap["Refresh"] = action;
		}
		else
		{
			action();
		}
	}

	private void RefreshView(TipsAbyssDangoData data)
	{
		CurrentData = data;
		AttrListScrollData[] pluginShowAttributeList = DangoAbyssModel.Instance.GetPluginShowAttributeList(data.ConfigId);
		RefreshAttribute(pluginShowAttributeList);
		DangoAbyssDefine.DangoAbyssTagData[] pluginShowTagDataList = DangoAbyssModel.Instance.GetPluginShowTagDataList(data.ConfigId);
		RefreshTag(pluginShowTagDataList);
		string itemBgDesc = DangoAbyssConfig.Instance.GetItemBgDesc(data.ConfigId);
		GetText(6).SetText(itemBgDesc, true);
		RefreshState(data);
		RefreshInActiveRedItem(data);
		RefreshConfirmBtn(data);
		RefreshLockToggle(data);
		RefreshIcon(data);
		RefreshName(data);
		RefreshQuality(data);
		RefreshType(data);
	}

	private void RefreshState(TipsAbyssDangoData data)
	{
		StateConfirm = DangoAbyssDefine.EAbyssItemTipsState.None;
		if (data.DangoId > 0 && data.SlotIndex >= 0)
		{
			DangoAbyssDefine.IAbyssItemTipsData data2 = new DangoAbyssDefine.IAbyssItemTipsData
			{
				DangoId = data.DangoId,
				SlotIndex = data.SlotIndex,
				IncId = data.IncId
			};
			StateConfirm = DangoAbyssModel.Instance.GetDangoAbyssItemTipsConfirmState(data2);
		}
		Log.Instance.Info((ELogModule)199, (ELogAuthor)76, $"当前按钮状态：{StateConfirm}", default(ReadOnlySpan<(string, object)>));
	}

	private void RefreshIcon(TipsAbyssDangoData data)
	{
		DangoPluginIconInfo dangoPluginIconInfo = new DangoPluginIconInfo
		{
			PluginItemId = data.ConfigId
		};
		PluginIconItem?.RefreshByInfo(dangoPluginIconInfo);
	}

	private void RefreshLockToggle(TipsAbyssDangoData data)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		ItemConfig dangoItemConfig = DangoAbyssModel.Instance.GetDangoItemConfig(data.ConfigId);
		Nullable itemTypeConfig = InventoryConfig.Instance.GetItemTypeConfig((int)dangoItemConfig.ItemType.Value);
		_ = data.IncId;
		if (data.IncId > 0)
		{
			TipsLockButton.Refresh(data.IncId, data.CanClickLockButton);
			TipsLockButton? tipsLockButton = TipsLockButton;
			TypeInfo value = itemTypeConfig.Value;
			tipsLockButton.SetDeprecateToggleVisible(value.Deprecate);
			TipsLockButton?.SetUiActive(visibility: true);
		}
		else
		{
			TipsLockButton?.SetUiActive(visibility: false);
		}
	}

	private void RefreshConfirmBtn(TipsAbyssDangoData data)
	{
		ConfirmBtnItem.SetUiActive(visibility: true);
		switch (StateConfirm)
		{
		case DangoAbyssDefine.EAbyssItemTipsState.DiffDango:
			ConfirmBtnItem.TrySetLocalTextNew("Text_PhantomReplace_Text");
			break;
		case DangoAbyssDefine.EAbyssItemTipsState.TakeOff:
			ConfirmBtnItem.TrySetLocalTextNew("Text_PhantomTakeOff_Text");
			break;
		case DangoAbyssDefine.EAbyssItemTipsState.Switch:
			ConfirmBtnItem.TrySetLocalTextNew("Text_PhantomReplace_Text");
			break;
		case DangoAbyssDefine.EAbyssItemTipsState.Move:
			ConfirmBtnItem.TrySetLocalTextNew("Text_PhantomPutOn_Text");
			break;
		case DangoAbyssDefine.EAbyssItemTipsState.Replace:
			ConfirmBtnItem.TrySetLocalTextNew("Text_PhantomReplace_Text");
			break;
		case DangoAbyssDefine.EAbyssItemTipsState.PutOn:
			ConfirmBtnItem.TrySetLocalTextNew("Text_PhantomPutOn_Text");
			break;
		default:
			ConfirmBtnItem.SetUiActive(visibility: false);
			break;
		}
	}

	private void RefreshInActiveRedItem(TipsAbyssDangoData data)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		InActiveRedItem.SetUiActive(visibility: true);
		InActiveRedItem.SetDetailButtonVisible(visible: false);
		switch (StateConfirm)
		{
		case DangoAbyssDefine.EAbyssItemTipsState.ErrorDango:
		{
			int dangoItemBelongId = DangoAbyssModel.Instance.GetDangoItemBelongId(data.IncId);
			AbyssLittleRole value = DangoAbyssConfig.Instance.GetDangoRoleById(dangoItemBelongId).Value;
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew(value.Name, (string)null);
			InActiveRedItem.SetText("Text_DangoEquipErrorDango_Text", localTextNew);
			break;
		}
		case DangoAbyssDefine.EAbyssItemTipsState.Same:
			InActiveRedItem.SetText("Text_DangoEquipSame_Text");
			break;
		case DangoAbyssDefine.EAbyssItemTipsState.Repeat:
			InActiveRedItem.SetText("Text_DangoEquipRepeat_Text");
			break;
		default:
			InActiveRedItem.SetUiActive(visibility: false);
			break;
		}
	}

	private void RefreshAttribute(IReadOnlyList<AttrListScrollData> data)
	{
		AttributeScroller.RefreshByData(data);
	}

	private void RefreshTag(IReadOnlyList<DangoAbyssDefine.DangoAbyssTagData> data)
	{
		TagScroller.RefreshByData(data);
	}

	private void RefreshName(TipsAbyssDangoData data)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		UUIText text = GetText(10);
		AbyssQuality value = DangoAbyssConfig.Instance.GetAbyssQualityByPluginItemId(data.ConfigId).Value;
		FColor color = FColor.FromHex(value.DropColor);
		((UUIItem)text).SetColor(color);
		LguiUtil.Instance.SetLocalTextNew(text, data.Title);
	}

	private void RefreshQuality(TipsAbyssDangoData data)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		UUINiagara? uiNiagara = GetUiNiagara(13);
		uiNiagara.DeactivateSystem();
		UUITexture texture = GetTexture(11);
		AbyssQuality value = DangoAbyssConfig.Instance.GetAbyssQualityByPluginItemId(data.ConfigId).Value;
		string tipsQualityTexturePath = value.TipsQualityTexturePath;
		FColor color = FColor.FromHex(value.QualityColor);
		((UUIItem)uiNiagara).SetColor(color);
		uiNiagara.ActivateSystem(true);
		SetTextureByPath(tipsQualityTexturePath, texture);
	}

	private void RefreshType(TipsAbyssDangoData data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		AbyssItem value = DangoAbyssConfig.Instance.GetDangoItemById(data.ConfigId).Value;
		int slotType = value.SlotType;
		if (DangoAbyssDefine.textPluginType.TryGetValue((DangoAbyssDefine.ESlotType)slotType, out string value2))
		{
			LguiUtil.Instance.TrySetLocalTextNew(GetText(14), value2);
		}
	}

	private void OnConfirmBtnClick(int _)
	{
		if (StateConfirm == DangoAbyssDefine.EAbyssItemTipsState.DiffDango)
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.DangoAbyssEquipPluginDiffDango);
			confirmBoxDataNew.FunctionMap.Add(2, OnPluginItemEquipConfirm);
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		else
		{
			OnPluginItemEquipConfirm();
		}
	}

	private void OnPluginItemEquipConfirm()
	{
		if (CurrentData != null)
		{
			DangoAbyssDefine.IAbyssItemTipsData data = new DangoAbyssDefine.IAbyssItemTipsData
			{
				DangoId = CurrentData.DangoId,
				SlotIndex = CurrentData.SlotIndex,
				IncId = CurrentData.IncId
			};
			int[] dangoAbyssItemNewEquip = DangoAbyssModel.Instance.GetDangoAbyssItemNewEquip(data, StateConfirm);
			DangoAbyssActivityController.Instance.RequestPutPluginOnDango(CurrentData.DangoId, dangoAbyssItemNewEquip, StateConfirm);
		}
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length < 2)
		{
			return null;
		}
		string name = configParams[1];
		UUIItem guideUiItem = GetGuideUiItem(name);
		if (guideUiItem == null)
		{
			return null;
		}
		return new UUIItem[2] { guideUiItem, guideUiItem };
	}
}
