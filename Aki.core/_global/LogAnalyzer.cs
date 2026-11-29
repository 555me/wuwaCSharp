using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using CSharpScript.Typing;
using UnrealEngine;
using UnrealEngine.Bulitin.Utils;

public class LogAnalyzer : Singleton
{
	private const int STATISTICS_INTERVAL = 600000;

	private const double STATISTICS_MESSAGE_ERRO_THRESHOLD = 0.01;

	private const int STATISTICS_THRESHOLD = 10;

	private const int STATISTICS_MODULE_TOP_NUM = 10;

	private const int STATISTICS_ENGINE_CATEGORY_TOP_NUM = 10;

	private const int STATISTICS_AUTHOR_TOP_NUM = 10;

	private const int STATISTICS_MESSAGE_TOP_NUM = 10;

	private const int REPORT_INTERVAL = 60000;

	private const ELogLevel REPORT_LEVEL = ELogLevel.Error;

	private const int REPORT_NUM = 10;

	private const int SIMPLIFY_REPORT_NUM = 100;

	private const int SIMPLIFY_REPORT_MESSAGE_MAX_LENGTH = 100;

	private const string REPLACE_BRANCH_WORD = "branch_";

	private int[] LevelStatistics = Array.Empty<int>();

	private int[] ModuleStatistics = Array.Empty<int>();

	private readonly Dictionary<FName, int> EngineCategoryStatistics = new Dictionary<FName, int>();

	private int[] AuthorStatistics = Array.Empty<int>();

	private readonly Dictionary<string, int> MessageStatistics = new Dictionary<string, int>();

	private TimerHandle? StatisticsTimer;

	private TimerHandle? ReportTimer;

	private int ReportCount;

	private readonly Dictionary<string, int> SimplifyReports = new Dictionary<string, int>();

	private int PlayerId;

	private string P4Version;

	private string Branch;

	private readonly Stat StatisticsStat = Stat.Create("LogAnalyzer.Statistics");

	private readonly Stat ReportStat = Stat.Create("LogAnalyzer.Report");

	private readonly Stat CountStat = Stat.Create("LogAnalyzer.Count");

	private readonly Stat TrackStat = Stat.Create("LogAnalyzer.Track");

	private static LogAnalyzer? _instance;

	public static LogAnalyzer Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new LogAnalyzer();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public void SetPlayerId(int playerId)
	{
		PlayerId = playerId;
	}

	public void SetP4Version(string version)
	{
		P4Version = version;
		Log.Instance.Info((ELogModule)6, (ELogAuthor)3, "P4Version信息", ("P4Version", (object)P4Version));
	}

	public string GetP4Version()
	{
		return P4Version;
	}

	public void SetBranch(string inBranch)
	{
		string text = inBranch;
		if (text.StartsWith("branch_"))
		{
			text = text.Substring("branch_".Length);
		}
		Branch = text;
		Log.Instance.Info((ELogModule)6, (ELogAuthor)3, "Branch信息", ("Branch", (object)Branch));
	}

	public string GetBranch()
	{
		return Branch;
	}

	public void Initialize(bool enable, string branch)
	{
		SetBranch(branch);
		if (enable)
		{
			InitCounter();
			InitReport();
			FLogDelegate val = DelegateUtils.ToManualReleaseDelegate<FLogDelegate>((Delegate)new Action<FName, int, string, string>(EngineLogHandle));
			bool flag = UKuroLogAnalyzerLibrary.Initialize(2, ref val, 4096);
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("结果", flag);
			buffer[1] = ("Branch", Branch);
			instance.Info((ELogModule)6, (ELogAuthor)3, "LogAnalyzer.Initialize", buffer);
		}
	}

	public void Clear()
	{
		bool flag = UKuroLogAnalyzerLibrary.Clear();
		Log.Instance.Info((ELogModule)6, (ELogAuthor)3, "LogAnalyzer.Clear", ("结果", (object)flag));
	}

