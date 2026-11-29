namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPlotAudioConfigT
{
	public IPlotVoiceFadeOutOnInterruptT VoiceFadeOutOnInterrupt { get; set; }

	public IPlotAudioConfigT()
	{
		VoiceFadeOutOnInterrupt = null;
	}
}
