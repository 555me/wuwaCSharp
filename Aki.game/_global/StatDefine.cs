using System;
using System.Collections.Generic;
using CSharpScript.Typing;
using UnrealEngine;

public class StatDefine : IStaticVariableResetter
{
	public const bool BATTLESTAT_ENABLED = true;

	public const string BATTLESTAT_GROUP = "STATGROUP_KuroBattle";

	public static Dictionary<string, Stat?>? battleStat;

	private static Action<UObject, string, APlayerController?>? orgExecuteConsoleCommand;

	static StatDefine()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	private static Dictionary<string, Stat?> InitializeBattleStat()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>
		{
			{ "BulletTick", "Bullet Tick" },
			{ "BulletAfterTick", "Bullet AfterTick" },
			{ "MonsterTick", "Monster Tick" },
			{ "FightCameraTick", "FightCamera Tick" },
			{ "BulletCreate", "Bullet Create" },
			{ "BulletDestroy", "Bullet Destroy" }
		};
		Dictionary<string, Stat> dictionary2 = new Dictionary<string, Stat>();
		foreach (KeyValuePair<string, string> item in dictionary)
		{
			dictionary2[item.Key] = Stat.CreateNoFlameGraph(item.Value, "", "STATGROUP_KuroBattle");
		}
		return dictionary2;
	}

	private static void StatConsoleCommand(UObject worldContextObject, string command, APlayerController? specificPlayer = null)
	{
		double microseconds = KuroTime.GetMicroseconds64();
		orgExecuteConsoleCommand?.Invoke(worldContextObject, command, specificPlayer);
		double num = KuroTime.GetMicroseconds64() - microseconds;
		string text = command.Replace("[ .]+", "_");
		FKuroPerfSightHelper.PostValueFloat1("ExecuteConsoleCommand", text, (float)num);
	}

	public static void InitStatConsoleCommand()
	{
		orgExecuteConsoleCommand = UKismetSystemLibrary.ExecuteConsoleCommand;
	}

	public static void CreateStaticDefaultValue()
	{
		battleStat = InitializeBattleStat();
	}

	public static void ResetStaticDefaultValue()
	{
		battleStat = null;
		orgExecuteConsoleCommand = null;
	}
}
