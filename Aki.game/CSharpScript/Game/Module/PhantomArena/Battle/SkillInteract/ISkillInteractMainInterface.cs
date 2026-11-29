using CSharpScript.Game.Module.PhantomArena.Battle.Model;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.PhantomArena.Battle.SkillInteract;

public interface ISkillInteractMainInterface
{
	UniTask StartSkillInteract();

	void CancelSkillInteract();

	ISkillTriggerInfo GetData();

	void FinishSkillInteract();
}
