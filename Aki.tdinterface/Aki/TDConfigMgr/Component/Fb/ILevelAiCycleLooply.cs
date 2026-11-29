using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ILevelAiCycleLooply : ILevelAiCycleModeType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ILevelAiCycleLooply Instance;

	public override ELevelAiCycleMode Type => (ELevelAiCycleMode)Instance.Type;

	public virtual bool IsCircle => Instance.IsCircle;

	public static ILevelAiCycleLooply Create(Aki.UniverseEditor.Interface.Fbs.Component.ILevelAiCycleLooply? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILevelAiCycleLooply
		{
			Instance = instance.Value
		};
	}
}
