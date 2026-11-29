using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IImmediateAddBuff : IAddBuffMode
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IImmediateAddBuff Instance;

	public override EBuffProducerMode Type => (EBuffProducerMode)Instance.Type;

	public static IImmediateAddBuff Create(Aki.UniverseEditor.Interface.Fbs.Component.IImmediateAddBuff? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IImmediateAddBuff
		{
			Instance = instance.Value
		};
	}
}
