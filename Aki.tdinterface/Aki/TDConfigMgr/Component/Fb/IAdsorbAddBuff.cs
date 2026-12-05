using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IAdsorbAddBuff : IAddBuffMode
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IAdsorbAddBuff Instance;

	public override EBuffProducerMode Type => (EBuffProducerMode)Instance.Type;

	public virtual int Speed => Instance.Speed;

	public static IAdsorbAddBuff Create(Aki.UniverseEditor.Interface.Fbs.Component.IAdsorbAddBuff? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IAdsorbAddBuff
		{
			Instance = instance.Value
		};
	}
}
