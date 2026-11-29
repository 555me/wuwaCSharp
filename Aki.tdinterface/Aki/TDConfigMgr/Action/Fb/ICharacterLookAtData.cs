using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ICharacterLookAtData
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ICharacterLookAtData Instance;

	public virtual ECharacterLookAt Type => (ECharacterLookAt)Instance.Type;

	public static ICharacterLookAtData Create(Aki.UniverseEditor.Interface.Fbs.Action.ICharacterLookAtData? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICharacterLookAtData
		{
			Instance = instance.Value
		};
	}
}
