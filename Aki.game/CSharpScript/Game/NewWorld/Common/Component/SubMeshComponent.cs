using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;
using CSharpScript.Game.Effect;
using CSharpScript.Game.NewWorld.Character.Common.Component;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Common.Component;

public class SubMeshComponent : EntityComponent
{
	public class SubMeshItem
	{
		protected bool VisibleInternal;

		private TimerHandle? InvisibleTimer;

		public int CurrentPdHandle;

		public int CurrentEffectHandle;

		private readonly USceneComponent? OriginAttachComp;

		private readonly FName OriginAttachSocketName = FNameUtil.NONE;

		private readonly Transform OriginRelativeTransform = Transform.Create();

		private bool FrozenInternal;

		private Nullable SnapshotWorldTransform;

		public bool Visible => VisibleInternal;

		public bool IsFrozen => FrozenInternal;

		public string Name { get; }

		public USkeletalMeshComponent Mesh { get; }

		public void SetVisible(bool v, float delay = 0f)
		{
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Expected Obj, but got Unknown
			if (VisibleInternal != v)
			{
				VisibleInternal = v;
				if (InvisibleTimer != null)
				{
					TimerSystem.Instance.Remove(InvisibleTimer);
					InvisibleTimer = null;
				}
				if (!VisibleInternal && delay > 0f)
				{
					InvisibleTimer = TimerSystem.Instance.Delay((TTimerAction)DelayInvisible, delay, (Stat)null, (string)null, true, 1f);
				}
				else
				{
					((USceneComponent)Mesh).SetVisibility(v, false);
				}
			}
		}

		private void DelayInvisible(float delta)
		{
			((USceneComponent)Mesh).SetVisibility(false, false);
			InvisibleTimer = null;
		}

		public SubMeshItem(string name, USkeletalMeshComponent mesh)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			Name = name;
			Mesh = mesh;
			VisibleInternal = ((USceneComponent)mesh).bVisible;
			OriginAttachComp = ((USceneComponent)mesh).GetAttachParent();
			OriginAttachSocketName = ((USceneComponent)mesh).GetAttachSocketName();
			Transform originRelativeTransform = OriginRelativeTransform;
			FTransform relativeTransform = ((USceneComponent)mesh).GetRelativeTransform();
			originRelativeTransform.FromUeTransform(ref relativeTransform);
		}

