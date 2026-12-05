using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IElementalBoxTargetPrefabPos : IElementalBoxTargetPosTypeBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IElementalBoxTargetPrefabPos Instance;

	public override EElementalBoxTargetPosType Type => (EElementalBoxTargetPosType)Instance.Type;

	public virtual string TargetKey => Instance.TargetKey;

	public static IElementalBoxTargetPrefabPos Create(Aki.UniverseEditor.Interface.Fbs.Action.IElementalBoxTargetPrefabPos? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IElementalBoxTargetPrefabPos
		{
			Instance = instance.Value
		};
	}
}
