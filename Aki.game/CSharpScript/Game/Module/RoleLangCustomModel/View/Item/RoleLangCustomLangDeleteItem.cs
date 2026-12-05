using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Launcher.Update;
using UnrealEngine;

namespace CSharpScript.Game.Module.RoleLangCustomModel.View.Item;

public class RoleLangCustomLangDeleteItem : GridProxyAbstract<IRoleLangCustomLangSelectInfo>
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

	public Action<IRoleLangCustomLangSelectInfo, bool>? OnToggleStateChangedCallback;

	public Func<IRoleLangCustomLangSelectInfo, bool>? OnToggleSelectedCheck;

	public IRoleLangCustomLangSelectInfo ItemData;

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
	}

	protected override void OnStart()
	{
		GetExtendToggle(0).CanExecuteChange.Bind((Func<bool>)ToggleCanChangeState);
		GetExtendToggle(0).OnStateChange.Add((Action<EToggleState>)OnToggleStateChanged);
		GetExtendToggle(0).OnUndeterminedClicked.Add((Action)OnUndeterminedClicked);
	}

	public override void Refresh(IRoleLangCustomLangSelectInfo data, bool isSelected, int gridIndex)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		ItemData = data;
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
		((UUISelectableComponent)GetExtendToggle(0)).SetSelfInteractive(ToggleIsEnable());
		if (!ToggleIsEnable())
		{
			GetExtendToggle(0).SetToggleState((EToggleState)2, false, false, false);
		}
		else if (OnToggleSelectedCheck != null)
		{
			SetSelected(OnToggleSelectedCheck(data));
		}
	}

	public void RefreshStateTag()
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Invalid comparison between Unknown and I4
		//IL_0063: Invalid comparison between Unknown and I4
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		bool flag = RoleLangCustomModel.Instance.GetRoleLangType(ItemData.RoleId) == ItemData.LangIndex;
		bool flag2 = IsSameAsGlobalLang();
		RoleLangCustomLangPackageInfo info = new RoleLangCustomLangPackageInfo
		{
			RoleId = ItemData.RoleId,
			LangIndex = ItemData.LangIndex
		};
		ELanguageDownloadStatus downloadStatus = RoleLangCustomModel.Instance.GetDownloadStatus(info);
		bool flag3 = (int)downloadStatus == 0;
		bool flag4 = (int)downloadStatus == 1;
		bool flag5 = flag | flag3 | flag4 | flag2;
		GetItem(3).SetUIActive(flag5);
		if (!flag5)
		{
			return;
		}
		string text = "";
		if (flag)
		{
			text = "Label_VoiceDIY_Use";
		}
		else if (flag2)
		{
			text = "VoiceDIY_DefaultVoice";
		}
		else
		{
			text = ((!flag4) ? "Label_VoiceDIY_Not_Downloaded" : "Label_VoiceDIY_Downloading");
		}
		GetText(5).ShowTextNew(text);
		((UUIItem)GetSprite(14)).SetUIActive(flag3 | flag2);
		bool flag6 = false;
		if (flag4)
		{
			flag6 = RoleLangCustomModel.Instance.GetUpdateManager().IsDownloading(info);
		}
		((UUIItem)GetSprite(15)).SetUIActive(flag4 & flag6);
		((UUIItem)GetSprite(16)).SetUIActive(flag4 && !flag6);
		((UUIItem)GetSprite(17)).SetUIActive(flag);
		if (flag)
		{
			UUISprite? sprite = GetSprite(4);
			if (sprite != null)
			{
				((UUIItem)sprite).SetColor(IsCurrentUsingColor);
			}
		}
		else if (flag3 | flag2)
		{
			UUISprite? sprite2 = GetSprite(4);
			if (sprite2 != null)
			{
				((UUIItem)sprite2).SetColor(NoResourceColor);
			}
		}
		else if (flag4)
		{
			UUISprite? sprite3 = GetSprite(4);
			if (sprite3 != null)
			{
				((UUIItem)sprite3).SetColor(DownloadingColor);
			}
		}
	}

	protected bool IsSameAsGlobalLang()
	{
		int languageTypeByAudioCode = LanguageSystem.Instance.GetLanguageTypeByAudioCode(LanguageSystem.Instance.PackageAudio);
		return ItemData.LangIndex == languageTypeByAudioCode;
	}

	protected bool ToggleIsEnable()
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Invalid comparison between Unknown and I4
		if (!UKuroLauncherLibrary.NeedHotPatch())
		{
			return false;
		}
		if (IsSameAsGlobalLang())
		{
			return false;
		}
		if (RoleLangCustomModel.Instance.GetRoleLangType(ItemData.RoleId) == ItemData.LangIndex)
		{
			return false;
		}
		if ((int)RoleLangCustomModel.Instance.GetDownloadStatus(new RoleLangCustomLangPackageInfo
		{
			RoleId = ItemData.RoleId,
			LangIndex = ItemData.LangIndex
		}) != 2)
		{
			return false;
		}
		return true;
	}

	public void SetSelected(bool isSelected, bool fireEvent = false)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (ToggleIsEnable())
		{
			GetExtendToggle(0).SetToggleState((EToggleState)(isSelected ? 1 : 0), fireEvent, false, false);
		}
	}

	private bool ToggleCanChangeState()
	{
		return true;
	}

	private void OnToggleStateChanged(EToggleState state)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		OnToggleStateChangedCallback?.Invoke(ItemData, (int)state == 1);
	}

	private void OnUndeterminedClicked()
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Invalid comparison between Unknown and I4
		bool flag = RoleLangCustomModel.Instance.GetRoleLangType(ItemData.RoleId) == ItemData.LangIndex;
		bool flag2 = IsSameAsGlobalLang();
		RoleLangCustomLangPackageInfo info = new RoleLangCustomLangPackageInfo
		{
			RoleId = ItemData.RoleId,
			LangIndex = ItemData.LangIndex
		};
		bool flag3 = (int)RoleLangCustomModel.Instance.GetDownloadStatus(info) == 0;
		string textId = string.Empty;
		if (flag)
		{
			textId = "VoiceDIY_Tips_CannotDelete_Inuse";
		}
		else if (flag2)
		{
			textId = "VoiceDIY_Tips_CannotDelete_DefaultVoice";
		}
		else if (flag3)
		{
			textId = "VoiceDIY_Tips_CannotDelete_NotDownloaded";
		}
		ScrollingTipsController.Instance.ShowTipsByTextId(textId);
	}

	static RoleLangCustomLangDeleteItem()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
	}
}
