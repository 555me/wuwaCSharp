using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IFastReturnPosBase
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IFastReturnPosBase Instance;

	public virtual EFastReturnPosType Type => (EFastReturnPosType)Instance.Type;

	public static IFastReturnPosBase Create(Aki.UniverseEditor.Interface.Fbs.Quest.IFastReturnPosBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFastReturnPosBase
		{
			Instance = instance.Value
		};
	}
}
