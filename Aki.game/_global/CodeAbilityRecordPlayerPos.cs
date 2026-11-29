using System.Collections.Generic;
using UnrealEngine;

public class CodeAbilityRecordPlayerPos(CharacterSpecialSkillComponent specialSkillComponent, string abilityName) : CodeAbilityBase(specialSkillComponent, abilityName)
{
	private TimerHandle? Timer;

	private int MaxRecordCount;

	private string BlackboardKey = "";

	private int RecordInterval;

	private Queue<Vector> RecordPositions = new Queue<Vector>(4);

	protected override bool OnInit(FKuroCodeFunctionPayload payload)
	{
		MaxRecordCount = ((IReadOnlyDictionary<string, int>)payload.IntValues).GetValueOrDefault("记录数量", 10);
		int valueOrDefault = ((IReadOnlyDictionary<string, int>)payload.IntValues).GetValueOrDefault("记录时长", 1000);
		BlackboardKey = ((IReadOnlyDictionary<string, string>)payload.StringValues).GetValueOrDefault("黑板Key", "PlayerPos");
		RecordInterval = valueOrDefault / MaxRecordCount;
		if (RecordInterval < 20)
		{
			RecordInterval = 20;
			MaxRecordCount = valueOrDefault / RecordInterval;
		}
		return true;
	}

	protected override bool OnBegin()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected Obj, but got Unknown
		RecordPositions.Clear();
		RecordPosition();
		Timer = TimerSystem.Instance.Forever((TTimerAction)OnTimer, (float)RecordInterval, 1f, (Stat)null, (string)null, true);
		return true;
	}

	protected override void OnEnd(string reason)
	{
		if (Timer != null)
		{
			TimerSystem.Instance.Remove(Timer);
			Timer = null;
		}
	}

	private void OnTimer(float delta)
	{
		RecordPosition();
	}

	private void RecordPosition()
	{
		if (RecordPositions.Size >= MaxRecordCount)
		{
			RecordPositions.Pop();
		}
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity != null && getCurrentEntity.Valid)
		{
			Vector actorLocationProxy = ((Entity)getCurrentEntity.Entity).GetComponent<BaseActorComponent>().ActorLocationProxy;
			RecordPositions.Push(actorLocationProxy);
		}
		Vector val = default;
		if (RecordPositions.TryGetFront(ref val))
		{
			BlackboardController.Instance.SetVectorValueByEntity(((ObjectBase)GetOwnerEntity()).Id, BlackboardKey, val.X, val.Y, val.Z);
		}
	}
}
