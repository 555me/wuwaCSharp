using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class CompleteChildQuest : ActionParams
{
	private ICompleteChildQuest Instance;

	public virtual int QuestId => Instance.QuestId;

	public virtual int NodeId => Instance.NodeId;

	public static CompleteChildQuest Create(ICompleteChildQuest? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new CompleteChildQuest
		{
			Instance = instance.Value
		};
	}
}