	private void InitCounter()
	{
		Log.Instance.Delegate = Count;
		int num = Enum.GetNames(typeof(ELogLevel)).Length;
		LevelStatistics = new int[num];
		int num2 = Enum.GetNames(typeof(ELogAuthor)).Length;
		AuthorStatistics = new int[num2];
		int num3 = Enum.GetNames(typeof(ELogModule)).Length;
		ModuleStatistics = new int[num3];
		if (StatisticsTimer != null)
		{
			TimerSystem.Instance.Remove(StatisticsTimer);
			StatisticsTimer = null;
		}
		int num4 = 0;
		StatisticsTimer = TimerSystem.GameplayTimeInstance.Forever((float delta) =>
		{
			//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_0248: Unknown result type (might be due to invalid IL or missing references)
			num4++;
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("num", num4);
			buffer[1] = ("detail", LevelStatistics);
			instance.Warn((ELogModule)6, (ELogAuthor)1, "日志级别统计", buffer);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append('{');
			for (int i = 0; i < LevelStatistics.Length; i++)
			{
				if (i > 0)
				{
					stringBuilder.Append(',');
				}
				stringBuilder.Append('"');
				stringBuilder.Append(i);
				stringBuilder.Append("\":");
				stringBuilder.Append(LevelStatistics[i]);
				LevelStatistics[i] = 0;
			}
			stringBuilder.Append('}');
			Track("log_level_report", new LogReportRecord(PlayerId, num4, stringBuilder));
			List<(ELogModule, int)> list = new List<(ELogModule, int)>();
			for (int j = 0; j < ModuleStatistics.Length; j++)
			{
				int num5 = ModuleStatistics[j];
				if (num5 > 10)
				{
					list.Add(((ELogModule)j, num5));
				}
				ModuleStatistics[j] = 0;
			}
			if (list.Count > 0)
			{
				list.Sort(((ELogModule, int) a, (ELogModule, int) b) => b.Item2.CompareTo(a.Item2));
				KeepTop(list, 10);
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("num", num4);
				buffer2[1] = ("detail", list);
				instance2.Warn((ELogModule)6, (ELogAuthor)1, "模块输出统计", buffer2);
				StringBuilder stringBuilder2 = new StringBuilder();
				stringBuilder2.Append('{');
				for (int num6 = 0; num6 < list.Count; num6++)
				{
					if (num6 > 0)
					{
						stringBuilder2.Append(',');
					}
					(ELogModule, int) tuple = list[num6];
					stringBuilder2.Append('"');
					stringBuilder2.Append(ELogModuleExtensions.ToEnumString(tuple.Item1));
					stringBuilder2.Append("\":");
					stringBuilder2.Append(tuple.Item2);
				}
				stringBuilder2.Append('}');
				Track("log_module_report", new LogReportRecord(PlayerId, num4, stringBuilder2));
			}
			List<(FName, int)> list2 = new List<(FName, int)>();
			foreach (KeyValuePair<FName, int> engineCategoryStatistic in EngineCategoryStatistics)
			{
				if (engineCategoryStatistic.Value > 10)
				{
					list2.Add((engineCategoryStatistic.Key, engineCategoryStatistic.Value));
				}
			}
			EngineCategoryStatistics.Clear();
			if (list2.Count > 0)
			{
				list2.Sort(((FName, int) a, (FName, int) b) => b.Item2.CompareTo(a.Item2));
				KeepTop(list2, 10);
				Log instance3 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
				buffer3[0] = ("num", num4);
				buffer3[1] = ("detail", list2);
				instance3.Warn((ELogModule)6, (ELogAuthor)1, "Category输出统计", buffer3);
				StringBuilder stringBuilder3 = new StringBuilder();
				stringBuilder3.Append('{');
				for (int num7 = 0; num7 < list2.Count; num7++)
				{
					if (num7 > 0)
					{
						stringBuilder3.Append(',');
					}
					(FName, int) tuple2 = list2[num7];
					stringBuilder3.Append('"');
					stringBuilder3.Append(LogRecordJsonWriter.EscapeJsString(((object)tuple2.Item1/*cast due to constrained. prefix*/).ToString()));
					stringBuilder3.Append("\":");
					stringBuilder3.Append(tuple2.Item2);
				}
				stringBuilder3.Append('}');
				Track("log_engine_category_report", new LogReportRecord(PlayerId, num4, stringBuilder3));
			}
			List<(string, int)> list3 = new List<(string, int)>();
			for (int num8 = 0; num8 < AuthorStatistics.Length; num8++)
			{
				int num9 = AuthorStatistics[num8];
				if (num9 > 10)
				{
					list3.Add((LogDefine.logAuthorInfo[num8].Item1, num9));
				}
			}
			for (int num10 = 0; num10 < AuthorStatistics.Length; num10++)
			{
				AuthorStatistics[num10] = 0;
			}
			if (list3.Count > 0)
			{
				list3.Sort(((string, int) a, (string, int) b) => b.Item2.CompareTo(a.Item2));
				KeepTop(list3, 10);
				Log instance4 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer4 = default;
				buffer4[0] = ("num", num4);
				buffer4[1] = ("detail", list3);
				instance4.Warn((ELogModule)6, (ELogAuthor)1, "作者输出统计", buffer4);
				StringBuilder stringBuilder4 = new StringBuilder();
				stringBuilder4.Append('{');
				for (int num11 = 0; num11 < list3.Count; num11++)
				{
					if (num11 > 0)
					{
						stringBuilder4.Append(',');
					}
					(string, int) tuple3 = list3[num11];
					stringBuilder4.Append('"');
					stringBuilder4.Append(LogRecordJsonWriter.EscapeJsString(tuple3.Item1));
					stringBuilder4.Append("\":");
					stringBuilder4.Append(tuple3.Item2);
				}
				stringBuilder4.Append('}');
				Track("log_author_report", new LogReportRecord(PlayerId, num4, stringBuilder4));
			}
			double num12 = (double)delta * 0.01;
			List<(string, int)> list4 = new List<(string, int)>();
			List<(string, int)> list5 = new List<(string, int)>();
			foreach (KeyValuePair<string, int> messageStatistic in MessageStatistics)
			{
				int value = messageStatistic.Value;
				if ((double)value > num12)
				{
					list4.Add((messageStatistic.Key, value));
				}
				else if (value > 10)
				{
					list5.Add((messageStatistic.Key, value));
				}
			}
			MessageStatistics.Clear();
			if (list4.Count > 0)
			{
				Log instance5 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer5 = default;
				buffer5[0] = ("num", num4);
				buffer5[1] = ("detail", list4);
				instance5.Error((ELogModule)6, (ELogAuthor)1, "日志输出过多", buffer5);
			}
			if (list5.Count > 0)
			{
				list5.Sort(((string, int) a, (string, int) b) => b.Item2.CompareTo(a.Item2));
				KeepTop(list5, 10);
				Log instance6 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer6 = default;
				buffer6[0] = ("num", num4);
				buffer6[1] = ("detail", list5);
				instance6.Warn((ELogModule)6, (ELogAuthor)1, "日志输出统计", buffer6);
				StringBuilder stringBuilder5 = new StringBuilder();
				stringBuilder5.Append('{');
				for (int num13 = 0; num13 < list5.Count; num13++)
				{
					if (num13 > 0)
					{
						stringBuilder5.Append(',');
					}
					(string, int) tuple4 = list5[num13];
					stringBuilder5.Append('"');
					stringBuilder5.Append(num13);
					stringBuilder5.Append("\":{\"Msg\":\"");
					stringBuilder5.Append(LogRecordJsonWriter.EscapeJsString(tuple4.Item1));
					stringBuilder5.Append("\",\"Count\":");
					stringBuilder5.Append(tuple4.Item2);
					stringBuilder5.Append('}');
				}
				stringBuilder5.Append('}');
				Track("log_message_report", new LogReportRecord(PlayerId, num4, stringBuilder5));
			}
		}, 600000f, 1f, null, "LogAnalyzer.StatisticsTimer", needCheckMaxInterval: false);
	}

