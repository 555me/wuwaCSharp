using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IAssignLoadingBackground : IOperation
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IAssignLoadingBackground Instance;

	public override EOperation Type => (EOperation)Instance.Type;

	public virtual string ImagePath => Instance.ImagePath;

	public static IAssignLoadingBackground Create(Aki.UniverseEditor.Interface.Fbs.Quest.IAssignLoadingBackground? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IAssignLoadingBackground
		{
			Instance = instance.Value
		};
	}
}
