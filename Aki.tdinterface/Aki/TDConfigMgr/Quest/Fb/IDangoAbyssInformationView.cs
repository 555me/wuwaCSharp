using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IDangoAbyssInformationView : IInformationViewType
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IDangoAbyssInformationView Instance;

	public override EInformationViewType Type => (EInformationViewType)Instance.Type;

	public static IDangoAbyssInformationView Create(Aki.UniverseEditor.Interface.Fbs.Quest.IDangoAbyssInformationView? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDangoAbyssInformationView
		{
			Instance = instance.Value
		};
	}
}
