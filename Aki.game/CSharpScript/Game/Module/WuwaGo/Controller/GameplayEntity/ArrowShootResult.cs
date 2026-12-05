using CSharpScript.Game.Module.WuwaGo.Model.Role;

namespace CSharpScript.Game.Module.WuwaGo.Controller.GameplayEntity;

public class ArrowShootResult : IArrowShootResult
{
	public WuWaGoRole? HitRole { get; set; }

	public required bool HitWall { get; set; }

	public required float TargetDistanceMeter { get; set; }
}
