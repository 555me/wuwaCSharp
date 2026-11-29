public class LevelBuffSceneItem : LevelBuffBase
{
	public LevelBuffSceneItem(Entity entity, long buffId, string[] @params, float param1, float param2)
		: base(entity, buffId, @params, param1, param2)
	{
	}

	public override void OnRemoved(bool bPremature)
	{
	}

	public override void OnStackChanged(int newCount, int oldCount, bool bPremature)
	{
	}
}
