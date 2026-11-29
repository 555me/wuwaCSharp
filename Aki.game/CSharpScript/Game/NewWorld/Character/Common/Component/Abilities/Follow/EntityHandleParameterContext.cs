using CSharpScript.Game.Utils.ResponsibilityChain;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow;

public class EntityHandleParameterContext(EntityHandle entityHandle) : IParameterContext
{
	public EntityHandle EntityHandle = entityHandle;

	public EPlayerFollowerHandlerType? OutPlayerFollowerHandlerType;

	public bool IsValid()
	{
		return EntityHandle.Valid;
	}
}
