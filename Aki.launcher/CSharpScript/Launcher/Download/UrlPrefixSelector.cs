using System;
using System.Collections.Generic;
using CSharpScript.Launcher.BaseConfig;
using CSharpScript.Launcher.Util;
using UnrealEngine;

namespace CSharpScript.Launcher.Download;

public class UrlPrefixSelector : Singleton
{
	private const float INLINE_SPEED_RATIO = 0.8f;

	private const float INLINE_PRICE_RATIO = 0.2f;

	private const float TEST_TIME = 5f;

	private const long BigIntZero = 0L;

	private const long BigIntKb = 1024L;

	private List<UrlPrefixInfo>? PrimaryUrlList;

	private float SpeedRatio;

	private float PriceRatio;

	private string LastFormulaName = "client_builtin";

	private readonly Dictionary<string, double> LastRawValueMap = new Dictionary<string, double>();

	private static UrlPrefixSelector? _instance;

	public static UrlPrefixSelector Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new UrlPrefixSelector();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public void Init()
	{
		if (PrimaryUrlList == null)
		{
			InitInternal(ManagePrimary(), BaseConfigController.Instance.GetSpeedRatio().HasValue ? BaseConfigController.Instance.GetSpeedRatio().Value : 0.8f, BaseConfigController.Instance.GetPriceRatio().HasValue ? BaseConfigController.Instance.GetPriceRatio().Value : 0.2f);
		}
	}

	private Dictionary<string, int> ManagePrimary()
	{
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		List<ICdnUrlData> cdnUrl = BaseConfigController.Instance.GetCdnUrl();
		if (cdnUrl != null)
		{
			for (int i = 0; i < cdnUrl.Count; i++)
			{
				ICdnUrlData cdnUrlData = cdnUrl[i];
				string url = cdnUrlData.url;
				string weight = cdnUrlData.weight;
				dictionary[url] = int.Parse(weight);
			}
		}
		return dictionary;
	}

	public void SetUrl(string primaryUrl, float speedRatio, float priceRatio)
	{
		LauncherLog instance = LauncherLog.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("primary", primaryUrl);
		buffer[1] = ("speedRatio", speedRatio);
		buffer[2] = ("priceRatio", priceRatio);
		instance.Info("设置远程前缀参数", buffer);
		HotPatchLog hotPatchLog = new HotPatchLog();
		hotPatchLog.s_step_id = "set_remote_prefix";
		hotPatchLog.s_step_result = $"{primaryUrl}|{speedRatio}|{priceRatio}";
		HotPatchLogReport.Instance.Report(hotPatchLog);
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		if (!string.IsNullOrEmpty(primaryUrl))
		{
			string text = primaryUrl.Trim();
			if (text != "")
			{
				string[] array = text.Split(';');
				for (int i = 0; i < array.Length; i++)
				{
					string[] array2 = array[i].Split(',');
					if (array2.Length >= 2)
					{
						dictionary[array2[0].Trim()] = int.Parse(array2[1].Trim());
					}
				}
			}
		}
		InitInternal(dictionary, speedRatio, priceRatio);
	}

	private void InitInternal(Dictionary<string, int> primaryUrlMap, float speedRatio, float priceRatio)
	{
		if (primaryUrlMap.Count > 0)
		{
			List<UrlPrefixInfo> list = new List<UrlPrefixInfo>();
			int num = 0;
			float evalTime = GetEvalTime();
			foreach (KeyValuePair<string, int> item in primaryUrlMap)
			{
				string key = item.Key;
				int value = item.Value;
				UrlPrefixInfo urlPrefixInfo = new UrlPrefixInfo();
				urlPrefixInfo.Address = key;
				urlPrefixInfo.Price = value;
				urlPrefixInfo.OriginOrder = num++;
				urlPrefixInfo.EvalPoint = 0;
				urlPrefixInfo.IsEvaluated = false;
				urlPrefixInfo.RemainDownloadTime = evalTime;
				urlPrefixInfo.DownloadedSize = 0L;
				urlPrefixInfo.Speed = 0;
				list.Add(urlPrefixInfo);
			}
			ShuffleOrSortByOrigin(list);
			PrimaryUrlList = list;
		}
		if (primaryUrlMap.Count == 0)
		{
			PrimaryUrlList = new List<UrlPrefixInfo>();
		}
		SpeedRatio = ((speedRatio != 0f) ? speedRatio : 0.8f);
		PriceRatio = ((priceRatio != 0f) ? priceRatio : 0.2f);
	}

