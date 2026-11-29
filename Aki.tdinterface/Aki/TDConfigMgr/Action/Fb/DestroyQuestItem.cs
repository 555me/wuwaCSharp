using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class DestroyQuestItem : ActionParams
{
	private IDestroyQuestItem Instance;

	public virtual int ItemId => Instance.ItemId;

	public virtual int Count => Instance.Count;

	public virtual bool IsAll => Instance.IsAll;

	public static DestroyQuestItem Create(IDestroyQuestItem? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new DestroyQuestItem
		{
			Instance = instance.Value
		};
	}
}
