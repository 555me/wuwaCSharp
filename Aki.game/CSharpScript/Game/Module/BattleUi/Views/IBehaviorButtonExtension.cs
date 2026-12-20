namespace CSharpScript.Game.Module.BattleUi.Views;

public interface IBehaviorButtonExtension
{
	void Attach(BehaviorButtonContext context);

	void OnPressed();

	void OnReleased();

	void Cancel();

	void Detach();
}
