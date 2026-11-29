public class FlyRaceStrengthHandle : RaceStrengthHandle
{
	protected override void InitTagAndAttributeId()
	{
		FormationAttributeId = EFormationAttributeId.FlameRaceStrength;
		VisibleTagId = GameplayTagDefine.EGameplayTagId["关卡.圣火追逐.专用ui"];
		SpeedUpTagId = GameplayTagDefine.EGameplayTagId["关卡.圣火追逐.能量不衰减"];
	}
}
