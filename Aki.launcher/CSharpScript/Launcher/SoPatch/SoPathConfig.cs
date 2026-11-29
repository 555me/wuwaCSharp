using System.Collections.Generic;
using System.Text.Json;

namespace CSharpScript.Launcher.SoPatch;

public class SoPathConfig
{
	private readonly SoVersion SoVer;

	public int CurVerNum => SoVer.CurVer;

	public bool IsValid => SoVer.CurVer >= 0;

	public int UpdateTime => SoVer.UpdateTime;

	private SoPathConfig(SoVersion soVer)
	{
		SoVer = soVer;
	}

	public (int, string, Dictionary<int, SoEnableInfo>) GetLatestAvailableVer(long deviceValue, string osVer, string manufacturer, string model)
	{
		Dictionary<int, SoEnableInfo> dictionary = new Dictionary<int, SoEnableInfo>(SoVer.CurVer);
		for (int num = SoVer.CurVer; num > 0; num--)
		{
			if (!SoVer.Versions.TryGetValue(num, out VersionInfo value) || value.PatchInfo == null)
			{
				continue;
			}
			SoEnableInfo soEnableInfo = new SoEnableInfo();
			soEnableInfo.IsPublished = value.IsPublished;
			dictionary.Add(num, soEnableInfo);
			if (!value.IsPublished)
			{
				continue;
			}
			bool flag = true;
			if (value.Filters != null && value.Filters.Count > 0)
			{
				for (int i = 0; i < value.Filters.Count; i++)
				{
					MobileFilter mobileFilter = value.Filters[i];
					if ((!string.IsNullOrEmpty(mobileFilter.OSVersion) && mobileFilter.OSVersion.Length > 0) || (!string.IsNullOrEmpty(mobileFilter.Manufacturer) && mobileFilter.Manufacturer.Length > 0) || (!string.IsNullOrEmpty(mobileFilter.Model) && mobileFilter.Model.Length > 0))
					{
						CheckConditions checkConditions = new CheckConditions();
						int num2 = 0;
						SoPatchDefine.CheckCondition(mobileFilter.OSVersion, osVer, checkConditions, num2++);
						SoPatchDefine.CheckCondition(mobileFilter.Manufacturer, manufacturer, checkConditions, num2++);
						SoPatchDefine.CheckCondition(mobileFilter.Model, model, checkConditions, num2++);
						if (checkConditions.Meet())
						{
							flag = false;
							break;
						}
					}
				}
				soEnableInfo.IsFilterMeet = !flag;
				if (!flag)
				{
					continue;
				}
			}
			if (value.Gray != null)
			{
				int num3 = (int)(deviceValue % value.Gray.Divisor);
				flag = num3 >= value.Gray.Down && num3 <= value.Gray.Up;
				soEnableInfo.Gray = (float)(value.Gray.Up - value.Gray.Down + 1) * 1f / (float)value.Gray.Divisor;
				soEnableInfo.IsGrayHit = flag;
				if (!flag)
				{
					continue;
				}
			}
			return (num, value.PatchInfo.Md5, dictionary);
		}
		return (-1, "", dictionary);
	}

	public (int, string) FindVerNum(string verStr, long deviceValue, string osVer, string manufacturer, string model)
	{
		if (verStr == null || verStr.Length <= 0)
		{
			return (-1, "");
		}
		foreach (KeyValuePair<int, VersionInfo> version in SoVer.Versions)
		{
			int key = version.Key;
			VersionInfo value = version.Value;
			if (value == null || value.PatchInfo == null || value.PatchInfo.Md5 != verStr)
			{
				continue;
			}
			if (!value.IsPublished)
			{
				return (-1, "");
			}
			bool flag = true;
			if (value.Filters != null && value.Filters.Count > 0)
			{
				for (int i = 0; i < value.Filters.Count; i++)
				{
					MobileFilter mobileFilter = value.Filters[i];
					if ((!string.IsNullOrEmpty(mobileFilter.OSVersion) && mobileFilter.OSVersion.Length > 0) || (!string.IsNullOrEmpty(mobileFilter.Manufacturer) && mobileFilter.Manufacturer.Length > 0) || (!string.IsNullOrEmpty(mobileFilter.Model) && mobileFilter.Model.Length > 0))
					{
						CheckConditions checkConditions = new CheckConditions();
						int num = 0;
						SoPatchDefine.CheckCondition(mobileFilter.OSVersion, osVer, checkConditions, num++);
						SoPatchDefine.CheckCondition(mobileFilter.Manufacturer, manufacturer, checkConditions, num++);
						SoPatchDefine.CheckCondition(mobileFilter.Model, model, checkConditions, num++);
						if (checkConditions.Meet())
						{
							flag = false;
							break;
						}
					}
				}
				if (!flag)
				{
					return (-1, "");
				}
			}
			if (value.Gray != null)
			{
				int num2 = (int)(deviceValue % value.Gray.Divisor);
				if (num2 < value.Gray.Down || num2 > value.Gray.Up)
				{
					return (-1, "");
				}
			}
			return (key, value.PatchInfo.DestHash);
		}
		return (-1, "");
	}

