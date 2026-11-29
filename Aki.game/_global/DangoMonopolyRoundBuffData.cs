public class DangoMonopolyRoundBuffData : IDangoMonopolyRoundBuffData
{
	public int DangoId { get; set; }

	public int PropertyId { get; set; }

	public int GridId { get; set; }

	public bool IsActive { get; set; }

	public string DangoIcon { get; set; } = "";

	public string DangoName { get; set; } = "";

	public string PropertyDesc { get; set; } = "";

	public string PropertyTitle { get; set; } = "";
}
