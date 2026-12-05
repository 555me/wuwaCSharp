using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IGroupAiMode
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IGroupAiMode Instance;

	public virtual EGroupAiMode Type => (EGroupAiMode)Instance.Type;

	public static IGroupAiMode Create(Aki.UniverseEditor.Interface.Fbs.Component.IGroupAiMode? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IGroupAiMode
		{
			Instance = instance.Value
		};
	}
}
