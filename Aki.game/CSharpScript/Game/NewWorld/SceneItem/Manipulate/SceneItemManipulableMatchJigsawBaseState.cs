using CSharpScript.Game.NewWorld.SceneItem.Jigsaw;

namespace CSharpScript.Game.NewWorld.SceneItem.Manipulate;

public class SceneItemManipulableMatchJigsawBaseState : SceneItemManipulableMatchOutletState
{
	public SceneItemManipulableMatchJigsawBaseState(SceneItemManipulatableComponent SceneItem)
		: base(SceneItem)
	{
	}

	protected override void OnEnter()
	{
		SceneItem.TryAddTagById(GetIsCorrect() ? GameplayTagDefine.EGameplayTagId["关卡.Common.属性.底座中.正确"] : GameplayTagDefine.EGameplayTagId["关卡.Common.属性.底座中.错误"]);
		SceneItem.IsCanBeHeld = true;
		OpenPhysicsSplit();
	}

	protected override void OnExit()
	{
		SceneItem.TryRemoveTagById(GameplayTagDefine.EGameplayTagId["关卡.Common.属性.底座中.正确"]);
		SceneItem.TryRemoveTagById(GameplayTagDefine.EGameplayTagId["关卡.Common.属性.底座中.错误"]);
		ClosePhysicsSplit();
	}

	private bool GetIsCorrect()
	{
		SceneItemJigsawItemComponent component = ((EntityComponent)SceneItem).Entity.GetComponent<SceneItemJigsawItemComponent>();
		SceneItemJigsawBaseComponent putDownBase = component.PutDownBase;
		JigsawIndex index = ((putDownBase != null && ((EntityComponent)putDownBase).Valid) ? component.PutDownIndex : null);
		return SceneItem.ActivatedOutlet.GetIsCorrect(((EntityComponent)SceneItem).Entity, index);
	}
}