	public void Reset()
	{
		if (PrimaryUrlList != null)
		{
			float evalTime = GetEvalTime();
			for (int i = 0; i < PrimaryUrlList.Count; i++)
			{
				UrlPrefixInfo urlPrefixInfo = PrimaryUrlList[i];
				urlPrefixInfo.DownloadedSize = 0L;
				urlPrefixInfo.Speed = 0;
				urlPrefixInfo.RemainDownloadTime = evalTime;
				urlPrefixInfo.EvalPoint = 0;
				urlPrefixInfo.IsEvaluated = false;
			}
			if (PrimaryUrlList.Count > 1)
			{
				ShuffleOrSortByOrigin(PrimaryUrlList);
			}
		}
	}

	public void Evaluated(long remainKb, int remainFileCount)
	{
		if (PrimaryUrlList == null)
		{
			return;
		}
		LastFormulaName = "client_builtin";
		LastRawValueMap.Clear();
		ICdnScoreCfg cdnScoreCfg = BaseConfigController.Instance.GetCdnScoreCfg();
		CdnScoreSelectionResult cdnScoreSelectionResult = CdnScoreFormula.Select(cdnScoreCfg);
		string reason = cdnScoreSelectionResult.Reason;
		ICdnScoreFormula formula = cdnScoreSelectionResult.Formula;
		bool flag = false;
		if (formula != null)
		{
			string text = ApplyCdnScoreFormula(formula, remainKb, remainFileCount);
			if (text != null)
			{
				reason = text;
				LauncherLog.Instance.Info("CDN评分公式执行失败，回退客户端默认公式", ("error", (object)text));
			}
			else
			{
				LastFormulaName = formula.Name;
				flag = true;
			}
		}
		ReportCdnScoreSelection(cdnScoreCfg?.UsedCandidate, reason, flag, remainKb, remainFileCount, (!flag) ? "desc" : formula?.Order);
		if (PrimaryUrlList.Count > 1)
		{
			PrimaryUrlList.Sort((UrlPrefixInfo a, UrlPrefixInfo b) => (b.EvalPoint - a.EvalPoint == 0) ? (a.OriginOrder - b.OriginOrder) : (b.EvalPoint - a.EvalPoint));
		}
		if (PrimaryUrlList != null && PrimaryUrlList.Count > 0)
		{
			for (int num = 0; num < PrimaryUrlList.Count; num++)
			{
				UrlPrefixInfo urlPrefixInfo = PrimaryUrlList[num];
				LauncherLog instance = LauncherLog.Instance;
				_003C_003Ey__InlineArray7<(string, object)> buffer = default;
				buffer[0] = ("prefix", urlPrefixInfo.Address);
				buffer[1] = ("size", urlPrefixInfo.DownloadedSize);
				buffer[2] = ("speed", urlPrefixInfo.Speed);
				buffer[3] = ("price", urlPrefixInfo.Price);
				buffer[4] = ("originOrder", urlPrefixInfo.OriginOrder);
				buffer[5] = ("raw", GetLastRawValue(urlPrefixInfo.Address));
				buffer[6] = ("point", urlPrefixInfo.EvalPoint);
				instance.Info("整体完成评估", buffer);
			}
		}
	}

	public string GetLastFormulaName()
	{
		return LastFormulaName;
	}

	public double? GetLastRawValue(string address)
	{
		if (!LastRawValueMap.TryGetValue(address, out var value))
		{
			return null;
		}
		return value;
	}

	private void ReportCdnScoreSelection(string? usedCandidate, string reason, bool usedConfiguredFormula, long remainKb, int remainFileCount, string? order)
	{
		LauncherLog instance = LauncherLog.Instance;
		_003C_003Ey__InlineArray7<(string, object)> buffer = default;
		buffer[0] = ("source", usedConfiguredFormula ? "cdn_config" : "client_builtin");
		buffer[1] = ("selected", LastFormulaName);
		buffer[2] = ("used", usedCandidate);
		buffer[3] = ("reason", reason);
		buffer[4] = ("remainSize", remainKb);
		buffer[5] = ("fileCount", remainFileCount);
		buffer[6] = ("order", order);
		instance.Info("CDN评分公式选择结果", buffer);
		HotPatchLog hotPatchLog = new HotPatchLog();
		hotPatchLog.s_step_id = "cdn_score_cfg_select";
		Dictionary<string, object> value = new Dictionary<string, object>
		{
			{ "Selected", LastFormulaName },
			{ "Reason", reason },
			{ "Used", usedCandidate }
		};
		hotPatchLog.s_step_result = LauncherJson.Stringify(value);
		HotPatchLogReport.Instance.Report(hotPatchLog);
	}

