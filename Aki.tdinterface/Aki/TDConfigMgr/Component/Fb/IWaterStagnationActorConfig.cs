using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IWaterStagnationActorConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IWaterStagnationActorConfig Instance;

	public virtual int SeqRefEntity => Instance.SeqRefEntity;

	public static IWaterStagnationActorConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IWaterStagnationActorConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IWaterStagnationActorConfig
		{
			Instance = instance.Value
		};
	}
}
