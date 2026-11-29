using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ISpecialProcess
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ISpecialProcess Instance;

	public virtual ESpecialProcess Type => (ESpecialProcess)Instance.Type;

	public static ISpecialProcess Create(Aki.UniverseEditor.Interface.Fbs.Quest.ISpecialProcess? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISpecialProcess
		{
			Instance = instance.Value
		};
	}
}
