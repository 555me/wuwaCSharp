using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Utils.Priority;

public class CustomPriorityManager<T> : IClear where T : struct, Enum
{
	private const string DEBUG_KEY = "CustomPriorityManager";

	private readonly Dictionary<T, ICustomPriorityConfigWrapper<T>> Registry = new Dictionary<T, ICustomPriorityConfigWrapper<T>>();

	private readonly PriorityQueue<T> PriorityQueue;

	private readonly string Identifier;

	private void LogInternal(string message, ELogLevel logLevel = (ELogLevel)0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between I4 and Unknown
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected I4, but got Unknown
		if (SundryModel.Instance.GetModuleDebugLevel("CustomPriorityManager") >= (int)logLevel)
		{
			switch ((int)logLevel)
			{
			case 0:
			{
				Log instance3 = Log.Instance;
				string text3 = "[PriorityManager] [" + Identifier + "] " + message;
				_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
				buffer3[0] = ("Registry", new List<T>(Registry.Keys));
				buffer3[1] = ("Top", PriorityQueue.Empty ? ((T?)null) : new T?(PriorityQueue.Top));
				instance3.Error((ELogModule)16, (ELogAuthor)73, text3, (ReadOnlySpan<(string, object)>)buffer3);
				break;
			}
			case 1:
			{
				Log instance2 = Log.Instance;
				string text2 = "[PriorityManager] [" + Identifier + "] " + message;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("Registry", new List<T>(Registry.Keys));
				buffer2[1] = ("Top", PriorityQueue.Empty ? ((T?)null) : new T?(PriorityQueue.Top));
				instance2.Warn((ELogModule)16, (ELogAuthor)73, text2, (ReadOnlySpan<(string, object)>)buffer2);
				break;
			}
			case 2:
			{
				Log instance = Log.Instance;
				string text = "[PriorityManager] [" + Identifier + "] " + message;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("Registry", new List<T>(Registry.Keys));
				buffer[1] = ("Top", PriorityQueue.Empty ? ((T?)null) : new T?(PriorityQueue.Top));
				instance.Info((ELogModule)16, (ELogAuthor)73, text, (ReadOnlySpan<(string, object)>)buffer);
				break;
			}
			}
		}
	}

	public CustomPriorityManager(string identifier)
	{
		Identifier = identifier;
		PriorityQueue = new PriorityQueue<T>((Comparison<T>)((T a, T b) =>
		{
			ICustomPriorityConfigWrapper<T> customPriorityConfigWrapper = (Registry.TryGetValue(a, out ICustomPriorityConfigWrapper<T> value) ? value : null);
			ICustomPriorityConfigWrapper<T> customPriorityConfigWrapper2 = (Registry.TryGetValue(b, out ICustomPriorityConfigWrapper<T> value2) ? value2 : null);
			if (customPriorityConfigWrapper == null || customPriorityConfigWrapper2 == null)
			{
				LogInternal($"[Compare] config not registered for {a} or {b}", (ELogLevel)0);
				return 0;
			}
			return customPriorityConfigWrapper.Priority - customPriorityConfigWrapper2.Priority;
		}));
	}

	public bool Register(T enumValue, ICustomPriorityConfig<T> config)
	{
		if (Registry.ContainsKey(enumValue))
		{
			LogInternal($"[Register] enumValue [{enumValue}] already registered", (ELogLevel)0);
			return false;
		}
		int priority = config.Priority ?? Convert.ToInt32(enumValue);
		Registry[enumValue] = new CustomPriorityConfigWrapper<T>
		{
			Enable = config.Enable,
			Enum = enumValue,
			Priority = priority,
			EnterWrapper = (bool isReentrant, bool isForce, string reason) =>
			{
				LogInternal($"[Enter] [Reentrant: {isReentrant}] [Force: {isForce}] [Reason: {reason}] [Enum: {enumValue}]", (ELogLevel)2);
				return config.EnterCallback?.Invoke(new CustomPriorityCallbackParam
				{
					IsReentrant = isReentrant,
					IsForce = isForce
				}) ?? false;
			},
			EnterReentrant = config.EnterReentrant,
			ForceEnterCallback = config.ForceEnterCallback,
			ExitWrapper = (bool isForce, string reason) =>
			{
				LogInternal($"[Exit] [Force: {isForce}] [Reason: {reason}] [Enum: {enumValue}]", (ELogLevel)2);
				return config.ExitCallback?.Invoke(new CustomPriorityCallbackParam
				{
					IsForce = isForce
				}) ?? false;
			},
			ForceExitCallback = config.ForceExitCallback
		};
		if (config.Enable)
		{
			TryEnter(enumValue, "Register");
		}
		return true;
	}

