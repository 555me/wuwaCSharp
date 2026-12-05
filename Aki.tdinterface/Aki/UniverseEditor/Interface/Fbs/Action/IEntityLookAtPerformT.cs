namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IEntityLookAtPerformT
{
	public int EntityId { get; set; }

	public int FaceExpressionId { get; set; }

	public int OverlapMontageId { get; set; }

	public ILookAtPerformOverlapMontageConfigT OverlapMontageConfig { get; set; }

	public byte NullMask { get; set; }

	public IEntityLookAtPerformT()
	{
		EntityId = 0;
		FaceExpressionId = 0;
		OverlapMontageId = 0;
		OverlapMontageConfig = null;
		NullMask = 0;
	}
}
