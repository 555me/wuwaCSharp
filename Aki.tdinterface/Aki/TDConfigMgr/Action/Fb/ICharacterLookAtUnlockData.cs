using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ICharacterLookAtUnlockData : ICharacterLookAtData
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ICharacterLookAtUnlockData Instance;

	public override ECharacterLookAt Type => (ECharacterLookAt)Instance.Type;

	public static ICharacterLookAtUnlockData Create(Aki.UniverseEditor.Interface.Fbs.Action.ICharacterLookAtUnlockData? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICharacterLookAtUnlockData
		{
			Instance = instance.Value
		};
	}
}
