using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IInformationSubTitle
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IInformationSubTitle Instance;

	public virtual string TidTitle => Instance.TidTitle;

	public virtual string TidContent => Instance.TidContent;

	public virtual string? EdTidTitle => null;

	public virtual string? EdTidContent => null;

	public static IInformationSubTitle Create(Aki.UniverseEditor.Interface.Fbs.Quest.IInformationSubTitle? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IInformationSubTitle
		{
			Instance = instance.Value
		};
	}
}
