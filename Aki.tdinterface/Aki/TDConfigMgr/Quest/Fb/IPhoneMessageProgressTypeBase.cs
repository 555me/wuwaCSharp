using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IPhoneMessageProgressTypeBase
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IPhoneMessageProgressTypeBase Instance;

	public virtual EPhoneMessageProgressType Type => (EPhoneMessageProgressType)Instance.Type;

	public static IPhoneMessageProgressTypeBase Create(Aki.UniverseEditor.Interface.Fbs.Quest.IPhoneMessageProgressTypeBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPhoneMessageProgressTypeBase
		{
			Instance = instance.Value
		};
	}
}
