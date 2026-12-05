using CSharpScript.Game.Module.WuwaGo.Model.Role;

namespace CSharpScript.Game.Module.WuwaGo.Controller.GameplayEntity;

public interface IArrowShootResult
{
	WuWaGoRole? HitRole { get; set; }

	bool HitWall { get; set; }

	float TargetDistanceMeter { get; set; }
}
