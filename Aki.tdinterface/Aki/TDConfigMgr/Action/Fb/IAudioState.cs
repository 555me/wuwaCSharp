using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IAudioState
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IAudioState Instance;

	public virtual string Group => Instance.Group;

	public virtual string State => Instance.State;

	public static IAudioState Create(Aki.UniverseEditor.Interface.Fbs.Action.IAudioState? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IAudioState
		{
			Instance = instance.Value
		};
	}
}
