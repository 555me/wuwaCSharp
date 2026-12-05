using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ICharacterLookAtEmptyData : ICharacterLookAtData
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ICharacterLookAtEmptyData Instance;

	public override ECharacterLookAt Type => (ECharacterLookAt)Instance.Type;

	public static ICharacterLookAtEmptyData Create(Aki.UniverseEditor.Interface.Fbs.Action.ICharacterLookAtEmptyData? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICharacterLookAtEmptyData
		{
			Instance = instance.Value
		};
	}
}
