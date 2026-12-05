using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IActivateAllCorrectPiece : IJigsawCompleteCondition
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IActivateAllCorrectPiece Instance;

	public override EJigsawCompleteCondition Type => (EJigsawCompleteCondition)Instance.Type;

	public static IActivateAllCorrectPiece Create(Aki.UniverseEditor.Interface.Fbs.Component.IActivateAllCorrectPiece? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IActivateAllCorrectPiece
		{
			Instance = instance.Value
		};
	}
}
