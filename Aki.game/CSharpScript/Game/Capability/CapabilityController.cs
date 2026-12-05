using System;
using System.Collections.Generic;
using CSharpScript.Core.Framework;
using UnrealEngine;

namespace CSharpScript.Game.Capability;

[TickController(0)]
public class CapabilityController : ControllerBase
{
	private readonly Stat StatTickGroup = Stat.Create("Capability.TickGroup", "", "");

	private readonly Stat StatTickHostDefaultGroup = Stat.Create("Capability.TickHostDefaultGroup", "", "");

	private readonly Stat StatCollectSchedule = Stat.Create("Capability.CollectSchedule", "", "");

	private readonly Stat StatRunSchedule = Stat.Create("Capability.RunSchedule", "", "");

	private readonly Stat StatPreTick = Stat.Create("Capability.PreTick", "", "");

	private readonly Stat StatTickActive = Stat.Create("Capability.TickActive", "", "");

	private readonly Stat StatTryActivate = Stat.Create("Capability.TryActivate", "", "");

	private readonly Stat StatInterruptByTags = Stat.Create("Capability.InterruptByTags", "", "");

	private static CapabilityController? _Instance;

	public static CapabilityController Instance => _Instance;

	public CapabilityDebugger GetDebugger()
	{
		return CapabilityModel.Instance.Debugger;
	}

	protected override bool OnClear()
	{
		UnregisterAllTickGroups();
		CapabilityModel instance = CapabilityModel.Instance;
		instance?.GroupScheduleCache.Clear();
		instance?.BumpScheduleGeneration();
		return true;
	}

	public void RegisterGameObject(ICapabilityGameObject go)
	{
		CapabilityModel.Instance.GameObjects.Add(go);
		CapabilityModel.Instance.BumpScheduleGeneration();
	}

	public void UnregisterGameObject(ICapabilityGameObject go)
	{
		CapabilityModel.Instance.GameObjects.Remove(go);
		CapabilityModel.Instance.BumpScheduleGeneration();
	}

	public void OnCapabilityAdded(Capability cap)
	{
		GetDebugger().LogEvent(Time.Instance.NowSeconds, cap, CapabilityCommonDefine.ECapabilityDebugEvent.Setup);
		EnsureTickGroupRegisteredFor(cap);
		CapabilityModel.Instance.BumpScheduleGeneration();
	}

	public void OnCapabilityRemoved(Capability cap)
	{
		CapabilityDebugger debugger = GetDebugger();
		if (cap.IsActive())
		{
			debugger.LogEvent(Time.Instance.NowSeconds, cap, CapabilityCommonDefine.ECapabilityDebugEvent.OnDeactivated, "removed");
			debugger.EndActiveSpan(Time.Instance.NowSeconds, cap);
		}
		CapabilityModel.Instance.BumpScheduleGeneration();
	}

	public void OnCapabilityBlocked(Capability cap, int tag)
	{
		CapabilityDebugger debugger = GetDebugger();
		debugger.LogEvent(Time.Instance.NowSeconds, cap, CapabilityCommonDefine.ECapabilityDebugEvent.Blocked, GameplayTagUtils.GetNameByTagId(tag));
		if (cap.IsActive())
		{
			debugger.EndActiveSpan(Time.Instance.NowSeconds, cap);
		}
	}

	public void OnCapabilityUnblocked(Capability cap, int tag)
	{
		GetDebugger().LogEvent(Time.Instance.NowSeconds, cap, CapabilityCommonDefine.ECapabilityDebugEvent.Unblocked, GameplayTagUtils.GetNameByTagId(tag));
	}

	protected override void OnTick(float deltaMilliseconds)
	{
	}

	public void TickHostDefaultGroup(ICapabilityGameObject host, float deltaMilliseconds)
	{
		if (host.IsValid())
		{
			List<IScheduledEntry> orBuildHostDefaultSchedule = GetOrBuildHostDefaultSchedule(host);
			if (orBuildHostDefaultSchedule.Count != 0)
			{
				RunSchedule(orBuildHostDefaultSchedule, deltaMilliseconds);
			}
		}
	}

