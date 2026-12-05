using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class VisionSkinView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EComponent
	{
		CaptionItem,
		DefaultBtn,
		DefaultMarkItem,
		DefaultText,
		UseSkinBtn,
		MonsterNameText,
		MonsterLoopScrollView,
		MonsterItem,
		LockItem,
		GetTipsBtn
	}

	private PopupCaptionItem? CaptionItem;

	private IVisionSkinViewOpenParam? CurrentParam;

	private int CurrentUniqueId = -1;

	private int CurrentMonsterId = -1;

	private int CurrentItemId;

	private int OriginalItemId;

	private LoopScrollView<VisionSkinItem, int>? PhantomLoopScrollView;

	private VisionSkinItem? CurrentPhantom;

	private SkeletalObserverHandle? VisionSkeletalHandle;

	private UUIExtendToggle? CurrentToggle;

	private int CurrentEquipmentSkin;

	private bool OnlyShow => CurrentParam?.ShowItemIdList != null;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUIText)),
			(6, typeof(UUILoopScrollViewComponent)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(4, new Action(OnClickUseSkinBtn)),
			(9, new Action(OnClickGetTipsBtn))
		};
	}

	protected override void OnStart()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(1);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
		}
		GetItem(2).SetUIActive(false);
		UUIText? text = GetText(3);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
		VisionSkeletalHandle = UiSceneManager.Instance.GetVisionSkeletalHandle();
		CaptionItem = new PopupCaptionItem(GetItem(0));
		CaptionItem.SetCloseCallBack(OnClickBackBtn);
		CaptionItem.SetTitleByTextIdAndArgNew("VisionSkinTitleText");
		CaptionItem.SetHelpBtnActive(state: false);
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(6);
		AActor owner = ((UActorComponent)GetItem(7)).GetOwner();
		PhantomLoopScrollView = new LoopScrollView<VisionSkinItem, int>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), OnCreateItem);
		CurrentParam = OpenParam as IVisionSkinViewOpenParam;
		IVisionSkinViewOpenParam? currentParam = CurrentParam;
		if (currentParam != null && currentParam.UniqueId.HasValue)
		{
			InitByUniqueId(CurrentParam.UniqueId.Value);
		}
		else if (CurrentParam?.ShowItemIdList != null)
		{
			InitByItemIdList(CurrentParam.ShowItemIdList);
		}
	}

	private void InitByUniqueId(int uniqueId)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		CurrentUniqueId = uniqueId;
		PhantomBattleData phantomItemDataByUniqueId = PhantomBattleController.Instance.GetPhantomItemDataByUniqueId(CurrentUniqueId);
		if (phantomItemDataByUniqueId != null)
		{
			PhantomItem val = phantomItemDataByUniqueId.GetConfig();
			CurrentMonsterId = val.MonsterId;
			CurrentEquipmentSkin = phantomItemDataByUniqueId.SkinId;
			val = phantomItemDataByUniqueId.GetSkinConfig();
			string monsterName = val.MonsterName;
			LguiUtil.Instance.SetLocalTextNew(GetText(5), monsterName);
		}
	}

	private void InitByItemIdList(int[] itemIdList)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		Nullable phantomItemById = PhantomBattleConfig.Instance.GetPhantomItemById(itemIdList[0]);
		if (phantomItemById.HasValue)
		{
			PhantomItem value = phantomItemById.Value;
			string monsterName = value.MonsterName;
			LguiUtil.Instance.SetLocalTextNew(GetText(5), monsterName);
			UUIItem? item = GetItem(8);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			UUIButtonComponent? button = GetButton(1);
			if (button != null)
			{
				((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
			}
			UUIButtonComponent? button2 = GetButton(4);
			if (button2 != null)
			{
				((ULGUIBehaviour)button2).RootUIComp.Get().SetUIActive(false);
			}
		}
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnVisionSkinEquip, (Action)RefreshItemCurrentEquipment);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnVisionSkinEquip, (Action)RefreshItemCurrentEquipment);
	}

	protected override void OnBeforeShow()
	{
		if (CurrentMonsterId > 0)
		{
			ShowByUniqueId(CurrentMonsterId);
		}
		else if (CurrentParam?.ShowItemIdList != null)
		{
			ShowByItemIdList(CurrentParam.ShowItemIdList);
		}
	}

	private void ShowByUniqueId(int uniqueId)
	{
		int[] phantomList = PhantomBattleModel.Instance.GetMonsterSkinListByMonsterId(uniqueId);
		if (phantomList != null)
		{
			int selectIndex = 0;
			selectIndex = ((CurrentEquipmentSkin != 0) ? Array.IndexOf(phantomList, CurrentEquipmentSkin) : 0);
			if (selectIndex == -1)
			{
				selectIndex = 0;
			}
			PhantomLoopScrollView?.RefreshByData(phantomList, keepContentPosition: false, () =>
			{
				PhantomLoopScrollView?.SelectGridProxy(selectIndex);
				CurrentPhantom = PhantomLoopScrollView?.UnsafeGetGridProxy(selectIndex);
				CurrentToggle = CurrentPhantom?.GetItemGridExtendToggle();
				CurrentPhantom?.SetCurrentEquipmentVisible(bVisible: true);
				CurrentItemId = phantomList[selectIndex];
				OriginalItemId = CurrentItemId;
			});
			SetLockShow(isLock: false);
			SetUseSkinBtnEnable(able: false);
		}
	}

	private void ShowByItemIdList(int[] configList)
	{
		int selectedIndex = Array.IndexOf(configList, CurrentItemId);
		if (selectedIndex < 0)
		{
			selectedIndex = 0;
		}
		PhantomLoopScrollView?.RefreshByData(configList, keepContentPosition: false, () =>
		{
			PhantomLoopScrollView?.ScrollToGridIndex(selectedIndex);
			PhantomLoopScrollView?.SelectGridProxy(selectedIndex);
			UUIExtendToggle toggle = PhantomLoopScrollView?.UnsafeGetGridProxy(selectedIndex)?.GetItemGridExtendToggle();
			OnPhantomItemClick(configList[selectedIndex], toggle);
		});
	}

	private void RefreshMesh(int itemId)
	{
		if (CurrentItemId == itemId)
		{
			PlayMeshEffect();
			return;
		}
		CheckAndCreateVisionHandle();
		bool isChangeLocation = CurrentParam?.ShowItemIdList != null;
		PhantomBattleController.Instance.SetMeshShow(itemId, PlayMeshEffect, VisionSkeletalHandle, isChangeLocation);
		CurrentItemId = itemId;
	}

	private void PlayMeshEffect()
	{
		if (VisionSkeletalHandle != null)
		{
			UiModelBase model = VisionSkeletalHandle.Model;
			if (model != null)
			{
				UiModelUtil.Instance.PlayEffectOnRoot(model, "VisionLevelUpEffect");
				UiModelUtil.Instance.SetRenderingMaterial(model, "VisionStepupController");
			}
		}
	}

	private void CheckAndCreateVisionHandle()
	{
		if (!UiSceneManager.Instance.HasVisionSkeletalHandle())
		{
			UiSceneManager.Instance.InitVisionSkeletalHandle();
		}
		VisionSkeletalHandle = UiSceneManager.Instance.GetVisionSkeletalHandle();
	}

	private void OnClickUseSkinBtn()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		Nullable phantomItemById = PhantomBattleConfig.Instance.GetPhantomItemById(CurrentItemId);
		PhantomBattleController instance = PhantomBattleController.Instance;
		int currentUniqueId = CurrentUniqueId;
		int skinId;
		if (phantomItemById.HasValue)
		{
			PhantomItem valueOrDefault = phantomItemById.GetValueOrDefault();
			if (valueOrDefault.ParentMonsterId > 0)
			{
				skinId = CurrentItemId;
				goto IL_0045;
			}
		}
		skinId = 0;
		goto IL_0045;
		IL_0045:
		instance.PhantomSkinChangeRequest(currentUniqueId, skinId, changeDefault: true);
		PlayMeshEffect();
	}

	private void OnClickBackBtn()
	{
		CloseMe();
	}

	private void OnClickGetTipsBtn()
	{
		ItemController.Instance.OpenItemTipsByItemId(CurrentItemId);
	}

	private VisionSkinItem OnCreateItem()
	{
		VisionSkinItem visionSkinItem = new VisionSkinItem();
		visionSkinItem.SetClickToggleEvent(OnPhantomItemClick);
		visionSkinItem.BindCanToggleExecuteChange(CanToggleChange);
		return visionSkinItem;
	}

	private void OnPhantomItemClick(int data, UUIExtendToggle toggle)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? currentToggle = CurrentToggle;
		if (currentToggle != null)
		{
			currentToggle.SetToggleStateForce((EToggleState)0, false, false, false);
		}
		CurrentToggle = toggle;
		Nullable phantomItemById = PhantomBattleConfig.Instance.GetPhantomItemById(data);
		if (!phantomItemById.HasValue)
		{
			return;
		}
		PhantomItem value = phantomItemById.Value;
		string monsterName = value.MonsterName;
		LguiUtil.Instance.SetLocalTextNew(GetText(5), monsterName);
		RefreshMesh(data);
		if (!OnlyShow)
		{
			value = phantomItemById.Value;
			_ = value.ParentMonsterId;
			value = phantomItemById.Value;
			SetLockShow(value.ParentMonsterId > 0 && !PhantomBattleModel.Instance.GetSkinIsUnlock(data));
			if (CurrentEquipmentSkin != 0)
			{
				SetUseSkinBtnEnable(data != CurrentEquipmentSkin);
				return;
			}
			value = phantomItemById.Value;
			_ = value.ParentMonsterId;
			value = phantomItemById.Value;
			SetUseSkinBtnEnable(value.ParentMonsterId > 0);
		}
	}

	private void SetLockShow(bool isLock)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(8);
		if (item != null)
		{
			item.SetUIActive(isLock);
		}
		UUIButtonComponent? button = GetButton(9);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(isLock);
		}
		UUIButtonComponent? button2 = GetButton(4);
		if (button2 != null)
		{
			((ULGUIBehaviour)button2).RootUIComp.Get().SetUIActive(!isLock);
		}
	}

	private void SetUseSkinBtnEnable(bool able)
	{
		UUIButtonComponent? button = GetButton(4);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(able);
		}
	}

	private bool CanToggleChange(int currentItemId)
	{
		return CurrentItemId != currentItemId;
	}

	private void RefreshItemCurrentEquipment()
	{
		if (OnlyShow)
		{
			return;
		}
		int[] monsterSkinListByMonsterId = PhantomBattleModel.Instance.GetMonsterSkinListByMonsterId(CurrentMonsterId);
		if (monsterSkinListByMonsterId == null)
		{
			return;
		}
		PhantomBattleData phantomItemDataByUniqueId = PhantomBattleController.Instance.GetPhantomItemDataByUniqueId(CurrentUniqueId);
		if (phantomItemDataByUniqueId != null)
		{
			CurrentEquipmentSkin = phantomItemDataByUniqueId.SkinId;
			int num = 0;
			num = ((CurrentEquipmentSkin != 0) ? Array.IndexOf(monsterSkinListByMonsterId, CurrentEquipmentSkin) : 0);
			if (num == -1)
			{
				num = 0;
			}
			CurrentPhantom?.SetCurrentEquipmentVisible(bVisible: false);
			CurrentPhantom = PhantomLoopScrollView?.UnsafeGetGridProxy(num);
			CurrentPhantom?.SetCurrentEquipmentVisible(bVisible: true);
			SetUseSkinBtnEnable(able: false);
		}
	}

	protected override void OnAfterDestroy()
	{
		if (OnlyShow)
		{
			UiSceneManager.Instance.DestroyVisionSkeletalHandle();
		}
		else
		{
			EventSystem.Instance.Emit(EEventName.VisionSkinViewClose, CurrentItemId != OriginalItemId);
		}
	}
}
