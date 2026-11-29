using CSharpScript.Game.Input;

namespace CSharpScript.Game.Module.Interaction;

public interface ILongPressInteractRestriction
{
	void Enter(EInputAction? triggerAction);

	void Press(EInputAction? triggerAction);

	void Release(EInputAction? triggerAction);

	void Exit(EInputAction? triggerAction);
}
