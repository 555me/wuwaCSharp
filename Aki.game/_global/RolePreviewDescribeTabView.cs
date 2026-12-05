using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using AkiClient.Game.Aki.Character.Role.Common.Data.Enum;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class RolePreviewDescribeTabView : UiTabViewBase
{
	private enum ERolePreviewDescribeTabViewCom
	{
		NameText,
		WeaponTypeText,
		IntroductionText,
		WeaponTitleText,
		CharacterVoiceTitleText,
		CharacterVoiceNameText,
		AttributeIconTexture,
		AttributeText
	}

	protected UUIText? CharacterVoiceTitleText;

	protected UUIText? CharacterVoiceNameText;

	protected UUITexture? AttributeIconTexture;

	protected UUIText? AttributeText;

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUITexture));
		num2++;
		span[num2] = (7, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		InitText();
		PlayMontageStart();
	}

	protected override void OnBeforeDestroy()
	{
		CharacterVoiceTitleText = null;
		CharacterVoiceNameText = null;
		AttributeIconTexture = null;
		AttributeText = null;
	}

	private void InitText()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		RoleInstance curSelectMainRoleInstance = RoleModel.Instance.GetCurSelectMainRoleInstance();
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(curSelectMainRoleInstance.GetRoleId());
		if (roleConfig.HasValue)
		{
			UUIText? text = GetText(0);
			RoleInfo value = roleConfig.Value;
			text.ShowTextNew(value.Name);
			WeaponConfig instance = WeaponConfig.Instance;
			value = roleConfig.Value;
			string weaponTypeName = instance.GetWeaponTypeName(value.WeaponType);
			GetText(1).SetText(weaponTypeName, true);
			UUIText? text2 = GetText(2);
			value = roleConfig.Value;
			text2.ShowTextNew(value.Introduction);
		}
		LguiUtil.Instance.SetLocalText(GetText(3), "RoleFilterWeapon");
		CharacterVoiceTitleText = GetText(4);
		CharacterVoiceNameText = GetText(5);
		AttributeIconTexture = GetTexture(6);
		AttributeText = GetText(7);
		SetCharacterVoiceInfo();
		SetAttributeInfo();
	}

	protected virtual void SetCharacterVoiceInfo()
	{
		((UUIItem)CharacterVoiceTitleText).SetUIActive(false);
		((UUIItem)CharacterVoiceNameText).SetUIActive(false);
	}

	protected virtual void SetAttributeInfo()
	{
		((UUIItem)AttributeIconTexture).SetUIActive(false);
		((UUIItem)AttributeText).SetUIActive(false);
	}

	protected void PlayMontageStart()
	{
		RoleController.Instance.PlayRoleMontage(EPerformanceRoleState.Attribute_Perform);
	}

	protected override void OnBeforeShow()
	{
		PlayMontageStart();
	}
}
