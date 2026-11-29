using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IJigsawCompleteCondition
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IJigsawCompleteCondition Instance;

	public virtual EJigsawCompleteCondition Type => (EJigsawCompleteCondition)Instance.Type;

	public static IJigsawCompleteCondition Create(Aki.UniverseEditor.Interface.Fbs.Component.IJigsawCompleteCondition? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IJigsawCompleteCondition
		{
			Instance = instance.Value
		};
	}
}
