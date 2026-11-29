using Aki.UniverseEditor.Interface.Fbs.Common;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IAudioFadeT
{
	public EAudioFadeCurveType FadeCurve { get; set; }

	public int FadeDuration { get; set; }

	public IAudioFadeT()
	{
		FadeCurve = EAudioFadeCurveType.Log3;
		FadeDuration = 0;
	}
}
