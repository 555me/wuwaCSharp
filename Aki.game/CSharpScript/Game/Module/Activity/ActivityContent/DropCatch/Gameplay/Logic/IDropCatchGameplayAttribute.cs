namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Gameplay.Logic;

public interface IDropCatchGameplayAttribute
{
	float GetBaseValue();

	float GetFinalValue();

	void SetFinalValue(float value);

	void Reset();
}
