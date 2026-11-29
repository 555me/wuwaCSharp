using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IEaseData
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IEaseData Instance;

	public virtual EEaseType Type => (EEaseType)Instance.Type;

	public virtual float Duration => Instance.Duration;

	public static IEaseData Create(Aki.UniverseEditor.Interface.Fbs.Action.IEaseData? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IEaseData
		{
			Instance = instance.Value
		};
	}
}
