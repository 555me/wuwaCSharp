using CSharpScript.Game.Input;

public interface ICharacterInputObserver
{
	void OnInputPress(EInputAction action, float time);

	void OnInputRelease(EInputAction action, float time);

	void OnObserverCleared()
	{
	}
}