	public void UnRegister(T enumValue)
	{
		TryExit(enumValue, "UnRegister");
		Registry.Remove(enumValue);
	}

	public bool ClearObject()
	{
		TryExitAll("ClearObject");
		Registry.Clear();
		return true;
	}

	public bool TryEnter(T enumValue, string reason = "")
	{
		LogInternal($"[TryEnter] [{reason}] [{enumValue}]", (ELogLevel)2);
		ICustomPriorityConfigWrapper<T> customPriorityConfigWrapper = (Registry.TryGetValue(enumValue, out ICustomPriorityConfigWrapper<T> value) ? value : null);
		if (customPriorityConfigWrapper == null)
		{
			LogInternal($"[TryEnter] [{reason}] [{enumValue}] not registered", (ELogLevel)0);
			return false;
		}
		customPriorityConfigWrapper.Enable = true;
		T? val = (PriorityQueue.Empty ? ((T?)null) : new T?(PriorityQueue.Top));
		if (object.Equals(val, enumValue))
		{
			if (customPriorityConfigWrapper.EnterReentrant == true)
			{
				customPriorityConfigWrapper.EnterWrapper(arg1: true, arg2: false, reason + " [same as top]");
			}
			else if (customPriorityConfigWrapper.ForceEnterCallback == true)
			{
				customPriorityConfigWrapper.EnterWrapper(arg1: false, arg2: true, reason + " [same as top]");
			}
			return false;
		}
		if (PriorityQueue.Has(enumValue))
		{
			if (customPriorityConfigWrapper.ForceEnterCallback == true)
			{
				customPriorityConfigWrapper.EnterWrapper(arg1: false, arg2: true, reason + " [lower priority than top]");
			}
			return false;
		}
		PriorityQueue.Push(enumValue);
		if (object.Equals(val, PriorityQueue.Top))
		{
			LogInternal($"[TryEnter] [{reason}] [{enumValue}] [with lower priority than current {val}]", (ELogLevel)1);
			if (customPriorityConfigWrapper.ForceEnterCallback == true)
			{
				customPriorityConfigWrapper.EnterWrapper(arg1: false, arg2: true, reason + " [lower priority than top]");
			}
			return false;
		}
		if (val.HasValue)
		{
			Registry.TryGetValue(val.Value, out ICustomPriorityConfigWrapper<T> value2);
			value2?.ExitWrapper(arg1: false, reason);
		}
		customPriorityConfigWrapper.EnterWrapper(arg1: false, arg2: false, reason);
		return true;
	}

	public bool TryExit(T enumValue, string reason = "")
	{
		LogInternal($"[TryExit] [{reason}] [{enumValue}]", (ELogLevel)2);
		ICustomPriorityConfigWrapper<T> customPriorityConfigWrapper = (Registry.TryGetValue(enumValue, out ICustomPriorityConfigWrapper<T> value) ? value : null);
		if (customPriorityConfigWrapper == null)
		{
			LogInternal($"[Exit] [{reason}] [{enumValue}] not registered", (ELogLevel)0);
			return false;
		}
		customPriorityConfigWrapper.Enable = false;
		if (!PriorityQueue.Has(enumValue))
		{
			if (customPriorityConfigWrapper.ForceExitCallback == true)
			{
				customPriorityConfigWrapper.ExitWrapper(arg1: false, reason + " [not in priority queue]");
			}
			return false;
		}
		T? val = (PriorityQueue.Empty ? ((T?)null) : new T?(PriorityQueue.Top));
		PriorityQueue.Remove(enumValue);
		if (object.Equals(enumValue, val))
		{
			customPriorityConfigWrapper?.ExitWrapper(arg1: false, reason);
			T? val2 = (PriorityQueue.Empty ? ((T?)null) : new T?(PriorityQueue.Top));
			if (val2.HasValue)
			{
				Registry.TryGetValue(val2.Value, out ICustomPriorityConfigWrapper<T> value2);
				value2?.EnterWrapper(arg1: false, arg2: false, reason);
			}
		}
		return true;
	}

	public void TryExitAll(string reason = "")
	{
		while (!PriorityQueue.Empty)
		{
			T top = PriorityQueue.Top;
			if (!object.Equals(top, null))
			{
				TryExit(top, "TryExitAll: " + reason);
				continue;
			}
			break;
		}
	}
}
