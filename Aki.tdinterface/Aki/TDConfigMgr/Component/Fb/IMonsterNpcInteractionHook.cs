using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IMonsterNpcInteractionHook : IMonsterNpcInteractionConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IMonsterNpcInteractionHook Instance;

	public override EMonsterNpcInteractionType Type => (EMonsterNpcInteractionType)Instance.Type;

	public static IMonsterNpcInteractionHook Create(Aki.UniverseEditor.Interface.Fbs.Component.IMonsterNpcInteractionHook? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMonsterNpcInteractionHook
		{
			Instance = instance.Value
		};
	}
}
