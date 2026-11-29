using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Skin;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class RoleGenderChangeView : UiViewBase
{
	public enum ERoleGenderChangeViewDefine
	{
		LeftIcon,
		RightIcon,
		CancelButton,
		ConfirmButton,
		TitleText,
		LeftButtonText,
		RightButtonText,
		ConfirmButtonInteractionGroup
	}

	private const int MALE_CONFIGID = 1501;

	private const int FEMALE_CONFIGID = 1502;

	public RoleGenderChangeView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIButtonComponent)),
			(3, typeof(UUIButtonComponent)),
			(4, typeof(UUIText)),
			(5, typeof(UUIText)),
			(6, typeof(UUIText)),
			(7, typeof(UUIInteractionGroup))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(2, new Action(OnClickCancel)),
			(3, new Action(OnClickConfirm))
		};
	}

	protected override void OnStart()
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		int? curSelectMainRoleId = RoleModel.Instance.GetCurSelectMainRoleId();
		if (curSelectMainRoleId == 0)
		{
			return;
		}
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(curSelectMainRoleId.Value);
		if (!roleConfig.HasValue)
		{
			return;
		}
		int sex = WorldLevelModel.Instance.Sex;
		RoleInfo value = roleConfig.Value;
		int elementId = value.ElementId;
		LoginDefine.ELoginSex gender = ((sex != 1) ? LoginDefine.ELoginSex.Boy : LoginDefine.ELoginSex.Girl);
		IReadOnlyList<MainRoleConfig> mainRoleByGender = RoleConfig.Instance.GetMainRoleByGender(gender);
		if (mainRoleByGender == null)
		{
			return;
		}
		int count = mainRoleByGender.Count;
		Nullable val = null;
		int? num = null;
		for (int i = 0; i < count; i++)
		{
			MainRoleConfig val2 = mainRoleByGender[i];
			Nullable roleConfig2 = RoleConfig.Instance.GetRoleConfig(val2.Id);
			if (roleConfig2.HasValue)
			{
				value = roleConfig2.Value;
				if (elementId == value.ElementId)
				{
					num = val2.Id;
					val = roleConfig2;
					break;
				}
			}
		}
		if (val.HasValue)
		{
			(string, string) roleHeadIcon = GetRoleHeadIcon(roleConfig.Value, val.Value);
			SetRoleIcon(roleHeadIcon.Item1, GetTexture(0), curSelectMainRoleId.Value);
			if (num.HasValue)
			{
				SetRoleIcon(roleHeadIcon.Item2, GetTexture(1), num.Value);
			}
			bool interactable = MainRoleModel.Instance.CanChangeSex();
			UUIInteractionGroup? interactionGroup = GetInteractionGroup(7);
			if (interactionGroup != null)
			{
				interactionGroup.SetInteractable(interactable);
			}
			int value2 = ConfigCommonParamById.GetIntConfig("ChangeSexCd").Value;
			LguiUtil.Instance.SetLocalText(GetText(4), "GenderTransfer", new _003C_003Ez__ReadOnlySingleElementList<object>(Math.Round((double)value2 / TimeUtil.Instance.Hour)));
			LguiUtil.Instance.SetLocalText(GetText(5), "Cancel");
			LguiUtil.Instance.SetLocalText(GetText(6), "Confirm");
		}
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnRoleChangeEnd, (Action)OnRoleChangeEnd);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnRoleChangeEnd, (Action)OnRoleChangeEnd);
	}

	private void OnRoleChangeEnd()
	{
		ScrollingTipsController.Instance.ShowTipsById("GenderTransferSuccess");
		CloseMe();
	}

	protected void OnClickCancel()
	{
		CloseMe();
	}

	protected void OnClickConfirm()
	{
		TsBaseCharacter baseCharacter = Global.BaseCharacter;
		object obj;
		if (baseCharacter == null)
		{
			obj = null;
		}
		else
		{
			CharacterActorComponent? characterActorComponent = baseCharacter.CharacterActorComponent;
			obj = ((characterActorComponent != null) ? ((EntityComponent)characterActorComponent).Entity : null);
		}
		if (obj != null)
		{
			BaseTagComponent component = ((EntityComponent)baseCharacter.CharacterActorComponent).Entity.GetComponent<BaseTagComponent>();
			if (component != null && component.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.进入战斗"]))
			{
				ScrollingTipsController.Instance.ShowTipsByText(TextConfig.Instance.GetTextById("CanNotTransferInFight"));
				CloseMe();
				return;
			}
		}
		if (RoleModel.Instance.HasAnyTrialRole())
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Text_CanNotChangeSexWhenTrail_Text");
			CloseMe();
		}
		else
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.RoleGenderChangeConfirmBox);
			confirmBoxDataNew.FunctionMap.Add(2, SendRoleSexChangeRequest);
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
	}

	private void SendRoleSexChangeRequest()
	{
		int sex = ((WorldLevelModel.Instance.Sex != 1) ? 1 : 0);
		MainRoleController.Instance.SendRoleSexChangeRequest(sex);
	}

	private (string? FromPath, string? TargetPath) GetRoleHeadIcon(RoleInfo fromConfig, RoleInfo targetConfig)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		RoleInstance roleInstanceById = RoleModel.Instance.GetRoleInstanceById(fromConfig.Id);
		if (roleInstanceById == null)
		{
			return (FromPath: fromConfig.RoleHeadIconBig, TargetPath: targetConfig.RoleHeadIconBig);
		}
		int roleSkinId = roleInstanceById.GetRoleSkinId();
		RoleSkinData roleSkinData = RoleSkinModel.Instance.GetRoleSkinData(roleSkinId);
		if (roleSkinData == null)
		{
			return (FromPath: fromConfig.RoleHeadIconBig, TargetPath: targetConfig.RoleHeadIconBig);
		}
		bool flag = PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Female;
		SkinConfig instance = SkinConfig.Instance;
		RoleSkin roleSkinConfig = roleSkinData.GetRoleSkinConfig();
		IReadOnlyList<RoleSkin> skinGroupList = instance.GetSkinGroupList(roleSkinConfig.GroupId);
		if (skinGroupList == null)
		{
			return (FromPath: fromConfig.RoleHeadIconBig, TargetPath: targetConfig.RoleHeadIconBig);
		}
		string item = null;
		foreach (RoleSkin item2 in skinGroupList)
		{
			RoleSkin current = item2;
			if (flag)
			{
				if (current.RoleId == 1501)
				{
					item = current.RoleHeadIconBig;
				}
			}
			else if (current.RoleId == 1502)
			{
				item = current.RoleHeadIconBig;
			}
		}
		roleSkinConfig = roleSkinData.GetRoleSkinConfig();
		return (FromPath: roleSkinConfig.RoleHeadIconBig, TargetPath: item);
	}
}
