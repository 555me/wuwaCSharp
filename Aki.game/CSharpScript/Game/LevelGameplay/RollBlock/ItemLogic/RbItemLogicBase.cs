using System.Reflection;
using Aki.Protocol;

namespace CSharpScript.Game.LevelGamePlay.RollBlock.ItemLogic;

public class RbItemLogicBase
{
	protected RbItemComponent? Owner;

	public bool NeedUpdate;

	public RbItemLogicBase(RbItemComponent owner)
	{
		Owner = owner;
		MethodInfo method = GetType().GetMethod("Update", BindingFlags.Instance | BindingFlags.Public);
		MethodInfo method2 = typeof(RbItemLogicBase).GetMethod("Update", BindingFlags.Instance | BindingFlags.Public);
		NeedUpdate = method != null && method2 != null && method != method2;
	}

	public virtual void Start(OneOf<RbBreakableObstaclePbType, RbLaserEmitterPbType> info)
	{
	}

	public virtual void End()
	{
	}

	public virtual void Update(float delta)
	{
	}

	public virtual void OnRbItemUpdate(OneOf<RbBreakableObstaclePbType, RbLaserEmitterPbType> info)
	{
	}

	public virtual void OnStateChange(int stateId)
	{
	}
}
