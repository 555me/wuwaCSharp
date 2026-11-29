using System;
using System.Collections.Generic;
using Aki.Config;
using UnrealEngine;

public class MailImportantDropDownItem : MailDropDownItem
{
	public MailImportantDropDownItem(UUIItem uiItem)
		: base(uiItem)
	{
	}

	public override MailData[] GetFilteredMailList()
	{
		List<MailData> importantMails = MailModel.Instance.GetImportantMails();
		Log instance = Log.Instance;
		(string, object) reference = ("length", importantMails?.Count);
		instance.Info((ELogModule)58, (ELogAuthor)28, "邮件界面：获取重要邮件", new ReadOnlySpan<(string, object)>(in reference));
		return importantMails.ToArray();
	}

	public override string GetTitleText()
	{
		return GetFilteredMailList().Length.ToString();
	}

	protected override void OnShowDropDownItemBase(MailFilter data)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(1), data.Name);
		SetMailCount(GetTitleText());
	}
}
