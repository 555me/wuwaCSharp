using Aki.Config;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.InteractHandler;

public abstract class ManipulateInteractHandlerBase(IManipulateInteractContext context) : IManipulateInteractHandler
{
	protected readonly IManipulateInteractContext Context = context;

	public abstract bool Start();

	public abstract void End();

	protected void ApplyInteractBuff()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		RoleInfo value = Context.ActorComp.CreatureData.GetRoleConfig().Value;
		string roleBody = value.RoleBody;
		Context.CurBuffId = ((roleBody == "MaleXL") ? 640003013 : 640003012);
		Context.BuffComp.AddBuff(Context.CurBuffId.Value, new AddBuffParam
		{
			InstigatorId = Context.CreatureDataComp.GetCreatureDataId(),
			Level = 1,
			Reason = "[CharacterManipulateInteractComponent]"
		});
	}

	protected void RemoveInteractBuffImmediate()
	{
		if (Context.BuffComp != null && Context.CurBuffId.HasValue)
		{
			Context.BuffComp.RemoveBuff(Context.CurBuffId.Value, -1, "[CharacterManipulateInteractComponent]");
			Context.CurBuffId = null;
		}
	}
}
