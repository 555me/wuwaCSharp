using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IDisableHLOD : IOperation
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IDisableHLOD Instance;

	public override EOperation Type => (EOperation)Instance.Type;

	public virtual bool IsDisable => Instance.IsDisable;

	public static IDisableHLOD Create(Aki.UniverseEditor.Interface.Fbs.Quest.IDisableHLOD? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDisableHLOD
		{
			Instance = instance.Value
		};
	}
}
