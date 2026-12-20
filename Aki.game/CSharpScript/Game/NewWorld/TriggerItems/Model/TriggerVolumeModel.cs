using System;
using System.Collections.Generic;

namespace CSharpScript.Game.NewWorld.TriggerItems.Model;

[Model(0)]
public class TriggerVolumeModel : ModelBase
{
	private Dictionary<int, Dictionary<int, TsTriggerVolume>>? TriggerVolumeCache;

	private static TriggerVolumeModel? _Instance;

	public static TriggerVolumeModel Instance => _Instance;

	protected override bool OnInit()
	{
		TriggerVolumeCache = new Dictionary<int, Dictionary<int, TsTriggerVolume>>();
		return true;
	}

	public void AddTriggerVolume(int groupId, int index, TsTriggerVolume tsTriggerVolume)
	{
		if (TriggerVolumeCache != null)
		{
			if (!TriggerVolumeCache.TryGetValue(groupId, out Dictionary<int, TsTriggerVolume> value))
			{
				value = new Dictionary<int, TsTriggerVolume>();
				TriggerVolumeCache[groupId] = value;
			}
			value[index] = tsTriggerVolume;
		}
	}

	public void RemoveTriggerVolume(int groupId, int index)
	{
		if (TriggerVolumeCache != null && TriggerVolumeCache.TryGetValue(groupId, out Dictionary<int, TsTriggerVolume> value))
		{
			value.Remove(index);
		}
	}

	public TsTriggerVolume? GetTriggerVolume(int groupId, int index)
	{
		if (TriggerVolumeCache == null || !TriggerVolumeCache.TryGetValue(groupId, out Dictionary<int, TsTriggerVolume> value))
		{
			return null;
		}
		if (!value.TryGetValue(index, out var value2))
		{
			return null;
		}
		return value2;
	}

	protected override bool OnClear()
	{
		TriggerVolumeCache = null;
		return true;
	}

	public static TriggerVolumeModel GetOrCreateInstance()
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
		_Instance = new TriggerVolumeModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static TriggerVolumeModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
