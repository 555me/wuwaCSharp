using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ILevelAiCycleModeType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ILevelAiCycleModeType Instance;

	public virtual ELevelAiCycleMode Type => (ELevelAiCycleMode)Instance.Type;

	public static ILevelAiCycleModeType Create(Aki.UniverseEditor.Interface.Fbs.Component.ILevelAiCycleModeType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILevelAiCycleModeType
		{
			Instance = instance.Value
		};
	}
}
