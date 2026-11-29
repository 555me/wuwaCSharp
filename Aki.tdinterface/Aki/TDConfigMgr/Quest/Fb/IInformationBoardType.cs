using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IInformationBoardType
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IInformationBoardType Instance;

	public virtual EInformationBoardType Type => (EInformationBoardType)Instance.Type;

	public static IInformationBoardType Create(Aki.UniverseEditor.Interface.Fbs.Quest.IInformationBoardType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IInformationBoardType
		{
			Instance = instance.Value
		};
	}
}
