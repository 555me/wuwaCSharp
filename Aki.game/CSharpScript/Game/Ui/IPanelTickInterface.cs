namespace CSharpScript.Game.Ui;

public interface IPanelTickInterface
{
	void Tick(float deltaTime);

	void AfterTick(float deltaTime);
}
