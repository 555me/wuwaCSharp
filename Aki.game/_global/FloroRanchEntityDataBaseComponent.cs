using Aki.Protocol;

public abstract class FloroRanchEntityDataBaseComponent : FloroRanchEntityComponentBase
{
	public abstract void RefreshEntityData(FloroRanchPlayUnit entityData);

	public abstract string Info();

	public abstract string DebugInfo();
}
