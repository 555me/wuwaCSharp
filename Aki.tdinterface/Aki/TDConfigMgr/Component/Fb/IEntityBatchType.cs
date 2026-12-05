using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IEntityBatchType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IEntityBatchType Instance;

	public virtual EEntityBatchType Type => (EEntityBatchType)Instance.Type;

	public static IEntityBatchType Create(Aki.UniverseEditor.Interface.Fbs.Component.IEntityBatchType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IEntityBatchType
		{
			Instance = instance.Value
		};
	}
}
