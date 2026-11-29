using System.Collections.Generic;
using AkiClient.Game.Aki.Data.Entity.Struct;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

public class UiMotorSoarWingComponent : UiModelComponentBase
{
	private UiModelDataComponent? ModelDataComponent;

	private UiModelActorComponent? ActorComponent;

	private UiMotorDataComponent? MotorDataComponent;

	private SkeletalObserverHandle? SoarWingHandle;

	private ESoaringWingState CurState;

	private int SoarWingId;

	private bool CanShowMotorSoarWing;

	private readonly HashSet<int> SoarWingEffectHandleSet = new HashSet<int>();

	protected override void OnInit()
	{
		ModelDataComponent = Owner.CheckGetComponent<UiModelDataComponent>();
		ActorComponent = Owner.CheckGetComponent<UiModelActorComponent>();
		MotorDataComponent = Owner.CheckGetComponent<UiMotorDataComponent>();
		SoarWingHandle = SkeletalObserverManager.NewSkeletalObserver(EUiModelUseWay.MotorSoarWingOnMotor);
		SetActive(isActive: false);
	}

	protected override void OnStart()
	{
		EventSystem.Instance.AddWithTarget(Owner, EEventName.OnUiModelLoadComplete, OnMotorMeshLoadComplete);
		EventSystem.Instance.AddWithTarget(Owner, EEventName.BeforeUiModelLoadStart, OnUiMotorModelStartLoad);
	}

	protected override void OnEnd()
	{
		EventSystem.Instance.RemoveWithTarget(Owner, EEventName.OnUiModelLoadComplete, OnMotorMeshLoadComplete);
		EventSystem.Instance.RemoveWithTarget(Owner, EEventName.BeforeUiModelLoadStart, OnUiMotorModelStartLoad);
		DestroySoarWingEffects();
		if (SoarWingHandle != null)
		{
			SkeletalObserverManager.DestroySkeletalObserver(SoarWingHandle);
			SoarWingHandle = null;
		}
	}

	private bool IsMotorLoadComplete()
	{
		UiModelDataComponent? modelDataComponent = ModelDataComponent;
		if (modelDataComponent == null)
		{
			return false;
		}
		return modelDataComponent.GetModelLoadState() == EUiModelLoadState.LoadComplete;
	}

	public void TrySetActive(bool isActive)
	{
		if (!isActive || (IsMotorLoadComplete() && CanShowMotorSoarWing))
		{
			SetActive(isActive);
		}
	}

	public void SetActive(bool isActive)
	{
		if ((!isActive || CurState != ESoaringWingState.Showing) && (isActive || CurState != ESoaringWingState.Hidden))
		{
			(SoarWingHandle?.Model?.CheckGetComponent<UiModelDataComponent>())?.SetVisible(isActive);
			CurState = ((!isActive) ? ESoaringWingState.Hidden : ESoaringWingState.Showing);
		}
	}

	public void SetSoarWingId(int soarWingId)
	{
		SoarWingId = soarWingId;
	}

	public void SetCanShowSoarWing(bool canShow)
	{
		CanShowMotorSoarWing = canShow;
	}

	public void RefreshSoarWing(int soarWingId)
	{
		if (!CanShowMotorSoarWing)
		{
			SetActive(isActive: false);
			DestroySoarWingEffects();
			return;
		}
		DestroySoarWingEffects();
		UiDecorationLoadComponent uiDecorationLoadComponent = (SoarWingHandle?.Model)?.CheckGetComponent<UiDecorationLoadComponent>();
		if (uiDecorationLoadComponent != null && ActorComponent != null)
		{
			uiDecorationLoadComponent.SetAttachActorComponent(ActorComponent);
			uiDecorationLoadComponent.SetAttachSkinId(MotorDataComponent.GetSkinId());
			uiDecorationLoadComponent.LoadModelByModelId(soarWingId, 0, waitMeshStreaming: false, () =>
			{
				TrySetActive(isActive: true);
				SpawnSoarWingEffects(soarWingId);
			});
		}
	}

	public void RefreshCurSoarWing()
	{
		RefreshSoarWing(SoarWingId);
	}

	private SDecorationConfig GetSoarWingConfig(int configId)
	{
		return DataTableUtil.GetDataTableRowFromName<SDecorationConfig>(EDataTable.DecorationConfig, configId.ToString());
	}

	private void SpawnSoarWingEffects(int soarWingId)
	{
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		if (!CanShowMotorSoarWing || soarWingId <= 0 || SoarWingEffectHandleSet.Count > 0)
		{
			return;
		}
		SDecorationConfig soarWingConfig = GetSoarWingConfig(soarWingId);
		if (soarWingConfig.Effects.Num() <= 0)
		{
			return;
		}
		USkeletalMeshComponent val = SoarWingHandle?.Model?.CheckGetComponent<UiModelActorComponent>()?.MainMeshComponent;
		if (val == null)
		{
			return;
		}
		UiModelEffectComponent uiModelEffectComponent = SoarWingHandle?.Model?.CheckGetComponent<UiModelEffectComponent>();
		if (uiModelEffectComponent != null)
		{
			for (int i = 0; i < soarWingConfig.Effects.Num(); i++)
			{
				SDecorationConfig_Effect sDecorationConfig_Effect = soarWingConfig.Effects.Get(i);
				UiModelEffectPlayContext context = new UiModelEffectPlayContext
				{
					EffectPath = ((FSoftObjectPtr)sDecorationConfig_Effect.EffectData).ToAssetPathName(),
					AttachTargetComponent = (USceneComponent?)(object)val,
					Transform = MathUtils.Instance.DefaultTransformDouble,
					SocketName = (FNameUtil.GetDynamicFName(sDecorationConfig_Effect.EffectSocketName) ?? FNameUtil.EMPTY)
				};
				int item = uiModelEffectComponent.PlayEffectByContext(context);
				SoarWingEffectHandleSet.Add(item);
			}
		}
	}

	private void DestroySoarWingEffects()
	{
		if (SoarWingEffectHandleSet.Count <= 0)
		{
			return;
		}
		UiModelEffectComponent uiModelEffectComponent = SoarWingHandle?.Model?.CheckGetComponent<UiModelEffectComponent>();
		if (uiModelEffectComponent == null)
		{
			SoarWingEffectHandleSet.Clear();
			return;
		}
		foreach (int item in SoarWingEffectHandleSet)
		{
			uiModelEffectComponent.StopEffect(item);
		}
		SoarWingEffectHandleSet.Clear();
	}

	private void OnMotorMeshLoadComplete()
	{
		TrySetActive(isActive: true);
		SpawnSoarWingEffects(SoarWingId);
	}

	private void OnUiMotorModelStartLoad()
	{
		SetActive(isActive: false);
		RefreshSoarWing(SoarWingId);
	}
}
