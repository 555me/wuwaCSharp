using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IGridPaintingGameplay : IUiGame
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IGridPaintingGameplay Instance;

	public override ESimpleGameplayType Type => (ESimpleGameplayType)Instance.Type;

	public virtual int GroupId => Instance.GroupId;

	public static IGridPaintingGameplay Create(Aki.UniverseEditor.Interface.Fbs.Action.IGridPaintingGameplay? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IGridPaintingGameplay
		{
			Instance = instance.Value
		};
	}
}
