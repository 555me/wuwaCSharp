namespace CSharpScript.Game.NewWorld.SceneItem.Manipulate;

internal class SceneItemManipulableResetState : SceneItemManipulableBaseState
{
	public SceneItemManipulableResetState(SceneItemManipulatableComponent sceneItem)
		: base(sceneItem)
	{
	}

	protected override void OnEnter()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		base.OnEnter();
		SceneItem.TryAddTagById(GameplayTagDefine.EGameplayTagId["关卡.Common.属性.未被控"]);
		if (!FNameUtil.IsNothing(SceneItem.ManipulateBaseConfig.待机状态碰撞预设))
		{
			SceneItem.ActorComp.GetPrimitiveComponent().SetCollisionProfileName(SceneItem.ManipulateBaseConfig.待机状态碰撞预设, true);
		}
		OpenPhysicsSplit();
		PropComp.IsMoving = false;
		if (SceneItem.FinishCheckInitAttach && SceneItem.EnableDynamicAttach)
		{
			SceneItem.TryReqAttachToFloor();
		}
	}

	protected override void OnExit()
	{
		base.OnExit();
		SceneItem.TryRemoveTagById(GameplayTagDefine.EGameplayTagId["关卡.Common.属性.未被控"]);
		ClosePhysicsSplit();
		PropComp.IsMoving = true;
	}
}
