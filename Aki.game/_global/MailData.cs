using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class MailData : ScrollViewDataBase
{
	public string Id = "0";

	public int ConfigId;

	public int Time;

	public int FinishTime;

	public int Level = 1;

	public string Title = "";

	public string Content = "";

	public string Sender = "";

	public long ExpiryTime;

	public bool IsIntervalMail;

	public long IntervalExpiryTime;

	public PbMailAttachment[] AttachmentInfos = new PbMailAttachment[0];

	public long ReadTime;

	private EMailAttachment AttachmentStatus;

	private int MailScannedState;

	private string ShowMainContent = "";

	private string ShowSubContent = "";

	private int ShowSubIconId;

	private string ShowSubContentColor = "";

	private int ShowSubContentJumpId;

	private int ShowSubContentJumpParam;

	private int ShowSubContentJumpParam2;

	private string QuestionActiveId = "";

	private string SubTitle = "";

	private string SubUrl = "";

	private bool IsQuestion;

	private bool IfShowNewMail;

	private bool UseDefaultBrowser;

	private string QuestionPass = "";

	private bool IfLandscape = true;

	private bool NeedPlayerInfo;

	private int PlayerInfoFormatStyle;

	public bool IsFavorite;

	private int AddReason;

	public EMailAttachment GetAttachmentStatus()
	{
		return AttachmentStatus;
	}

	public void SetAttachmentStatus(EMailAttachment attachmentStatus)
	{
		AttachmentStatus = attachmentStatus;
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("MailId", Id);
		buffer[1] = ("attachmentStatus", attachmentStatus);
		instance.Info((ELogModule)58, (ELogAuthor)28, "邮件详情：设置附件领取状态", (ReadOnlySpan<(string, object)>)buffer);
	}

	public bool GetWasScanned()
	{
		return MailScannedState == 1;
	}

	public void SetWasScanned(int scanned)
	{
		MailScannedState = ((scanned == 1) ? scanned : 0);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("MailId", Id);
		buffer[1] = ("scanned", scanned);
		instance.Info((ELogModule)58, (ELogAuthor)28, "邮件详情：设置阅读状态", (ReadOnlySpan<(string, object)>)buffer);
	}

	public void SetShowSubIconId(int iconId)
	{
		ShowSubIconId = iconId;
	}

	public void SetShowSubContentColor(string color)
	{
		ShowSubContentColor = color;
	}

	public void SetShowSubContentJumpId(int jumpId)
	{
		ShowSubContentJumpId = jumpId;
	}

	public void SetShowSubContentJumpParam(int jumpParam)
	{
		ShowSubContentJumpParam = jumpParam;
	}

	public void SetShowSubContentJumpParam2(int jumpParam2)
	{
		ShowSubContentJumpParam2 = jumpParam2;
	}

	public void SetQuestionActiveId(string questionId)
	{
		QuestionActiveId = questionId;
	}

	public void SetSubTitle(string title)
	{
		SubTitle = title;
	}

	public void SetSubUrl(string url)
	{
		SubUrl = url;
	}

	public void SetIsQuestion(bool isQuestion)
	{
		IsQuestion = isQuestion;
	}

	public void SetIfShowNewMail(bool show)
	{
		IfShowNewMail = show;
	}

	public void SetUseDefaultBrowser(bool use)
	{
		UseDefaultBrowser = use;
	}

	public void SetQuestionPass(string pass)
	{
		QuestionPass = pass;
	}

	public void SetIfLandscape(bool landscape)
	{
		IfLandscape = landscape;
	}

	public void SetNeedPlayerInfo(bool need)
	{
		NeedPlayerInfo = need;
	}

	public void SetPlayerInfoFormatStyle(int style)
	{
		PlayerInfoFormatStyle = style;
	}

	public int GetReceiveTime()
	{
		return Time;
	}

	public int GetMailLevel()
	{
		return Level;
	}

	public string GetTitle()
	{
		return Title;
	}

	public void SetText(string text)
	{
		Content = text;
		string[] array = text.Split(new string[1] { "@&&" }, StringSplitOptions.None);
		ShowMainContent = array[0];
		if (array.Length > 1)
		{
			PhraseExtraItem(array[1]);
		}
	}

	private void PhraseExtraItem(string subText)
	{
		ShowSubContentColor = "FFFFFFFF";
		ShowSubIconId = 0;
		ShowSubContentJumpId = 0;
		ShowSubContentJumpParam = 0;
		ShowSubContentJumpParam2 = 0;
		SubUrl = "";
		IsQuestion = false;
		QuestionActiveId = "";
		ShowSubContent = "";
		List<string> list = NoLinq.OrderByDescendingToList<string, int>((IEnumerable<string>)MailParamHandlerDefine.mailParamHandlerMapDefine.Keys, (Func<string, int>)((string text2) => text2.Length));
		List<string> list2 = new List<string>(list.Count);
		for (int num = 0; num < list.Count; num++)
		{
			list2.Add(Regex.Escape(list[num]));
		}
		string text = string.Join("|", list2);
		string[] array = new Regex("[,\\s;]+(?=(?:" + text + ")(?:=|[,\\s;]|$))").Split(subText);
		List<string> list3 = new List<string>(array.Length);
		for (int num2 = 0; num2 < array.Length; num2++)
		{
			if (array[num2].Length > 0)
			{
				list3.Add(array[num2]);
			}
		}
		foreach (string item in list3)
		{
			int num3 = item.IndexOf('=');
			string key = ((num3 != -1) ? item.Substring(0, num3) : item);
			if (MailParamHandlerDefine.mailParamHandlerMapDefine.TryGetValue(key, out IMailParamHandler value))
			{
				string value2 = ((num3 != -1) ? item.Substring(num3 + 1) : "");
				value.Handler(this, value2);
			}
			else
			{
				ShowSubContent += item;
			}
		}
	}

	public bool GetIfLandscape()
	{
		return IfLandscape;
	}

	public bool GetUseDefaultBrowser()
	{
		return UseDefaultBrowser;
	}

	public bool GetIfShowNewMail()
	{
		return IfShowNewMail;
	}

	public string GetText()
	{
		return ShowMainContent;
	}

	public string GetSubText()
	{
		return ShowSubContent;
	}

	public string GetQuestionPass()
	{
		return QuestionPass;
	}

	public int GetSubTextIconId()
	{
		return ShowSubIconId;
	}

	public string GetSubTextColor()
	{
		return ShowSubContentColor;
	}

	public bool IsQuestionMail()
	{
		return IsQuestion;
	}

	public string GetQuestionUrl()
	{
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		LoginModel instance = LoginModel.Instance;
		PlayerInfoModel instance2 = PlayerInfoModel.Instance;
		string stringConfig = ConfigCommonParamById.GetStringConfig("mail_question_key");
		string text = QuestionActiveId + instance2.GetId() + ";" + instance.GetServerId() + stringConfig;
		text = UKuroStaticLibrary.HashStringWithSHA1(text);
		LanguageDefine value = LanguageConfig.Instance.GetLanguageDefineByLanguageCode(LanguageSystem.Instance.PackageLanguage).Value;
		int questionnaireId = value.QuestionnaireId;
		return $"{SubUrl}?sojumpparm={instance2.GetId()?.ToString()};{instance.GetServerId()?.ToString()}&parmsign={text}&langv={questionnaireId}";
	}

	public string GetSubUrl()
	{
		string text = SubUrl;
		if (NeedPlayerInfo)
		{
			PublicUtil.EExternalUrlReason reason = ((PlayerInfoFormatStyle != 0) ? PublicUtil.EExternalUrlReason.MailH5 : PublicUtil.EExternalUrlReason.Mail);
			text = PublicUtil.Instance.GetExternalUrl(text, reason) ?? text;
			text = PublicUtil.Instance.GetExtendExternalUrl(text, !UseDefaultBrowser);
		}
		return text;
	}

	public string GetSubTitle()
	{
		return SubTitle;
	}

	public string GetLinkButtonTitle()
	{
		if (ShowSubContent.Length > 0)
		{
			return ShowSubContent;
		}
		return SubTitle;
	}

	public int GetSubContentJumpId()
	{
		return ShowSubContentJumpId;
	}

	public int GetSubContentJumpParam()
	{
		return ShowSubContentJumpParam;
	}

	public int GetSubContentJumpParam2()
	{
		return ShowSubContentJumpParam2;
	}

	public string GetSender()
	{
		return Sender;
	}

	public PbMailAttachment[] GetAttachmentInfo()
	{
		return AttachmentInfos;
	}

	public long GetExpiryTime()
	{
		return ExpiryTime;
	}

	public bool IsPastScheduledDeletionTime()
	{
		if (!IsIntervalMail)
		{
			return false;
		}
		long num = ((IntervalExpiryTime > 0) ? IntervalExpiryTime : ExpiryTime);
		if (num <= 0)
		{
			return false;
		}
		return TimeUtil.Instance.GetServerTimeStamp() / (double)TimeUtil.Instance.InverseMillisecond >= (double)num;
	}

	public bool NeedExpiredUnfavoriteConfirm()
	{
		if (IsIntervalMail && IsFavorite)
		{
			return IsPastScheduledDeletionTime();
		}
		return false;
	}

	public bool CanShowFavoriteControl()
	{
		if (GetWasScanned())
		{
			return GetAttachmentStatus() != EMailAttachment.AttachmentRemained;
		}
		return false;
	}

	public void SetFavorite(bool isFavorite)
	{
		IsFavorite = isFavorite;
	}

	public void SetAddReason(int reason)
	{
		AddReason = reason;
	}

	public int GetAddReason()
	{
		return AddReason;
	}
}