	public (int, string, string) GetFileInfo(int ver)
	{
		if (ver <= 0)
		{
			return (-1, "", "");
		}
		if (!SoVer.Versions.TryGetValue(ver, out VersionInfo value) || value.PatchInfo == null)
		{
			return (-1, "", "");
		}
		return (value.PatchInfo.Size, value.PatchInfo.Name, value.PatchInfo.Hash);
	}

	public static SoPathConfig Parse(string appParallel, string jsonStr)
	{
		SoVersion soVersion = new SoVersion();
		if (appParallel == null || appParallel.Trim().Length <= 0)
		{
			return new SoPathConfig(soVersion);
		}
		using JsonDocument jsonDocument = JsonDocument.Parse(jsonStr);
		JsonElement rootElement = jsonDocument.RootElement;
		int updateTime = -1;
		if (rootElement.TryGetProperty("UpdateTime", out var value) && value.ValueKind == JsonValueKind.Number && value.TryGetInt32(out var value2))
		{
			updateTime = value2;
		}
		soVersion.UpdateTime = updateTime;
		if (!rootElement.TryGetProperty("Infos", out var value3) || !value3.TryGetProperty(appParallel, out var value4))
		{
			return new SoPathConfig(soVersion);
		}
		int curVer = -1;
		if (value4.TryGetProperty("CurVer", out var value5) && value5.ValueKind == JsonValueKind.Number && value5.TryGetInt32(out var value6))
		{
			curVer = value6;
		}
		soVersion.CurVer = curVer;
		if (value4.TryGetProperty("Versions", out var value7) && value7.ValueKind == JsonValueKind.Object)
		{
			foreach (JsonProperty item in value7.EnumerateObject())
			{
				string name = item.Name;
				JsonElement value8 = item.Value;
				VersionInfo versionInfo = new VersionInfo();
				if (value8.TryGetProperty("VerNum", out var value9) && value9.ValueKind == JsonValueKind.Number && value9.TryGetInt32(out var value10))
				{
					versionInfo.VerNum = value10;
				}
				else
				{
					versionInfo.VerNum = -1;
				}
				if (value8.TryGetProperty("IsPublished", out var value11))
				{
					versionInfo.IsPublished = value11.ValueKind == JsonValueKind.True;
				}
				if (value8.TryGetProperty("Filters", out var value12) && value12.ValueKind == JsonValueKind.Array)
				{
					foreach (JsonElement item2 in value12.EnumerateArray())
					{
						MobileFilter mobileFilter = new MobileFilter();
						mobileFilter.OSVersion = ((item2.TryGetProperty("OSVersion", out var value13) && value13.ValueKind == JsonValueKind.String) ? (value13.GetString() ?? "") : "");
						mobileFilter.Manufacturer = ((item2.TryGetProperty("Manufacturer", out var value14) && value14.ValueKind == JsonValueKind.String) ? (value14.GetString() ?? "") : "");
						mobileFilter.Model = ((item2.TryGetProperty("Model", out var value15) && value15.ValueKind == JsonValueKind.String) ? (value15.GetString() ?? "") : "");
						versionInfo.Filters.Add(mobileFilter);
					}
				}
				if (value8.TryGetProperty("Gray", out var value16) && value16.ValueKind == JsonValueKind.Object)
				{
					GrayInfo grayInfo = new GrayInfo();
					grayInfo.Divisor = ((!value16.TryGetProperty("Divisor", out var value17) || value17.ValueKind != JsonValueKind.Number || !value17.TryGetInt32(out var value18)) ? 1 : value18);
					grayInfo.Down = ((value16.TryGetProperty("Down", out var value19) && value19.ValueKind == JsonValueKind.Number && value19.TryGetInt32(out var value20)) ? value20 : 0);
					grayInfo.Up = ((value16.TryGetProperty("Up", out var value21) && value21.ValueKind == JsonValueKind.Number && value21.TryGetInt32(out var value22)) ? value22 : 0);
					versionInfo.Gray = grayInfo;
				}
				if (value8.TryGetProperty("PatchInfo", out var value23) && value23.ValueKind == JsonValueKind.Object)
				{
					SoPatchFileInfo soPatchFileInfo = new SoPatchFileInfo();
					soPatchFileInfo.Name = ((value23.TryGetProperty("Name", out var value24) && value24.ValueKind == JsonValueKind.String) ? (value24.GetString() ?? "") : "");
					soPatchFileInfo.Size = ((value23.TryGetProperty("Size", out var value25) && value25.ValueKind == JsonValueKind.Number && value25.TryGetInt32(out var value26)) ? value26 : 0);
					soPatchFileInfo.Hash = ((value23.TryGetProperty("Hash", out var value27) && value27.ValueKind == JsonValueKind.String) ? (value27.GetString() ?? "") : "");
					soPatchFileInfo.Md5 = ((value23.TryGetProperty("Md5", out var value28) && value28.ValueKind == JsonValueKind.String) ? (value28.GetString() ?? "") : "");
					soPatchFileInfo.DestHash = ((value23.TryGetProperty("DestHash", out var value29) && value29.ValueKind == JsonValueKind.String) ? (value29.GetString() ?? "") : "");
					versionInfo.PatchInfo = soPatchFileInfo;
				}
				int key = int.Parse(name);
				soVersion.Versions[key] = versionInfo;
			}
		}
		return new SoPathConfig(soVersion);
	}
}
