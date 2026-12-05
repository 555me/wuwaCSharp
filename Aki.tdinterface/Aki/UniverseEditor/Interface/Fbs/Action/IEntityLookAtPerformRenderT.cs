namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IEntityLookAtPerformRenderT
{
	public int EntityId { get; set; }

	public int FaceExpressionId { get; set; }

	public IMontageIdT OverlapMontageId { get; set; }

	public ILookAtPerformOverlapMontageConfigT OverlapMontageConfig { get; set; }

	public byte NullMask { get; set; }

	public IEntityLookAtPerformRenderT()
	{
		EntityId = 0;
		FaceExpressionId = 0;
		OverlapMontageId = null;
		OverlapMontageConfig = null;
		NullMask = 0;
	}
}
