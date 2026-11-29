using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch;

public interface IDropItemInstance
{
	UniTask OnInit(IDropCatchDropItemParams @params);

	void OnTick(float deltaTime);

	IDropCatchBounds GetItemBounds();

	void OnCollision(IRoleInstance role);

	int GetInstanceId();

	int GetItemId();

	void OnRecycle();

	void Destroy();
}
