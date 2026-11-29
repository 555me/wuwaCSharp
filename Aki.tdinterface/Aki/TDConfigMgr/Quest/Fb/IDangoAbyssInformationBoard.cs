using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IDangoAbyssInformationBoard : IInformationBoardType
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IDangoAbyssInformationBoard Instance;

	public override EInformationBoardType Type => (EInformationBoardType)Instance.Type;

	public static IDangoAbyssInformationBoard Create(Aki.UniverseEditor.Interface.Fbs.Quest.IDangoAbyssInformationBoard? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDangoAbyssInformationBoard
		{
			Instance = instance.Value
		};
	}
}
