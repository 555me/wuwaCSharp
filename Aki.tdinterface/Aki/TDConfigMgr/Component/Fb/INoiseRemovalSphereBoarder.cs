using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class INoiseRemovalSphereBoarder : INoiseRemovalBoarderBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.INoiseRemovalSphereBoarder Instance;

	public override ENoiseRemovalBoarderShape Type => (ENoiseRemovalBoarderShape)Instance.Type;

	public virtual float Radius => Instance.Radius;

	public static INoiseRemovalSphereBoarder Create(Aki.UniverseEditor.Interface.Fbs.Component.INoiseRemovalSphereBoarder? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new INoiseRemovalSphereBoarder
		{
			Instance = instance.Value
		};
	}
}
