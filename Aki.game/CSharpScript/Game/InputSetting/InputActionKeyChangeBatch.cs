using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.InputSetting;

public sealed class InputActionKeyChangeBatch : IStaticVariableResetter
{
	public sealed class Scope : IDisposable
	{
		private readonly bool Started;

		private bool Completed;

		private bool Disposed;

		internal Scope(bool started)
		{
			Started = started;
		}

		public void Complete()
		{
			Completed = true;
		}

		public void Dispose()
		{
			if (!Disposed)
			{
				Disposed = true;
				End(Started, Completed);
			}
		}
	}

	private static bool Enabled;

	private static Event<EEventName>? DisplayEvents;

	private static int Depth;

	private static List<string>? PendingActionNames;

	private static bool IsDispatching;

	static InputActionKeyChangeBatch()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	private InputActionKeyChangeBatch()
	{
	}

	public static void CreateStaticDefaultValue()
	{
		DisplayEvents?.ClearObject();
		DisplayEvents = new Event<EEventName>();
		Enabled = true;
		Depth = 0;
		PendingActionNames = null;
		IsDispatching = false;
	}

	public static void ResetStaticDefaultValue()
	{
		DisplayEvents?.ClearObject();
		DisplayEvents = null;
		Enabled = true;
		Depth = 0;
		PendingActionNames = null;
		IsDispatching = false;
	}

	public static void SetActionKeyBatchEnabled(bool enabled)
	{
		Enabled = enabled;
	}

	public static Scope Begin()
	{
		int num;
		if (!IsDispatching)
		{
			if (Depth <= 0)
			{
				num = (Enabled ? 1 : 0);
				if (num == 0)
				{
					goto IL_003b;
				}
			}
			else
			{
				num = 1;
			}
			if (Depth++ == 0)
			{
				PendingActionNames = new List<string>(256);
			}
		}
		else
		{
			num = 0;
		}
		goto IL_003b;
		IL_003b:
		return new Scope((byte)num != 0);
	}

	public static bool TryCollect(string actionName)
	{
		if (Depth == 0 || IsDispatching)
		{
			return false;
		}
		PendingActionNames.Add(actionName);
		return true;
	}

	private static void End(bool started, bool completed)
	{
		if (!started || --Depth != 0)
		{
			return;
		}
		List<string> pendingActionNames = PendingActionNames;
		PendingActionNames = null;
		if (pendingActionNames == null || pendingActionNames.Count == 0)
		{
			return;
		}
		IsDispatching = true;
		try
		{
			EventSystem.Instance.Emit(EEventName.OnActionKeysChangedBatch, new InputActionKeysChangedBatch(pendingActionNames));
		}
		catch (Exception ex) when (!completed)
		{
			Log.Instance.ErrorWithStack((ELogModule)32, (ELogAuthor)10, "输入切换失败后的批量按键通知异常", ex, default(ReadOnlySpan<(string, object)>));
		}
		finally
		{
			IsDispatching = false;
		}
	}

	internal static bool AddDisplayListener(Action<string> handle)
	{
		return DisplayEvents.Add(EEventName.OnActionKeyChanged, (Delegate)handle);
	}

	internal static bool RemoveDisplayListener(Action<string> handle)
	{
		return DisplayEvents.Remove(EEventName.OnActionKeyChanged, (Delegate)handle);
	}

	internal static bool Notify(string actionName)
	{
		bool flag = TryCollect(actionName);
		bool flag2 = EventSystem.Instance.Emit(EEventName.OnActionKeyChanged, actionName);
		if (!flag2 | flag)
		{
			return flag2;
		}
		try
		{
			return DisplayEvents.Emit<string>(EEventName.OnActionKeyChanged, actionName);
		}
		catch (Exception ex)
		{
			Log.Instance.ErrorWithStack((ELogModule)10, (ELogAuthor)37, "输入按键单项显示通知异常", ex, default(ReadOnlySpan<(string, object)>));
			return false;
		}
	}
}
