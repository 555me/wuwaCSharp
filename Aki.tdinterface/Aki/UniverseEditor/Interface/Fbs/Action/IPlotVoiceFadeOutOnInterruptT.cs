using Aki.UniverseEditor.Interface.Fbs.Common;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPlotVoiceFadeOutOnInterruptT
{
	public float FadeDuration { get; set; }

	public EAudioFadeCurveType FadeCurve { get; set; }

	public byte NullMask { get; set; }

	public IPlotVoiceFadeOutOnInterruptT()
	{
		FadeDuration = 0f;
		FadeCurve = EAudioFadeCurveType.Log3;
		NullMask = 0;
	}
}
