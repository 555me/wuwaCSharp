using System;
using System.Collections.Generic;
using Aki.Game.LevelGamePlay.ElementalCasket.ElementalField;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.ElementalCasket.ElementalField;

public class SceneItemElementalFieldActorController : IElementalFieldCameraBlockTarget
{
	private readonly string ActorKey = "";

	private readonly List<int> EntityPbDataIds = new List<int>();

	private UStaticMeshComponent? MeshComponent;

	private readonly HashSet<SceneItemElementalFieldComponent> SubscribedComponents = new HashSet<SceneItemElementalFieldComponent>();

	private bool CameraBlockApplied;

	public SceneItemElementalFieldActorController(string actorKey, List<int> entityPbDataIds)
	{
		ActorKey = actorKey;
		EntityPbDataIds = entityPbDataIds.GetRange(0, entityPbDataIds.Count);
		EventSystem.Instance.Add(EEventName.OnSceneItemElementalFieldReady, (Delegate)new Action<int>(OnFieldComponentReady));
	}

	private void OnFieldComponentReady(int pbDataId)
	{
		if (EntityPbDataIds.Contains(pbDataId))
		{
			TrySubscribeAll();
		}
	}

	public void OnActorReady(AActor actor)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		UActorComponent componentByClass = actor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UStaticMeshComponent.StaticClass()));
		UStaticMeshComponent val = (UStaticMeshComponent)(object)((componentByClass is UStaticMeshComponent) ? componentByClass : null);
		if (val == null || !((UnrealObject)val).IsValid())
		{
			Log.Instance.Error((ELogModule)109, (ELogAuthor)73, "[SceneItemElementalFieldActorController]Actor缺少StaticMeshComponent", new ReadOnlySpan<(string, object)>(("actorKey", (object)ActorKey)));
			return;
		}
		MeshComponent = val;
		((UPrimitiveComponent)MeshComponent).SetCollisionProfileName(FNameUtil.GetDynamicFName("Custom").Value, true);
		InitCameraBlock();
		TrySubscribeAll();
	}

	private void InitCameraBlock()
	{
		CameraBlockApplied = false;
		ApplyCameraBlockInternal(block: false);
		ElementalFieldCameraBlockController.Instance.RegisterTarget(this);
	}

	public bool ApplyCameraBlock(bool block)
	{
		if (CameraBlockApplied == block)
		{
			UStaticMeshComponent? meshComponent = MeshComponent;
			if (meshComponent == null)
			{
				return false;
			}
			return ((UnrealObject)meshComponent).IsValid();
		}
		if (!ApplyCameraBlockInternal(block))
		{
			return false;
		}
		CameraBlockApplied = block;
		return true;
	}

	private bool ApplyCameraBlockInternal(bool block)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		UStaticMeshComponent? meshComponent = MeshComponent;
		if (meshComponent == null || !((UnrealObject)meshComponent).IsValid())
		{
			return false;
		}
		((UPrimitiveComponent)MeshComponent).SetCollisionResponseToChannel(ElementalCasketDefine.elementalFieldCameraBlockChannel, (ECollisionResponse)(block ? 2 : 0));
		return true;
	}

	public void TrySubscribeAll()
	{
		ElementalCasketModel.Instance.ElementalFieldAllControllers.Add(this);
		foreach (int entityPbDataId in EntityPbDataIds)
		{
			WorldEntity worldEntity = CreatureModel.Instance.GetEntityByPbDataId(entityPbDataId)?.Entity;
			if (worldEntity != null)
			{
				SceneItemElementalFieldComponent sceneItemElementalFieldComponent = ((Entity)worldEntity).CheckGetComponent<SceneItemElementalFieldComponent>();
				if (sceneItemElementalFieldComponent == null)
				{
					Log.Instance.Error((ELogModule)109, (ELogAuthor)73, "[SceneItemElementalFieldActorController]Entity缺少SceneItemElementalFieldComponent", new ReadOnlySpan<(string, object)>(("pbDataId", (object)entityPbDataId)));
				}
				else if (!SubscribedComponents.Contains(sceneItemElementalFieldComponent))
				{
					SubscribedComponents.Add(sceneItemElementalFieldComponent);
					EventSystem.Instance.AddWithTarget((object)sceneItemElementalFieldComponent, EEventName.OnSceneItemElementalFieldSnapshotChange, (Delegate)new Action<ISceneItemElementalFieldSnapshot<ESceneItemElementalFieldShapeType>>(OnSnapshotChange));
				}
			}
		}
		Refresh();
	}

	private void UnsubscribeAll()
	{
		foreach (SceneItemElementalFieldComponent subscribedComponent in SubscribedComponents)
		{
			EventSystem.Instance.RemoveWithTarget((object)subscribedComponent, EEventName.OnSceneItemElementalFieldSnapshotChange, (Delegate)new Action<ISceneItemElementalFieldSnapshot<ESceneItemElementalFieldShapeType>>(OnSnapshotChange));
		}
		SubscribedComponents.Clear();
	}

	private void OnSnapshotChange(ISceneItemElementalFieldSnapshot<ESceneItemElementalFieldShapeType>? snapshot)
	{
		Refresh();
	}

	public void Destroy()
	{
		ElementalCasketModel.Instance.ElementalFieldAllControllers.Remove(this);
		EventSystem.Instance.Remove(EEventName.OnSceneItemElementalFieldReady, (Delegate)new Action<int>(OnFieldComponentReady));
		UnsubscribeAll();
		ElementalFieldCameraBlockController.Instance.UnregisterTarget(this);
		CameraBlockApplied = false;
		MeshComponent = null;
	}

	private bool CheckComponent(string paramName, object value)
	{
		UStaticMeshComponent? meshComponent = MeshComponent;
		if (meshComponent == null || !((UnrealObject)meshComponent).IsValid())
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("actorKey", ActorKey);
			buffer[1] = ("paramName", paramName);
			buffer[2] = ("value", value);
			instance.Error((ELogModule)109, (ELogAuthor)73, "[SceneItemElementalFieldActorController]MeshComponent无效", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		return true;
	}

	private void SetScalarParam(string paramName, float value)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		if (CheckComponent(paramName, value))
		{
			Nullable dynamicFName = FNameUtil.GetDynamicFName(paramName);
			((UMeshComponent)MeshComponent).SetScalarParameterValueOnMaterials(dynamicFName ?? FNameUtil.NONE, value);
		}
	}

	private void SetVectorParam(string paramName, FVector value)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		if (CheckComponent(paramName, value))
		{
			Nullable dynamicFName = FNameUtil.GetDynamicFName(paramName);
			((UMeshComponent)MeshComponent).SetVectorParameterValueOnMaterials(dynamicFName ?? FNameUtil.NONE, value);
		}
	}

	private void Refresh()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		UStaticMeshComponent? meshComponent = MeshComponent;
		if (meshComponent == null || !((UnrealObject)meshComponent).IsValid())
		{
			return;
		}
		if (((UPrimitiveComponent)MeshComponent).GetCollisionResponseToChannel(KuroCollisionChannel.PawnPlayer) != TEnumAsByte<ECollisionResponse>.op_Implicit((ECollisionResponse)2))
		{
			((UPrimitiveComponent)MeshComponent).SetCollisionResponseToChannel(KuroCollisionChannel.PawnPlayer, (ECollisionResponse)2);
		}
		if (((UPrimitiveComponent)MeshComponent).GetCollisionObjectType() != TEnumAsByte<ECollisionChannel>.op_Implicit(ElementalCasketModel.Instance.FireElementalFieldBlockTarget.TargetChannel))
		{
			((UPrimitiveComponent)MeshComponent).SetCollisionObjectType(ElementalCasketModel.Instance.FireElementalFieldBlockTarget.TargetChannel);
		}
		if (((UPrimitiveComponent)MeshComponent).GetCollisionResponseToChannel(ElementalCasketDefine.coneTraceCollisionChannel) == TEnumAsByte<ECollisionResponse>.op_Implicit((ECollisionResponse)2))
		{
			((UPrimitiveComponent)MeshComponent).SetCollisionResponseToChannel(ElementalCasketDefine.coneTraceCollisionChannel, (ECollisionResponse)0);
		}
		if (((UPrimitiveComponent)MeshComponent).GetCollisionEnabled() != TEnumAsByte<ECollisionEnabled>.op_Implicit((ECollisionEnabled)1))
		{
			((UPrimitiveComponent)MeshComponent).SetCollisionEnabled((ECollisionEnabled)1);
		}
		if (!((UPrimitiveComponent)MeshComponent).GetGenerateOverlapEvents())
		{
			((UPrimitiveComponent)MeshComponent).SetGenerateOverlapEvents(true);
		}
		List<ISceneItemElementalFieldSphereSnapshot> list = new List<ISceneItemElementalFieldSphereSnapshot>();
		ISceneItemElementalFieldConeSnapshot sceneItemElementalFieldConeSnapshot = null;
		foreach (SceneItemElementalFieldComponent subscribedComponent in SubscribedComponents)
		{
			ISceneItemElementalFieldSnapshot<ESceneItemElementalFieldShapeType> snapshot = subscribedComponent.GetSnapshot();
			if (snapshot == null || !snapshot.Enabled)
			{
				continue;
			}
			if (snapshot.ShapeType == ESceneItemElementalFieldShapeType.Sphere)
			{
				if (list.Count < 2)
				{
					list.Add((ISceneItemElementalFieldSphereSnapshot)snapshot);
				}
			}
			else if (snapshot.ShapeType == ESceneItemElementalFieldShapeType.Cone && sceneItemElementalFieldConeSnapshot == null)
			{
				sceneItemElementalFieldConeSnapshot = (ISceneItemElementalFieldConeSnapshot)snapshot;
			}
		}
		ApplyParams(list, sceneItemElementalFieldConeSnapshot);
	}

	private void ApplyParams(List<ISceneItemElementalFieldSphereSnapshot> spheres, ISceneItemElementalFieldConeSnapshot? cone)
	{
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		FVectorDouble center;
		for (int i = 0; i < 2; i++)
		{
			ISceneItemElementalFieldSphereSnapshot sceneItemElementalFieldSphereSnapshot = ((i < spheres.Count) ? spheres[i] : null);
			if (sceneItemElementalFieldSphereSnapshot != null)
			{
				SetScalarParam(ElementalCasketDefine.PARAM_SPHERE_ENABLE[i], 1f);
				SetScalarParam(ElementalCasketDefine.PARAM_SPHERE_RADIUS[i], (float)sceneItemElementalFieldSphereSnapshot.SphereRadius);
				string paramName = ElementalCasketDefine.PARAM_SPHERE_CENTER[i];
				center = sceneItemElementalFieldSphereSnapshot.Center;
				SetVectorParam(paramName, center.ToVector());
			}
			else
			{
				SetScalarParam(ElementalCasketDefine.PARAM_SPHERE_ENABLE[i], 0f);
			}
		}
		if (cone != null)
		{
			SetScalarParam("InfluenceCone_Enable", 1f);
			SetScalarParam("InfluenceCone_HalfAngle", (float)cone.ConeHalfAngle);
			SetScalarParam("Range", (float)cone.ConeHeight);
			center = cone.Center;
			SetVectorParam("LightPos", center.ToVector());
			SetVectorParam("LightDir", cone.ConeAxis);
		}
		else
		{
			SetScalarParam("InfluenceCone_Enable", 0f);
		}
	}
}
