namespace CSharpScript.Game.Module.BattleUi.Views;

public class MonsterNpcAttackMachine
{
	private enum EState
	{
		NoUpdate,
		Updated
	}

	public float TargetPercent;

	public float CurrentPercent;

	public float Duration;

	private EState State;

	public float UpdatePercent(float delta)
	{
		if (CurrentPercent == TargetPercent)
		{
			State = EState.NoUpdate;
			return CurrentPercent;
		}
		if (Duration <= 0f)
		{
			CurrentPercent = TargetPercent;
			State = EState.Updated;
			return CurrentPercent;
		}
		float num = (TargetPercent - CurrentPercent) / Duration;
		CurrentPercent += num * delta;
		Duration -= delta;
		State = EState.Updated;
		return CurrentPercent;
	}

	public void SetTargetPercent(float percent, float lerpTime)
	{
		TargetPercent = percent;
		Duration = lerpTime;
	}

	public bool HasUpdate()
	{
		return State == EState.Updated;
	}
}
