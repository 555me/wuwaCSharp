using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class VisionRecommendView : UiViewBase
{
	private enum EComponent
	{
		FetterGroupVerticalLayout,
		FetterGroupItem,
		SelectFetterGroupName,
		GoFetterGroupDetailViewBtn,
		FetterGroupContentVerticalLayout,
		FetterGroupContentItem,
		ConfirmBoxBtn,
		BtnConfirmChange
	}

	private ButtonItem? BtnConfirmChange;

	private ButtonItem? BtnConfirmBox;

	private int CurrentSelectIndex;

	private int CurrentSelectRoleId;

	private GenericLayout<FetterItemContent, FetterGroupContentData>? FetterItemLayout;

	private GenericLayout<VisionFetterDescItem, VisionFetterDescData>? Layout;

	private bool IsFromRoleDev;

	private Action<int, int, int?>? OnChangeFetterGroupSuccessCallBack;

	private Func<int, int>? GetSelectedPlanIdCallBack;

	public VisionRecommendView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIVerticalLayout)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIText)),
			(3, typeof(UUIButtonComponent)),
			(4, typeof(UUIVerticalLayout)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (3, new Action(OnClickGoFetterGroupDetailViewBtn)) };
	}

	protected override void OnStart()
	{
		if (OpenParam is IVisionRecommendViewOpenParam visionRecommendViewOpenParam)
		{
			CurrentSelectRoleId = visionRecommendViewOpenParam.RoleId;
			IsFromRoleDev = visionRecommendViewOpenParam.IsFromRoleDev;
			OnChangeFetterGroupSuccessCallBack = visionRecommendViewOpenParam.SuccessCallBack;
			GetSelectedPlanIdCallBack = visionRecommendViewOpenParam.GetSelectedPlanIdCallBack;
			FetterItemLayout = new GenericLayout<FetterItemContent, FetterGroupContentData>((UUILayoutBase)(object)GetVerticalLayout(0), InitGridItem);
			Layout = new GenericLayout<VisionFetterDescItem, VisionFetterDescData>((UUILayoutBase)(object)GetVerticalLayout(4), InitItem);
			InitBtnConfirmChange();
			InitBtnConfirmBox();
			RefreshButtonVisibility();
		}
	}

	private void InitBtnConfirmChange()
	{
		BtnConfirmChange = new ButtonItem(GetItem(7));
		BtnConfirmChange.SetLocalTextNew("RoleProject_PhantomRecommend_Tips01");
		BtnConfirmChange.SetFunction(OnClickBtnConfirmChange);
	}

	private void InitBtnConfirmBox()
	{
		BtnConfirmBox = new ButtonItem(GetItem(6));
		BtnConfirmBox.SetLocalTextNew("PrefabTextItem_PhantomQuickEquip_Text");
		BtnConfirmBox.SetFunction(OnClickConfirmBoxBtn);
	}

	private void RefreshButtonVisibility()
	{
		UUIItem item = GetItem(6);
		UUIItem item2 = GetItem(7);
		if (IsFromRoleDev)
		{
			if (item != null)
			{
				item.SetUIActive(false);
			}
			if (item2 != null)
			{
				item2.SetUIActive(true);
			}
		}
		else
		{
			if (item != null)
			{
				item.SetUIActive(true);
			}
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
		}
	}

	private VisionFetterDescItem InitItem()
	{
		return new VisionFetterDescItem();
	}

	private FetterItemContent InitGridItem()
	{
		return new FetterItemContent();
	}

	private void OnClickConfirmBoxBtn(int _)
	{
		TryOneKeyEquip();
	}

	private void TryOneKeyEquip()
	{
		List<VisionFetterRecommendInfo> roleFetterRecommendInfo = VisionRecommendModel.Instance.GetRoleFetterRecommendInfo(CurrentSelectRoleId);
		if (roleFetterRecommendInfo == null || roleFetterRecommendInfo.Count == 0)
		{
			return;
		}
		VisionFetterRecommendInfo recommendInfo = roleFetterRecommendInfo[CurrentSelectIndex];
		RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(CurrentSelectRoleId);
		if (roleDataById == null)
		{
			return;
		}
		if (!PhantomBattleModel.Instance.GetRoleIfEquipVision(roleDataById.GetRoleId()))
		{
			int[] recommendEquipUniqueIdList = VisionRecommendModel.Instance.GetRecommendEquipUniqueIdList(roleDataById.GetRoleId(), recommendInfo);
			if (recommendEquipUniqueIdList != null)
			{
				PhantomBattleController.Instance.SendPhantomAutoPutRequest(roleDataById.GetRoleId(), recommendEquipUniqueIdList);
				UiManager.Instance.CloseView(EUiViewName.VisionRecommendView);
			}
		}
		else
		{
			DoOpenSupplementConfirmBox();
		}
	}

	private void DoOpenSupplementConfirmBox()
	{
		List<VisionFetterRecommendInfo> roleFetterRecommendInfo = VisionRecommendModel.Instance.GetRoleFetterRecommendInfo(CurrentSelectRoleId);
		if (roleFetterRecommendInfo == null || roleFetterRecommendInfo.Count == 0)
		{
			return;
		}
		VisionFetterRecommendInfo currentSelectRecommendInfo = roleFetterRecommendInfo[CurrentSelectIndex];
		RoleDataBase roleInstance = RoleModel.Instance.GetRoleDataById(CurrentSelectRoleId);
		if (roleInstance == null)
		{
			return;
		}
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.PhantomSupplementTips);
		confirmBoxDataNew.FunctionMap.Add(1, () =>
		{
			ConfirmBoxController.Instance.CloseConfirmBoxView();
		});
		confirmBoxDataNew.FunctionMap.Add(2, () =>
		{
			int[] recommendEquipUniqueIdList = VisionRecommendModel.Instance.GetRecommendEquipUniqueIdList(roleInstance.GetRoleId(), currentSelectRecommendInfo);
			ConfirmBoxController.Instance.CloseConfirmBoxView();
			if (recommendEquipUniqueIdList != null)
			{
				PhantomBattleController.Instance.SendPhantomAutoPutRequest(roleInstance.GetRoleId(), recommendEquipUniqueIdList);
			}
			UiManager.Instance.CloseView(EUiViewName.VisionRecommendView);
		});
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void OnClickGoFetterGroupDetailViewBtn()
	{
		CloseMe((bool _) =>
		{
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			List<VisionFetterRecommendInfo> roleFetterRecommendInfo = VisionRecommendModel.Instance.GetRoleFetterRecommendInfo(CurrentSelectRoleId);
			if (roleFetterRecommendInfo != null && roleFetterRecommendInfo.Count != 0)
			{
				bool showFastFilter = RoleModel.Instance.IsRoleOwned(CurrentSelectRoleId);
				VisionFetterRecommendInfo visionFetterRecommendInfo = roleFetterRecommendInfo[CurrentSelectIndex];
				UniTaskExtensions.Forget(PhantomBattleController.Instance.OpenPhantomBattleFetterView(visionFetterRecommendInfo.GetRecommendFetterGroupId(), CurrentSelectRoleId, showFastFilter, visionFetterRecommendInfo.BuildFetterList()));
				EventSystem.Instance.Emit(EEventName.HideVisionTabRole);
			}
		});
	}

	private void OnClickFetterGroupContentItem(FetterGroupContentData data)
	{
		CurrentSelectIndex = data.Index;
		RefreshFetterLayout();
		RefreshViewInfoByCurrentSelectIndex(CurrentSelectIndex);
		RefreshSelectGroupName();
		RefreshBtnConfirmChangeState();
	}

	protected override void OnBeforeShow()
	{
		CurrentSelectIndex = 0;
		RefreshFetterLayout();
		RefreshViewInfoByCurrentSelectIndex(CurrentSelectIndex);
		RefreshSelectGroupName();
		RefreshBtnConfirmChangeState();
		RefreshButtonVisibility();
	}

	private void RefreshFetterLayout()
	{
		List<VisionFetterRecommendInfo> roleFetterRecommendInfo = VisionRecommendModel.Instance.GetRoleFetterRecommendInfo(CurrentSelectRoleId);
		roleFetterRecommendInfo?.Sort((VisionFetterRecommendInfo a, VisionFetterRecommendInfo b) => b.GetUsage() - a.GetUsage());
		List<FetterGroupContentData> list = new List<FetterGroupContentData>();
		int num = roleFetterRecommendInfo?.Count ?? 0;
		for (int num2 = 0; num2 < num; num2++)
		{
			FetterGroupContentData fetterGroupContentData = new FetterGroupContentData();
			fetterGroupContentData.Index = num2;
			fetterGroupContentData.CurrentSelectIndex = CurrentSelectIndex;
			fetterGroupContentData.VisionFetterRecommendInfo = roleFetterRecommendInfo[num2];
			fetterGroupContentData.ClickCallBack = OnClickFetterGroupContentItem;
			list.Add(fetterGroupContentData);
		}
		FetterItemLayout?.RefreshByData(list);
	}

	private void RefreshFetterInfoLayout(VisionFetterRecommendInfo data)
	{
		List<VisionFetterDescData> fetterDescByRecommendInfo = VisionRecommendModel.Instance.GetFetterDescByRecommendInfo(data);
		if (fetterDescByRecommendInfo != null)
		{
			Layout?.RefreshByData(fetterDescByRecommendInfo);
		}
	}

	private void RefreshViewInfoByCurrentSelectIndex(int selectIndex)
	{
		List<VisionFetterRecommendInfo> roleFetterRecommendInfo = VisionRecommendModel.Instance.GetRoleFetterRecommendInfo(CurrentSelectRoleId);
		if (roleFetterRecommendInfo != null && roleFetterRecommendInfo.Count != 0)
		{
			VisionFetterRecommendInfo data = roleFetterRecommendInfo[selectIndex];
			RefreshFetterInfoLayout(data);
		}
	}

	private void RefreshSelectGroupName()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		List<VisionFetterRecommendInfo> roleFetterRecommendInfo = VisionRecommendModel.Instance.GetRoleFetterRecommendInfo(CurrentSelectRoleId);
		if (roleFetterRecommendInfo != null && roleFetterRecommendInfo.Count != 0)
		{
			VisionFetterRecommendInfo visionFetterRecommendInfo = roleFetterRecommendInfo[CurrentSelectIndex];
			PhantomFetterGroup fetterGroupById = PhantomBattleConfig.Instance.GetFetterGroupById(visionFetterRecommendInfo.GetRecommendFetterGroupId());
			GetText(2).ShowTextNew(fetterGroupById.FetterGroupName);
		}
	}

	private void RefreshBtnConfirmChangeState()
	{
		if (!IsFromRoleDev || GetSelectedPlanIdCallBack == null)
		{
			return;
		}
		List<VisionFetterRecommendInfo> roleFetterRecommendInfo = VisionRecommendModel.Instance.GetRoleFetterRecommendInfo(CurrentSelectRoleId);
		if (roleFetterRecommendInfo != null && roleFetterRecommendInfo.Count != 0)
		{
			VisionFetterRecommendInfo visionFetterRecommendInfo = roleFetterRecommendInfo[CurrentSelectIndex];
			if (GetSelectedPlanIdCallBack(CurrentSelectRoleId) == visionFetterRecommendInfo.GetPlanId())
			{
				BtnConfirmChange.SetLocalTextNew("RoleProject_PhantomRecommend_Tips01");
				BtnConfirmChange.SetEnableClick(state: false);
			}
			else
			{
				BtnConfirmChange.SetLocalTextNew("RoleProject_PhantomRecommend_Button01");
				BtnConfirmChange.SetEnableClick(state: true);
			}
		}
	}

	private void OnClickBtnConfirmChange(int _)
	{
		if (IsFromRoleDev)
		{
			List<VisionFetterRecommendInfo> roleFetterRecommendInfo = VisionRecommendModel.Instance.GetRoleFetterRecommendInfo(CurrentSelectRoleId);
			if (roleFetterRecommendInfo != null && roleFetterRecommendInfo.Count != 0)
			{
				VisionFetterRecommendInfo visionFetterRecommendInfo = roleFetterRecommendInfo[CurrentSelectIndex];
				OnChangeFetterGroupSuccessCallBack?.Invoke(CurrentSelectRoleId, visionFetterRecommendInfo.GetPlanId(), null);
				CloseMe();
			}
		}
	}
}
