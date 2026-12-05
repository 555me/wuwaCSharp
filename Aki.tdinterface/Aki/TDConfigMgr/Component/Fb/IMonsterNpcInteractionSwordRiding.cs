using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IMonsterNpcInteractionSwordRiding : IMonsterNpcInteractionConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IMonsterNpcInteractionSwordRiding Instance;

	public override EMonsterNpcInteractionType Type => (EMonsterNpcInteractionType)Instance.Type;

	public static IMonsterNpcInteractionSwordRiding Create(Aki.UniverseEditor.Interface.Fbs.Component.IMonsterNpcInteractionSwordRiding? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMonsterNpcInteractionSwordRiding
		{
			Instance = instance.Value
		};
	}
}
