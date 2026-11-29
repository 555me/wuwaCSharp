using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class WheelTowerAssistancePanel : UiPanelBase
{
	private GenericLayout<WheelTowerAssistanceAvatarItem, RoleDataWithBranch>? _roleIconLayout;

	private int _assistanceBuffId;

	private int _remainActiveNum;

	public Action<int>? ConfirmCallback { get; set; }

	public Action? MediaClickCallback { get; set; }

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (7, new Action(OnClickConfirm));
		BtnBindInfo = list2;
	}

	private void OnClickConfirm()
	{
		if (_remainActiveNum > 0)
		{
			if (WheelTowerModel.Instance.GetAssistanceBurnRoleIdList().Count != 3)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("NewTower_SPBUFFRoleNofull");
			}
			else
			{
				ConfirmCallback?.Invoke(_assistanceBuffId);
			}
		}
	}

	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		UUIHorizontalLayout horizontalLayout = GetHorizontalLayout(4);
		if (horizontalLayout == null)
		{
			return UniTask.CompletedTask;
		}
		UUIItem val = ((ULGUIBehaviour)horizontalLayout).RootUIComp.Get();
		if (val != null)
		{
			int num = val.GetAttachUIChildren().Num();
			for (int i = 0; i < num; i++)
			{
				UUIItem attachUIChild = val.GetAttachUIChild(i);
				if (attachUIChild != null)
				{
					attachUIChild.SetUIActive(false);
				}
			}
		}
		Func<WheelTowerAssistanceAvatarItem> gridProxyCreateFunction = CreateAvatarItem;
		AActor owner = ((UActorComponent)GetItem(5)).GetOwner();
		_roleIconLayout = new GenericLayout<WheelTowerAssistanceAvatarItem, RoleDataWithBranch>((UUILayoutBase)(object)horizontalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
		return UniTask.CompletedTask;
	}

	private WheelTowerAssistanceAvatarItem CreateAvatarItem()
	{
		return new WheelTowerAssistanceAvatarItem
		{
			ClickCallback = OnClickAvatarSlot
		};
	}

	private void OnClickAvatarSlot()
	{
		if (_remainActiveNum <= 0)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("NewTower_NoSPBUFFtimes");
		}
		else
		{
			MediaClickCallback?.Invoke();
		}
	}

	public void Refresh(int buffId, int remainActiveNum)
	{
		_assistanceBuffId = buffId;
		_remainActiveNum = remainActiveNum;
		RefreshBuffInfo();
		RefreshActiveNumText();
		RefreshRoleSlots();
		RefreshConfirmButton();
	}

	private void RefreshActiveNumText()
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(6), "NewTower_SPBUFF_Times", new _003C_003Ez__ReadOnlySingleElementList<object>(_remainActiveNum));
	}

	private void RefreshRoleSlots()
	{
		List<int> assistanceBurnRoleIdList = WheelTowerModel.Instance.GetAssistanceBurnRoleIdList();
		List<RoleDataWithBranch> list = new List<RoleDataWithBranch>();
		for (int i = 0; i < 3; i++)
		{
			int roleId = ((i < assistanceBurnRoleIdList.Count) ? assistanceBurnRoleIdList[i] : 0);
			list.Add(new RoleDataWithBranch(roleId, 0));
		}
		_roleIconLayout?.RefreshByData(list);
	}

	private void RefreshConfirmButton()
	{
		bool selfInteractive = WheelTowerModel.Instance.GetAssistanceBurnRoleIdList().Count == 3;
		UUIButtonComponent? button = GetButton(7);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(selfInteractive);
		}
	}

	private void RefreshBuffInfo()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		Nullable buffConfigById = WheelTowerConfig.Instance.GetBuffConfigById(_assistanceBuffId);
		if (!buffConfigById.HasValue)
		{
			UUIItem? item = GetItem(0);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			return;
		}
		NewTowerBuff value = buffConfigById.Value;
		SetTextureShowUntilLoaded(value.Icon, GetTexture(1));
		UUIText? text = GetText(2);
		if (text != null)
		{
			value = buffConfigById.Value;
			text.ShowTextNew(value.Name);
		}
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text2 = GetText(3);
		value = buffConfigById.Value;
		string desc = value.Desc;
		value = buffConfigById.Value;
		instance.SetLocalTextNew(text2, desc, value.DescParam());
		UUIItem? item2 = GetItem(0);
		if (item2 != null)
		{
			item2.SetUIActive(true);
		}
	}
}
