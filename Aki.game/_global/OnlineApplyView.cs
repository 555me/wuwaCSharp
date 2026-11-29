using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Personal;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class OnlineApplyView : UiTickViewBase
{
	private enum EOnlineApplyView
	{
		RoleTexture = 0,
		PlayerName = 1,
		HandleBtn = 2,
		ApplySprite = 3,
		MoreSprite = 4,
		CountDown = 5,
		CountDownProgressBar = 6,
		MultipleApplyText = 7,
		CancelBtn = 8,
		TexturePc = 15,
		ThirdPartyItem = 16,
		ThirdPartyText = 17,
		ThirdPartyTexture = 18
	}

	private UUIText? CountDown;

	private UUISprite? CountDownBar;

	private bool HaveClosed;

	public OnlineApplyView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 13;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUISprite));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIText));
		num2++;
		span[num2] = (18, typeof(UUITexture));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnClickHandleBtn));
		num++;
		span2[num] = (8, new Action(OnClickCancelBtn));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		CountDown = GetText(5);
		CountDownBar = GetSprite(6);
		RefreshView();
		RefreshPcItem();
		RefreshThirdPartyItem();
	}

	protected override void OnTick(float delta)
	{
		OnlineApplyData currentApply = OnlineModel.Instance.CurrentApply;
		if (currentApply == null || currentApply.ApplyTimeLeftTime < 0.0)
		{
			if (!HaveClosed)
			{
				CloseMe();
				HaveClosed = true;
			}
		}
		else
		{
			CountDown.SetText(TimeUtil.Instance.GetCoolDown(currentApply.ApplyTimeLeftTime), true);
			CountDownBar.SetFillAmount((float)currentApply.ApplyTimeLeftTime / (float)OnlineModel.Instance.ApplyCd);
		}
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnRefreshApply, (Action)CallServerNotifyOnlineApply);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnRefreshApply, (Action)CallServerNotifyOnlineApply);
	}

	public void RefreshView()
	{
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		int currentApplySize = OnlineModel.Instance.GetCurrentApplySize();
		UUIItem item = GetItem(3);
		UUIItem item2 = GetItem(4);
		UUIText text = GetText(7);
		if (currentApplySize <= 1)
		{
			item.SetUIActive(true);
			item2.SetUIActive(false);
			LguiUtil.Instance.SetLocalText(text, "OnlineSingleApply");
		}
		else
		{
			item.SetUIActive(false);
			item2.SetUIActive(true);
			LguiUtil.Instance.SetLocalText(text, "OnlineMultipleApply", new _003C_003Ez__ReadOnlySingleElementList<object>(currentApplySize));
		}
		OnlineApplyData currentApply = OnlineModel.Instance.CurrentApply;
		if (currentApply != null)
		{
			GetText(1).SetText(currentApply.Name, true);
			CountDown.SetText(TimeUtil.Instance.GetCoolDown(OnlineModel.Instance.CurrentApply.ApplyTimeLeftTime), true);
			CountDownBar.SetFillAmount((float)currentApply.ApplyTimeLeftTime / (float)OnlineModel.Instance.ApplyCd);
			PlayerHeadData playerHeadData = PersonalModel.Instance.GetPlayerHeadData(currentApply.HeadId, needLog: false);
			if (playerHeadData != null)
			{
				SetTextureByPath(playerHeadData.GetRoleHeadIconCircle(), GetTexture(0));
			}
			UUIButtonComponent? button = GetButton(8);
			if (button != null)
			{
				((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(true);
			}
		}
	}

	private void OnClickHandleBtn()
	{
		if (OnlineModel.Instance.GetCurrentApplySize() <= 1)
		{
			if (OnlineModel.Instance.CurrentApply == null)
			{
				Log.Instance.Error((ELogModule)44, (ELogAuthor)5, "当前申请不存在", default(ReadOnlySpan<(string, object)>));
				UiManager.Instance.CloseView(EUiViewName.OnlineMultipleApplyView);
			}
			else
			{
				OnlineController.Instance.AgreeJoinResultRequest(OnlineModel.Instance.CurrentApply.PlayerId, result: true);
			}
		}
		else
		{
			UiManager.Instance.OpenView(EUiViewName.OnlineMultipleApplyView);
			CloseMe();
		}
	}

	private void OnClickCancelBtn()
	{
		if (OnlineModel.Instance.CurrentApply == null)
		{
			Log.Instance.Error((ELogModule)44, (ELogAuthor)5, "当前申请不存在", default(ReadOnlySpan<(string, object)>));
			UiManager.Instance.CloseView(EUiViewName.OnlineMultipleApplyView);
		}
		else
		{
			OnlineController.Instance.AgreeJoinResultRequest(OnlineModel.Instance.CurrentApply.PlayerId, result: false);
		}
	}

	private void RefreshPcItem()
	{
		if (KuroSdkController.Instance.NeedShowThirdPartyId())
		{
			bool flag = OnlineModel.Instance.CurrentApply.ThirdOnlineId != "";
			UUIItem? item = GetItem(15);
			if (item != null)
			{
				item.SetUIActive(!flag);
			}
		}
		else
		{
			UUIItem? item2 = GetItem(15);
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
		}
	}

	private void RefreshThirdPartyItem()
	{
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		if (KuroSdkController.Instance.NeedShowThirdPartyId())
		{
			bool flag = OnlineModel.Instance.CurrentApply.ThirdOnlineId != "";
			UUIItem? item = GetItem(16);
			if (item != null)
			{
				item.SetUIActive(flag);
			}
			if (flag)
			{
				string thirdOnlineId = OnlineModel.Instance.CurrentApply.ThirdOnlineId;
				UUIText? text = GetText(17);
				if (text != null)
				{
					text.SetText(thirdOnlineId, true);
				}
			}
			string thirdPartyLogoTexturePath = UiResourceConfig.Instance.GetThirdPartyLogoTexturePath(ELogoSize.Medium);
			SetTextureByPath(thirdPartyLogoTexturePath, GetTexture(18));
			string thirdPartyTextColor = UiResourceConfig.Instance.GetThirdPartyTextColor(EConsoleColorSet.Set1);
			UUIText? text2 = GetText(17);
			if (text2 != null)
			{
				((UUIItem)text2).SetColor(FColor.FromHex(thirdPartyTextColor));
			}
		}
		else
		{
			UUIItem? item2 = GetItem(16);
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
		}
	}

	private void CallServerNotifyOnlineApply()
	{
		RefreshView();
	}
}