	private string? ApplyCdnScoreFormula(ICdnScoreFormula formula, long remainKb, int remainFileCount)
	{
		if (PrimaryUrlList == null || PrimaryUrlList.Count == 0)
		{
			return null;
		}
		ENetworkType networkConnectionType = (ENetworkType)UKuroLauncherLibrary.GetNetworkConnectionType();
		List<(UrlPrefixInfo, double)> list = new List<(UrlPrefixInfo, double)>(PrimaryUrlList.Count);
		for (int i = 0; i < PrimaryUrlList.Count; i++)
		{
			UrlPrefixInfo urlPrefixInfo = PrimaryUrlList[i];
			Dictionary<string, double> vars = new Dictionary<string, double>
			{
				["speed"] = urlPrefixInfo.Speed,
				["weight"] = urlPrefixInfo.Price,
				["originOrder"] = urlPrefixInfo.OriginOrder,
				["remainSize"] = remainKb,
				["fileCount"] = remainFileCount,
				["networkType"] = ((networkConnectionType == ENetworkType.Cell) ? 1 : 0)
			};
			CdnScoreEvalResult cdnScoreEvalResult = CdnScoreFormula.Evaluate(formula, vars);
			if (cdnScoreEvalResult.Error != null)
			{
				return cdnScoreEvalResult.Error;
			}
			list.Add((urlPrefixInfo, cdnScoreEvalResult.Value.Value));
		}
		int sign = ((formula.Order == "asc") ? 1 : (-1));
		list.Sort(((UrlPrefixInfo Info, double Value) a, (UrlPrefixInfo Info, double Value) b) =>
		{
			double num2 = (a.Value - b.Value) * (double)sign;
			if (num2 < 0.0)
			{
				return -1;
			}
			return (num2 > 0.0) ? 1 : (a.Info.OriginOrder - b.Info.OriginOrder);
		});
		for (int num = 0; num < list.Count; num++)
		{
			list[num].Item1.EvalPoint = list.Count - num;
			LastRawValueMap[list[num].Item1.Address] = list[num].Item2;
		}
		return null;
	}

	public List<UrlPrefixInfo> GetPrimaryPrefixList()
	{
		if (PrimaryUrlList == null)
		{
			return new List<UrlPrefixInfo>();
		}
		ShuffleOrSortByOrigin(PrimaryUrlList);
		return PrimaryUrlList;
	}

	public List<string> GetAllPrefixList(bool bSorted = false)
	{
		if (PrimaryUrlList == null)
		{
			LauncherLog.Instance.Error("未初始化UrlPrefixSelector就调用了GetAllPrefixList", default(ReadOnlySpan<(string, object)>));
			return new List<string>();
		}
		if (bSorted && PrimaryUrlList.Count > 1)
		{
			PrimaryUrlList.Sort((UrlPrefixInfo a, UrlPrefixInfo b) => (b.EvalPoint - a.EvalPoint == 0) ? (a.OriginOrder - b.OriginOrder) : (b.EvalPoint - a.EvalPoint));
		}
		List<string> list = new List<string>();
		for (int num = 0; num < PrimaryUrlList.Count; num++)
		{
			list.Add(PrimaryUrlList[num].Address);
		}
		if (!bSorted && IsEvalShuffle())
		{
			ProcedureUtil.randomArray(list);
		}
		return list;
	}

	public float CalculateUrlPoint(int price, float downloadSpeed)
	{
		return downloadSpeed * SpeedRatio - (float)price * PriceRatio;
	}

	private IEvalNetworkConfig? GetEvalNetworkConfig()
	{
		IEvalConfig cdnEvalCfg = BaseConfigController.Instance.GetCdnEvalCfg();
		if (cdnEvalCfg == null)
		{
			return null;
		}
		if (UKuroLauncherLibrary.GetNetworkConnectionType() != 3)
		{
			return cdnEvalCfg.Broadband;
		}
		return cdnEvalCfg.Cellular;
	}

	public bool IsEvalShuffle()
	{
		return GetEvalNetworkConfig()?.Shuffle ?? true;
	}

	public float GetEvalTime()
	{
		float? num = GetEvalNetworkConfig()?.EvalTime;
		if (!num.HasValue || !(num.Value > 0f))
		{
			return 5f;
		}
		return num.Value;
	}

	public float GetSkipEvalSizeMb()
	{
		float? num = GetEvalNetworkConfig()?.SkipSize;
		if (!num.HasValue || !(num.Value > 0f))
		{
			return 0f;
		}
		return num.Value;
	}

	private void ShuffleOrSortByOrigin(List<UrlPrefixInfo> list)
	{
		if (IsEvalShuffle())
		{
			ProcedureUtil.randomArray(list);
		}
		else if (list.Count > 1)
		{
			list.Sort((UrlPrefixInfo a, UrlPrefixInfo b) => a.OriginOrder - b.OriginOrder);
		}
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		UrlPrefixSelector? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static UrlPrefixSelector()
	{
		StaticVariableRegister.RegisterAndExecute(CreateStaticDefaultValue, ResetStaticDefaultValue);
	}
}
