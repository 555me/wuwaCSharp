using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IFollowDecorationConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IFollowDecorationConfig Instance;

	public virtual EFollowDecorationType Type => (EFollowDecorationType)Instance.Type;

	public static IFollowDecorationConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IFollowDecorationConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFollowDecorationConfig
		{
			Instance = instance.Value
		};
	}
}