	public void TickGroup(ETickingGroup group, float deltaMilliseconds)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		List<IScheduledEntry> orBuildGroupSchedule = GetOrBuildGroupSchedule(group);
		if (orBuildGroupSchedule.Count != 0)
		{
			RunSchedule(orBuildGroupSchedule, deltaMilliseconds);
		}
	}

	private List<IScheduledEntry> GetOrBuildGroupSchedule(ETickingGroup group)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		CapabilityModel instance = CapabilityModel.Instance;
		if (instance.GroupScheduleCacheGeneration == instance.ScheduleGeneration)
		{
			List<IScheduledEntry> valueOrDefault = instance.GroupScheduleCache.GetValueOrDefault(group);
			if (valueOrDefault != null)
			{
				return valueOrDefault;
			}
		}
		else
		{
			instance.GroupScheduleCache.Clear();
			instance.GroupScheduleCacheGeneration = instance.ScheduleGeneration;
		}
		List<IScheduledEntry> list = new List<IScheduledEntry>();
		foreach (ICapabilityGameObject gameObject in instance.GameObjects)
		{
			if (!gameObject.IsValid())
			{
				continue;
			}
			foreach (Capability value in gameObject.GetCapabilities().Values)
			{
				ScheduledEntry scheduledEntry = MakeScheduledEntry(value);
				if (scheduledEntry.EffectiveGroup == (Nullable)group)
				{
					list.Add(scheduledEntry);
				}
			}
		}
		list.Sort((IScheduledEntry a, IScheduledEntry b) => a.EffectiveOrder - b.EffectiveOrder);
		instance.GroupScheduleCache[group] = list;
		return list;
	}

	private List<IScheduledEntry> GetOrBuildHostDefaultSchedule(ICapabilityGameObject host)
	{
		CapabilityModel instance = CapabilityModel.Instance;
		HostDefaultScheduleCacheEntry hostDefaultScheduleCacheEntry = default;
		if (instance.HostDefaultScheduleCache.TryGetValue(host, ref hostDefaultScheduleCacheEntry) && hostDefaultScheduleCacheEntry.Generation == instance.ScheduleGeneration)
		{
			return hostDefaultScheduleCacheEntry.Schedule;
		}
		List<IScheduledEntry> list = new List<IScheduledEntry>();
		foreach (Capability value in host.GetCapabilities().Values)
		{
			ScheduledEntry scheduledEntry = MakeScheduledEntry(value);
			if (!scheduledEntry.EffectiveGroup.HasValue)
			{
				list.Add(scheduledEntry);
			}
		}
		list.Sort((IScheduledEntry a, IScheduledEntry b) => a.EffectiveOrder - b.EffectiveOrder);
		instance.HostDefaultScheduleCache.Set(host, new HostDefaultScheduleCacheEntry
		{
			Generation = instance.ScheduleGeneration,
			Schedule = list
		});
		return list;
	}

	private void RunSchedule(List<IScheduledEntry> schedule, float deltaMilliseconds)
	{
		foreach (IScheduledEntry item in schedule)
		{
			double now = Time.Instance.Now;
			try
			{
				item.Cap.PreTick(deltaMilliseconds);
			}
			catch (Exception err)
			{
				LogError("PreTick", item.Cap, err);
			}
			GetDebugger().LogEvent(Time.Instance.NowSeconds, item.Cap, CapabilityCommonDefine.ECapabilityDebugEvent.PreTick, null, Time.Instance.Now - now);
		}
		foreach (IScheduledEntry item2 in schedule)
		{
			Capability cap = item2.Cap;
			if (cap.IsActive())
			{
				TickActiveCapability(cap, deltaMilliseconds);
			}
			else
			{
				TryActivateCapability(cap, deltaMilliseconds);
			}
		}
	}

	private void EnsureTickGroupRegisteredFor(Capability cap)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		ICapabilityConfig config = cap.GetConfig();
		if (config.TickGroup.HasValue)
		{
			EnsureTickGroupRegistered(config.TickGroup.Value);
		}
		if (config.InactiveTickGroup.HasValue)
		{
			EnsureTickGroupRegistered(config.InactiveTickGroup.Value);
		}
	}

	private void EnsureTickGroupRegistered(ETickingGroup group)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		CapabilityModel instance = CapabilityModel.Instance;
		if (!instance.RegisteredTickGroups.ContainsKey(group))
		{
			string text = CapabilityCommonDefine.ueTickingGroupName.GetValueOrDefault(group) ?? $"Group{group}";
			Action<float> action = (float deltaMilliseconds) =>
			{
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				TickGroup(group, deltaMilliseconds);
			};
			Ticker val = TickSystem.Instance.Add(action, "Capability_" + text, group, false, 0, false);
			if (val != null)
			{
				instance.RegisteredTickGroups[group] = val.Id;
			}
		}
	}

	private void UnregisterAllTickGroups()
	{
		CapabilityModel instance = CapabilityModel.Instance;
		foreach (int value in instance.RegisteredTickGroups.Values)
		{
			TickSystem.Instance.Remove(value);
		}
		instance.RegisteredTickGroups.Clear();
	}

	private ScheduledEntry MakeScheduledEntry(Capability cap)
	{
		ICapabilityConfig config = cap.GetConfig();
		bool flag = !cap.IsActive() && config.InactiveTickGroup.HasValue && config.InactiveTickGroupOrder.HasValue;
		return new ScheduledEntry
		{
			Cap = cap,
			EffectiveGroup = (flag ? config.InactiveTickGroup : config.TickGroup),
			EffectiveOrder = (flag ? config.InactiveTickGroupOrder.Value : config.TickGroupOrder)
		};
	}

	private void TryActivateCapability(Capability cap, float dt)
	{
		if (cap.IsBlocked())
		{
			return;
		}
		CapabilityDebugger debugger = GetDebugger();
		bool flag = false;
		try
		{
			flag = cap.ShouldActivate();
		}
		catch (Exception err)
		{
			LogError("ShouldActivate", cap, err);
		}
		debugger.LogEvent(Time.Instance.NowSeconds, cap, CapabilityCommonDefine.ECapabilityDebugEvent.ShouldActivate, flag ? "true" : "false");
		if (flag)
		{
			List<int> interruptsTags = cap.GetConfig().InterruptsTags;
			if (interruptsTags.Count > 0)
			{
				InterruptByTags(cap, interruptsTags);
			}
			try
			{
				cap.OnActivated();
			}
			catch (Exception err2)
			{
				LogError("OnActivated", cap, err2);
			}
			cap.InternalSetActive();
			CapabilityModel.Instance.BumpScheduleGeneration();
			debugger.LogEvent(Time.Instance.NowSeconds, cap, CapabilityCommonDefine.ECapabilityDebugEvent.OnActivated);
			debugger.BeginActiveSpan(Time.Instance.NowSeconds, cap);
			TickActiveCapability(cap, dt);
		}
	}

	private void InterruptByTags(Capability activator, IReadOnlyList<int> interruptTags)
	{
		CapabilityDebugger debugger = GetDebugger();
		foreach (Capability item in activator.OwnerGameObject?.GetCapabilities().Values ?? new List<Capability>())
		{
			if (item == activator || !item.IsActive())
			{
				continue;
			}
			List<int> tags = item.GetConfig().Tags;
			bool flag = false;
			foreach (int interruptTag in interruptTags)
			{
				if (tags.Contains(interruptTag))
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				debugger.LogEvent(Time.Instance.NowSeconds, item, CapabilityCommonDefine.ECapabilityDebugEvent.Interrupted, activator.GetCapabilityId());
				try
				{
					item.OnDeactivated();
				}
				catch (Exception err)
				{
					LogError("OnDeactivated(Interrupt)", item, err);
				}
				item.InternalSetDeactivated();
				CapabilityModel.Instance.BumpScheduleGeneration();
				debugger.EndActiveSpan(Time.Instance.NowSeconds, item);
			}
		}
	}

	private void TickActiveCapability(Capability cap, float dt)
	{
		CapabilityDebugger debugger = GetDebugger();
		bool flag = false;
		try
		{
			flag = cap.ShouldDeactivate();
		}
		catch (Exception err)
		{
			LogError("ShouldDeactivate", cap, err);
		}
		debugger.LogEvent(Time.Instance.NowSeconds, cap, CapabilityCommonDefine.ECapabilityDebugEvent.ShouldDeactivate, flag ? "true" : "false");
		if (flag)
		{
			try
			{
				cap.OnDeactivated();
			}
			catch (Exception err2)
			{
				LogError("OnDeactivated", cap, err2);
			}
			cap.InternalSetDeactivated();
			CapabilityModel.Instance.BumpScheduleGeneration();
			debugger.LogEvent(Time.Instance.NowSeconds, cap, CapabilityCommonDefine.ECapabilityDebugEvent.OnDeactivated);
			debugger.EndActiveSpan(Time.Instance.NowSeconds, cap);
		}
		else
		{
			double now = Time.Instance.Now;
			try
			{
				cap.TickActive(dt);
			}
			catch (Exception err3)
			{
				LogError("TickActive", cap, err3);
			}
			debugger.LogEvent(Time.Instance.NowSeconds, cap, CapabilityCommonDefine.ECapabilityDebugEvent.TickActive, null, Time.Instance.Now - now);
		}
	}

	private void LogError(string stage, Capability cap, object err)
	{
		if (err is Exception ex)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("stage", stage);
			buffer[1] = ("capability", cap.GetCapabilityId());
			buffer[2] = ("error", ex.Message);
			instance.ErrorWithStack((ELogModule)343, (ELogAuthor)73, "Capability 生命周期回调异常", ex, (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("stage", stage);
			buffer2[1] = ("capability", cap.GetCapabilityId());
			buffer2[2] = ("error", err.ToString());
			instance2.Error((ELogModule)343, (ELogAuthor)73, "Capability 生命周期回调异常", (ReadOnlySpan<(string, object)>)buffer2);
		}
	}

	public static CapabilityController GetOrCreateInstance()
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
		_Instance = new CapabilityController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static CapabilityController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
