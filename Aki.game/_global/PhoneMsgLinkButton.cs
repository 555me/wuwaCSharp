using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.PhoneMessage;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class PhoneMsgLinkButton : UiPanelBase
{
	protected PhoneMsgChatData? Data;

	private Nullable attachmentConfig;

	private int InfoId;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUITexture))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnBtnPhoneCardClick)) };
	}

	public void RefreshContent(string textKey, int infoId, PhoneMsgChatData data)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		LguiUtil.Instance.SetLocalTextNew(GetText(1), textKey);
		InfoId = infoId;
		Data = data;
		attachmentConfig = ConfigPhoneMessageAttachmentById.GetConfig(data.ContentNum, true);
		ref Nullable reference = ref attachmentConfig;
		object obj;
		if (!reference.HasValue)
		{
			obj = null;
		}
		else
		{
			PhoneMessageAttachment valueOrDefault = reference.GetValueOrDefault();
			obj = valueOrDefault.Type;
		}
		string text = (string)obj;
		if (text == "InformationView")
		{
			string resourcePath = UiResourceConfig.Instance.GetResourcePath("T_PhoneSystemCardIcon");
			SetTextureByPath(resourcePath, GetTexture(3));
		}
		else if (text == "CoordinateTeleport")
		{
			string resourcePath2 = UiResourceConfig.Instance.GetResourcePath("T_PhoneSystemCardIcon02");
			SetTextureByPath(resourcePath2, GetTexture(3));
		}
	}

	public void RefreshCoordinateContent(PhoneMsgChatData data)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		attachmentConfig = ConfigPhoneMessageAttachmentById.GetConfig(data.ContentNum, true);
		ref Nullable reference = ref attachmentConfig;
		int accessPathId;
		if (!reference.HasValue)
		{
			accessPathId = 0;
		}
		else
		{
			PhoneMessageAttachment valueOrDefault = reference.GetValueOrDefault();
			accessPathId = valueOrDefault.CoordinateTeleportId;
		}
		string coordinateMarkName = GetCoordinateMarkName(accessPathId);
		LguiUtil.Instance.SetLocalTextNew(GetText(1), coordinateMarkName);
		LguiUtil.Instance.SetLocalTextNew(GetText(2), "PhoneSystem_ClickToMap");
		string resourcePath = UiResourceConfig.Instance.GetResourcePath("T_PhoneSystemCardIcon02");
		SetTextureByPath(resourcePath, GetTexture(3));
	}

	private string GetCoordinateMarkName(int accessPathId)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		if (accessPathId <= 0)
		{
			return "";
		}
		Nullable accessPathConfig = SkipInterfaceConfig.Instance.GetAccessPathConfig(accessPathId);
		if (accessPathConfig.HasValue)
		{
			AccessPath value = accessPathConfig.Value;
			if (!string.IsNullOrEmpty(value.Val1))
			{
				value = accessPathConfig.Value;
				if (!int.TryParse(value.Val1, out var result))
				{
					return "";
				}
				Nullable config = ConfigDynamicMapMarkByMarkId.GetConfig(result, true);
				if (config.HasValue)
				{
					DynamicMapMark value2 = config.Value;
					return value2.MarkTitle;
				}
				Nullable configMark = MapConfig.Instance.GetConfigMark(result);
				if (configMark.HasValue)
				{
					MapMark value3 = configMark.Value;
					return value3.MarkTitle;
				}
				return "";
			}
		}
		return "";
	}

	private void OnBtnPhoneCardClick()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		ref Nullable reference = ref attachmentConfig;
		object obj;
		if (!reference.HasValue)
		{
			obj = null;
		}
		else
		{
			PhoneMessageAttachment valueOrDefault = reference.GetValueOrDefault();
			obj = valueOrDefault.Type;
		}
		string text = (string)obj;
		if (text == "InformationView")
		{
			OnBtnPhoneCardClickInfo();
		}
		else if (text == "CoordinateTeleport")
		{
			OnBtnPhoneCardClickCoordinate();
		}
	}

	private void OnBtnPhoneCardClickInfo()
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		InfoDisplayController.Instance.OpenInfoDisplay(InfoId);
		PhoneMsgShortMsgData phoneMsgShortMsgDataByShortMsgId = PhoneMsgModel.Instance.GetPhoneMsgShortMsgDataByShortMsgId(Data.ShortMessageId);
		Nullable phoneMsgConfig = PhoneMsgConfig.Instance.GetPhoneMsgConfig(Data.ShortMessageId);
		if (phoneMsgShortMsgDataByShortMsgId != null && phoneMsgConfig.HasValue)
		{
			OnClickShortMessageLogEvent onClickShortMessageLogEvent = new OnClickShortMessageLogEvent();
			onClickShortMessageLogEvent.i_id = Data.ShortMessageId;
			onClickShortMessageLogEvent.i_type = (Data.IsGroupChat ? 1 : 2);
			ShortMessage value = phoneMsgConfig.Value;
			onClickShortMessageLogEvent.i_role_id = value.WhichChat;
			onClickShortMessageLogEvent.l_received_time = phoneMsgShortMsgDataByShortMsgId.UnLockTime;
			onClickShortMessageLogEvent.i_config_id = InfoId;
			LogReportController.Instance.LogReport(onClickShortMessageLogEvent);
		}
	}

	private void OnBtnPhoneCardClickCoordinate()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		PhoneMessageAttachment value = attachmentConfig.Value;
		SkipTaskManager.RunByConfigId(value.CoordinateTeleportId);
	}
}
