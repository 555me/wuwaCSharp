using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPlayPianoGameplay : IUiGame
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPlayPianoGameplay Instance;

	public override ESimpleGameplayType Type => (ESimpleGameplayType)Instance.Type;

	public virtual int SplineEntityId => Instance.SplineEntityId;

	public virtual int RangeEntityId => Instance.RangeEntityId;

	public static IPlayPianoGameplay Create(Aki.UniverseEditor.Interface.Fbs.Action.IPlayPianoGameplay? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPlayPianoGameplay
		{
			Instance = instance.Value
		};
	}
}
