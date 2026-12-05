namespace CSharpScript.Game.Module.RoleUi.RoleDevelop;

public interface IRoleDevelopPhantomSuitData
{
	int DevelopRoleId { get; set; }

	int FetterGroupId { get; set; }

	VisionFetterRecommendInfo VisionFetterRecommendInfo { get; set; }

	int? FirstVisionMonsterId { get; set; }

	bool? IsNeedFetterButton { get; set; }
}
