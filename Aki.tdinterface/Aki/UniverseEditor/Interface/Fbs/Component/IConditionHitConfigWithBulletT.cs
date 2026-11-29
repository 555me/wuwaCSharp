using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IConditionHitConfigWithBulletT
{
	public IConditionGroupT Conditions { get; set; }

	public string State { get; set; }

	public THitBulletTypeUnion HitBullets { get; set; }

	public IConditionHitConfigWithBulletT()
	{
		Conditions = null;
		State = null;
		HitBullets = null;
	}
}
