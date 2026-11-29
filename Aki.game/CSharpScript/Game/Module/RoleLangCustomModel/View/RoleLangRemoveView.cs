using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.RoleLangCustomModel.View.Item;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using CSharpScript.Launcher.Update;
using UnrealEngine;

namespace CSharpScript.Game.Module.RoleLangCustomModel.View;

public class RoleLangRemoveView(UiViewInfo info) : UiViewBase(info)
{
	private enum EDefine
	{
		BtnBackB,
		TxtTitle,
		VoiceActingItemScroll,
		VoiceActingItem,
		TxtDesc,
		BtnConfirmB,
		BtnCloseAll
	}

	protected int RoleId;

	protected Action? CloseCallback;

	protected Action? ClickedDeleteCallback;

	protected GenericScrollViewNew<RoleLangCustomLangDeleteItem, IRoleLangCustomLangSelectInfo> VoiceScroll;

	protected HashSet<int> CurSelectedSet = new HashSet<int>();

	protected IRoleLangCustomLangSelectInfo? CurrentIsPlayingInfo;

	protected int? PlayAudioHandle;

	protected string? OldAudioCode;

	protected int? OldCodeRoleId;

	protected bool IsNormalEnd = true;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 3;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickedBtnBackB));
		num++;
		span2[num] = (5, new Action(OnClickedBtnConfirmB));
		num++;
		span2[num] = (6, new Action(OnClickedBtnBackB));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		IRoleLangCustomDeleteInfo roleLangCustomDeleteInfo = OpenParam as IRoleLangCustomDeleteInfo;
		RoleId = roleLangCustomDeleteInfo.RoleId;
		CloseCallback = roleLangCustomDeleteInfo.CloseCallback;
		ClickedDeleteCallback = roleLangCustomDeleteInfo.RefreshCallback;
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(RoleId);
		if (RoleModel.Instance.IsMainRole(RoleId))
		{
			UUIText? text = GetText(1);
			if (text != null)
			{
				text.SetText(FunctionModel.Instance.GetPlayerName() ?? "", true);
			}
		}
		else
		{
			UUIText? text2 = GetText(1);
			if (text2 != null)
			{
				RoleInfo value = roleConfig.Value;
				text2.ShowTextNew(value.Name);
			}
		}
		VoiceScroll = new GenericScrollViewNew<RoleLangCustomLangDeleteItem, IRoleLangCustomLangSelectInfo>(GetScrollViewWithScrollbar(2), CreateVoiceActingItem);
		RefreshVoiceList();
	}

	protected override void OnBeforeHide()
	{
		CloseCallback?.Invoke();
	}

	protected override void OnBeforeDestroy()
	{
		StopCurrentAudioEvent();
	}

	protected void RefreshVoiceList()
	{
		List<int> allLanguageTypeForAudio = LanguageUpdateManager.Instance.GetAllLanguageTypeForAudio();
		allLanguageTypeForAudio.Sort((int a, int b) => a - b);
		List<IRoleLangCustomLangSelectInfo> list = new List<IRoleLangCustomLangSelectInfo>();
		foreach (int item in allLanguageTypeForAudio)
		{
			list.Add(new RoleLangCustomLangSelectInfo
			{
				RoleId = RoleId,
				LangIndex = item
			});
		}
		StopCurrentAudioEvent();
		CurrentIsPlayingInfo = null;
		VoiceScroll.RefreshByData(list);
		RefreshButton();
	}

	protected void RefreshButton()
	{
		((UUISelectableComponent)GetButton(5)).SetSelfInteractive(CurSelectedSet.Count > 0);
	}

	protected void StopCurrentAudioEvent()
	{
		if (!string.IsNullOrEmpty(OldAudioCode))
		{
			string roleLangStateGroup = RoleConfig.Instance.GetRoleLangStateGroup(OldCodeRoleId.Value);
			AudioSystem.Instance.SetState(roleLangStateGroup, OldAudioCode, false);
		}
		if (PlayAudioHandle.HasValue && PlayAudioHandle.Value != 0)
		{
			AudioSystem.Instance.ExecuteAction(PlayAudioHandle.Value, (EAudioActionType)0, (Nullable)null);
		}
		PlayAudioHandle = null;
		OldAudioCode = null;
		OldCodeRoleId = null;
	}

	private void OnClickedBtnBackB()
	{
		CloseMe();
	}

	private void OnClickedBtnConfirmB()
	{
		if (CurSelectedSet.Count == 0)
		{
			return;
		}
		List<IRoleLangCustomLangPackageInfo> list = new List<IRoleLangCustomLangPackageInfo>();
		foreach (int item in CurSelectedSet)
		{
			if (RoleLangCustomModel.Instance.CheckPackageAudioDownloading(item))
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("VoiceDIY_CannotDeleteTips");
				return;
			}
			list.Add(new RoleLangCustomLangPackageInfo
			{
				RoleId = RoleId,
				LangIndex = item
			});
		}
		RoleLangCustomModel.Instance.GetUpdateManager().DeletePackage(list);
		ScrollingTipsController.Instance.ShowTipsByTextId("Notice_VoiceDIY_Delete_Success");
		CurSelectedSet.Clear();
		RefreshVoiceList();
		ClickedDeleteCallback?.Invoke();
	}

	private RoleLangCustomLangDeleteItem CreateVoiceActingItem()
	{
		return new RoleLangCustomLangDeleteItem
		{
			OnToggleStateChangedCallback = OnVoiceItemToggleStateChanged,
			OnToggleSelectedCheck = CheckVoiceSelectedCallback
		};
	}

	private void OnVoiceItemToggleStateChanged(IRoleLangCustomLangSelectInfo data, bool isSelected)
	{
		if (isSelected)
		{
			CurSelectedSet.Add(data.LangIndex);
		}
		else
		{
			CurSelectedSet.Remove(data.LangIndex);
		}
		foreach (RoleLangCustomLangDeleteItem scrollItem in VoiceScroll.GetScrollItemList())
		{
			scrollItem.SetSelected(CheckVoiceSelectedCallback(scrollItem.ItemData));
		}
		RefreshButton();
	}

	private bool CheckVoiceSelectedCallback(IRoleLangCustomLangSelectInfo data)
	{
		return CurSelectedSet.Contains(data.LangIndex);
	}
}
