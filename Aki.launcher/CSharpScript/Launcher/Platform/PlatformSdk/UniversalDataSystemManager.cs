using System;
using UnrealEngine;

namespace CSharpScript.Launcher.Platform.PlatformSdk;

public class UniversalDataSystemManager
{
	private const int SCE_NP_UNIVERSAL_DATA_SYSTEM_INVALID_CONTEXT = -1;

	private const int SCE_NP_UNIVERSAL_DATA_SYSTEM_INVALID_HANDLE = -1;

	private const int UNIVERSAL_DATA_SYSTEM_MEMORY_POOL_SIZE = 262144;

	private const int SCE_OK = 0;

	private int Context = -1;

	private int Handle = -1;

	private readonly int PoolSize = 262144;

	private bool IsRegistered;

	private string? UserId;

	public void Initialize(string userId)
	{
		UserId = userId;
		UKuroStaticPS5Library.InitNpUniversalDataSystem(PoolSize);
		IsRegistered = false;
	}

	public void Start()
	{
		CreateContext();
		CreateHandle();
		RegisterContext();
	}

	public void Stop()
	{
		AbortHandle();
		DestroyHandle();
		DestroyContext();
	}

	private void CreateHandle()
	{
		if (UserId == null)
		{
			LauncherLog.Instance.Debug("UniversalDataSystemManager: CreateHandle Fail!!! UserId Is Empty", default(ReadOnlySpan<(string, object)>));
			return;
		}
		int handle = 0;
		int num = UKuroStaticPS5Library.CreateUdsHandle(ref handle);
		if (num != 0)
		{
			LauncherLog.Instance.Debug("UniversalDataSystemManager: CreateUdsHandle Fail", ("result", (object)num));
		}
		else
		{
			Handle = handle;
		}
	}

	private void AbortHandle()
	{
		int num = UKuroStaticPS5Library.AbortUdsHandle(Handle);
		if (num != 0)
		{
			LauncherLog.Instance.Debug("UniversalDataSystemManager: AbortUdsHandle Fail", ("result", (object)num));
		}
	}

	private void DestroyHandle()
	{
		int num = UKuroStaticPS5Library.DestroyUdsHandle(Handle);
		if (num != 0)
		{
			LauncherLog.Instance.Debug("UniversalDataSystemManager: DestroyUdsHandle Fail", ("result", (object)num));
		}
		else
		{
			Handle = -1;
		}
	}

	private void RegisterContext()
	{
		int num = UKuroStaticPS5Library.RegisterUdsContext(Context, Handle);
		if (num != 0)
		{
			LauncherLog.Instance.Debug("UniversalDataSystemManager: RegisterUdsContext Fail", ("result", (object)num));
		}
		else
		{
			IsRegistered = true;
		}
	}

	private void CreateContext()
	{
		if (UserId == null)
		{
			LauncherLog.Instance.Debug("UniversalDataSystemManager: CreateUdsContext Fail!!! UserId Is Empty", default(ReadOnlySpan<(string, object)>));
			return;
		}
		int context = Context;
		int num = UKuroStaticPS5Library.CreateUdsContext(ref UserId, ref context);
		if (num != 0)
		{
			LauncherLog.Instance.Debug("UniversalDataSystemManager: CreateUdsContext Fail", ("result", (object)num));
		}
		Context = context;
	}

	private void DestroyContext()
	{
		if (Context == -1)
		{
			LauncherLog.Instance.Debug("UniversalDataSystemManager: DestroyUdsContext Fail!!! Context Is Empty", default(ReadOnlySpan<(string, object)>));
			return;
		}
		int num = UKuroStaticPS5Library.DestroyUdsContext(Context);
		if (num != 0)
		{
			LauncherLog.Instance.Debug("UniversalDataSystemManager: DestroyUdsContext Fail", ("result", (object)num));
		}
		IsRegistered = false;
	}

	private EventData? CreateEvent(string eventName)
	{
		long eventPtr = 0L;
		long proPtr = 0L;
		int num = UKuroStaticPS5Library.CreateUdsEvent(ref eventName, ref eventPtr, ref proPtr);
		if (num != 0)
		{
			LauncherLog.Instance.Debug("UniversalDataSystemManager: CreateUdsEvent Fail", ("result", (object)num));
			return null;
		}
		EventData result = new EventData
		{
			EventName = eventName,
			EventPtr = eventPtr,
			ProPtr = proPtr
		};
		LauncherLog.Instance.Debug("UniversalDataSystemManager: CreateUdsEvent Success", ("eventName", (object)eventName));
		return result;
	}

