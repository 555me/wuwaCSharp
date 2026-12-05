using CSharpScript.Game.Module.ActivityAction;

namespace CSharpScript.Game.Module.SolarSchool;

public abstract class SolarSchoolActionBase : ActivityActionBase
{
	public virtual bool ConsumesActionPoint => false;

	public virtual bool NeedPrepareFirstScreen => false;
}
