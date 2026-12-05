using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISetJigsawItemType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISetJigsawItemType Instance;

	public virtual ESetJigsawItemType Type => (ESetJigsawItemType)Instance.Type;

	public static ISetJigsawItemType Create(Aki.UniverseEditor.Interface.Fbs.Action.ISetJigsawItemType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISetJigsawItemType
		{
			Instance = instance.Value
		};
	}
}
