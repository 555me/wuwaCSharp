using AkiClient.Game.Aki.Character.BaseCharacter;

namespace CSharpScript.Game.Module.QuickTimeAction.Condition;

public class CfgLazyConditionForAttribute : CfgLazyConditionBase
{
	public ESkillBehaviorComparisonLogic ComparisonLogic;

	public int Value;

	public int RangeL;

	public int RangeR;

	public int AttributeId1;

	public int AttributeId2;

	public int AttributeRate;

	public bool Reverse;

	public CfgLazyConditionForAttribute()
	{
		ConditionType = ELazyConditionType.属性检测;
	}
}
