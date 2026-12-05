using System;
using System.Collections.Generic;

public class GameSettingsInitValueSource
{
	private readonly Dictionary<EGameSettingsInitSourceType, OneOf<int, float, double>> InitSourceMap = new Dictionary<EGameSettingsInitSourceType, OneOf<int, float, double>>();

	private readonly EFunction FunctionId;

	public Nullable ValidInitValue
	{
		get
		{
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			if (GameSettingsDefine.gameSettingsInitSourceTypePriority == null)
			{
				Log.Instance.Error((ELogModule)247, (ELogAuthor)65, "gameSettingsInitSourceTypePriority 未初始化", new ReadOnlySpan<(string, object)>(("functionId", (object)(int)FunctionId)));
				return null;
			}
			EGameSettingsInitSourceType[] gameSettingsInitSourceTypePriority = GameSettingsDefine.gameSettingsInitSourceTypePriority;
			foreach (EGameSettingsInitSourceType key in gameSettingsInitSourceTypePriority)
			{
				if (InitSourceMap.TryGetValue(key, out var value))
				{
					return value;
				}
			}
			Log.Instance.Error((ELogModule)247, (ELogAuthor)65, "不能获得有效的数据缓存，返回undefined", new ReadOnlySpan<(string, object)>(("functionId", (object)(int)FunctionId)));
			return null;
		}
	}

	public GameSettingsInitValueSource(EFunction functionId)
	{
		FunctionId = functionId;
	}

	public void CacheValue(OneOf<int, float, double> value, EGameSettingsInitSourceType sourceType)
	{
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		if (InitSourceMap.ContainsKey(sourceType))
		{
			OneOf<int, float, double> val = InitSourceMap[sourceType];
			if (!val.Equals(value))
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer = default;
				buffer[0] = ("functionId", (int)FunctionId);
				buffer[1] = ("sourceType", sourceType);
				buffer[2] = ("existValue", val);
				buffer[3] = ("newValue", value);
				instance.Error((ELogModule)247, (ELogAuthor)65, "收集设置数据时，出现来源重复且值不一致。当前数据弃置", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
		else
		{
			InitSourceMap[sourceType] = value;
		}
	}

	public void RefreshCacheValue(OneOf<int, float, double> value, EGameSettingsInitSourceType sourceType)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		InitSourceMap[sourceType] = value;
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("functionId", (int)FunctionId);
		buffer[1] = ("sourceType", sourceType);
		buffer[2] = ("value", value);
		instance.Info((ELogModule)247, (ELogAuthor)96, "[GameSettingsInitValueSource] 刷新缓存值", (ReadOnlySpan<(string, object)>)buffer);
	}

	public bool HasCachedSource(EGameSettingsInitSourceType sourceType)
	{
		return InitSourceMap.ContainsKey(sourceType);
	}

	public Nullable GetCachedValueBySourceType(EGameSettingsInitSourceType sourceType)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		if (InitSourceMap.TryGetValue(sourceType, out var value))
		{
			return value;
		}
		return null;
	}
}
