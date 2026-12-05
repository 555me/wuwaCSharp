namespace CSharpScript.Game.LevelGamePlay.AlertArea;

public class AlertAreaData
{
	public float MinAlertValue;

	public float MaxAlertValue;

	public float AlertValue;

	public bool AlertUiEnabled;

	public bool AlertUiVisible;

	public AlertAreaData(float MinAlertValue, float MaxAlertValue)
	{
		this.MinAlertValue = MinAlertValue;
		this.MaxAlertValue = MaxAlertValue;
	}
}
