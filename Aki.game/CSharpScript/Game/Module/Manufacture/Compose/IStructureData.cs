namespace CSharpScript.Game.Module.Manufacture.Compose;

public class IStructureData : IBaseItemData
{
	public ESubStructureDataType SubType { get; set; }

	public int StructureCount { get; set; }

	public int LastRoleId { get; set; }
}
