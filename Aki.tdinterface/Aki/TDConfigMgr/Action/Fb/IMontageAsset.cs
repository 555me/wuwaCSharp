using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IMontageAsset : IMontageConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IMontageAsset Instance;

	public override EMontageConfigType Type => (EMontageConfigType)Instance.Type;

	public virtual string Asset => Instance.Asset;

	public static IMontageAsset Create(Aki.UniverseEditor.Interface.Fbs.Action.IMontageAsset? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMontageAsset
		{
			Instance = instance.Value
		};
	}
}
