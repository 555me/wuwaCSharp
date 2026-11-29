using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IMowBuffDistribute : IShowUi
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IMowBuffDistribute Instance;

	public override EShowUiType Type => (EShowUiType)Instance.Type;

	public virtual int BoardId => Instance.BoardId;

	public static IMowBuffDistribute Create(Aki.UniverseEditor.Interface.Fbs.Quest.IMowBuffDistribute? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMowBuffDistribute
		{
			Instance = instance.Value
		};
	}
}
