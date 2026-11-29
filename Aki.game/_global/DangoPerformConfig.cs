using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;

public class DangoPerformConfig
{
	public EDangoActionPerformType ActionType;

	public EDangoActionTargetType ActionTargetType;

	public EDangoActionPerformType RecursionActionType;

	public int Duration;

	public List<DangoPerformEffectConfig> EffectConfigList = new List<DangoPerformEffectConfig>();
}
