namespace CSharpScript.Game.Ui;

internal class UiComponentsTweenData
{
	public float TargetAlpha;

	public float TargetSize;

	public float Time;

	public UiComponentsTweenData(float alpha, float size, float time)
	{
		TargetAlpha = alpha;
		TargetSize = size;
		Time = time;
	}
}
