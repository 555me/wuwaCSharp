using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Aki.Config;

public class DeserializeConfig : Singleton, IDeserializeConfigProxy
{
	private const double RATE_10000 = 0.0001;

	private const int MAX_CODES = 65535;

	private readonly List<int> TempCodes = new List<int>();

	[StaticVariableRuleIgnore]
	private readonly Stat ParseIntStat = Stat.Create("DeserializeConfig.Instance.ParseInt");

	[StaticVariableRuleIgnore]
	private readonly Stat ParseBigIntStat = Stat.Create("DeserializeConfig.ParseBigInt");

	[StaticVariableRuleIgnore]
	private readonly Stat ParseFloatStat = Stat.Create("DeserializeConfig.Instance.ParseFloat");

	[StaticVariableRuleIgnore]
	private readonly Stat ParseFloat64Stat = Stat.Create("DeserializeConfig.ParseFloat64");

	[StaticVariableRuleIgnore]
	private readonly Stat ParseBooleanStat = Stat.Create("DeserializeConfig.ParseBoolean");

	[StaticVariableRuleIgnore]
	private readonly Stat ParseStringRangeStat = Stat.Create("DeserializeConfig.Instance.ParseStringRange");

	[StaticVariableRuleIgnore]
	private readonly Stat ParseStringStat = Stat.Create("DeserializeConfig.ParseString");

	private static DeserializeConfig? _instance;

