using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IGraph3dEdgeBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IGraph3dEdgeBase Instance;

	public virtual int Id => Instance.Id;

	public virtual int From => Instance.From;

	public virtual int To => Instance.To;

	public static IGraph3dEdgeBase Create(Aki.UniverseEditor.Interface.Fbs.Component.IGraph3dEdgeBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IGraph3dEdgeBase
		{
			Instance = instance.Value
		};
	}
}
