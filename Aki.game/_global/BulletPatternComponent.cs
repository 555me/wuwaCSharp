using System;
using CSharpScript.Game.Common.Event;
using UnrealEngine;
using UnrealEngine.Extension;

public class BulletPatternComponent : EntityComponent, IStaticVariableResetter
{
	private static UKuroFastCollisionAlgorithm? Algorithm;

	private static int ActiveInstanceCount;

	private bool HasBulletPatternSkillInternal;

	public bool HasBulletPatternSkill => HasBulletPatternSkillInternal;

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	static BulletPatternComponent()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static UKuroFastCollisionAlgorithm? GetKuroFastCollisionAlgorithm()
	{
		return Algorithm;
	}

	protected override bool OnStart()
	{
		HasBulletPatternSkillInternal = ((EntityComponent)this).Entity.GetComponent<BaseSkillComponent>()?.DtKuroBulletInfo != null;
		if (HasBulletPatternSkillInternal)
		{
			StartBulletPatternEnvironment();
		}
		return true;
	}

	protected override bool OnEnd()
	{
		if (HasBulletPatternSkillInternal)
		{
			StopBulletPatternEnvironment();
		}
		return true;
	}

	private void StartBulletPatternEnvironment()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		if (++ActiveInstanceCount == 1 && BulletModel.Instance.GetKuroBulletWorld() == null)
		{
			Algorithm = KuroFastCollisionController.Instance.CreateAlgorithm(TWeakObjectPtr<UClass>.op_Implicit(ClassExtension.ToWeakClass(UKuroFastCollisionAlgorithm_Grid.StaticClass())), tickEnabled: true);
			BulletModel.Instance.StartKuroBulletWorld(Algorithm, needHitWorldEntity: true);
			UBulletWorld kuroBulletWorld = BulletModel.Instance.GetKuroBulletWorld();
			Nullable val = ((EntityComponent)this).Entity.GetComponent<CharacterActorComponent>()?.ActorLocation;
			if (val.HasValue && kuroBulletWorld != null)
			{
				kuroBulletWorld.EnableFlatGroundByAbovePoint(val.Value);
			}
			EventSystem.Instance.Emit(EEventName.BulletPatternEnvironmentChanged, p1: true);
		}
	}

	private void StopBulletPatternEnvironment()
	{
		if (--ActiveInstanceCount == 0 && Algorithm != null)
		{
			KuroFastCollisionController.Instance.DestroyAlgorithm(Algorithm);
			BulletModel.Instance.StopKuroBulletWorld();
			EventSystem.Instance.Emit(EEventName.BulletPatternEnvironmentChanged, p1: false);
			Algorithm = null;
		}
	}

	public static void CreateStaticDefaultValue()
	{
		Algorithm = null;
		ActiveInstanceCount = 0;
	}

	public static void ResetStaticDefaultValue()
	{
		Algorithm = null;
		ActiveInstanceCount = 0;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		BulletPatternComponent bulletPatternComponent = (BulletPatternComponent)(object)componentTemplate;
		HasBulletPatternSkillInternal = bulletPatternComponent.HasBulletPatternSkillInternal;
		return true;
	}
}
