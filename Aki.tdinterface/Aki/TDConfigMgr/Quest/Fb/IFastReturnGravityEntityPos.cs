using Aki.TDConfigMgr.Action;
using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IFastReturnGravityEntityPos : IFastReturnPosBase
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IFastReturnGravityEntityPos Instance;

	private ITeleportTransitionType _TransitionOptionCache;

	private bool _TransitionOptionInited;

	public override EFastReturnPosType Type => (EFastReturnPosType)Instance.Type;

	public virtual int EntityId => Instance.EntityId;

	public virtual ITeleportTransitionType TransitionOption
	{
		get
		{
			if (_TransitionOptionInited)
			{
				return _TransitionOptionCache;
			}
			_TransitionOptionInited = true;
			_TransitionOptionCache = QuestReadHelper.ReadIFastReturnGravityEntityPos_TransitionOption(Instance);
			return _TransitionOptionCache;
		}
	}

	public static IFastReturnGravityEntityPos Create(Aki.UniverseEditor.Interface.Fbs.Quest.IFastReturnGravityEntityPos? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFastReturnGravityEntityPos
		{
			Instance = instance.Value
		};
	}
}
