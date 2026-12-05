using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IGroupFinishConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IGroupFinishConfig Instance;

	public virtual EGroupFinishConfig Type => (EGroupFinishConfig)Instance.Type;

	public static IGroupFinishConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IGroupFinishConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IGroupFinishConfig
		{
			Instance = instance.Value
		};
	}
}
