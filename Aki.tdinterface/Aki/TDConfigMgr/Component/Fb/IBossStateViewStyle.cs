using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IBossStateViewStyle
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IBossStateViewStyle Instance;

	public virtual EBossStateViewStyle Type => (EBossStateViewStyle)Instance.Type;

	public static IBossStateViewStyle Create(Aki.UniverseEditor.Interface.Fbs.Component.IBossStateViewStyle? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IBossStateViewStyle
		{
			Instance = instance.Value
		};
	}
}
