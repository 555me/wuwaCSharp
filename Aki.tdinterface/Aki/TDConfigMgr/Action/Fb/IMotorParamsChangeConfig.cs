using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IMotorParamsChangeConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IMotorParamsChangeConfig Instance;

	public virtual EMotorParamsChangeType Type => (EMotorParamsChangeType)Instance.Type;

	public static IMotorParamsChangeConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.IMotorParamsChangeConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMotorParamsChangeConfig
		{
			Instance = instance.Value
		};
	}
}
