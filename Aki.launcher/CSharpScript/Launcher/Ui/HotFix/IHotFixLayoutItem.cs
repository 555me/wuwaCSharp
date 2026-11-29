using UnrealEngine;

namespace CSharpScript.Launcher.Ui.HotFix;

public interface IHotFixLayoutItem
{
	void SetRootActor(AActor actor);

	void Refresh(IHotFixLayoutData data);

	void SetActive(bool active);

	void Destroy();
}
