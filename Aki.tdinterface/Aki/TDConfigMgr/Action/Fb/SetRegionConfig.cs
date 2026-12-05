using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class SetRegionConfig : ActionParams
{
	private ISetRegionConfig Instance;

	public virtual ERegionConfigType Type => (ERegionConfigType)Instance.Type;

	public static SetRegionConfig Create(ISetRegionConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SetRegionConfig
		{
			Instance = instance.Value
		};
	}
}
