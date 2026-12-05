namespace Aki.UniverseEditor.Interface.Fbs.Entity;

public class IEntityVoxelInfoT
{
	public int EntityId { get; set; }

	public IVoxelInfoT VoxelInfo { get; set; }

	public IEntityVoxelInfoT()
	{
		EntityId = 0;
		VoxelInfo = null;
	}
}
