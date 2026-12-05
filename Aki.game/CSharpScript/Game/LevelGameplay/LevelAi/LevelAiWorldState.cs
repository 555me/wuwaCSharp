using System;
using System.Collections.Generic;

namespace CSharpScript.Game.LevelGamePlay.LevelAi;

public class LevelAiWorldState : IStaticVariableResetter
{
	private static int UidGenerator;

	public readonly int Uid = ++UidGenerator;

	public Dictionary<string, bool> BooleanWorldState = new Dictionary<string, bool>();

	public Dictionary<string, long> IntWorldState = new Dictionary<string, long>();

	static LevelAiWorldState()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public void SetBooleanWorldState(string key, bool value)
	{
		BooleanWorldState[key] = value;
	}

	public void SetIntWorldState(string key, long value)
	{
		IntWorldState[key] = value;
	}

	public void RemoveBooleanWorldState(string key)
	{
		BooleanWorldState.Remove(key);
	}

	public void RemoveIntWorldState(string key)
	{
		IntWorldState.Remove(key);
	}

	public bool GetBooleanWorldState(string key)
	{
		return BooleanWorldState[key];
	}

	public long GetIntWorldState(string key)
	{
		return IntWorldState[key];
	}

	public LevelAiWorldState MakeCopy()
	{
		LevelAiWorldState levelAiWorldState = new LevelAiWorldState();
		foreach (KeyValuePair<string, bool> item in BooleanWorldState)
		{
			levelAiWorldState.BooleanWorldState[item.Key] = item.Value;
		}
		foreach (KeyValuePair<string, long> item2 in IntWorldState)
		{
			levelAiWorldState.IntWorldState[item2.Key] = item2.Value;
		}
		return levelAiWorldState;
	}

	public static void CreateStaticDefaultValue()
	{
		UidGenerator = 0;
	}

	public static void ResetStaticDefaultValue()
	{
		UidGenerator = 0;
	}
}
