using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IMorseCode : IUiGame
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IMorseCode Instance;

	public override ESimpleGameplayType Type => (ESimpleGameplayType)Instance.Type;

	public virtual string MorseCodeId => Instance.MorseCodeId;

	public static IMorseCode Create(Aki.UniverseEditor.Interface.Fbs.Action.IMorseCode? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMorseCode
		{
			Instance = instance.Value
		};
	}
}
