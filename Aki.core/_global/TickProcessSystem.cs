using System;
using System.Collections.Generic;
using UnrealEngine;

public class TickProcessSystem : Singleton
{
	private readonly Dictionary<ETickingGroup, Ticker> TickerMap = new Dictionary<ETickingGroup, Ticker>();

	private readonly HashSet<int> RemoveProcessSet = new HashSet<int>();

	private readonly HashSet<int> AddProcessSet = new HashSet<int>();

	private bool IsTicking;

	private readonly Dictionary<ETickingGroup, HashSet<TickProcess>> TickProcessGroupMap = new Dictionary<ETickingGroup, HashSet<TickProcess>>();

	private readonly Dictionary<int, TickProcess> TickProcessMap = new Dictionary<int, TickProcess>();

	private static TickProcessSystem? _instance;

	public static TickProcessSystem Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new TickProcessSystem();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	private void AddToTickSystem(ETickingGroup group, bool tickEvenPaused)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected I4, but got Unknown
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		if (!TickerMap.ContainsKey(group))
		{
			Ticker ticker = null;
			switch ((int)group)
			{
			case 0:
				ticker = TickSystem.Instance.Add(TickPrePhysics, "TickProcess_PrePhysics", group, tickEvenPaused);
				break;
			case 1:
				ticker = TickSystem.Instance.Add(TickStartPhysics, "TickProcess_StartPhysics", group, tickEvenPaused);
				break;
			case 2:
				ticker = TickSystem.Instance.Add(TickDuringPhysics, "TickProcess_DuringPhysics", group, tickEvenPaused);
				break;
			case 3:
				ticker = TickSystem.Instance.Add(TickEndPhysics, "TickProcess_EndPhysics", group, tickEvenPaused);
				break;
			case 4:
				ticker = TickSystem.Instance.Add(TickPostPhysics, "TickProcess_PostPhysics", group, tickEvenPaused);
				break;
			case 5:
				ticker = TickSystem.Instance.Add(TickPostUpdateWork, "TickProcess_PostUpdateWork", group, tickEvenPaused);
				break;
			case 6:
				ticker = TickSystem.Instance.Add(TickLastDemotable, "TickProcess_LastDemotable", group, tickEvenPaused);
				break;
			case 7:
				ticker = TickSystem.Instance.Add(TickNewlySpawned, "TickProcess_NewlySpawned", group, tickEvenPaused);
				break;
			}
			if (ticker != null)
			{
				TickerMap[group] = ticker;
			}
		}
	}

	private void RemoveFromTickSystem(ETickingGroup group)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (TickerMap.TryGetValue(group, out Ticker value) && value != null)
		{
			TickerMap.Remove(group);
			TickSystem.Instance.Remove(value.Id);
		}
	}

	private void TickPrePhysics(float deltaTime)
	{
		Tick(deltaTime, (ETickingGroup)0);
	}

	private void TickStartPhysics(float deltaTime)
	{
		Tick(deltaTime, (ETickingGroup)1);
	}

	private void TickDuringPhysics(float deltaTime)
	{
		Tick(deltaTime, (ETickingGroup)2);
	}

	private void TickEndPhysics(float deltaTime)
	{
		Tick(deltaTime, (ETickingGroup)3);
	}

	private void TickPostPhysics(float deltaTime)
	{
		Tick(deltaTime, (ETickingGroup)4);
	}

	private void TickPostUpdateWork(float deltaTime)
	{
		Tick(deltaTime, (ETickingGroup)5);
	}

	private void TickLastDemotable(float deltaTime)
	{
		Tick(deltaTime, (ETickingGroup)6);
	}

	private void TickNewlySpawned(float deltaTime)
	{
		Tick(deltaTime, (ETickingGroup)7);
	}

	private void Tick(float deltaTime, ETickingGroup group)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		if (!TickProcessGroupMap.ContainsKey(group))
		{
			return;
		}
		HashSet<TickProcess> hashSet = TickProcessGroupMap[group];
		if (hashSet.Count < 1)
		{
			return;
		}
		IsTicking = true;
		foreach (TickProcess item in hashSet)
		{
			if (item.Tick(deltaTime))
			{
				RemoveProcessSet.Add(item.Id);
			}
		}
		IsTicking = false;
		if (AddProcessSet.Count > 0)
		{
			foreach (int item2 in AddProcessSet)
			{
				if (TickProcessMap.TryGetValue(item2, out TickProcess value) && value != null && TickProcessGroupMap.TryGetValue(value.Group, out HashSet<TickProcess> value2))
				{
					value2.Add(value);
				}
			}
			AddProcessSet.Clear();
		}
		if (RemoveProcessSet.Count <= 0)
		{
			return;
		}
		foreach (int item3 in RemoveProcessSet)
		{
			UnregisterTickProcess(item3);
		}
		RemoveProcessSet.Clear();
	}

	public void Initialize()
	{
		TickerMap.Clear();
		RemoveProcessSet.Clear();
		AddProcessSet.Clear();
		IsTicking = false;
		TickProcessGroupMap.Clear();
		TickProcessMap.Clear();
	}

	public int RegisterTickProcess(ETickingGroup group, bool tickEvenPaused, Action<float> callback, string reason)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		if (!TickProcessGroupMap.ContainsKey(group))
		{
			TickProcessGroupMap[group] = new HashSet<TickProcess>();
			AddToTickSystem(group, tickEvenPaused);
		}
		TickProcess tickProcess = new TickProcess();
		tickProcess.Init(callback, group, ETickProcessLifeType.Forever, 0f, reason);
		HashSet<TickProcess> value;
		if (IsTicking)
		{
			AddProcessSet.Add(tickProcess.Id);
		}
		else if (TickProcessGroupMap.TryGetValue(group, out value))
		{
			value.Add(tickProcess);
		}
		TickProcessMap[tickProcess.Id] = tickProcess;
		return tickProcess.Id;
	}

	public int RegisterOnceTickProcess(ETickingGroup group, bool tickEvenPaused, Action<float> callback)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		if (!TickProcessGroupMap.ContainsKey(group))
		{
			TickProcessGroupMap[group] = new HashSet<TickProcess>();
			AddToTickSystem(group, tickEvenPaused);
		}
		TickProcess tickProcess = new TickProcess();
		tickProcess.Init(callback, group, ETickProcessLifeType.Once);
		HashSet<TickProcess> value;
		if (IsTicking)
		{
			AddProcessSet.Add(tickProcess.Id);
		}
		else if (TickProcessGroupMap.TryGetValue(group, out value))
		{
			value.Add(tickProcess);
		}
		TickProcessMap[tickProcess.Id] = tickProcess;
		return tickProcess.Id;
	}

	public int RegisterDelayTickProcess(ETickingGroup group, bool tickEvenPaused, Action<float> callback, float lifeTime)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		if (!TickProcessGroupMap.ContainsKey(group))
		{
			TickProcessGroupMap[group] = new HashSet<TickProcess>();
			AddToTickSystem(group, tickEvenPaused);
		}
		TickProcess tickProcess = new TickProcess();
		tickProcess.Init(callback, group, ETickProcessLifeType.Delay, lifeTime);
		HashSet<TickProcess> value;
		if (IsTicking)
		{
			AddProcessSet.Add(tickProcess.Id);
		}
		else if (TickProcessGroupMap.TryGetValue(group, out value))
		{
			value.Add(tickProcess);
		}
		TickProcessMap[tickProcess.Id] = tickProcess;
		return tickProcess.Id;
	}

	public void UnregisterTickProcess(int processId)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		if (!TickProcessMap.TryGetValue(processId, out TickProcess value) || value == null)
		{
			return;
		}
		if (IsTicking)
		{
			RemoveProcessSet.Add(processId);
			return;
		}
		TickProcessMap.Remove(processId);
		ETickingGroup key = value.Group;
		if (TickProcessGroupMap.TryGetValue(key, out HashSet<TickProcess> value2))
		{
			value2.Remove(value);
		}
	}

	public void Clear()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		foreach (ETickingGroup key in TickProcessGroupMap.Keys)
		{
			RemoveFromTickSystem(key);
		}
		TickProcessMap.Clear();
		TickProcessGroupMap.Clear();
		RemoveProcessSet.Clear();
		AddProcessSet.Clear();
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		TickProcessSystem? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static TickProcessSystem()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
