using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IMontageConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IMontageConfig Instance;

	public virtual EMontageConfigType Type => (EMontageConfigType)Instance.Type;

	public static IMontageConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.IMontageConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMontageConfig
		{
			Instance = instance.Value
		};
	}
}
