using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ICharacterLookAtPlayerData : ICharacterLookAtData
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ICharacterLookAtPlayerData Instance;

	public override ECharacterLookAt Type => (ECharacterLookAt)Instance.Type;

	public static ICharacterLookAtPlayerData Create(Aki.UniverseEditor.Interface.Fbs.Action.ICharacterLookAtPlayerData? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICharacterLookAtPlayerData
		{
			Instance = instance.Value
		};
	}
}
