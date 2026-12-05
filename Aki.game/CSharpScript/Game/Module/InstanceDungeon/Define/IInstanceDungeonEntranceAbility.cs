using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.InstanceDungeon.Define;

public abstract class IInstanceDungeonEntranceAbility : UiPanelBase
{
	public abstract string ResourceId { get; }

	public abstract UniTask RefreshExternalAsync();

	public virtual void RefreshOnTick()
	{
	}
}
