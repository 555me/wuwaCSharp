public class VisionEquipmentViewOpenParam : IVisionEquipmentViewOpenParam
{
	public int RoleId { get; set; }

	public int SelectIndex { get; set; }

	public ERoleViewSource? Source { get; set; }
}
