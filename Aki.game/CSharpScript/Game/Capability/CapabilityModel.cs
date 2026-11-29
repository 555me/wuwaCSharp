using System;
using System.Collections.Generic;
using CSharpScript.Game.Capability.Editor;
using UnrealEngine;

namespace CSharpScript.Game.Capability;

[Model(0)]
public class CapabilityModel : ModelBase
{
	public readonly HashSet<ICapabilityGameObject> GameObjects = new HashSet<ICapabilityGameObject>();

	public readonly CapabilityDebugger Debugger = new CapabilityDebugger();

	public CapabilityTimelineDebugger? TimelineDebugger;

	public readonly Dictionary<ETickingGroup, int> RegisteredTickGroups = new Dictionary<ETickingGroup, int>();

	public int ScheduleGeneration;

	public readonly Dictionary<ETickingGroup, List<IScheduledEntry>> GroupScheduleCache = new Dictionary<ETickingGroup, List<IScheduledEntry>>();

	public int GroupScheduleCacheGeneration = -1;

	public readonly WeakMap<ICapabilityGameObject, HostDefaultScheduleCacheEntry> HostDefaultScheduleCache = new WeakMap<ICapabilityGameObject, HostDefaultScheduleCacheEntry>();

	private static CapabilityModel? _Instance;

	public static CapabilityModel Instance => _Instance;

	public void BumpScheduleGeneration()
	{
		ScheduleGeneration++;
	}

	private void ClearDebugger()
	{
		Debugger.Clear();
	}

	protected override bool OnInit()
	{
		return true;
	}

	protected override bool OnLeaveLevel()
	{
		ClearDebugger();
		return true;
	}

	protected override bool OnChangeMode()
	{
		ClearDebugger();
		return true;
	}

	protected override bool OnClear()
	{
		ClearDebugger();
		return true;
	}

	public static CapabilityModel GetOrCreateInstance()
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
		_Instance = new CapabilityModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static CapabilityModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
