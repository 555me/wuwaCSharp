using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common;

[Model(0)]
public class SoundAreaPlayTipsModel : ModelBase
{
	private readonly Dictionary<int, int> CurrentLevelShowInfoIdCountMap = new Dictionary<int, int>();

	private static SoundAreaPlayTipsModel? _Instance;

	public static SoundAreaPlayTipsModel Instance => _Instance;

	protected override bool OnLeaveLevel()
	{
		CurrentLevelShowInfoIdCountMap.Clear();
		return true;
	}

	private int GetInfoIdCountType(int infoId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigSoundAreaPlayInfoById.GetConfig(infoId, true);
		if (!config.HasValue)
		{
			return 0;
		}
		SoundAreaPlayInfo valueOrDefault = config.GetValueOrDefault();
		return valueOrDefault.MaxCountType;
	}

	public void AddShowInfoIdCount(int infoId)
	{
		switch (GetInfoIdCountType(infoId))
		{
		case 0:
		{
			Dictionary<int, int> dictionary = LocalStorage.GetPlayer<Dictionary<int, int>>(ELocalStoragePlayerKey.SilentTips) ?? new Dictionary<int, int>();
			dictionary.TryGetValue(infoId, out var value2);
			value2++;
			dictionary[infoId] = value2;
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.SilentTips, dictionary);
			break;
		}
		case 1:
		{
			CurrentLevelShowInfoIdCountMap.TryGetValue(infoId, out var value);
			value++;
			CurrentLevelShowInfoIdCountMap[infoId] = value;
			break;
		}
		}
	}

	public int GetInfoIdShowCount(int infoId)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigSoundAreaPlayInfoById.GetConfig(infoId, true);
		int infoIdCountType = GetInfoIdCountType(infoId);
		if (config.HasValue)
		{
			SoundAreaPlayInfo valueOrDefault = config.GetValueOrDefault();
			if (valueOrDefault.MaxCount > 0)
			{
				switch (infoIdCountType)
				{
				case 0:
				{
					(LocalStorage.GetPlayer<Dictionary<int, int>>(ELocalStoragePlayerKey.SilentTips) ?? new Dictionary<int, int>()).TryGetValue(infoId, out var value2);
					return value2;
				}
				case 1:
				{
					CurrentLevelShowInfoIdCountMap.TryGetValue(infoId, out var value);
					return value;
				}
				}
			}
		}
		return 0;
	}

	public bool CheckInfoIdCanShow(int infoId)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigSoundAreaPlayInfoById.GetConfig(infoId, true);
		if (config.HasValue)
		{
			SoundAreaPlayInfo val = config.GetValueOrDefault();
			if (val.MaxCount > 0)
			{
				int infoIdShowCount = GetInfoIdShowCount(infoId);
				val = config.Value;
				if (infoIdShowCount >= val.MaxCount)
				{
					return false;
				}
			}
		}
		return true;
	}

	public static SoundAreaPlayTipsModel GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new SoundAreaPlayTipsModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static SoundAreaPlayTipsModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
