namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IMovingCameraTimeParamsT
{
	public float FadeInTime { get; set; }

	public float AfterFadeInStayTime { get; set; }

	public float FadeOutTime { get; set; }

	public float BeforeFadeOutStayTime { get; set; }

	public IMovingCameraTimeParamsT()
	{
		FadeInTime = 0f;
		AfterFadeInStayTime = 0f;
		FadeOutTime = 0f;
		BeforeFadeOutStayTime = 0f;
	}
}
