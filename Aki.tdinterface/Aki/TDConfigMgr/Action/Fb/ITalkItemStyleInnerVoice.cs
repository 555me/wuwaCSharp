using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITalkItemStyleInnerVoice : ITalkItemStyle
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITalkItemStyleInnerVoice Instance;

	public override ETalkItemStyle Type => (ETalkItemStyle)Instance.Type;

	public static ITalkItemStyleInnerVoice Create(Aki.UniverseEditor.Interface.Fbs.Action.ITalkItemStyleInnerVoice? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITalkItemStyleInnerVoice
		{
			Instance = instance.Value
		};
	}
}
