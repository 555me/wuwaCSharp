using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class INoiseRemovalBoarderBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.INoiseRemovalBoarderBase Instance;

	public virtual ENoiseRemovalBoarderShape Type => (ENoiseRemovalBoarderShape)Instance.Type;

	public static INoiseRemovalBoarderBase Create(Aki.UniverseEditor.Interface.Fbs.Component.INoiseRemovalBoarderBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new INoiseRemovalBoarderBase
		{
			Instance = instance.Value
		};
	}
}
