using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IFavoriteBtNodeInfo
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IFavoriteBtNodeInfo Instance;

	public virtual int Id => Instance.Id;

	public virtual string Desc => Instance.Desc;

	public static IFavoriteBtNodeInfo Create(Aki.UniverseEditor.Interface.Fbs.Quest.IFavoriteBtNodeInfo? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFavoriteBtNodeInfo
		{
			Instance = instance.Value
		};
	}
}
