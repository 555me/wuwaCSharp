using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Common.NumberSelect;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class UseBuffItemView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	private enum EChildType
	{
		TitleText,
		TargetRoleItem1,
		TargetRoleItem2,
		TargetRoleItem3,
		EnsureButton,
		CancelButton,
		NumberSelect
	}

	private readonly List<BuffTargetRoleItem> BuffTargetRoleItemList = new List<BuffTargetRoleItem>();

	private BuffTargetRoleItem? SelectedBuffTargetRoleItem;

	private UseBuffItemRoleData? SelectedUseBuffItemRoleData;

	private NumberSelectComponent? NumberSelect;

	private INumberSelectData? NumberSelectData;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(4, new Action(OnClickedEnsureButton)),
			(5, new Action(OnClickedCancelButton))
		};
	}

	private void OnClickedEnsureButton()
	{
		if (SelectedUseBuffItemRoleData == null)
		{
			CloseUseBuffItemView();
			return;
		}
		int useItemConfigId = SelectedUseBuffItemRoleData.UseItemConfigId;
		if ((float)BuffItemModel.Instance.GetBuffItemRemainCdTime(useItemConfigId) > 0f)
		{
			ScrollingTipsController.Instance.ShowTipsById("UseBuffCdText");
			return;
		}
		if (SelectedUseBuffItemRoleData.CurrentAttribute <= 0f)
		{
			if (!BuffItemConfig.Instance.IsResurrectionItem(useItemConfigId))
			{
				ScrollingTipsController.Instance.ShowTipsById("UseBuffToDeadRole");
				return;
			}
		}
		else if (BuffItemConfig.Instance.IsResurrectionItem(useItemConfigId))
		{
			ScrollingTipsController.Instance.ShowTipsById("UseBuffToAliveRole");
			return;
		}
		float currentAttribute = SelectedUseBuffItemRoleData.CurrentAttribute;
		float num = SelectedUseBuffItemRoleData.GetAddAttribute();
		float maxAttribute = SelectedUseBuffItemRoleData.MaxAttribute;
		if (currentAttribute + num > maxAttribute)
		{
			string roleName = SelectedUseBuffItemRoleData.RoleName;
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew((currentAttribute >= maxAttribute) ? EConfirmBoxConfigId.UseBuffItemToMaxLifeRoleTips : EConfirmBoxConfigId.UseBuffItemOverflow);
			Action value = () =>
			{
				UiViewSequence.StopSequenceByKey("Popup");
				UiViewSequence.SequencePlayReverseByKey("Popup", block: false);
				EnsureUseItem();
			};
			Action value2 = () =>
			{
				UiViewSequence.StopSequenceByKey("Popup");
				UiViewSequence.SequencePlayReverseByKey("Popup", block: false);
			};
			confirmBoxDataNew.SetTextArgs(roleName);
			confirmBoxDataNew.FunctionMap.Add(2, value);
			confirmBoxDataNew.FunctionMap.Add(1, value2);
			confirmBoxDataNew.IsEscViewTriggerCallBack = false;
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
			UiViewSequence.StopSequenceByKey("Popup");
			UiViewSequence.PlaySequence("Popup");
		}
		else
		{
			EnsureUseItem();
		}
	}

	private void OnClickedCancelButton()
	{
		CloseUseBuffItemView();
	}

	private void InitializeUseBuffItemView(int useItemConfigId)
	{
		CreateAllBuffTargetRoleItems();
		RefreshAllBuffTargetRoleItems();
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		bool flag = false;
		foreach (BuffTargetRoleItem buffTargetRoleItem in BuffTargetRoleItemList)
		{
			UseBuffItemRoleData useBuffItemRoleData = buffTargetRoleItem.GetUseBuffItemRoleData();
			if (useBuffItemRoleData != null && useBuffItemRoleData.GetEntityId() == getCurrentEntity.Id)
			{
				SelectedUseBuffTargetRoleItem(buffTargetRoleItem);
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			SelectedUseBuffTargetRoleItem(BuffTargetRoleItemList[0]);
		}
	}

	private TableTextArgNew GetExchangeTableText(int selectValue)
	{
		return new TableTextArgNew(TextConfig.Instance.GetTextContentIdById("ItemUseCount"), new _003C_003Ez__ReadOnlySingleElementList<object>(selectValue));
	}

	private void ValueChangeFunction(int selectValue)
	{
		SelectedUseBuffItemRoleData.SetUseItemCount(selectValue);
		RefreshAttributePreview();
	}

	private int GetUseBuffItemMaxNumber()
	{
		int useItemConfigId = SelectedUseBuffItemRoleData.UseItemConfigId;
		if (BuffItemConfig.Instance.IsResurrectionItem(useItemConfigId))
		{
			return 1;
		}
		if (BuffItemConfig.Instance.GetBuffItemTotalCdTime(useItemConfigId) > 0)
		{
			return 1;
		}
		return SelectedUseBuffItemRoleData.GetUseItemMaxCount();
	}

	private void InitNumberSelect()
	{
		NumberSelect = new NumberSelectComponent(GetItem(6));
		NumberSelectData = new INumberSelectData
		{
			MaxNumber = GetUseBuffItemMaxNumber(),
			GetExchangeTableText = GetExchangeTableText,
			ValueChangeFunction = ValueChangeFunction
		};
		NumberSelect.Init(NumberSelectData);
	}

	protected override void OnStart()
	{
		int? num = OpenParam as int?;
		if (num.HasValue)
		{
			InitializeUseBuffItemView(num.Value);
			InitNumberSelect();
		}
	}

	protected override void OnBeforeDestroy()
	{
		ResetUseBuffItemView();
		NumberSelect.Destroy();
		NumberSelectData = null;
		NumberSelect = null;
		ConfirmBoxController.Instance.CloseConfirmBoxView();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int, long, int>(EEventName.OnUseBuffItem, OnUseBuffItem);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnUseBuffItem, (Delegate)new Action<int, long, int>(OnUseBuffItem));
	}

	protected override void OnTick(float delta)
	{
		foreach (BuffTargetRoleItem buffTargetRoleItem in BuffTargetRoleItemList)
		{
			buffTargetRoleItem.Tick(delta);
		}
	}

	private void OnUseBuffItem(int itemConfigId, long endCdTimeStamp, int useCount)
	{
		if (SelectedBuffTargetRoleItem != null)
		{
			FinishUseBuffItem();
		}
	}

	private void CloseUseBuffItemView()
	{
		UiManager.Instance.CloseView(EUiViewName.UseBuffItemView);
	}

	public void ResetUseBuffItemView()
	{
		foreach (BuffTargetRoleItem buffTargetRoleItem in BuffTargetRoleItemList)
		{
			buffTargetRoleItem.ResetBuffTargetRoleItem();
		}
		BuffTargetRoleItemList.Clear();
		SelectedUseBuffItemRoleData = null;
		SelectedBuffTargetRoleItem = null;
		BuffItemModel.Instance.ClearAllUseBuffItemRoleData();
	}

	private void CreateAllBuffTargetRoleItems()
	{
		foreach (UUIItem item in new List<UUIItem>
		{
			GetItem(1),
			GetItem(2),
			GetItem(3)
		})
		{
			AActor owner = ((UActorComponent)item).GetOwner();
			BuffTargetRoleItem buffTargetRoleItem = new BuffTargetRoleItem();
			buffTargetRoleItem.Initialize(owner);
			buffTargetRoleItem.BindOnClickedBuffTargetRoleItem(OnClickedBuffTargetRoleItem);
			buffTargetRoleItem.BindOnUseItemAnimationFinished(OnUseItemAnimationFinished);
			BuffTargetRoleItemList.Add(buffTargetRoleItem);
		}
	}

	private void OnClickedBuffTargetRoleItem(BuffTargetRoleItem buffTargetRoleItem)
	{
		SelectedUseBuffTargetRoleItem(buffTargetRoleItem);
	}

	private void SelectedUseBuffTargetRoleItem(BuffTargetRoleItem buffTargetRoleItem)
	{
		UseBuffItemRoleData useBuffItemRoleData = buffTargetRoleItem.GetUseBuffItemRoleData();
		if (useBuffItemRoleData == null)
		{
			ScrollingTipsController.Instance.ShowTipsById("NoneRole");
		}
		else if (!buffTargetRoleItem.IsSelected())
		{
			buffTargetRoleItem.SetSelected(bSelected: true);
			if (SelectedUseBuffItemRoleData != null)
			{
				SelectedUseBuffItemRoleData.SetUseItemCount(0);
			}
			if (SelectedBuffTargetRoleItem != null)
			{
				SelectedBuffTargetRoleItem.SetSelected(bSelected: false);
			}
			SelectedUseBuffItemRoleData = useBuffItemRoleData;
			SelectedBuffTargetRoleItem = buffTargetRoleItem;
			useBuffItemRoleData.SetUseItemCount(1);
			RefreshAttributePreview();
			RefreshTitleText();
			if (NumberSelectData != null)
			{
				NumberSelect?.Init(NumberSelectData);
			}
		}
	}

	private void OnUseItemAnimationFinished()
	{
		FinishUseBuffItem();
	}

	private void FinishUseBuffItem()
	{
		InventoryModel instance = InventoryModel.Instance;
		int useItemConfigId = SelectedUseBuffItemRoleData.UseItemConfigId;
		if (instance.GetItemCountByConfigId(useItemConfigId) < 1)
		{
			CloseUseBuffItemView();
			return;
		}
		int useBuffItemMaxNumber = GetUseBuffItemMaxNumber();
		NumberSelect.SetLimitMaxValue(useBuffItemMaxNumber);
		NumberSelect.Refresh(useBuffItemMaxNumber);
	}

	private void RefreshAllBuffTargetRoleItems()
	{
		IReadOnlyDictionary<int, UseBuffItemRoleData> allUseBuffItemRole = BuffItemModel.Instance.GetAllUseBuffItemRole();
		foreach (BuffTargetRoleItem buffTargetRoleItem2 in BuffTargetRoleItemList)
		{
			buffTargetRoleItem2.SetActive(visibility: false);
		}
		int num = 0;
		for (int i = 0; i < BuffTargetRoleItemList.Count; i++)
		{
			int key = i + 1;
			allUseBuffItemRole.TryGetValue(key, out var value);
			BuffTargetRoleItem buffTargetRoleItem = BuffTargetRoleItemList[num];
			if (value != null)
			{
				buffTargetRoleItem.RefreshBuffTargetRoleItem(value);
				buffTargetRoleItem.SetActive(visibility: true);
				num++;
			}
			else
			{
				buffTargetRoleItem.RemoveRole();
			}
		}
	}

	private void RefreshAttributePreview()
	{
		if (SelectedUseBuffItemRoleData != null && SelectedBuffTargetRoleItem != null)
		{
			float currentAttribute = SelectedUseBuffItemRoleData.CurrentAttribute;
			float maxAttribute = SelectedUseBuffItemRoleData.MaxAttribute;
			float addAttribute = SelectedUseBuffItemRoleData.GetAddAttribute();
			SelectedBuffTargetRoleItem.RefreshPreviewUseItem(currentAttribute, maxAttribute, addAttribute);
		}
	}

	private void RefreshTitleText()
	{
		if (SelectedUseBuffItemRoleData != null)
		{
			string roleName = SelectedUseBuffItemRoleData.RoleName;
			UUIText text = GetText(0);
			LguiUtil.Instance.SetLocalText(text, "UseBuffTitle", new _003C_003Ez__ReadOnlySingleElementList<object>(roleName));
		}
	}

	private void EnsureUseItem()
	{
		if (SelectedUseBuffItemRoleData == null)
		{
			CloseUseBuffItemView();
			return;
		}
		int useItemConfigId = SelectedUseBuffItemRoleData.UseItemConfigId;
		int useItemCount = SelectedUseBuffItemRoleData.UseItemCount;
		int roleConfigId = SelectedUseBuffItemRoleData.RoleConfigId;
		BuffItemControl.Instance.RequestUseBuffItem(useItemConfigId, useItemCount, roleConfigId);
	}
}
