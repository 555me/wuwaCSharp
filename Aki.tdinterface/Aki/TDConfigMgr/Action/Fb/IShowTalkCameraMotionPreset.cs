using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IShowTalkCameraMotionPreset : IShowTalkCameraMotion
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IShowTalkCameraMotionPreset Instance;

	private IFlowCameraShake? _CamShakeCache;

	private bool _CamShakeInited;

	public override EShowTalkCameraMotionType Type => (EShowTalkCameraMotionType)Instance.Type;

	public virtual string Sequence => Instance.Sequence;

	public virtual IFlowCameraShake? CamShake
	{
		get
		{
			if (_CamShakeInited)
			{
				return _CamShakeCache;
			}
			_CamShakeInited = true;
			_CamShakeCache = IFlowCameraShake.Create(Instance.CamShake);
			return _CamShakeCache;
		}
	}

	public static IShowTalkCameraMotionPreset Create(Aki.UniverseEditor.Interface.Fbs.Action.IShowTalkCameraMotionPreset? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IShowTalkCameraMotionPreset
		{
			Instance = instance.Value
		};
	}
}
