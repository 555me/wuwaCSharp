using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ITakePhoto2BeforeYourEyesMode : ITakePhoto2ModeBase
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ITakePhoto2BeforeYourEyesMode Instance;

	private Aki.TDConfigMgr.Quest.ITakePhoto2SuccessCameraBehaviorBase _SuccessCameraBehaviorCache;

	private bool _SuccessCameraBehaviorInited;

	private ITakePhoto2SuccessCameraRestriction? _SuccessCameraRestrictionCache;

	private bool _SuccessCameraRestrictionInited;

	public override ETakePhoto2Mode Type => (ETakePhoto2Mode)Instance.Type;

	public virtual Aki.TDConfigMgr.Quest.ITakePhoto2SuccessCameraBehaviorBase SuccessCameraBehavior
	{
		get
		{
			if (_SuccessCameraBehaviorInited)
			{
				return _SuccessCameraBehaviorCache;
			}
			_SuccessCameraBehaviorInited = true;
			_SuccessCameraBehaviorCache = QuestReadHelper.ReadITakePhoto2BeforeYourEyesMode_SuccessCameraBehavior(Instance);
			return _SuccessCameraBehaviorCache;
		}
	}

	public virtual ITakePhoto2SuccessCameraRestriction? SuccessCameraRestriction
	{
		get
		{
			if (_SuccessCameraRestrictionInited)
			{
				return _SuccessCameraRestrictionCache;
			}
			_SuccessCameraRestrictionInited = true;
			_SuccessCameraRestrictionCache = ITakePhoto2SuccessCameraRestriction.Create(Instance.SuccessCameraRestriction);
			return _SuccessCameraRestrictionCache;
		}
	}

	public static ITakePhoto2BeforeYourEyesMode Create(Aki.UniverseEditor.Interface.Fbs.Quest.ITakePhoto2BeforeYourEyesMode? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITakePhoto2BeforeYourEyesMode
		{
			Instance = instance.Value
		};
	}
}
