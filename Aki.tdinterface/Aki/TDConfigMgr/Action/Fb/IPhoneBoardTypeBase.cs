using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPhoneBoardTypeBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPhoneBoardTypeBase Instance;

	public virtual EPhoneBoardType Type => (EPhoneBoardType)Instance.Type;

	public static IPhoneBoardTypeBase Create(Aki.UniverseEditor.Interface.Fbs.Action.IPhoneBoardTypeBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPhoneBoardTypeBase
		{
			Instance = instance.Value
		};
	}
}
