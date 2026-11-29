using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class UiModelLoadingIconComponent : UiModelComponentBase
{
	protected UiModelActorComponent? UiModelActorComponent;

	protected UiModelDataComponent? UiModelDataComponent;

	protected RoleModelLoadingItem? LoadingItem;

	private UUIItem? FollowUiItem;

	protected override void OnInit()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		LoadingItem = new RoleModelLoadingItem();
		UniTaskExtensions.Forget(LoadingItem.CreateByResourceIdAsync("UiItem_Loading_Prefab", UiLayer.Instance.GetLayerRootUiItem(ELayerType.Pop)));
		UiModelActorComponent = Owner.CheckGetComponent<UiModelActorComponent>();
		UiModelDataComponent = Owner.CheckGetComponent<UiModelDataComponent>();
	}

	protected override void OnStart()
	{
		EventSystem.Instance.AddWithTarget(Owner, EEventName.BeforeUiModelLoadStart, BeforeModelLoadStart);
		EventSystem.Instance.AddWithTarget(Owner, EEventName.OnUiModelLoadComplete, OnModelLoadComplete);
	}

	protected override void OnTick(float deltaTime)
	{
		RefreshIconPosition();
	}

	protected override void OnEnd()
	{
		EventSystem.Instance.RemoveWithTarget(Owner, EEventName.BeforeUiModelLoadStart, BeforeModelLoadStart);
		EventSystem.Instance.RemoveWithTarget(Owner, EEventName.OnUiModelLoadComplete, OnModelLoadComplete);
		LoadingItem.Destroy();
	}

	private void BeforeModelLoadStart()
	{
		NeedTick = true;
		RefreshIconPosition();
		LoadingItem.SetLoadingActive(value: true);
	}

	private void OnModelLoadComplete()
	{
		NeedTick = false;
		LoadingItem.SetLoadingActive(value: false);
	}

	public void SetLoadingOpen(bool isOpen)
	{
		LoadingItem.SetLoadingOpen(isOpen);
	}

	public void SetLoadingActive(bool state)
	{
		LoadingItem.SetLoadingActive(state);
	}

	public void SetFollowUiItem(UUIItem? item)
	{
		FollowUiItem = item;
		if (NeedTick)
		{
			RefreshIconPosition();
		}
	}

	private void RefreshIconPosition()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		UUIItem followUiItem = FollowUiItem;
		if (followUiItem != null)
		{
			if (((UnrealObject)followUiItem).IsValid())
			{
				FVector lGUISpaceAbsolutePosition = followUiItem.GetLGUISpaceAbsolutePosition();
				FVector2D pivot = followUiItem.GetPivot();
				UUIItem layerRootUiItem = UiLayer.Instance.GetLayerRootUiItem(ELayerType.Pop);
				if (layerRootUiItem != null)
				{
					FVector lGUISpaceAbsolutePosition2 = layerRootUiItem.GetLGUISpaceAbsolutePosition();
					FVector2D pivot2 = layerRootUiItem.GetPivot();
					float num = lGUISpaceAbsolutePosition2.X + (0.5f - pivot2.X) * layerRootUiItem.GetWidth();
					float num2 = lGUISpaceAbsolutePosition2.Y + (0.5f - pivot2.Y) * layerRootUiItem.GetHeight();
					FVector2D iconPosition = new FVector2D(lGUISpaceAbsolutePosition.X + (0.5f - pivot.X) * followUiItem.GetWidth() - num, lGUISpaceAbsolutePosition.Y + (0.5f - pivot.Y) * followUiItem.GetHeight() - num2);
					LoadingItem.SetIconPosition(iconPosition);
				}
			}
		}
		else if (UiModelDataComponent?.GetLoadingIconFollowState() == true && UiModelActorComponent != null)
		{
			FVector2D actorLguiPos = UiModelUtil.Instance.GetActorLguiPos(UiModelActorComponent.GetActor());
			LoadingItem.SetIconPosition(actorLguiPos);
		}
	}
}
