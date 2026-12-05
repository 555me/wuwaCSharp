public class BulletConditionResult
{
	public bool HasConstResult;

	public bool ConstResult;

	public bool KeepEnable;

	public bool KeepDisable;

	public void Clear()
	{
		HasConstResult = false;
		ConstResult = false;
		KeepEnable = false;
		KeepDisable = false;
	}
}
