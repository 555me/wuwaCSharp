using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IDynamicSummonGongduolaPointT
{
	public int EntityId { get; set; }

	public string Id { get; set; }

	public IVectorInfoT Position { get; set; }

	public IVectorInfoT Rotation { get; set; }

	public EWorldAxisType Gravity { get; set; }

	public IDynamicSummonGongduolaPointT()
	{
		EntityId = 0;
		Id = null;
		Position = null;
		Rotation = null;
		Gravity = EWorldAxisType.PositiveX;
	}
}
