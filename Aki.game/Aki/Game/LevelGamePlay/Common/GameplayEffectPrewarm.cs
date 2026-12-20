using System;
using System.Collections.Generic;
using CSharpScript.Game.Effect;
using UnrealEngine;

namespace Aki.Game.LevelGamePlay.Common;

public class GameplayEffectPrewarm : Singleton
{
	private const string PREWARM_REASON = "GameplayEffectPrewarm";

	private readonly List<string> Queue = new List<string>();

	private readonly HashSet<string> PendingPaths = new HashSet<string>();

	private bool IsScheduled;

	private static GameplayEffectPrewarm? _instance;

	public static GameplayEffectPrewarm Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new GameplayEffectPrewarm();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public void PreCreate(string? path)
	{
		if (!string.IsNullOrWhiteSpace(path) && EffectSystem.Instance.GetEffectLruCount(path) <= 0 && PendingPaths.Add(path))
		{
			Queue.Add(path);
			ScheduleNext();
		}
	}

	private void ScheduleNext()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		if (!IsScheduled && Queue.Count != 0)
		{
			IsScheduled = true;
			TimerSystem.Instance.Next((TTimerAction)((float _) =>
			{
				IsScheduled = false;
				SpawnNext();
			}), (Stat)null, (string)null);
		}
	}

	private void SpawnNext()
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		List<string> queue = Queue;
		string path = queue[queue.Count - 1];
		Queue.RemoveAt(Queue.Count - 1);
		if (EffectSystem.Instance.SpawnEffect((UObject?)(object)GlobalData.GameInstance, new Nullable(MathUtils.Instance.DefaultTransformDouble), path, "GameplayEffectPrewarm", new EffectContext(), EEffectType.Scene, null, (ELoadEffectResult result, int id) =>
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Expected Obj, but got Unknown
			PendingPaths.Remove(path);
			if (result == ELoadEffectResult.Success)
			{
				TimerSystem.Instance.Next((TTimerAction)((float _) =>
				{
					EffectSystem.Instance.StopEffectById(id, "GameplayEffectPrewarm", immediately: true);
				}), (Stat)null, (string)null);
			}
		}, null, prepare: true) == 0)
		{
			PendingPaths.Remove(path);
		}
		ScheduleNext();
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		GameplayEffectPrewarm? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static GameplayEffectPrewarm()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
