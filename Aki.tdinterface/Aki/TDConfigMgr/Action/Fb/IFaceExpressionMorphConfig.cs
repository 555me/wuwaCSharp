using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IFaceExpressionMorphConfig : IFaceExpressionConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IFaceExpressionMorphConfig Instance;

	public override EFaceExpressionConfigType Type => (EFaceExpressionConfigType)Instance.Type;

	public virtual string MorphData => Instance.MorphData;

	public static IFaceExpressionMorphConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.IFaceExpressionMorphConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFaceExpressionMorphConfig
		{
			Instance = instance.Value
		};
	}
}
