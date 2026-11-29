using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ITakePhoto2Target
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ITakePhoto2Target Instance;

	private ITakePhoto2TargetCameraDistanceCondition? _TargetCameraDistanceConditionCache;

	private bool _TargetCameraDistanceConditionInited;

	public virtual ETakePhoto2TargetType Type => (ETakePhoto2TargetType)Instance.Type;

	public virtual bool? IsOptionalTarget
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.IsOptionalTarget;
		}
	}

	public virtual ITakePhoto2TargetCameraDistanceCondition? TargetCameraDistanceCondition
	{
		get
		{
			if (_TargetCameraDistanceConditionInited)
			{
				return _TargetCameraDistanceConditionCache;
			}
			_TargetCameraDistanceConditionInited = true;
			_TargetCameraDistanceConditionCache = ITakePhoto2TargetCameraDistanceCondition.Create(Instance.TargetCameraDistanceCondition);
			return _TargetCameraDistanceConditionCache;
		}
	}

	public static ITakePhoto2Target Create(Aki.UniverseEditor.Interface.Fbs.Quest.ITakePhoto2Target? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITakePhoto2Target
		{
			Instance = instance.Value
		};
	}
}
