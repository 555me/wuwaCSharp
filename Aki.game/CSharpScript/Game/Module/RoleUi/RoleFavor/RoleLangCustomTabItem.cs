using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.RoleLangCustomModel;
using CSharpScript.Game.Module.Util;
using CSharpScript.Launcher.Update;
using UnrealEngine;

namespace CSharpScript.Game.Module.RoleUi.RoleFavor;

public class RoleLangCustomTabItem : GridProxyAbstract<IRoleLangCustomInfo>
{
	private enum EToggle
	{
		ToggleItem,
		TxtName,
		PanelCheckState,
		BtnDownloadProgress,
		SpriteDownloadFill,
		SpritePauseIcon,
		SpritePlayIcon,
		BtnDownload
	}

	public Action<IRoleLangCustomInfo>? OnClickedCallback;

	public Func<bool>? CheckScrollActiveCallback;

	public bool NeedTick;

	protected IRoleLangCustomInfo ItemData;

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		num2++;
		span[num2] = (6, typeof(UUISprite));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (7, new Action(OnClickedBtnDownload));
		num++;
		span2[num] = (3, new Action(OnClickedBtnDownloadProgress));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		GetExtendToggle(0).CanExecuteChange.Bind((Func<bool>)ToggleCanChangeState);
		GetExtendToggle(0).OnStateChange.Add((Action<EToggleState>)OnToggleStateChanged);
	}

	public override void Refresh(IRoleLangCustomInfo data, bool isSelected, int gridIndex)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		ItemData = data;
		Nullable roleLangCustomConfigById = MenuBaseConfig.Instance.GetRoleLangCustomConfigById(data.LangIndex);
		PublicUtil instance = PublicUtil.Instance;
		RoleVoiceLanguage value = roleLangCustomConfigById.Value;
		string configTextByKey = instance.GetConfigTextByKey(value.Text);
		LguiUtil.Instance.SetLocalTextNew(GetText(1), "VoiceDIY_Dubbing", new _003C_003Ez__ReadOnlySingleElementList<object>(configTextByKey));
		EToggleState val = (EToggleState)((CSharpScript.Game.Module.RoleLangCustomModel.RoleLangCustomModel.Instance.GetRoleLangType(data.RoleId) == data.LangIndex) ? 1 : 0);
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState(val, false, false, false);
		}
		RefreshButton();
	}

	protected bool RefreshButton()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Invalid comparison between Unknown and I4
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Invalid comparison between Unknown and I4
		//IL_004f: Invalid comparison between Unknown and I4
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		bool needTick = NeedTick;
		RoleLangCustomUpdateManager updateManager = CSharpScript.Game.Module.RoleLangCustomModel.RoleLangCustomModel.Instance.GetUpdateManager();
		RoleLangCustomLangPackageInfo info = new RoleLangCustomLangPackageInfo
		{
			RoleId = ItemData.RoleId,
			LangIndex = ItemData.LangIndex
		};
		ELanguageDownloadStatus downloadStatus = CSharpScript.Game.Module.RoleLangCustomModel.RoleLangCustomModel.Instance.GetDownloadStatus(info);
		bool flag = (int)downloadStatus == 2;
		bool flag2 = (int)downloadStatus == 1;
		bool uIActive = (int)downloadStatus == 0;
		GetItem(2).SetUIActive(flag);
		((ULGUIBehaviour)GetButton(3)).RootUIComp.Get().SetUIActive(flag2);
		((ULGUIBehaviour)GetButton(7)).RootUIComp.Get().SetUIActive(uIActive);
		if (flag2)
		{
			NeedTick = true;
			bool flag3 = updateManager.IsDownloading(info);
			List<int> downloadProgress = updateManager.GetDownloadProgress(info);
			int num = downloadProgress[0];
			int num2 = downloadProgress[1];
			float fillAmount = ((num2 == 0) ? 1f : ((float)num / (float)num2));
			GetSprite(4).SetFillAmount(fillAmount);
			((UUIItem)GetSprite(5)).SetUIActive(flag3);
			((UUIItem)GetSprite(6)).SetUIActive(!flag3);
		}
		else if (flag)
		{
			NeedTick = false;
		}
		if (needTick)
		{
			return !NeedTick;
		}
		return false;
	}

	public bool OnTick()
	{
		if (!NeedTick)
		{
			return false;
		}
		return RefreshButton();
	}

	private bool ToggleCanChangeState()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Invalid comparison between Unknown and I4
		if (CheckScrollActiveCallback != null && !CheckScrollActiveCallback())
		{
			return true;
		}
		RoleLangCustomLangPackageInfo info = new RoleLangCustomLangPackageInfo
		{
			RoleId = ItemData.RoleId,
			LangIndex = ItemData.LangIndex
		};
		return (int)CSharpScript.Game.Module.RoleLangCustomModel.RoleLangCustomModel.Instance.GetDownloadStatus(info) == 2;
	}

	private void OnToggleStateChanged(EToggleState state)
	{
		OnClickedCallback?.Invoke(ItemData);
	}

	private void OnClickedBtnDownload()
	{
		if (CSharpScript.Game.Module.RoleLangCustomModel.RoleLangCustomModel.Instance.CheckPackageAudioDownloading(ItemData.LangIndex))
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("VoiceDIY_Tips_DownloadingEntireVoice");
			return;
		}
		RoleLangCustomLangPackageInfo info = new RoleLangCustomLangPackageInfo
		{
			RoleId = ItemData.RoleId,
			LangIndex = ItemData.LangIndex
		};
		CSharpScript.Game.Module.RoleLangCustomModel.RoleLangCustomModel.Instance.StartDownloading(info);
		NeedTick = true;
	}

	private void OnClickedBtnDownloadProgress()
	{
		RoleLangCustomLangPackageInfo info = new RoleLangCustomLangPackageInfo
		{
			RoleId = ItemData.RoleId,
			LangIndex = ItemData.LangIndex
		};
		if (CSharpScript.Game.Module.RoleLangCustomModel.RoleLangCustomModel.Instance.GetUpdateManager().IsDownloading(info))
		{
			CSharpScript.Game.Module.RoleLangCustomModel.RoleLangCustomModel.Instance.PauseDownloading(info);
		}
		else
		{
			CSharpScript.Game.Module.RoleLangCustomModel.RoleLangCustomModel.Instance.StartDownloading(info);
		}
	}
}
