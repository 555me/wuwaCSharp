using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IInformationView : IShowUi
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IInformationView Instance;

	public override EShowUiType Type => (EShowUiType)Instance.Type;

	public virtual int InformationViewId => Instance.InformationViewId;

	public static IInformationView Create(Aki.UniverseEditor.Interface.Fbs.Quest.IInformationView? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IInformationView
		{
			Instance = instance.Value
		};
	}
}
