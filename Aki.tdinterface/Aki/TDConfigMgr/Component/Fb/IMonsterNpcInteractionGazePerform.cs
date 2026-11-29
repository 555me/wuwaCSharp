using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IMonsterNpcInteractionGazePerform : IMonsterNpcInteractionConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IMonsterNpcInteractionGazePerform Instance;

	public override EMonsterNpcInteractionType Type => (EMonsterNpcInteractionType)Instance.Type;

	public static IMonsterNpcInteractionGazePerform Create(Aki.UniverseEditor.Interface.Fbs.Component.IMonsterNpcInteractionGazePerform? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMonsterNpcInteractionGazePerform
		{
			Instance = instance.Value
		};
	}
}
