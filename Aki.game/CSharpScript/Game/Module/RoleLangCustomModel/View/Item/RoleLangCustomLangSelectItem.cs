using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Launcher.Update;
using UnrealEngine;

namespace CSharpScript.Game.Module.RoleLangCustomModel.View.Item;

public class RoleLangCustomLangSelectItem : GridProxyAbstract<IRoleLangCustomLangSelectInfo>
{
	private enum EDefine
	{
		TogItem,
		TxtLanguageName,
		TxtCvName,
		PanelStateTag,
		SpriteBg,
		TxtStateTitle,
		BtnPlay,
		SpritePlayIcon,
		SpritePauseIcon,
		BtnDownload,
		BtnDownloadProgress,
		SpriteDownloadFill,
		SpriteStarDownloadIcon,
		SpritePauseDownloadIcon,
		TagSpriteNoLoad,
		TagSpriteDownloading,
		TagSpritePause,
		TagSpriteUsing
	}

	public Action<IRoleLangCustomLangSelectInfo>? OnToggleStateChangedCallback;

	public Func<IRoleLangCustomLangSelectInfo, bool>? OnToggleSelectedCheck;

	public Func<IRoleLangCustomLangSelectInfo, bool>? CheckCurrentIsPlayingCallback;

	public Action<IRoleLangCustomLangSelectInfo>? OnPlayAudioCallback;

	public IRoleLangCustomLangSelectInfo ItemData;

	public bool NeedTick;

	protected int? AudioEventHandle;

	protected LevelSequencePlayer? LevelSequencePlayer;

	[StaticVariableRuleIgnore]
	private static readonly FColor NoResourceColor = FColor.FromHex("#99a4ad");

	[StaticVariableRuleIgnore]
	private static readonly FColor DownloadingColor = FColor.FromHex("#dae4e5");

	[StaticVariableRuleIgnore]
	private static readonly FColor IsCurrentUsingColor = FColor.FromHex("#79e4b5");

