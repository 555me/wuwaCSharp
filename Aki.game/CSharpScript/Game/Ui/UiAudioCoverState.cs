namespace CSharpScript.Game.Ui;

public class UiAudioCoverState
{
	private float AlphaInternal;

	private float LevelInternal;

	public float Alpha
	{
		get
		{
			return MathUtils.Instance.Clamp(AlphaInternal, 0f, 1f);
		}
		set
		{
			AlphaInternal = value;
		}
	}

	public float Level
	{
		get
		{
			return MathUtils.Instance.Clamp(LevelInternal, 0f, 1f);
		}
		set
		{
			LevelInternal = value;
		}
	}
}
