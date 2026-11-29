using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IGraph3dEdgeNormal : IGraph3dEdgeBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IGraph3dEdgeNormal Instance;

	public override int Id => Instance.Id;

	public override int From => Instance.From;

	public override int To => Instance.To;

	public static IGraph3dEdgeNormal Create(Aki.UniverseEditor.Interface.Fbs.Component.IGraph3dEdgeNormal? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IGraph3dEdgeNormal
		{
			Instance = instance.Value
		};
	}
}
