using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IInformationViewType
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IInformationViewType Instance;

	public virtual EInformationViewType Type => (EInformationViewType)Instance.Type;

	public static IInformationViewType Create(Aki.UniverseEditor.Interface.Fbs.Quest.IInformationViewType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IInformationViewType
		{
			Instance = instance.Value
		};
	}
}
