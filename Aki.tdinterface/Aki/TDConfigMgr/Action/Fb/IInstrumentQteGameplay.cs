using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IInstrumentQteGameplay : IUiGame
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IInstrumentQteGameplay Instance;

	public override ESimpleGameplayType Type => (ESimpleGameplayType)Instance.Type;

	public virtual EInstrumentType InstrumentType => (EInstrumentType)Instance.InstrumentType;

	public virtual int Id => Instance.Id;

	public static IInstrumentQteGameplay Create(Aki.UniverseEditor.Interface.Fbs.Action.IInstrumentQteGameplay? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IInstrumentQteGameplay
		{
			Instance = instance.Value
		};
	}
}
