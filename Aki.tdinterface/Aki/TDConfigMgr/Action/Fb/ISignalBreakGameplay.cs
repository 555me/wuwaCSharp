using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISignalBreakGameplay : IUiGame
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISignalBreakGameplay Instance;

	public override ESimpleGameplayType Type => (ESimpleGameplayType)Instance.Type;

	public virtual string SignalBreakId => Instance.SignalBreakId;

	public static ISignalBreakGameplay Create(Aki.UniverseEditor.Interface.Fbs.Action.ISignalBreakGameplay? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISignalBreakGameplay
		{
			Instance = instance.Value
		};
	}
}
