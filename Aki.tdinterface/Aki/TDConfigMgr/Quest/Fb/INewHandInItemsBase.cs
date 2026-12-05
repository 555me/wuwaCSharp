using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class INewHandInItemsBase
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.INewHandInItemsBase Instance;

	public virtual ENewHandInItemsType Type => (ENewHandInItemsType)Instance.Type;

	public static INewHandInItemsBase Create(Aki.UniverseEditor.Interface.Fbs.Quest.INewHandInItemsBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new INewHandInItemsBase
		{
			Instance = instance.Value
		};
	}
}
