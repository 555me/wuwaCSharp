using System;
using System.Collections.Generic;
using System.Text;
using UnrealEngine;

public class ActorSystemDebugger : Singleton
{
	private readonly string GetRecordPath = "f:/full_get_put_actor.csv";

	private readonly bool EnableDebugger;

	private readonly List<GetPutRecord> AllGetRecord = new List<GetPutRecord>();

	private static ActorSystemDebugger? _instance;

	public static ActorSystemDebugger Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new ActorSystemDebugger();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public void RecordGetPut(GetPutRecord record)
	{
		if (EnableDebugger)
		{
			AllGetRecord.Add(record);
		}
	}

	public void OutPutCsv(string? getRecordPath)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("类名,操作类型,是否命中,时间戳,此类型总数,命中率,池中总量,待销毁数量");
		for (int i = 0; i < AllGetRecord.Count; i++)
		{
			GetPutRecord getPutRecord = AllGetRecord[i];
			string text = getPutRecord.TimeStamp.ToString();
			if (text.Length > 5)
			{
				text = text.Substring(5);
			}
			stringBuilder.Append(getPutRecord.ClassName).Append(',').Append(getPutRecord.GetOrPut)
				.Append(',')
				.Append(getPutRecord.Hit)
				.Append(',')
				.Append(text)
				.Append(',')
				.Append(getPutRecord.ThisTypeTotal)
				.Append(',')
				.Append(getPutRecord.HitRate)
				.Append(',')
				.Append(getPutRecord.CurrentTotal)
				.Append(',')
				.Append(getPutRecord.PendingKillNum)
				.AppendLine();
		}
		string text2 = stringBuilder.ToString();
		if (!string.IsNullOrEmpty(getRecordPath))
		{
			UKuroStaticLibrary.SaveStringToFile(text2, getRecordPath, false);
		}
		else
		{
			UKuroStaticLibrary.SaveStringToFile(text2, GetRecordPath, false);
		}
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		ActorSystemDebugger? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static ActorSystemDebugger()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
