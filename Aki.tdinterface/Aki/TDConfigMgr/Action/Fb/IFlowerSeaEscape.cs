using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IFlowerSeaEscape : IUiGame
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IFlowerSeaEscape Instance;

	public override ESimpleGameplayType Type => (ESimpleGameplayType)Instance.Type;

	public virtual int EndAreaEntityId => Instance.EndAreaEntityId;

	public virtual string ConfigDa => Instance.ConfigDa;

	public virtual string SpreadingState => Instance.SpreadingState;

	public virtual string PausedState => Instance.PausedState;

	public virtual string ResetState => Instance.ResetState;

	public static IFlowerSeaEscape Create(Aki.UniverseEditor.Interface.Fbs.Action.IFlowerSeaEscape? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFlowerSeaEscape
		{
			Instance = instance.Value
		};
	}
}
