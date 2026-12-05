using System;
using System.Collections.Generic;

public class MailParamHandlerDefine : IStaticVariableResetter
{
	public static Dictionary<string, IMailParamHandler> mailParamHandlerMapDefine;

	static MailParamHandlerDefine()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		mailParamHandlerMapDefine = new Dictionary<string, IMailParamHandler>
		{
			["iconId"] = new MailParamHandler((MailData instance, string value) =>
			{
				if (int.TryParse(value, out var result))
				{
					instance.SetShowSubIconId(result);
				}
			}),
			["color"] = new MailParamHandler((MailData instance, string value) =>
			{
				string showSubContentColor = (value.StartsWith("#") ? value.Substring(1) : value);
				instance.SetShowSubContentColor(showSubContentColor);
			}),
			["jumpId"] = new MailParamHandler((MailData instance, string value) =>
			{
				string[] array = value.Split('/');
				List<string> list = new List<string>(array.Length);
				for (int i = 0; i < array.Length; i++)
				{
					string text = array[i].Trim();
					if (text.Length > 0)
					{
						list.Add(text);
					}
				}
				string[] array2 = list.ToArray();
				if (array2.Length != 0 && int.TryParse(array2[0], out var result) && result > 0)
				{
					instance.SetShowSubContentJumpId(result);
				}
				if (array2.Length > 1 && int.TryParse(array2[1], out var result2))
				{
					instance.SetShowSubContentJumpParam(result2);
				}
				if (array2.Length > 2 && int.TryParse(array2[2], out var result3))
				{
					instance.SetShowSubContentJumpParam2(result3);
				}
			}),
			["jumpParam"] = new MailParamHandler((MailData instance, string value) =>
			{
				if (int.TryParse(value, out var result))
				{
					instance.SetShowSubContentJumpParam(result);
				}
			}),
			["jumpParam2"] = new MailParamHandler((MailData instance, string value) =>
			{
				if (int.TryParse(value, out var result))
				{
					instance.SetShowSubContentJumpParam2(result);
				}
			}),
			["url"] = new MailParamHandler((MailData instance, string value) =>
			{
				instance.SetSubUrl(value);
			}),
			["showNewMail"] = new MailParamHandler((MailData instance, string value) =>
			{
				instance.SetIfShowNewMail(show: true);
			}),
			["useDefaultBrowser"] = new MailParamHandler((MailData instance, string value) =>
			{
				instance.SetUseDefaultBrowser(use: true);
			}),
			["isWenjuanxing"] = new MailParamHandler((MailData instance, string value) =>
			{
				if (int.TryParse(value, out var result))
				{
					instance.SetIsQuestion(result == 1);
				}
			}),
			["wenjuanId"] = new MailParamHandler((MailData instance, string value) =>
			{
				instance.SetQuestionActiveId(value);
			}),
			["wenjuanTitle"] = new MailParamHandler((MailData instance, string value) =>
			{
				instance.SetSubTitle(value);
			}),
			["subTitle"] = new MailParamHandler((MailData instance, string value) =>
			{
				instance.SetSubTitle(value);
			}),
			["wenjuanPass"] = new MailParamHandler((MailData instance, string value) =>
			{
				instance.SetQuestionPass(value);
			}),
			["is_orientation"] = new MailParamHandler((MailData instance, string value) =>
			{
				instance.SetIfLandscape(value == "landscape");
			}),
			["needPlayerInfo"] = new MailParamHandler((MailData instance, string value) =>
			{
				instance.SetNeedPlayerInfo(need: true);
			}),
			["playerInfoFormatStyle"] = new MailParamHandler((MailData instance, string value) =>
			{
				if (int.TryParse(value, out var result))
				{
					instance.SetPlayerInfoFormatStyle(result);
				}
			})
		};
	}

	public static void ResetStaticDefaultValue()
	{
		mailParamHandlerMapDefine = null;
	}
}
