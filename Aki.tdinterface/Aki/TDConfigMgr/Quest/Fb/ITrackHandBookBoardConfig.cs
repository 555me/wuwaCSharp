using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ITrackHandBookBoardConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ITrackHandBookBoardConfig Instance;

	public virtual int Id => Instance.Id;

	public static ITrackHandBookBoardConfig Create(Aki.UniverseEditor.Interface.Fbs.Quest.ITrackHandBookBoardConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITrackHandBookBoardConfig
		{
			Instance = instance.Value
		};
	}
}
