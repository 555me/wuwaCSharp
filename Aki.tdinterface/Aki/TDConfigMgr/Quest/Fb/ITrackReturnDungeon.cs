using Aki.TDConfigMgr.Action;
using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ITrackReturnDungeon
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ITrackReturnDungeon Instance;

	private ITeleportTransitionType _TransitionOptionCache;

	private bool _TransitionOptionInited;

	public virtual int DungeonId => Instance.DungeonId;

	public virtual bool? IsRegroup
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.IsRegroup;
		}
	}

	public virtual ITeleportTransitionType TransitionOption
	{
		get
		{
			if (_TransitionOptionInited)
			{
				return _TransitionOptionCache;
			}
			_TransitionOptionInited = true;
			_TransitionOptionCache = QuestReadHelper.ReadITrackReturnDungeon_TransitionOption(Instance);
			return _TransitionOptionCache;
		}
	}

	public virtual string? TidTip => Instance.TidTip;

	public virtual string? EdTidTip => null;

	public static ITrackReturnDungeon Create(Aki.UniverseEditor.Interface.Fbs.Quest.ITrackReturnDungeon? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITrackReturnDungeon
		{
			Instance = instance.Value
		};
	}
}