	private void PostEvent(EventData eventData)
	{
		int num = UKuroStaticPS5Library.PostUdsEvent(Context, Handle, eventData.EventPtr);
		if (num != 0)
		{
			LauncherLog instance = LauncherLog.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("result", num);
			buffer[1] = ("eventName", eventData.EventName);
			instance.Debug("UniversalDataSystemManager: PostUdsEvent Fail", buffer);
		}
		else
		{
			LauncherLog.Instance.Debug("UniversalDataSystemManager: PostUdsEvent Success", ("eventName", (object)eventData.EventName));
		}
	}

	private void DestroyEvent(EventData eventData)
	{
		int num = UKuroStaticPS5Library.DestroyUdsEvent(eventData.EventPtr);
		if (num != 0)
		{
			LauncherLog.Instance.Debug("UniversalDataSystemManager: DestroyUdsEvent Fail", ("result", (object)num));
		}
		else
		{
			LauncherLog.Instance.Debug("UniversalDataSystemManager: DestroyUdsEvent Success", ("eventName", (object)eventData.EventName));
		}
	}

	private void EventPropertyObjectSetString(EventData eventData, string key, string value)
	{
		int num = UKuroStaticPS5Library.UdsEventPropertyObjectSetString(eventData.ProPtr, ref key, ref value);
		if (num != 0)
		{
			LauncherLog instance = LauncherLog.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("result", num);
			buffer[1] = ("key", key);
			buffer[2] = ("value", value);
			instance.Debug("UniversalDataSystemManager: EventPropertyObjectSetString Fail", buffer);
		}
		else
		{
			LauncherLog instance2 = LauncherLog.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("eventName", eventData.EventName);
			buffer2[1] = ("key", key);
			buffer2[2] = ("value", value);
			instance2.Debug("UniversalDataSystemManager: EventPropertyObjectSetString Success", buffer2);
		}
	}

	private void EventPropertyArraySetString(EventData eventData, string key, TArray<string> value)
	{
		int num = UKuroStaticPS5Library.UdsEventPropertyArraySetString(eventData.ProPtr, ref key, ref value);
		if (num != 0)
		{
			LauncherLog instance = LauncherLog.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("result", num);
			buffer[1] = ("key", key);
			buffer[2] = ("value", value);
			instance.Debug("UniversalDataSystemManager: EventPropertyArraySetString Fail", buffer);
		}
		else
		{
			LauncherLog instance2 = LauncherLog.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("eventName", eventData.EventName);
			buffer2[1] = ("key", key);
			buffer2[2] = ("value", value);
			instance2.Debug("UniversalDataSystemManager: EventPropertyArraySetString Success", buffer2);
		}
	}

	public void StartActivity(string activityId)
	{
		EventData eventData = CreateEvent("activityStart");
		if (eventData != null)
		{
			EventPropertyObjectSetString(eventData, "activityId", activityId);
			PostEvent(eventData);
			DestroyEvent(eventData);
		}
	}

	public void EndActivity(string activityId, EPsActivityEndActivityOutcome outcome = EPsActivityEndActivityOutcome.Completed)
	{
		EventData eventData = CreateEvent("activityEnd");
		if (eventData != null)
		{
			EventPropertyObjectSetString(eventData, "activityId", activityId);
			EventPropertyObjectSetString(eventData, "outcome", outcome.ToEnumString());
			PostEvent(eventData);
			DestroyEvent(eventData);
		}
	}

	public void ChangeActivityAvailability(TArray<string>? availableActivities, TArray<string>? unavailableActivities)
	{
		EventData eventData = CreateEvent("activityAvailabilityChange");
		if (eventData != null)
		{
			if (availableActivities != null)
			{
				EventPropertyArraySetString(eventData, "availableActivities", availableActivities);
			}
			if (unavailableActivities != null)
			{
				EventPropertyArraySetString(eventData, "unavailableActivities", unavailableActivities);
			}
			EventPropertyObjectSetString(eventData, "mode", "full");
			PostEvent(eventData);
			DestroyEvent(eventData);
		}
	}

	public int GetHandle()
	{
		return Handle;
	}

	public int GetContext()
	{
		return Context;
	}

	public bool GetIsRegistered()
	{
		return IsRegistered;
	}
}