	public static DeserializeConfig Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new DeserializeConfig();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public DeserializeConfigResult<int> ParseInt(byte[] buffer, int startIndex = 0, params LogList<(string, object?)> pairs)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		DeserializeConfigResult<int> result = new DeserializeConfigResult<int>
		{
			Success = true,
			Value = 0,
			Position = startIndex
		};
		if (buffer.Length >= startIndex + 4)
		{
			result.Value = BitConverter.ToInt32(buffer, startIndex);
			result.Position = startIndex + 4;
		}
		else
		{
			Log.Instance.ErrorWithLogList((ELogModule)13, (ELogAuthor)2, "配置表序列化 int32 类型出错，请检查配置表定义与配置表数据是否一致！", pairs);
			result.Success = false;
		}
		return result;
	}

	public DeserializeConfigResult<long> ParseBigInt(byte[] buffer, int startIndex = 0, params LogList<(string, object?)> pairs)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		DeserializeConfigResult<long> result = new DeserializeConfigResult<long>
		{
			Success = true,
			Value = 0L,
			Position = startIndex
		};
		if (buffer.Length >= startIndex + 8)
		{
			result.Value = (long)BitConverter.ToDouble(buffer, startIndex);
			result.Position = startIndex + 8;
		}
		else
		{
			Log.Instance.ErrorWithLogList((ELogModule)13, (ELogAuthor)2, "配置表序列化 int64 类型出错，请检查配置表定义与配置表数据是否一致！", pairs);
			result.Success = false;
		}
		return result;
	}

	public DeserializeConfigResult<float> ParseFloat(byte[] buffer, int startIndex = 0, params LogList<(string, object?)> pairs)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		DeserializeConfigResult<float> result = new DeserializeConfigResult<float>
		{
			Success = true,
			Value = 0f,
			Position = startIndex
		};
		if (buffer.Length >= startIndex + 4)
		{
			int num = BitConverter.ToInt32(buffer, startIndex);
			result.Position = startIndex + 4;
			result.Value = (float)((double)num * 0.0001);
		}
		else
		{
			Log.Instance.ErrorWithLogList((ELogModule)13, (ELogAuthor)2, "配置表序列化 float 类型出错，请检查配置表定义与配置表数据是否一致！", pairs);
			result.Success = false;
		}
		return result;
	}

	public DeserializeConfigResult<double> ParseFloat64(byte[] buffer, int startIndex = 0, params LogList<(string, object?)> pairs)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		DeserializeConfigResult<double> result = new DeserializeConfigResult<double>
		{
			Success = true,
			Value = 0.0,
			Position = startIndex
		};
		if (buffer.Length >= startIndex + 8)
		{
			result.Value = BitConverter.ToDouble(buffer, startIndex);
			result.Position = startIndex + 8;
		}
		else
		{
			Log.Instance.ErrorWithLogList((ELogModule)13, (ELogAuthor)63, "配置表序列化 float64 类型出错，请检查配置表定义与配置表数据是否一致！", pairs);
			result.Success = false;
		}
		return result;
	}

	public DeserializeConfigResult<bool> ParseBoolean(byte[] buffer, int startIndex = 0, params LogList<(string, object?)> pairs)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		DeserializeConfigResult<bool> result = new DeserializeConfigResult<bool>
		{
			Success = true,
			Value = false,
			Position = startIndex
		};
		if (buffer.Length >= startIndex + 1)
		{
			result.Value = buffer[startIndex] == 1;
			result.Position = startIndex + 1;
		}
		else
		{
			Log.Instance.ErrorWithLogList((ELogModule)13, (ELogAuthor)2, "配置表序列化 bool 类型出错，请检查配置表定义与配置表数据是否一致！", pairs);
			result.Success = false;
		}
		return result;
	}

	public DeserializeConfigResult<string> ParseStringRange(byte[] buffer, int begin, int size, params LogList<(string, object?)> pairs)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_035f: Unknown result type (might be due to invalid IL or missing references)
		DeserializeConfigResult<string> result = new DeserializeConfigResult<string>
		{
			Success = false,
			Value = "",
			Position = begin
		};
		if (buffer.Length < begin + size)
		{
			Log.Instance.ErrorWithLogList((ELogModule)13, (ELogAuthor)2, "配置表序列化 string 类型出错，请检查配置表定义与配置表数据是否一致！", pairs);
			return result;
		}
		if (size == 0)
		{
			result.Success = true;
			return result;
		}
		int num = 0;
		int num2 = 0;
		List<string> list = null;
		int num3 = begin;
		while (num3 < begin + size)
		{
			num2 = buffer[num3];
			if (num2 >> 7 == 0)
			{
				TempCodes.Add(buffer[num3]);
				num3++;
			}
			else if ((num2 & 0xFC) == 252)
			{
				num = (buffer[num3] & 3) << 30;
				num |= (buffer[num3 + 1] & 0x3F) << 24;
				num |= (buffer[num3 + 2] & 0x3F) << 18;
				num |= (buffer[num3 + 3] & 0x3F) << 12;
				num |= (buffer[num3 + 4] & 0x3F) << 6;
				num |= buffer[num3 + 5] & 0x3F;
				TempCodes.Add(num);
				num3 += 6;
			}
			else if ((num2 & 0xF8) == 248)
			{
				num = (buffer[num3] & 7) << 24;
				num |= (buffer[num3 + 1] & 0x3F) << 18;
				num |= (buffer[num3 + 2] & 0x3F) << 12;
				num |= (buffer[num3 + 3] & 0x3F) << 6;
				num |= buffer[num3 + 4] & 0x3F;
				TempCodes.Add(num);
				num3 += 5;
			}
			else if ((num2 & 0xF0) == 240)
			{
				num = (buffer[num3] & 0xF) << 18;
				num |= (buffer[num3 + 1] & 0x3F) << 12;
				num |= (buffer[num3 + 2] & 0x3F) << 6;
				num |= buffer[num3 + 3] & 0x3F;
				TempCodes.Add(num);
				num3 += 4;
			}
			else if ((num2 & 0xE0) == 224)
			{
				num = (buffer[num3] & 0x1F) << 12;
				num |= (buffer[num3 + 1] & 0x3F) << 6;
				num |= buffer[num3 + 2] & 0x3F;
				TempCodes.Add(num);
				num3 += 3;
			}
			else if ((num2 & 0xC0) == 192)
			{
				num = (buffer[num3] & 0x3F) << 6;
				num |= buffer[num3 + 1] & 0x3F;
				TempCodes.Add(num);
				num3 += 2;
			}
			else
			{
				TempCodes.Add(buffer[num3]);
				num3++;
			}
			if (TempCodes.Count == 65535)
			{
				string item = string.Join("", TempCodes.ConvertAll((int c) => (char)c));
				TempCodes.Clear();
				if (list != null)
				{
					list.Add(item);
					continue;
				}
				list = new List<string> { item };
			}
		}
		string text = ((list != null) ? string.Join("", list) : null);
		if (TempCodes.Count > 0)
		{
			string text2 = string.Join("", TempCodes.ConvertAll((int c) => (char)c));
			TempCodes.Clear();
			text = ((text != null) ? (text + text2) : text2);
		}
		result.Value = text ?? "";
		result.Position = begin + size;
		result.Success = true;
		return result;
	}

	public DeserializeConfigResult<string> ParseString(byte[] buffer, int startIndex = 0, params LogList<(string, object?)> pairs)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		DeserializeConfigResult<string> result = new DeserializeConfigResult<string>
		{
			Success = false,
			Value = "",
			Position = startIndex
		};
		DeserializeConfigResult<int> val = ParseInt(buffer, startIndex, pairs);
		if (val.Success)
		{
			int value = val.Value;
			int begin = (result.Position = val.Position);
			if (value < 0)
			{
				Log.Instance.ErrorWithLogList((ELogModule)13, (ELogAuthor)2, "配置表序列化 string 类型出错，请检查配置表定义与配置表数据是否一致！", pairs);
				return result;
			}
			if (value == 0)
			{
				result.Success = true;
				return result;
			}
			result = ParseStringRange(buffer, begin, value, pairs);
		}
		return result;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		DeserializeConfig? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static DeserializeConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
