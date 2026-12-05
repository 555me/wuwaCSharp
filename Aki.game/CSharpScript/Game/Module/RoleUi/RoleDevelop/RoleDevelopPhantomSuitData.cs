namespace CSharpScript.Game.Module.RoleUi.RoleDevelop;

public class RoleDevelopPhantomSuitData : IRoleDevelopPhantomSuitData
{
	public int DevelopRoleId { get; set; }

	public int FetterGroupId { get; set; }

	public VisionFetterRecommendInfo VisionFetterRecommendInfo { get; set; }

	public int? FirstVisionMonsterId { get; set; }

	public bool? IsNeedFetterButton { get; set; }
}
