using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ILiveClearScConfig : ILiveScOperation
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ILiveClearScConfig Instance;

	public override ELiveScOperationType Type => (ELiveScOperationType)Instance.Type;

	public static ILiveClearScConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.ILiveClearScConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILiveClearScConfig
		{
			Instance = instance.Value
		};
	}
}
