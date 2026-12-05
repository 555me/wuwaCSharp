using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using CSharpScript.Launcher.BaseConfig;

namespace CSharpScript.Launcher.HotPatchKuroSdk;

public class SdkReportData
{
	public bool IfGlobalSdk;

	protected Dictionary<string, string>? EventData;

	public SdkReportData(Dictionary<string, string>? eventData)
	{
		EventData = eventData;
		IfGlobalSdk = BaseConfigController.Instance.GetPublicValue("SdkArea") != "CN";
	}

	public virtual string GetEventName()
	{
		LauncherLog.Instance.Debug("当前LogReport没有重写EventName,请重写EventName", default(ReadOnlySpan<(string, object)>));
		return "";
	}

	protected virtual string GetEventDataJson()
	{
		if (EventData == null)
		{
			return "{}";
		}
		int count = EventData.Count;
		if (count == 0)
		{
			return "{}";
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append('{');
		int num = 0;
		foreach (KeyValuePair<string, string> eventDatum in EventData)
		{
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(5, 2, stringBuilder2);
			handler.AppendLiteral("\"");
			handler.AppendFormatted(eventDatum.Key);
			handler.AppendLiteral("\":\"");
			handler.AppendFormatted(eventDatum.Value);
			handler.AppendLiteral("\"");
			stringBuilder2.Append(ref handler);
			if (count - 1 != num)
			{
				stringBuilder.Append(',');
			}
			num++;
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	public string GetReportString()
	{
		string text = JsonSerializer.Serialize(new Dictionary<string, string>
		{
			{
				"eventName",
				GetEventName()
			},
			{
				"eventParams",
				GetEventDataJson()
			}
		});
		LauncherLog.Instance.Info("上报埋点信息", ("finalJson", (object)text));
		return text;
	}
}
