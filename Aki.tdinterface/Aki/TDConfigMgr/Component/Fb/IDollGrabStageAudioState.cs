using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IDollGrabStageAudioState
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IDollGrabStageAudioState Instance;

	public virtual string Group => Instance.Group;

	public virtual string State => Instance.State;

	public static IDollGrabStageAudioState Create(Aki.UniverseEditor.Interface.Fbs.Component.IDollGrabStageAudioState? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDollGrabStageAudioState
		{
			Instance = instance.Value
		};
	}
}
