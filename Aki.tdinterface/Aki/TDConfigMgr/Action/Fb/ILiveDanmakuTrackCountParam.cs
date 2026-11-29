using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ILiveDanmakuTrackCountParam : ILiveParamConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ILiveDanmakuTrackCountParam Instance;

	public override ELiveParamType Type => (ELiveParamType)Instance.Type;

	public virtual int TrackCount => Instance.TrackCount;

	public static ILiveDanmakuTrackCountParam Create(Aki.UniverseEditor.Interface.Fbs.Action.ILiveDanmakuTrackCountParam? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILiveDanmakuTrackCountParam
		{
			Instance = instance.Value
		};
	}
}
