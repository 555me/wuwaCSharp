using System;
using System.Collections.Generic;
using UnrealEngine;

[StaticVariableRuleIgnore]
public class DelegateUtils
{
	private static Dictionary<Delegate, UnrealScriptDelegate>? _manualReleaseDelegates;

	private static Dictionary<Delegate, UnrealScriptDelegate> ManualReleaseDelegates => _manualReleaseDelegates;

	public static T ToManualReleaseDelegate<T>(Delegate callback) where T : UnrealScriptDelegate, new()
	{
		T val = new T();
		((UnrealScriptDelegate)val).DynamicBind(callback);
		ManualReleaseDelegates.Add(callback, (UnrealScriptDelegate)(object)val);
		return val;
	}

	public static void ReleaseManualReleaseDelegate(Delegate callBack)
	{
		ManualReleaseDelegates.Remove(callBack);
	}

	public static void CreateStaticDefaultValue()
	{
		_manualReleaseDelegates = new Dictionary<Delegate, UnrealScriptDelegate>();
	}

	public static void ResetStaticDefaultValue()
	{
		_manualReleaseDelegates = null;
	}
}
