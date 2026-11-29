using System;
using System.Collections.Generic;
using CSharpScript.Typing;
using UnrealEngine;
using UnrealEngine.Utils;

public class CycleCounter : Singleton
{
	public const int STAT_MAX_NAME_LENGTH = 800;

	private bool Enabled = KuroApplication.IsWithStat();

	private bool EnabledNew = KuroApplication.IsWithStat();

	private bool NeedCheck = !KuroApplication.IsBuildShipping();

	private bool NeedCheckNew = !KuroApplication.IsBuildShipping();

	private bool SwitchChanged;

	private readonly Stack<string> NameStack = new Stack<string>();

	private static CycleCounter? _instance;

	public bool IsEnabled => Enabled;

	public static CycleCounter Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new CycleCounter();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public void RefreshState()
	{
		SwitchChanged = false;
		if (Enabled != EnabledNew)
		{
			Enabled = EnabledNew;
			SwitchChanged = true;
			if (!Enabled)
			{
				int size = NameStack.Size;
				for (int i = 0; i < size; i++)
				{
					FKuroCycleCounter.StopCycleCounter();
				}
				NameStack.Clear();
			}
		}
		if (NeedCheck != NeedCheckNew)
		{
			NeedCheck = NeedCheckNew;
			SwitchChanged = true;
		}
	}

	public void SetEnable(bool enabled)
	{
		EnabledNew = enabled;
	}

	public void SetNeedCheck(bool enable)
	{
		NeedCheckNew = enable;
	}

	public void Start(string statName)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		if (Enabled)
		{
			FKuroCycleCounter.StartCycleCounterByName(FName.op_Implicit(statName));
			CheckStart(statName);
		}
	}

	public void CheckStart(string statName)
	{
		if (NeedCheck)
		{
			NameStack.Push(statName);
		}
	}

	public void Stop(string statName)
	{
		if (Enabled && IsPassedStackCheck(statName))
		{
			FKuroCycleCounter.StopCycleCounter();
		}
	}

	public bool IsPassedStackCheck(string statName)
	{
		if (!NeedCheck)
		{
			return true;
		}
		if (NameStack.Size > 0)
		{
			if (statName == NameStack.Peek())
			{
				NameStack.Pop();
				return true;
			}
			bool flag = false;
			foreach (string item in NameStack)
			{
				if (item == statName)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				List<string> list = new List<string>();
				list.Add(NameStack.Pop());
				string text = list[0];
				while (text != statName)
				{
					FKuroCycleCounter.StopCycleCounter();
					list.Add(NameStack.Pop());
					text = list[list.Count - 1];
				}
				UnrealLogger.Error("CycleCounter.Stop()匹配失败，已尝试从栈中恢复 current stat name: " + statName + ", none stopped names: " + string.Join(", ", list));
				return true;
			}
		}
		if (SwitchChanged)
		{
			UnrealLogger.Info("CycleCounter.Stop()匹配失败，但当前帧切换过开关状态 name: " + statName);
			return true;
		}
		UnrealLogger.Error("CycleCounter.Stop()匹配失败 name: " + statName);
		return false;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		CycleCounter? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static CycleCounter()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
