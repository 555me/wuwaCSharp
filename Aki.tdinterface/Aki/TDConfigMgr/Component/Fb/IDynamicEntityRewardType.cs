using Aki.TDConfigMgr.Action;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IDynamicEntityRewardType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IDynamicEntityRewardType Instance;

	public virtual EDynamicEntityRewardType Type => (EDynamicEntityRewardType)Instance.Type;

	public static IDynamicEntityRewardType Create(Aki.UniverseEditor.Interface.Fbs.Component.IDynamicEntityRewardType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDynamicEntityRewardType
		{
			Instance = instance.Value
		};
	}
}
