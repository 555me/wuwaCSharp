public class FloroRanchDayEndTask : FloroRanchDailyTaskBase
{
	protected override void OnExecute()
	{
		FloroRanchEntityActionSystem.DayEnd();
		Complete();
	}
}
