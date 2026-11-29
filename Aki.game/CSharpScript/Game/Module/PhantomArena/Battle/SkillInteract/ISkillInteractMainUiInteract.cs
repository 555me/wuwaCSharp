namespace CSharpScript.Game.Module.PhantomArena.Battle.SkillInteract;

public interface ISkillInteractMainUiInteract
{
	bool ReceiveClickData(ESkillInteractMainUiInteractType type, params object[] data);
}
