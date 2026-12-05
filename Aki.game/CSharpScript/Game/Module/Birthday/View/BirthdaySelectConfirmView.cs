using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Skin;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Birthday.View;

public class BirthdaySelectConfirmView : UiViewBase, IUiViewResource
{
	private class EComponents
	{
		public const int TextureRole = 0;

		public const int ButtonReturn = 1;

		public const int ButtonGoto = 2;

		public const int TextConfirm = 3;

		public const int TextGo = 4;
	}

	private BirthdayInfo? BirthdayInfo;

	private bool IsClickBtn;

	public BirthdaySelectConfirmView(UiViewInfo info)
		: base(info)
	{
	}

	public string GetExtraResourceId(object? param = null)
	{
		if (!(param is BirthdayInfo birthdayInfo))
		{
			return "";
		}
		return BirthdayModel.Instance.GetSelectConfirmViewResource(birthdayInfo.Year);
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(OnReturnBtnClick));
		num++;
		span2[num] = (2, new Action(OnClickGotoButton));
		BtnBindInfo = list2;
	}

	protected override void OnBeforeShow()
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		BirthdayInfo = OpenParam as BirthdayInfo;
		int value = BirthdayInfo.RoleId.Value;
		int? num = RoleModel.Instance.GetRoleDataById(value)?.GetRoleSkinId();
		RoleInfo value2;
		if (!num.HasValue)
		{
			value2 = ConfigRoleInfoById.GetConfig(value, true).Value;
			num = value2.SkinId;
		}
		Nullable roleSkinConfig = SkinConfig.Instance.GetRoleSkinConfig(num.Value);
		object obj;
		if (!roleSkinConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			RoleSkin valueOrDefault = roleSkinConfig.GetValueOrDefault();
			obj = valueOrDefault.FormationRoleCard;
		}
		string text = (string)obj;
		if (text != null)
		{
			SetTextureByPath(text, GetTexture(0));
		}
		DateTime birthdayDate = BirthdayModel.Instance.GetBirthdayDate(BirthdayInfo.Year);
		LguiUtil.Instance.SetLocalTextNew(GetText(3), "BirthdayConfirmText", new _003C_003Ez__ReadOnlyArray<object>(new object[3] { BirthdayInfo.Year, birthdayDate.Month, birthdayDate.Day }));
		value2 = ConfigRoleInfoById.GetConfig(value, true).Value;
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew(value2.Name, (string)null);
		LguiUtil.Instance.SetLocalTextNew(GetText(4), "BirthdaySelected_GO", new _003C_003Ez__ReadOnlySingleElementList<object>(localTextNew));
	}

	private void RecordBirthdaySelectRole()
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		int value = BirthdayInfo.RoleId.Value;
		BirthdaySelectRoleEvent birthdaySelectRoleEvent = new BirthdaySelectRoleEvent();
		birthdaySelectRoleEvent.i_role_id = value;
		bool b_if_selected_role = BirthdayModel.Instance.IsRoleSelected(value);
		birthdaySelectRoleEvent.b_if_selected_role = b_if_selected_role;
		int birthdayCount = BirthdayModel.Instance.GetBirthdayCount();
		birthdaySelectRoleEvent.i_birthday_count = birthdayCount + 1;
		birthdaySelectRoleEvent.i_trigger_type = 1;
		Nullable config = ConfigBirthDayByYear.GetConfig(BirthdayInfo.Year, true);
		BirthDay value2 = config.Value;
		birthdaySelectRoleEvent.bird_round_id = value2.Id;
		LogReportController.Instance.LogReport(birthdaySelectRoleEvent);
	}

	private void OnReturnBtnClick()
	{
		if (!IsClickBtn)
		{
			CloseMe();
			IsClickBtn = true;
		}
	}

	private void OnClickGotoButton()
	{
		if (!IsClickBtn)
		{
			RecordBirthdaySelectRole();
			UiManager.Instance.CloseAndOpenView(ViewInfo.Name, EUiViewName.BirthdayLetterView, BirthdayInfo, (bool _) =>
			{
				UiManager.Instance.CloseView(EUiViewName.BirthdayRoleSelectView);
			});
			IsClickBtn = true;
		}
	}
}
