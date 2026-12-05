using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IMonsterShowOnDeathEffect : IMonsterShowOnDeathConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IMonsterShowOnDeathEffect Instance;

	public override EMonsterShowOnDeathType Type => (EMonsterShowOnDeathType)Instance.Type;

	public virtual int EffectId => Instance.EffectId;

	public static IMonsterShowOnDeathEffect Create(Aki.UniverseEditor.Interface.Fbs.Component.IMonsterShowOnDeathEffect? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMonsterShowOnDeathEffect
		{
			Instance = instance.Value
		};
	}
}
