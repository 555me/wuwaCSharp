namespace CSharpScript.Game.Module.Activity.ActivityContent.MowingRisk;

public class BuffNodeTweenData
{
	public float Percentage { get; set; }

	public MowingBuffUnit BuffNodeItem { get; set; }

	public BuffNodeTweenData(float percentage, MowingBuffUnit buffNodeItem)
	{
		Percentage = percentage;
		BuffNodeItem = buffNodeItem;
	}
}
