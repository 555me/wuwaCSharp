namespace CSharpScript.Game.Module.GeneralLogicTree.BehaviorNode.ChildQuestNode;

public class TickBehaviorNode(int nodeId) : ChildQuestNodeBase(nodeId)
{
	private TimerHandle? TimerId;

	protected float IntervalTime = 20f;

	protected override void OnStart(ENodeStatusUpdateReason reason)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected Obj, but got Unknown
		base.OnStart(reason);
		TimerId = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)Tick, (float)(int)IntervalTime, 1f, (Stat)null, (string)null, true);
	}

	protected override void OnEnd(bool bFinished)
	{
		RemoveTimer();
		base.OnEnd(bFinished);
	}

	protected void RemoveTimer()
	{
		if (TimerSystem.GameplayTimeInstance.Has(TimerId))
		{
			TimerSystem.GameplayTimeInstance.Remove(TimerId);
		}
	}

	private void Tick(float _)
	{
		OnTick(IntervalTime);
	}

	protected virtual void OnTick(float delta)
	{
	}
}