		public void AttachToNewSocket(FName attachName, FTransform transform)
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			((USceneComponent)Mesh).K2_AttachToComponent(OriginAttachComp, attachName, (EAttachmentRule)0, (EAttachmentRule)0, (EAttachmentRule)0, true, true);
			((USceneComponent)Mesh).K2_SetRelativeTransform(ref transform, false, ref WorldGlobal.SweepHitResult, true);
		}

		public void ResetAttach()
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			((USceneComponent)Mesh).K2_AttachToComponent(OriginAttachComp, OriginAttachSocketName, (EAttachmentRule)0, (EAttachmentRule)0, (EAttachmentRule)0, true, true);
			USkeletalMeshComponent mesh = Mesh;
			FTransform val = OriginRelativeTransform.ToUeTransformOld();
			((USceneComponent)mesh).K2_SetRelativeTransform(ref val, false, ref WorldGlobal.SweepHitResult, true);
		}

		public void TakeSnapshot()
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			SnapshotWorldTransform = ((USceneComponent)Mesh).K2_GetComponentToWorld();
			UAnimInstance animInstance = Mesh.GetAnimInstance();
			UKuroAnimInstance val = (UKuroAnimInstance)(object)((animInstance is UKuroAnimInstance) ? animInstance : null);
			if (val != null)
			{
				val.SaveExtraFollowSnapshot();
			}
		}

		public void ClearSnapshot()
		{
			SnapshotWorldTransform = null;
		}

		public void FreezeToWorld(bool visible = true)
		{
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			if (FrozenInternal)
			{
				return;
			}
			UAnimInstance animInstance = Mesh.GetAnimInstance();
			UKuroAnimInstance val = (UKuroAnimInstance)(object)((animInstance is UKuroAnimInstance) ? animInstance : null);
			if (val != null)
			{
				FTransform val2 = SnapshotWorldTransform ?? ((USceneComponent)Mesh).K2_GetComponentToWorld();
				val.FreezeExtraFollowAtWorldTransform(ref val2);
			}
			else
			{
				((USceneComponent)Mesh).K2_DetachFromComponent((EDetachmentRule)1, (EDetachmentRule)1, (EDetachmentRule)1, true);
				if (SnapshotWorldTransform.HasValue)
				{
					USkeletalMeshComponent mesh = Mesh;
					FTransform value = SnapshotWorldTransform.Value;
					((USceneComponent)mesh).K2_SetWorldTransform(ref value, false, ref WorldGlobal.SweepHitResult, true);
				}
			}
			SetVisible(visible);
			FrozenInternal = true;
		}

		public void Unfreeze()
		{
			if (FrozenInternal)
			{
				UAnimInstance animInstance = Mesh.GetAnimInstance();
				UKuroAnimInstance val = (UKuroAnimInstance)(object)((animInstance is UKuroAnimInstance) ? animInstance : null);
				if (val != null)
				{
					val.UnfreezeExtraFollow();
				}
				ResetAttach();
				ClearSnapshot();
				FrozenInternal = false;
			}
		}
	}

	public class SubMeshOrder
	{
		public bool Visible { get; }

		public PD_CharacterControllerData_C? CharControllerData { get; }

		public TSoftObjectPtr<UEffectModelBase>? EffectDataAssetRef { get; }

		public float DelayTime { get; }

		public SubMeshOrder(bool visible, PD_CharacterControllerData_C? charControllerData, TSoftObjectPtr<UEffectModelBase>? effectDataAssetRef, float delayTime)
		{
			Visible = visible;
			CharControllerData = charControllerData;
			EffectDataAssetRef = effectDataAssetRef;
			DelayTime = delayTime;
		}
	}

	[StaticVariableRuleIgnore]
	private static readonly HashSet<string> standardMeshNames = new HashSet<string> { "Mesh", "Hulu", "OtherCase0", "WeaponCase0", "WeaponCase1" };

	protected BaseActorComponent? ActorComp;

	protected CharacterActorComponent? CharActorComp;

	protected CharRenderingComponent? CharRenderComp;

	protected Dictionary<string, SubMeshItem> SubMeshMap = new Dictionary<string, SubMeshItem>();

	protected Dictionary<string, SubMeshOrder> SubMeshOrderMap = new Dictionary<string, SubMeshOrder>();

	private int NextHideMeshKey = 1;

	private readonly Dictionary<UMeshComponent, int> HideMeshMap = new Dictionary<UMeshComponent, int>();

	private readonly Dictionary<UMeshComponent, (bool, List<AActor>)> HideMeshChildActors = new Dictionary<UMeshComponent, (bool, List<AActor>)>();

	public override bool NeedClearInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEnableInternal => true;

	public override bool NeedAfterTickInternal => true;

	protected override bool OnStart()
	{
		ActorComp = ((EntityComponent)this).Entity.GetComponent<BaseActorComponent>();
		CharActorComp = ((EntityComponent)this).Entity.GetComponent<CharacterActorComponent>();
		CharRenderComp = CharActorComp?.Actor.CharRenderingComponent;
		return true;
	}

	protected override bool OnClear()
	{
		HideMeshMap.Clear();
		HideMeshChildActors.Clear();
		return true;
	}

	protected override void OnActivate()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		if (ActorComp == null)
		{
			return;
		}
		TArray<UActorComponent> val = ActorComp.Owner.K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(USkeletalMeshComponent.StaticClass()));
		for (int num = val.Num() - 1; num >= 0; num--)
		{
			UActorComponent val2 = val.Get(num);
			string name = ((UnrealUObject)val2).GetName();
			if (!standardMeshNames.Contains(name))
			{
				SubMeshMap[name] = new SubMeshItem(name, (USkeletalMeshComponent)(object)((val2 is USkeletalMeshComponent) ? val2 : null));
			}
		}
	}

	protected override void OnAfterTick(float delta)
	{
		DealSubMeshOrder();
	}

	protected override void OnEnable()
	{
		DealSubMeshOrder(allowEffect: false);
	}

	private void DealSubMeshOrder(bool allowEffect = true)
	{
		foreach (KeyValuePair<string, SubMeshOrder> item in SubMeshOrderMap)
		{
			SetSubMeshVisible(item.Key, item.Value, allowEffect);
		}
		SubMeshOrderMap.Clear();
	}

	protected void SetSubMeshVisible(string meshName, SubMeshOrder order, bool allowEffect = true)
	{
		if (SubMeshMap.TryGetValue(meshName, out SubMeshItem value))
		{
			if (value.IsFrozen)
			{
				value.Unfreeze();
			}
			if (value.Visible != order.Visible)
			{
				ApplySubMeshMaterialAndEffect(value, order, allowEffect);
				value.SetVisible(order.Visible, order.DelayTime);
			}
		}
	}

	protected void ApplySubMeshMaterialAndEffect(SubMeshItem subMeshItem, SubMeshOrder order, bool allowEffect = true)
	{
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		if (subMeshItem.CurrentPdHandle != 0)
		{
			CharRenderComp?.RemoveMaterialControllerData(subMeshItem.CurrentPdHandle);
			subMeshItem.CurrentPdHandle = 0;
		}
		if (allowEffect && order.CharControllerData != null)
		{
			subMeshItem.CurrentPdHandle = CharRenderComp?.AddMaterialControllerData((UObject?)(object)order.CharControllerData) ?? 0;
		}
		if (subMeshItem.CurrentEffectHandle != 0)
		{
			EffectSystem.Instance.StopEffectById(subMeshItem.CurrentEffectHandle, "SubMesh", immediately: true, true);
			subMeshItem.CurrentEffectHandle = 0;
		}
		if (!allowEffect || !(order.EffectDataAssetRef != (TSoftObjectPtr<UEffectModelBase>)null))
		{
			return;
		}
		string text = ((FSoftObjectPtr)order.EffectDataAssetRef).ToAssetPathName();
		if (!string.IsNullOrEmpty(text))
		{
			string path = CharActorComp?.GetReplaceEffect(text) ?? text;
			SkeletalMeshEffectContext skeletalMeshEffectContext = new SkeletalMeshEffectContext(((ObjectBase)((EntityComponent)this).Entity).Id);
			skeletalMeshEffectContext.SkeletalMeshComp = subMeshItem.Mesh;
			int num = EffectSystem.Instance.SpawnEffect((UObject?)(object)subMeshItem.Mesh, new Nullable(new FTransformDouble()), path, "SubMeshComponent", skeletalMeshEffectContext);
			if (num != 0 && EffectSystem.Instance.IsValid(num))
			{
				OneOf<KuroEffectActorHandle, AActor> effectActor = EffectSystem.Instance.GetEffectActor(num);
				subMeshItem.CurrentEffectHandle = num;
				effectActor.K2_AttachToComponent((USceneComponent?)(object)subMeshItem.Mesh, FNameUtil.NONE, (EAttachmentRule)0, (EAttachmentRule)0, (EAttachmentRule)0, bWeldSimulatedBodies: false);
				effectActor.D_K2_SetActorRelativeTransform(new FTransformDouble(), bSweep: false, ref WorldGlobal.SweepHitResult, bTeleport: true);
				EffectSystem.Instance.ForceCheckPendingInit(num);
			}
		}
	}

	public void SetSubMeshOrder(string meshName, bool visible, PD_CharacterControllerData_C? charControllerData, TSoftObjectPtr<UEffectModelBase>? effectDataAssetRef, float delayTime)
	{
		SubMeshOrderMap[meshName] = new SubMeshOrder(visible, charControllerData, effectDataAssetRef, delayTime);
	}

	public void SetSubMeshAttach(string componentName, FName attachName, FTransform transform)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		if (SubMeshMap.TryGetValue(componentName, out SubMeshItem value))
		{
			value.AttachToNewSocket(attachName, transform);
		}
	}

	public void ResetSubMeshAttach(string componentName)
	{
		if (SubMeshMap.TryGetValue(componentName, out SubMeshItem value))
		{
			value.ResetAttach();
		}
	}

	public void FreezeSubMesh(string meshName)
	{
		if (SubMeshMap.TryGetValue(meshName, out SubMeshItem value))
		{
			value.FreezeToWorld();
		}
	}

	public void FreezeSubMeshWithEffect(string meshName, bool visible, PD_CharacterControllerData_C? charControllerData, TSoftObjectPtr<UEffectModelBase>? effectDataAssetRef)
	{
		if (SubMeshMap.TryGetValue(meshName, out SubMeshItem value))
		{
			value.FreezeToWorld(visible);
			if (charControllerData != null || effectDataAssetRef != (TSoftObjectPtr<UEffectModelBase>)null)
			{
				ApplySubMeshMaterialAndEffect(value, new SubMeshOrder(visible, charControllerData, effectDataAssetRef, 0f));
			}
		}
	}

	public void PlaySubMeshEffectOnly(string meshName, bool visible, PD_CharacterControllerData_C? charControllerData, TSoftObjectPtr<UEffectModelBase>? effectDataAssetRef)
	{
		if (SubMeshMap.TryGetValue(meshName, out SubMeshItem value))
		{
			if (charControllerData != null || effectDataAssetRef != (TSoftObjectPtr<UEffectModelBase>)null)
			{
				ApplySubMeshMaterialAndEffect(value, new SubMeshOrder(visible, charControllerData, effectDataAssetRef, 0f));
			}
			value.SetVisible(visible);
		}
	}

	public void SnapshotSubMesh(string meshName)
	{
		if (SubMeshMap.TryGetValue(meshName, out SubMeshItem value))
		{
			value.TakeSnapshot();
		}
	}

	public void UnfreezeSubMesh(string meshName)
	{
		if (SubMeshMap.TryGetValue(meshName, out SubMeshItem value))
		{
			value.Unfreeze();
		}
	}

	public void ShowSubMeshWithEffect(string meshName, bool visible, PD_CharacterControllerData_C? charControllerData, TSoftObjectPtr<UEffectModelBase>? effectDataAssetRef)
	{
		if (SubMeshMap.TryGetValue(meshName, out SubMeshItem value))
		{
			if (value.IsFrozen)
			{
				value.Unfreeze();
			}
			if (charControllerData != null || effectDataAssetRef != (TSoftObjectPtr<UEffectModelBase>)null)
			{
				ApplySubMeshMaterialAndEffect(value, new SubMeshOrder(visible, charControllerData, effectDataAssetRef, 0f));
			}
			value.SetVisible(visible);
		}
	}

	public int SetHideMesh(UMeshComponent meshComp, bool visible, bool withChild, bool withChildActor, int inputKey = 0)
	{
		if (inputKey != 0 && HideMeshMap.TryGetValue(meshComp, out var value) && value != inputKey)
		{
			return value;
		}
		if (HideMeshChildActors.TryGetValue(meshComp, out (bool, List<AActor>) value2))
		{
			foreach (AActor item in value2.Item2)
			{
				item.SetActorHiddenInGame(!value2.Item1);
			}
			HideMeshChildActors.Remove(meshComp);
		}
		int num = NextHideMeshKey++;
		HideMeshMap[meshComp] = num;
		((USceneComponent)meshComp).SetVisibility(visible, withChild);
		if (withChildActor)
		{
			bool flag = !visible;
			List<AActor> list = new List<AActor>();
			HideMeshChildActors[meshComp] = (flag, list);
			CharacterActorComponent component = ((EntityComponent)this).Entity.GetComponent<CharacterActorComponent>();
			List<AActor> list2 = new List<AActor>();
			if (component != null && (object)((ACharacter)component.Actor).Mesh == meshComp)
			{
				TArray<AActor> val = new TArray<AActor>();
				((AActor)component.Actor).GetAllChildActors(ref val, true);
				for (int num2 = val.Num() - 1; num2 >= 0; num2--)
				{
					list2.Add(val.Get(num2));
				}
			}
			else
			{
				TArray<USceneComponent> attachChildren = ((USceneComponent)meshComp).AttachChildren;
				for (int num3 = attachChildren.Num() - 1; num3 >= 0; num3--)
				{
					AActor owner = ((UActorComponent)attachChildren.Get(num3)).GetOwner();
					if (owner != null)
					{
						list2.Add(owner);
					}
				}
			}
			foreach (AActor item2 in list2)
			{
				if (item2.bHidden != flag)
				{
					list.Add(item2);
					item2.SetActorHiddenInGame(flag);
				}
			}
		}
		if (visible & withChild)
		{
			((EntityComponent)this).Entity.GetComponent<CharacterOutlookComponent>()?.RefreshDecorationVisibility("SubMeshComponent.SetHideMesh.ShowChildren");
		}
		return num;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		SubMeshComponent subMeshComponent = (SubMeshComponent)(object)componentTemplate;
		if (subMeshComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (subMeshComponent.CharActorComp == null)
		{
			CharActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CharActorComp), "CharActorComp"))
		{
			return false;
		}
		if (subMeshComponent.CharRenderComp == null)
		{
			CharRenderComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CharRenderComp), "CharRenderComp"))
		{
			return false;
		}
		if (subMeshComponent.SubMeshMap == null)
		{
			SubMeshMap = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SubMeshMap), "SubMeshMap"))
		{
			return false;
		}
		if (subMeshComponent.SubMeshOrderMap == null)
		{
			SubMeshOrderMap = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SubMeshOrderMap), "SubMeshOrderMap"))
		{
			return false;
		}
		NextHideMeshKey = subMeshComponent.NextHideMeshKey;
		if (subMeshComponent.HideMeshMap != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)HideMeshMap), "HideMeshMap"))
		{
			return false;
		}
		if (subMeshComponent.HideMeshChildActors != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)HideMeshChildActors), "HideMeshChildActors"))
		{
			return false;
		}
		return true;
	}
}
