using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IMonsterNpcInteractionWallRun : IMonsterNpcInteractionConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IMonsterNpcInteractionWallRun Instance;

	public override EMonsterNpcInteractionType Type => (EMonsterNpcInteractionType)Instance.Type;

	public static IMonsterNpcInteractionWallRun Create(Aki.UniverseEditor.Interface.Fbs.Component.IMonsterNpcInteractionWallRun? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMonsterNpcInteractionWallRun
		{
			Instance = instance.Value
		};
	}
}
