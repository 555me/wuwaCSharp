using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPlotAudioConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPlotAudioConfig Instance;

	private IPlotVoiceFadeOutOnInterrupt? _VoiceFadeOutOnInterruptCache;

	private bool _VoiceFadeOutOnInterruptInited;

	public virtual IPlotVoiceFadeOutOnInterrupt? VoiceFadeOutOnInterrupt
	{
		get
		{
			if (_VoiceFadeOutOnInterruptInited)
			{
				return _VoiceFadeOutOnInterruptCache;
			}
			_VoiceFadeOutOnInterruptInited = true;
			_VoiceFadeOutOnInterruptCache = IPlotVoiceFadeOutOnInterrupt.Create(Instance.VoiceFadeOutOnInterrupt);
			return _VoiceFadeOutOnInterruptCache;
		}
	}

	public static IPlotAudioConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.IPlotAudioConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPlotAudioConfig
		{
			Instance = instance.Value
		};
	}
}
