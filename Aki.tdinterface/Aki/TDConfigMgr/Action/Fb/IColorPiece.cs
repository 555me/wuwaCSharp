using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IColorPiece
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IColorPiece Instance;

	public virtual EPieceColorType Color => (EPieceColorType)Instance.Color;

	public static IColorPiece Create(Aki.UniverseEditor.Interface.Fbs.Action.IColorPiece? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IColorPiece
		{
			Instance = instance.Value
		};
	}
}
