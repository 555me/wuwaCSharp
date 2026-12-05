using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ITrackQuestBranchBoardConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ITrackQuestBranchBoardConfig Instance;

	public virtual int Id => Instance.Id;

	public virtual bool? EnableAnimation
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.EnableAnimation;
		}
	}

	public static ITrackQuestBranchBoardConfig Create(Aki.UniverseEditor.Interface.Fbs.Quest.ITrackQuestBranchBoardConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITrackQuestBranchBoardConfig
		{
			Instance = instance.Value
		};
	}
}
