using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IPermanentRogueUi : IShowUi
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IPermanentRogueUi Instance;

	public override EShowUiType Type => (EShowUiType)Instance.Type;

	public virtual ERogueUiType UiType => (ERogueUiType)Instance.UiType;

	public virtual int BindId => Instance.BindId;

	public static IPermanentRogueUi Create(Aki.UniverseEditor.Interface.Fbs.Quest.IPermanentRogueUi? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPermanentRogueUi
		{
			Instance = instance.Value
		};
	}
}
