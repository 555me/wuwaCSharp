using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IAtomicProcessBase
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IAtomicProcessBase Instance;

	public virtual EAtomicProcess Type => (EAtomicProcess)Instance.Type;

	public static IAtomicProcessBase Create(Aki.UniverseEditor.Interface.Fbs.Quest.IAtomicProcessBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IAtomicProcessBase
		{
			Instance = instance.Value
		};
	}
}
