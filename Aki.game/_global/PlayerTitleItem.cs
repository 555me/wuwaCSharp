using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Personal;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class PlayerTitleItem : UiPanelBase
{
	private class EPlayerTitleDefine
	{
		public const int TextureBg = 0;

		public const int PanelStarTitle = 1;

		public const int TextureStarBg = 2;

		public const int TextureStarSmallIcon = 3;

		public const int TxtStarParam = 4;

		public const int TextureStarIcon = 6;

		public const int PanelComTitle = 7;

		public const int TextureComIcon = 8;

		public const int TxtName = 9;

		public const int TextureSelected = 10;

		public const int PanelInfoTip = 11;

		public const int ToggleRoot = 12;

		public const int NiagaraDecorateLeft = 13;

		public const int NiagaraDecorateRight = 14;

		public const int NiagaraBg = 15;

		public const int ItemRoleHeadPanel = 16;

		public const int TextureRoleHead = 17;
	}

	private Nullable PlayerTitleConfig;

	private bool IsPreview;

	private int PlayerTitleStarLevel;

	public Action CallBack = () =>
	{
	};

	public bool CanShowTip = true;

	protected override void OnRegisterComponent()
	{
		int num = 17;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUITexture));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUITexture));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUITexture));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (13, typeof(UUINiagara));
		num2++;
		span[num2] = (14, typeof(UUINiagara));
		num2++;
		span[num2] = (15, typeof(UUINiagara));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUITexture));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (12, new Action<EToggleState>(OnBtnClick));
		BtnBindInfo = list2;
	}

	public void Refresh(int? playerTitleId, int? playerTitleStarLevel, int? sex)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		if (!playerTitleId.HasValue || playerTitleId.Value == 0)
		{
			SetUiActive(visibility: false);
			return;
		}
		SetUiActive(visibility: true);
		PlayerTitleConfig = InventoryConfig.Instance.GetPlayerTitleItemConfig(playerTitleId.Value);
		if (PlayerTitleConfig.HasValue)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(9);
			PlayerTitle value = PlayerTitleConfig.Value;
			instance.SetLocalTextNew(text, value.TitleName);
			value = PlayerTitleConfig.Value;
			string titleBgIcon = value.TitleBgIcon;
			if (!string.IsNullOrEmpty(titleBgIcon))
			{
				SetTextureByPath(titleBgIcon, GetTexture(0));
			}
			value = PlayerTitleConfig.Value;
			string selectedIcon = value.SelectedIcon;
			SetTextureByPath(selectedIcon, GetTexture(10));
			value = PlayerTitleConfig.Value;
			int titleStyle = value.TitleStyle;
			UUIItem? item = GetItem(7);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			UUIItem? item2 = GetItem(16);
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
			UUIItem? item3 = GetItem(1);
			if (item3 != null)
			{
				item3.SetUIActive(false);
			}
			switch (titleStyle)
			{
			case 1:
				RefreshCommonTitle(sex == 0);
				break;
			case 2:
				RefreshStarTitle(playerTitleStarLevel);
				break;
			}
			RefreshDecorate();
		}
	}

	public void RefreshCommonTitle(bool isFemale)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		ref Nullable playerTitleConfig = ref PlayerTitleConfig;
		object value;
		PlayerTitle val;
		if (!playerTitleConfig.HasValue)
		{
			value = null;
		}
		else
		{
			val = playerTitleConfig.GetValueOrDefault();
			value = val.TitleIcon;
		}
		if (!string.IsNullOrEmpty((string?)value))
		{
			UUIItem? item = GetItem(7);
			if (item != null)
			{
				item.SetUIActive(true);
			}
			val = PlayerTitleConfig.Value;
			SetIconAndColor(val.TitleIcon, GetTexture(8));
		}
		val = PlayerTitleConfig.Value;
		if (string.IsNullOrEmpty(val.RoleHeadIcon))
		{
			return;
		}
		UUIItem? item2 = GetItem(16);
		if (item2 != null)
		{
			item2.SetUIActive(true);
		}
		val = PlayerTitleConfig.Value;
		string path = val.RoleHeadIcon;
		if (isFemale)
		{
			val = PlayerTitleConfig.Value;
			path = val.FemaleRoleHeadIcon;
		}
		UUITexture roleHeadTexture = GetTexture(17);
		SetTextureByPath(path, roleHeadTexture, null, (bool success) =>
		{
			if (success)
			{
				((UUITextureBase)roleHeadTexture).SetSizeFromTexture();
			}
		});
	}

	public void RefreshStarTitle(int? playerTitleStarLevel)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		PlayerTitle value = PlayerTitleConfig.Value;
		SetIconAndColor(value.TitleIcon, GetTexture(6));
		value = PlayerTitleConfig.Value;
		SetIconAndColor(value.StarTitleBgIcon, GetTexture(2));
		value = PlayerTitleConfig.Value;
		SetIconAndColor(value.StarTitleIcon, GetTexture(3));
		UUIText text = GetText(4);
		int valueOrDefault = playerTitleStarLevel.GetValueOrDefault();
		if (text != null)
		{
			PlayerTitleStarLevel = valueOrDefault;
			text.SetText(valueOrDefault.ToString(), true);
			Dictionary<int, string> playerTitleQualityToColor = PersonalDefine.playerTitleQualityToColor;
			value = PlayerTitleConfig.Value;
			((UUIItem)text).SetColor(FColor.FromHex(playerTitleQualityToColor[value.TitleQuality]));
		}
	}

	public void RefreshDecorate()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		PlayerTitle value = PlayerTitleConfig.Value;
		string decorateLeftNiagara = value.DecorateLeftNiagara;
		UUINiagara uiNiagara = GetUiNiagara(13);
		if (!string.IsNullOrEmpty(decorateLeftNiagara))
		{
			SetNiagaraSystemByPath(decorateLeftNiagara, uiNiagara);
			((UUIItem)uiNiagara).SetUIActive(true);
		}
		else
		{
			((UUIItem)uiNiagara).SetUIActive(false);
		}
		value = PlayerTitleConfig.Value;
		string decorateRightNiagara = value.DecorateRightNiagara;
		UUINiagara uiNiagara2 = GetUiNiagara(14);
		if (!string.IsNullOrEmpty(decorateRightNiagara))
		{
			SetNiagaraSystemByPath(decorateRightNiagara, uiNiagara2);
			((UUIItem)uiNiagara2).SetUIActive(true);
		}
		else
		{
			((UUIItem)uiNiagara2).SetUIActive(false);
		}
		value = PlayerTitleConfig.Value;
		string decorateBgNiagara = value.DecorateBgNiagara;
		UUINiagara uiNiagara3 = GetUiNiagara(15);
		if (!string.IsNullOrEmpty(decorateBgNiagara))
		{
			SetNiagaraSystemByPath(decorateBgNiagara, uiNiagara3);
			((UUIItem)uiNiagara3).SetUIActive(true);
		}
		else
		{
			((UUIItem)uiNiagara3).SetUIActive(false);
		}
	}

	private void SetIconAndColor(string iconPath, UUITexture iconItem)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		SetTextureByPath(iconPath, iconItem);
		PlayerTitle value = PlayerTitleConfig.Value;
		int titleQuality = value.TitleQuality;
		if (iconItem != null)
		{
			((UUIItem)iconItem).SetColor(FColor.FromHex(PersonalDefine.playerTitleQualityToColor[titleQuality]));
		}
	}

	public void SetIsPreview(bool isPreview)
	{
		IsPreview = isPreview;
	}

	private void OnBtnClick(EToggleState state)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		if (IsPreview)
		{
			return;
		}
		UUIItem item = GetItem(11);
		PersonalModel instance = PersonalModel.Instance;
		PlayerTitle value = PlayerTitleConfig.Value;
		string playerTitleInfoString = instance.GetPlayerTitleInfoString(value.Id, PlayerTitleStarLevel);
		value = PlayerTitleConfig.Value;
		string iconInTitleInfo = value.IconInTitleInfo;
		if (CanShowTip)
		{
			UiManager.Instance.OpenView(EUiViewName.PlayerTitleInfoTip, new PlayerTitleInfoTipParams
			{
				ItemForLocation = item,
				PlayerTitleInfoString = playerTitleInfoString,
				PlayerTitleInfoIcon = iconInTitleInfo
			}, (bool isSuccess, int viewId) =>
			{
				if (UiManager.Instance.GetViewByName(EUiViewName.PlayerTitleInfoTip) is PlayerTitleInfoTip playerTitleInfoTip)
				{
					playerTitleInfoTip.BindCloseCallback(SetToggleState);
				}
			});
		}
		CallBack();
	}

	private void SetToggleState()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(12);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)0, false, false, false);
		}
	}
}