	private void InitReport()
	{
		if (ReportTimer != null)
		{
			TimerSystem.Instance.Remove(ReportTimer);
			ReportTimer = null;
		}
		int num = 0;
		ReportTimer = TimerSystem.Instance.Forever((float _) =>
		{
			num++;
			ReportCount = 0;
			if (SimplifyReports.Count != 0)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append('{');
				int num2 = 0;
				foreach (KeyValuePair<string, int> simplifyReport in SimplifyReports)
				{
					if (num2 > 0)
					{
						stringBuilder.Append(',');
					}
					stringBuilder.Append('"');
					stringBuilder.Append(num2);
					stringBuilder.Append("\":{\"Msg\":\"");
					stringBuilder.Append(LogRecordJsonWriter.EscapeJsString(simplifyReport.Key));
					stringBuilder.Append("\",\"Count\":");
					stringBuilder.Append(simplifyReport.Value);
					stringBuilder.Append('}');
					num2++;
				}
				stringBuilder.Append('}');
				SimplifyReports.Clear();
				Track("log_report", new LogReportRecord(PlayerId, num, stringBuilder, P4Version, Branch));
			}
		}, 60000f);
	}

	private void Count(int id, ELogLevel level, ELogModule module, ELogAuthor author, string message, UnsafeStringBuilder? context, string stack)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		LogInternal(ts: true, id, level, module, author, null, message, context, stack);
	}

	public bool NeedLogContext(ELogLevel level)
	{
		if (level > ELogLevel.Error)
		{
			return false;
		}
		if (ReportCount < 10)
		{
			return true;
		}
		return false;
	}

	private void LogInternal(bool ts, int id, ELogLevel level, ELogModule module, ELogAuthor author, string? format, string message, UnsafeStringBuilder? context, string stack, Nullable engineCategory = null)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected I4, but got Unknown
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		LevelStatistics[(int)level]++;
		int num = (int)module;
		if ((uint)num < (uint)ModuleStatistics.Length)
		{
			ModuleStatistics[num]++;
		}
		AuthorStatistics[author]++;
		if (ts)
		{
			IncreaseCount(MessageStatistics, message);
		}
		else
		{
			IncreaseCount(MessageStatistics, format);
			IncreaseCount(EngineCategoryStatistics, engineCategory.Value);
		}
		if (level > ELogLevel.Error)
		{
			return;
		}
		if (ReportCount < 10)
		{
			ReportCount++;
			string msg = message;
			string context2;
			if (!ts && message != format)
			{
				msg = format;
				context2 = "{\"0\":{\"Key\":\"0\",\"Value\":\"" + LogRecordJsonWriter.EscapeJsString(message) + "\"}}";
			}
			else
			{
				context2 = ((object)context)?.ToString();
			}
			Track("log", new LogRecord(P4Version, Branch, PlayerId, id, level, module, engineCategory.HasValue ? ((object)engineCategory.GetValueOrDefault()/*cast due to constrained. prefix*/).ToString() : null, LogDefine.logAuthorInfo[author].Item1, msg, context2, stack));
		}
		else if (SimplifyReports.Count < 100)
		{
			string key;
			if (ts)
			{
				key = ((message.Length > 100) ? message.Substring(0, 100) : message);
			}
			else
			{
				key = format;
			}
			IncreaseCount(SimplifyReports, key);
		}
	}

	private static void IncreaseCount<TKey>(Dictionary<TKey, int> statistics, TKey key) where TKey : notnull
	{
		CollectionsMarshal.GetValueRefOrAddDefault(statistics, key, out var _)++;
	}

	private static void KeepTop<T>(List<T> list, int maxCount)
	{
		if (list.Count > maxCount)
		{
			list.RemoveRange(maxCount, list.Count - maxCount);
		}
	}

	private bool Track(string eventName, ILogRecord content)
	{
		string text = LogRecordJsonWriter.Write(content);
		if (string.IsNullOrEmpty(text))
		{
			return false;
		}
		FThinkingAnalyticsForCSharp.Track(eventName, text, 0);
		FKuroAnalyticsForCSharp.Track(eventName, text, 0);
		return true;
	}

	private void EngineLogHandle(FName category, int verbosity, string format, string message)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		ELogLevel eLogLevel;
		switch ((ELogVerbosity)verbosity)
		{
		case ELogVerbosity.Fatal:
		case ELogVerbosity.Error:
			eLogLevel = ELogLevel.Error;
			break;
		case ELogVerbosity.Warning:
			eLogLevel = ELogLevel.Warn;
			break;
		default:
			eLogLevel = ELogLevel.Info;
			break;
		}
		ELogLevel eLogLevel2 = eLogLevel;
		if (eLogLevel2 != ELogLevel.Info)
		{
			LogInternal(ts: false, Log.Instance.GenLogId(), eLogLevel2, (ELogModule)0, (ELogAuthor)0, format, message, null, string.Empty, category);
		}
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		LogAnalyzer? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static LogAnalyzer()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
