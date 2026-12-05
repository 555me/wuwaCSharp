using System;
using System.Collections.Generic;
using Aki.Config;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.Manager;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;
using UnrealEngine;

public class BulletLogicShowMesh : BulletLogicController<LogicDataShowMesh, object>
{
	private const int MIN_LOD = 99;

	private readonly LogicDataShowMesh Parameter;

	private CharRenderingComponent? CharRenderingComponent;

	private UPoseableMeshComponent? PoseComponent;

	private BulletInfo? BulletInfo;

	private readonly List<UPoseableMeshComponent> WeaponPoseComponent = new List<UPoseableMeshComponent>();

	public BulletLogicShowMesh(LogicDataShowMesh bulletLogicBase, Entity bullet)
		: base(bulletLogicBase, bullet)
	{
		Parameter = bulletLogicBase;
	}

	public override void BulletLogicAction(object? param = null)
	{
		BulletInfo = Bullet.GetBulletInfo();
		if (BulletInfo == null)
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)4, "无法获取BattleInfo", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (BulletInfo.Target == null)
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)4, "子弹没有目标，生成残影失败", default(ReadOnlySpan<(string, object)>));
			return;
		}
		SpawnGhostMesh();
		InitRenderingComponent();
		SetupWeapon();
		InitMaterialEffect();
	}

	public override void OnBulletDestroy()
	{
		BulletInfo bulletInfo = Bullet.GetBulletInfo();
		if (PoseComponent != null)
		{
			bulletInfo.Actor.K2_DestroyComponent((UActorComponent)(object)PoseComponent);
		}
		if (CharRenderingComponent != null)
		{
			bulletInfo.Actor.K2_DestroyComponent((UActorComponent)(object)CharRenderingComponent);
			CharRenderingComponent = null;
		}
		foreach (UPoseableMeshComponent item in WeaponPoseComponent)
		{
			if (item != null)
			{
				bulletInfo.Actor.K2_DestroyComponent((UActorComponent)(object)item);
			}
		}
		WeaponPoseComponent.Clear();
	}

	private bool SpawnGhostMesh()
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected Obj, but got Unknown
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		if (BulletInfo.Target == null)
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)4, "子弹没有目标，生成残影失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		USkeletalMeshComponent mesh = ((ACharacter)BulletInfo.Target.GetComponent<CharacterActorComponent>().Actor).Mesh;
		PoseComponent = GetPoseComponent(mesh);
		if (PoseComponent != null)
		{
			FHitResult val = new FHitResult();
			UPoseableMeshComponent? poseComponent = PoseComponent;
			FTransformDouble actorTransform = BulletInfo.ActorComponent.ActorTransform;
			((USceneComponent)poseComponent).D_K2_SetWorldTransform(ref actorTransform, false, ref val, true);
			PoseComponent.CopyPoseFromSkeletalComponent(((ACharacter)BulletInfo.Target.GetComponent<CharacterActorComponent>().Actor).Mesh);
			((USkinnedMeshComponent)PoseComponent).SetForcedLOD(99);
			((UPrimitiveComponent)PoseComponent).CastShadow = false;
			return true;
		}
		Log.Instance.Error((ELogModule)35, (ELogAuthor)4, "PoseComponent初始化失败", default(ReadOnlySpan<(string, object)>));
		return false;
	}

	private UPoseableMeshComponent? GetPoseComponent(USkeletalMeshComponent mesh)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		USceneComponent val = UKuroEffectLibrary.AddSceneComponent(BulletInfo.Actor, UPoseableMeshComponent.StaticClass(), (USceneComponent)null, false);
		USceneComponent obj = ((val is UPoseableMeshComponent) ? val : null);
		if (obj != null)
		{
			((USkinnedMeshComponent)obj).SetSkeletalMesh(((USkinnedMeshComponent)mesh).SkeletalMesh, false);
			return (UPoseableMeshComponent?)(object)obj;
		}
		return (UPoseableMeshComponent?)(object)obj;
	}

	private void InitRenderingComponent()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		if (CharRenderingComponent == null)
		{
			CharRenderingComponent = BulletInfo.Actor.AddComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(global::CharRenderingComponent.StaticClass()), false, ref MathUtils.Instance.DefaultTransform, false, default(FName)) as CharRenderingComponent;
		}
		if (CharRenderingComponent == null)
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)4, "BulletLogicShowMesh中渲染组件添加失败", default(ReadOnlySpan<(string, object)>));
			return;
		}
		CharRenderingComponent.Init(ECharacterRenderingType.LocalPlayer);
		CharRenderingComponent.AddComponentByCase(ECharacterControllerCaseType.BodyCase0, (UMeshComponent?)(object)PoseComponent);
	}

	private void SetupWeapon()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		Entity target = Bullet.GetBulletInfo().Target;
		if (target == null)
		{
			return;
		}
		CharacterWeaponComponent component = target.GetComponent<CharacterWeaponComponent>();
		if (component == null)
		{
			return;
		}
		CharacterWeaponMesh weaponMesh = component.GetWeaponMesh();
		RoleInfo value = target.GetComponent<CreatureDataComponent>().GetRoleConfig().Value;
		float[] array = value.WeaponScale();
		Vector val = Vector.Create((double)array[0], (double)array[1], (double)array[2]);
		int num = 0;
		ECharacterControllerCaseType[] array2 = new ECharacterControllerCaseType[5]
		{
			ECharacterControllerCaseType.WeaponCase0,
			ECharacterControllerCaseType.WeaponCase1,
			ECharacterControllerCaseType.WeaponCase2,
			ECharacterControllerCaseType.WeaponCase3,
			ECharacterControllerCaseType.WeaponCase4
		};
		CharacterWeapon[] characterWeapons = weaponMesh.CharacterWeapons;
		foreach (CharacterWeapon characterWeapon in characterWeapons)
		{
			if (!characterWeapon.WeaponHidden)
			{
				USceneComponent val2 = UKuroEffectLibrary.AddSceneComponent(BulletInfo.Actor, UPoseableMeshComponent.StaticClass(), (USceneComponent)null, false);
				UPoseableMeshComponent val3 = (UPoseableMeshComponent)(object)((val2 is UPoseableMeshComponent) ? val2 : null);
				UMeshComponent mesh = characterWeapon.Mesh;
				((USkinnedMeshComponent)val3).SetSkeletalMesh(((USkinnedMeshComponent)((mesh is USkeletalMeshComponent) ? mesh : null)).SkeletalMesh, false);
				UMeshComponent mesh2 = characterWeapon.Mesh;
				val3.CopyPoseFromSkeletalComponent((USkeletalMeshComponent)(object)((mesh2 is USkeletalMeshComponent) ? mesh2 : null));
				((USkinnedMeshComponent)val3).SetForcedLOD(99);
				((UPrimitiveComponent)val3).CastShadow = false;
				HangSingleWeapon((UMeshComponent)(object)val3, characterWeapon.BattleSocket.Value, val.ToUeVector(false));
				CharRenderingComponent.AddComponentByCase(array2[num + 1], (UMeshComponent?)(object)val3);
				WeaponPoseComponent.Add(val3);
				num++;
			}
			else
			{
				num++;
			}
		}
	}

	private void InitMaterialEffect()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		FSoftObjectPath materialEffect = Parameter.MaterialEffect;
		string materialPath = ((materialEffect != null) ? ((object)materialEffect.AssetPathName/*cast due to constrained. prefix*/).ToString() : null);
		if (string.IsNullOrEmpty(materialPath))
		{
			return;
		}
		ResourceSystem.Instance.LoadAsync<PD_CharacterControllerData_C>(materialPath, (Action<PD_CharacterControllerData_C, string>)((PD_CharacterControllerData_C? effect, string path) =>
		{
			if (effect == null)
			{
				Log.Instance.Error((ELogModule)35, (ELogAuthor)4, "无法找到BulletLogicShowMesh子弹材质效果", new ReadOnlySpan<(string, object)>(("EffectPath", (object)materialPath)));
			}
			else
			{
				CharRenderingComponent.AddMaterialControllerData((UObject?)(object)effect);
			}
		}), 100, "js_undefined");
	}

	private void HangSingleWeapon(UMeshComponent mesh, FName socketName, FVectorDouble scale)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected Obj, but got Unknown
		FTransformDouble val = new FTransformDouble();
		val.SetScale3D(ref scale);
		((USceneComponent)mesh).K2_AttachToComponent((USceneComponent)(object)PoseComponent, socketName, (EAttachmentRule)0, (EAttachmentRule)0, (EAttachmentRule)0, true, true);
		FHitResult val2 = new FHitResult();
		((USceneComponent)mesh).D_K2_SetRelativeTransform(ref val, false, ref val2, true);
	}
}
