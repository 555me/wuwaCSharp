using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IRogueAbilitySelect : IShowUi
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IRogueAbilitySelect Instance;

	public override EShowUiType Type => (EShowUiType)Instance.Type;

	public virtual ERogueAbilityType AbilityType => (ERogueAbilityType)Instance.AbilityType;

	public virtual int BindId => Instance.BindId;

	public static IRogueAbilitySelect Create(Aki.UniverseEditor.Interface.Fbs.Quest.IRogueAbilitySelect? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRogueAbilitySelect
		{
			Instance = instance.Value
		};
	}
}
