using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay;

public class EventTempData : IStaticVariableResetter
{
	public string EventType = "";

	public Dictionary<string, string>? EventParams;

	public ActionParams? EventParamsNew;

	public int EventEntityId;

	public GeneralContext? Context;

	public int PlayerId = -1;

	public int SessionId = -1;

	public int ActionIndex = -1;

	public int ActionId;

	public string ActionGuid = "";

	public bool IsAsync;

	public AActor? EventTrigger;

	private static List<EventTempData> Pool;

	static EventTempData()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public void Reset()
	{
		EventType = "";
		EventParams = null;
		EventParamsNew = null;
		EventType = "";
		Context = null;
		PlayerId = -1;
		SessionId = -1;
		ActionIndex = -1;
		ActionId = 0;
		EventEntityId = 0;
		EventTrigger = null;
		IsAsync = false;
	}

	public static EventTempData Create()
	{
		if (Pool.Count > 0)
		{
			EventTempData result = Pool[Pool.Count - 1];
			Pool.RemoveAt(Pool.Count - 1);
			return result;
		}
		return new EventTempData();
	}

	public static void Release(EventTempData data)
	{
		data.Reset();
		Pool.Add(data);
	}

	public static void CreateStaticDefaultValue()
	{
		Pool = new List<EventTempData>();
	}

	public static void ResetStaticDefaultValue()
	{
		Pool = null;
	}
}
