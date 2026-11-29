using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ILiveUiFinishConfig : ILiveUiConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ILiveUiFinishConfig Instance;

	public override ELiveUiType Type => (ELiveUiType)Instance.Type;

	public virtual int SettlementId => Instance.SettlementId;

	public static ILiveUiFinishConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.ILiveUiFinishConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILiveUiFinishConfig
		{
			Instance = instance.Value
		};
	}
}