	protected override void OnRegisterComponent()
	{
		int num = 18;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUISprite));
		num2++;
		span[num2] = (8, typeof(UUISprite));
		num2++;
		span[num2] = (9, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (10, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (11, typeof(UUISprite));
		num2++;
		span[num2] = (12, typeof(UUISprite));
		num2++;
		span[num2] = (13, typeof(UUISprite));
		num2++;
		span[num2] = (14, typeof(UUISprite));
		num2++;
		span[num2] = (15, typeof(UUISprite));
		num2++;
		span[num2] = (16, typeof(UUISprite));
		num2++;
		span[num2] = (17, typeof(UUISprite));
		ComponentRegisterInfos = list;
		num2 = 3;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (6, new Action(OnClickedBtnPlay));
		num++;
		span2[num] = (9, new Action(OnClickedBtnDownload));
		num++;
		span2[num] = (10, new Action(OnClickedBtnDownloadProgress));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		GetExtendToggle(0).CanExecuteChange.Bind((Func<bool>)ToggleCanChangeState);
		GetExtendToggle(0).OnStateChange.Add((Action<EToggleState>)OnToggleStateChanged);
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
	}

	public override void Refresh(IRoleLangCustomLangSelectInfo data, bool isSelected, int gridIndex)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		ItemData = data;
		LevelSequencePlayer? levelSequencePlayer = LevelSequencePlayer;
		if (levelSequencePlayer != null && levelSequencePlayer.IsPlayingSequence("Finished"))
		{
			LevelSequencePlayer.StopSequenceByKey("Finished", needEvent: false, toLastFrame: true);
		}
		Nullable roleLangCustomConfigById = MenuBaseConfig.Instance.GetRoleLangCustomConfigById(data.LangIndex);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(1);
		RoleVoiceLanguage value = roleLangCustomConfigById.Value;
		instance.SetLocalTextNew(text, value.Text);
		Nullable favorRoleInfoConfig = RoleFavorConfig.Instance.GetFavorRoleInfoConfig(data.RoleId);
		if (favorRoleInfoConfig.HasValue)
		{
			string item = "";
			FavorRoleInfo value2;
			if (data.LangIndex == 0)
			{
				PublicUtil instance2 = PublicUtil.Instance;
				value2 = favorRoleInfoConfig.Value;
				item = instance2.GetConfigTextByKey(value2.CVNameCn);
			}
			else if (data.LangIndex == 1)
			{
				PublicUtil instance3 = PublicUtil.Instance;
				value2 = favorRoleInfoConfig.Value;
				item = instance3.GetConfigTextByKey(value2.CVNameEn);
			}
			else if (data.LangIndex == 2)
			{
				PublicUtil instance4 = PublicUtil.Instance;
				value2 = favorRoleInfoConfig.Value;
				item = instance4.GetConfigTextByKey(value2.CVNameJp);
			}
			else if (data.LangIndex == 3)
			{
				PublicUtil instance5 = PublicUtil.Instance;
				value2 = favorRoleInfoConfig.Value;
				item = instance5.GetConfigTextByKey(value2.CVNameKo);
			}
			LguiUtil.Instance.SetLocalTextNew(GetText(2), "Role_VoiceDIY_CV", new _003C_003Ez__ReadOnlySingleElementList<object>(item));
		}
		RefreshStateTag();
		RefreshButtonState();
		if (AudioEventHandle.HasValue)
		{
			AudioSystem.Instance.ExecuteAction(AudioEventHandle.Value, (EAudioActionType)0, (Nullable)null);
			AudioEventHandle = null;
		}
		if (OnToggleSelectedCheck != null)
		{
			SetSelected(OnToggleSelectedCheck(ItemData));
		}
	}

	public bool OnTick(float delta)
	{
		if (!NeedTick)
		{
			return false;
		}
		RefreshButtonState();
		RefreshStateTag();
		if (!NeedTick)
		{
			LevelSequencePlayer?.PlayOrReplaySequenceByName("Finished");
		}
		return !NeedTick;
	}

	public void RefreshStateTag()
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Invalid comparison between Unknown and I4
		//IL_005c: Invalid comparison between Unknown and I4
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		bool flag = RoleLangCustomModel.Instance.GetRoleLangType(ItemData.RoleId) == ItemData.LangIndex;
		RoleLangCustomLangPackageInfo info = new RoleLangCustomLangPackageInfo
		{
			RoleId = ItemData.RoleId,
			LangIndex = ItemData.LangIndex
		};
		ELanguageDownloadStatus downloadStatus = RoleLangCustomModel.Instance.GetDownloadStatus(info);
		bool flag2 = (int)downloadStatus == 0;
		bool flag3 = (int)downloadStatus == 1;
		bool flag4 = flag | flag2 | flag3;
		GetItem(3).SetUIActive(flag4);
		if (!flag4)
		{
			return;
		}
		string text = "";
		if (flag)
		{
			text = "Label_VoiceDIY_Use";
		}
		else
		{
			text = ((!flag3) ? "Label_VoiceDIY_Not_Downloaded" : "Label_VoiceDIY_Downloading");
		}
		GetText(5).ShowTextNew(text);
		((UUIItem)GetSprite(14)).SetUIActive(flag2);
		bool flag5 = false;
		if (flag3)
		{
			flag5 = RoleLangCustomModel.Instance.GetUpdateManager().IsDownloading(info);
		}
		((UUIItem)GetSprite(15)).SetUIActive(flag3 & flag5);
		((UUIItem)GetSprite(16)).SetUIActive(flag3 && !flag5);
		((UUIItem)GetSprite(17)).SetUIActive(flag);
		if (flag)
		{
			UUISprite? sprite = GetSprite(4);
			if (sprite != null)
			{
				((UUIItem)sprite).SetColor(IsCurrentUsingColor);
			}
		}
		else if (flag2)
		{
			UUISprite? sprite2 = GetSprite(4);
			if (sprite2 != null)
			{
				((UUIItem)sprite2).SetColor(NoResourceColor);
			}
		}
		else if (flag3)
		{
			UUISprite? sprite3 = GetSprite(4);
			if (sprite3 != null)
			{
				((UUIItem)sprite3).SetColor(DownloadingColor);
			}
		}
	}

	public void RefreshButtonState()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Invalid comparison between Unknown and I4
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Invalid comparison between Unknown and I4
		//IL_003e: Invalid comparison between Unknown and I4
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		RoleLangCustomLangPackageInfo info = new RoleLangCustomLangPackageInfo
		{
			RoleId = ItemData.RoleId,
			LangIndex = ItemData.LangIndex
		};
		ELanguageDownloadStatus downloadStatus = RoleLangCustomModel.Instance.GetDownloadStatus(info);
		bool flag = (int)downloadStatus == 2;
		bool flag2 = (int)downloadStatus == 0;
		bool flag3 = (int)downloadStatus == 1;
		((ULGUIBehaviour)GetButton(6)).RootUIComp.Get().SetUIActive(flag);
		((ULGUIBehaviour)GetButton(9)).RootUIComp.Get().SetUIActive(flag2);
		((ULGUIBehaviour)GetButton(10)).RootUIComp.Get().SetUIActive(flag3);
		if (flag)
		{
			NeedTick = false;
			bool flag4 = CheckCurrentIsPlayingCallback?.Invoke(ItemData) ?? false;
			((UUIItem)GetSprite(7)).SetUIActive(!flag4);
			((UUIItem)GetSprite(8)).SetUIActive(flag4);
		}
		else if (!flag2 && flag3)
		{
			List<int> downloadProgress = RoleLangCustomModel.Instance.GetDownloadProgress(ItemData.RoleId, ItemData.LangIndex);
			int num = downloadProgress[0];
			int num2 = downloadProgress[1];
			float fillAmount = ((num2 == 0) ? 1f : ((float)num / (float)num2));
			GetSprite(11).SetFillAmount(fillAmount);
			bool flag5 = !RoleLangCustomModel.Instance.GetUpdateManager().IsDownloading(info);
			((UUIItem)GetSprite(12)).SetUIActive(flag5);
			((UUIItem)GetSprite(13)).SetUIActive(!flag5);
		}
	}

	public void SetSelected(bool isSelected, bool fireEvent = false)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)(isSelected ? 1 : 0), fireEvent, false, false);
	}

	public void SetNeedTick(bool needTick)
	{
		NeedTick = needTick;
	}

	private bool ToggleCanChangeState()
	{
		return true;
	}

	private void OnToggleStateChanged(EToggleState state)
	{
		OnToggleStateChangedCallback?.Invoke(ItemData);
	}

	private void OnClickedBtnPlay()
	{
		SetSelected(isSelected: true, fireEvent: true);
		OnPlayAudioCallback?.Invoke(ItemData);
		RefreshButtonState();
	}

	private void OnClickedBtnDownload()
	{
		if (RoleLangCustomModel.Instance.CheckPackageAudioDownloading(ItemData.LangIndex))
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("VoiceDIY_Tips_DownloadingEntireVoice");
			return;
		}
		RoleLangCustomLangPackageInfo info = new RoleLangCustomLangPackageInfo
		{
			RoleId = ItemData.RoleId,
			LangIndex = ItemData.LangIndex
		};
		if (!RoleLangCustomModel.Instance.CheckSpaceEnough(info))
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("VoiceDIY_Tips_OutOfMemory");
			return;
		}
		RoleLangCustomModel.Instance.StartDownloading(info);
		NeedTick = true;
	}

	private void OnClickedBtnDownloadProgress()
	{
		NeedTick = true;
		RoleLangCustomLangPackageInfo info = new RoleLangCustomLangPackageInfo
		{
			RoleId = ItemData.RoleId,
			LangIndex = ItemData.LangIndex
		};
		if (RoleLangCustomModel.Instance.GetUpdateManager().IsDownloading(info))
		{
			RoleLangCustomModel.Instance.PauseDownloading(info);
		}
		else
		{
			RoleLangCustomModel.Instance.StartDownloading(info);
		}
	}

	static RoleLangCustomLangSelectItem()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
	}
}
