using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITeleControlConfig : IExploreConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITeleControlConfig Instance;

	public override EExploreStateType Type => (EExploreStateType)Instance.Type;

	public virtual ETeleControlType TeleControlType => (ETeleControlType)Instance.TeleControlType;

	public static ITeleControlConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.ITeleControlConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITeleControlConfig
		{
			Instance = instance.Value
		};
	}
}
