using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IQuestActionContext : IActionContextType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IQuestActionContext Instance;

	public new virtual string Type => Instance.Type;

	public virtual bool? IsChildQuestOfDungeon
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.IsChildQuestOfDungeon;
		}
	}

	public static IQuestActionContext Create(Aki.UniverseEditor.Interface.Fbs.Action.IQuestActionContext? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IQuestActionContext
		{
			Instance = instance.Value
		};
	}
}
