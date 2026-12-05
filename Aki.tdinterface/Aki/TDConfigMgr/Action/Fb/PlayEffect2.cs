using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class PlayEffect2 : ActionParams
{
	private IPlayEffect2 Instance;

	public virtual EEffectType Type => (EEffectType)Instance.Type;

	public virtual string Path => Instance.Path;

	public static PlayEffect2 Create(IPlayEffect2? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new PlayEffect2
		{
			Instance = instance.Value
		};
	}
}
