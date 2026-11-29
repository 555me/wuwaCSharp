using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class INewHandInItemsProjectionMachine : INewHandInItemsBase
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.INewHandInItemsProjectionMachine Instance;

	public override ENewHandInItemsType Type => (ENewHandInItemsType)Instance.Type;

	public virtual int EntityId => Instance.EntityId;

	public virtual int ItemId => Instance.ItemId;

	public static INewHandInItemsProjectionMachine Create(Aki.UniverseEditor.Interface.Fbs.Quest.INewHandInItemsProjectionMachine? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new INewHandInItemsProjectionMachine
		{
			Instance = instance.Value
		};
	}
}
