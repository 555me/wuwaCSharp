using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class UiDangoOddsComponent : UiModelComponentBase
{
	protected UiModelActorComponent UiModelActorComponent;

	protected UiModelDataComponent UiModelDataComponent;

	protected RacingBetsOddsItem UiOddsItem;

	private readonly Vector OddsOffset = Vector.Create(0.0, 0.0, 120.0);

	private readonly Vector TargetOffset = Vector.Create(0.0, 0.0, 120.0);

	protected override void OnInit()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		UiOddsItem = new RacingBetsOddsItem();
		UiOddsItem.CreateByResourceIdAsync("UiItem_RoleBetNum", UiLayer.Instance.GetLayerRootUiItem(ELayerType.Pop));
		NeedTick = true;
		UiModelActorComponent = Owner.CheckGetComponent<UiModelActorComponent>();
		UiModelDataComponent = Owner.CheckGetComponent<UiModelDataComponent>();
	}

	protected override void OnStart()
	{
		EventSystem.Instance.AddWithTarget(Owner, EEventName.OnUiModelLoadComplete, OnModelLoadComplete);
	}

	protected override void OnTick(float deltaTime)
	{
		FollowRootPosition();
	}

	protected override void OnEnd()
	{
		EventSystem.Instance.RemoveWithTarget(Owner, EEventName.OnUiModelLoadComplete, OnModelLoadComplete);
		UiOddsItem.Destroy();
	}

	private void OnModelLoadComplete()
	{
		FollowRootPosition();
	}

	private void FollowRootPosition()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		if (UiModelActorComponent != null)
		{
			AActor actor = UiModelActorComponent.GetActor();
			float z = UiModelActorComponent.Actor.GetActorScale3D().Z;
			OddsOffset.Multiply((double)z, TargetOffset);
			FVector2D actorLguiPos = UiModelUtil.Instance.GetActorLguiPos(actor, TargetOffset);
			UiOddsItem.SetItemOffset(actorLguiPos);
		}
	}

	public void SetOffset(float offset)
	{
		if (offset != 0f)
		{
			OddsOffset.Z = offset;
		}
	}

	public void Refresh(int odds, int rank, bool isBet)
	{
		UiOddsItem.RefreshUi(odds, rank, isBet);
	}

	public void SetVisible(bool visible)
	{
		UiOddsItem.SetVisible(visible);
	}
}
