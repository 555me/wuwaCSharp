using System;
using AkiClient.Game.Aki.CreatureTools;
using AkiClient.Game.Aki.Data.Entity.Struct;
using UnrealEngine;
using UnrealEngine.Extension;

public class ActorUtils
{
	public static AActor? LoadActorByModelConfig(SModelConfig modelConfig, FTransformDouble transform)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		FName assetPathName = ((FSoftObjectPtr)modelConfig.蓝图).GetAssetPathName();
		if (assetPathName == FName.NAME_None)
		{
			Log.Instance.Error((ELogModule)83, (ELogAuthor)3, "[ActorUtils.LoadActorByModelConfig] 加载Actor失败，因为模型的蓝图没有设置。", new ReadOnlySpan<(string, object)>(("ModelId", (object)modelConfig.ID)));
			return null;
		}
		UClass loadedAsset = ResourceSystem.Instance.GetLoadedAsset<UClass>(((object)assetPathName/*cast due to constrained. prefix*/).ToString());
		if (loadedAsset == null || !((UnrealObject)loadedAsset).IsValid())
		{
			return null;
		}
		AActor val = ((!loadedAsset.IsChildOf(TsBaseItem.StaticClass())) ? ActorSystem.Instance.Spawn(loadedAsset.ClassStackOnlyPtr, transform, (AActor)null) : ActorSystem.Instance.Get(loadedAsset.ClassStackOnlyPtr, transform, (AActor)null, true));
		if (val != null && ((UnrealObject)val).IsValid())
		{
			val.SetActorHiddenInGame(true);
			val.SetActorTickEnabled(false);
			val.SetActorEnableCollision(false);
		}
		return val;
	}

	public static AActor? LoadActorByPath(string assetPathName, in FTransformDouble transform, int PbDataId)
	{
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(assetPathName) || assetPathName == "None")
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Path", assetPathName);
			buffer[1] = ("EntityConfigId", PbDataId);
			instance.Error((ELogModule)83, (ELogAuthor)7, "[ActorUtils.LoadActorByPath] 加载Actor失败，因为模型的蓝图没有设置。", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		UClass loadedAsset = ResourceSystem.Instance.GetLoadedAsset<UClass>(assetPathName);
		if (loadedAsset == null || !((UnrealObject)loadedAsset).IsValid())
		{
			return null;
		}
		AActor val = ((!loadedAsset.IsChildOf(TsBaseItem.StaticClass())) ? ActorSystem.Instance.Spawn(loadedAsset.ClassStackOnlyPtr, transform, (AActor)null) : ActorSystem.Instance.Get(loadedAsset.ClassStackOnlyPtr, transform, (AActor)null, true));
		if (val != null && ((UnrealObject)val).IsValid())
		{
			val.SetActorHiddenInGame(true);
			val.SetActorTickEnabled(false);
			val.SetActorEnableCollision(false);
		}
		return val;
	}

	public static void LoadAndChangeMeshAnim(USkeletalMeshComponent meshComp, TSoftObjectPtr<USkeletalMesh> meshClass, TSoftClassPtr<UAnimInstance> animBlueprintClass)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		string text = ((FSoftObjectPtr)meshClass).ToAssetPathName();
		if (!string.IsNullOrEmpty(text) && text != "None")
		{
			USkeletalMesh loadedAsset = ResourceSystem.Instance.GetLoadedAsset<USkeletalMesh>(text);
			if (loadedAsset != null && ((USkinnedMeshComponent)meshComp).SkeletalMesh != loadedAsset)
			{
				((USkinnedMeshComponent)meshComp).SetSkeletalMesh(loadedAsset, true);
			}
		}
		string text2 = ((FSoftObjectPtr)animBlueprintClass).ToAssetPathName();
		if (!string.IsNullOrEmpty(text2) && text2 != "None")
		{
			UClass loadedAsset2 = ResourceSystem.Instance.GetLoadedAsset<UClass>(text2);
			if (loadedAsset2 != null && meshComp.AnimClass.Get() != ClassExtension.ToClassStackOnlyPtr(loadedAsset2))
			{
				meshComp.SetAnimClass(ClassExtension.ToClassStackOnlyPtr(loadedAsset2));
			}
		}
	}

	public static EntityHandle? GetEntityByActor(AActor? actor, bool showLog = true)
	{
		if (!(actor is IBPI_CreatureInterface_C iBPI_CreatureInterface_C))
		{
			if (showLog)
			{
				Log.Instance.Error((ELogModule)83, (ELogAuthor)4, "[WorldBridge.GetEntityByActor] Actor未实现接口CreatureInterface", default(ReadOnlySpan<(string, object)>));
			}
			return null;
		}
		return CreatureModel.Instance.GetEntityById(iBPI_CreatureInterface_C.GetEntityId());
	}

	public static Nullable TryGetBoneSocket(AActor? actor, string? targetSocket)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		if (actor != null && ((UnrealObject)actor).IsValid())
		{
			UActorComponent componentByClass = actor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(USkeletalMeshComponent.StaticClass()));
			USkeletalMeshComponent val = (USkeletalMeshComponent)(object)((componentByClass is USkeletalMeshComponent) ? componentByClass : null);
			if (val != null && ((UnrealObject)val).IsValid())
			{
				Nullable dynamicFName = FNameUtil.GetDynamicFName(targetSocket);
				if (dynamicFName.HasValue && (((USceneComponent)val).DoesSocketExist(dynamicFName.Value) || ((USkinnedMeshComponent)val).GetBoneIndex(dynamicFName.Value) != -1))
				{
					return dynamicFName;
				}
			}
		}
		return null;
	}
}
