using System;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

public class CharacterCatapultComponent : EntityComponent, IStaticVariableResetter
{
	public const int MODEL_BUFFER_TIME_LENGTH = 200;

	public const int SUPER_CATAPULT_SKILL_ID = 400107;

	private CharacterActorComponent? ActorComp;

	private CharacterMoveComponent? MoveComp;

	private float RunTime;

	private BigJumpUnit? CatapultUnit;

	public bool LockRotator;

	private bool IsSuperCatapult;

	private static Vector? _tmpVector;

	public override Type[] Dependencies => new Type[2]
	{
		typeof(CharacterActorComponent),
		typeof(CharacterMoveComponent)
	};

	private static Vector TmpVector => _tmpVector;

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	static CharacterCatapultComponent()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		_tmpVector = Vector.Create();
	}

	public static void ResetStaticDefaultValue()
	{
		_tmpVector = null;
	}

	private void OnCustomMoveCatapult(float deltaSeconds)
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		if (!((double)deltaSeconds < 1E-08))
		{
			CatapultUnit.GetOffset(RunTime, deltaSeconds, TmpVector);
			RunTime += deltaSeconds;
			MoveComp.MoveCharacter(TmpVector, deltaSeconds);
			if (LockRotator)
			{
				ActorComp?.SetInputRotator((IRotator)(object)CatapultUnit.GetEndRotator());
			}
			if (RunTime > CatapultUnit.TimeLength)
			{
				ActorComp?.Actor.KuroSetMovementMode(new SetMovementModeInfo
				{
					Mode = (EMovementMode)3,
					Context = "[CharacterCatapultComponent.OnCustomMoveCatapult]"
				});
				CatapultUnit.GetSpeed(RunTime, TmpVector);
				MoveComp.SetForceSpeed((IVector)(object)TmpVector);
			}
		}
	}

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		CatapultUnit = new BigJumpUnit();
		return true;
	}

	protected override bool OnStart()
	{
		ActorComp = ((EntityComponent)this).Entity.GetComponent<CharacterActorComponent>();
		MoveComp = ((EntityComponent)this).Entity.GetComponent<CharacterMoveComponent>();
		EventSystem.Instance.AddWithTarget((object)((EntityComponent)this).Entity, EEventName.CustomMoveCatapult, (Delegate)new Action<float>(OnCustomMoveCatapult));
		return true;
	}

	protected override bool OnEnd()
	{
		EventSystem.Instance.RemoveWithTarget((object)((EntityComponent)this).Entity, EEventName.CustomMoveCatapult, (Delegate)new Action<float>(OnCustomMoveCatapult));
		return true;
	}

	public void SetConfig(float time1, Vector startPoint, Vector middlePoint, Vector endPoint, string curvePath = "", float gravity2 = 1960f, Rotator? endRotator = null, Vector? gravityDirect = null, bool isSuperCatapult = false)
	{
		IsSuperCatapult = isSuperCatapult;
		LockRotator = gravity2 > 0f;
		CatapultUnit.SetAll(time1, startPoint, middlePoint, endPoint, curvePath, gravity2, endRotator, gravityDirect);
	}

	public void StartCatapult()
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		CatapultUnit.SetStartPoint(ActorComp.ActorLocationProxy);
		CatapultUnit.Init();
		RunTime = 0f;
		ActorComp?.Actor.KuroSetMovementMode(new SetMovementModeInfo
		{
			Mode = (EMovementMode)6,
			CustomMode = 6,
			Context = "[CharacterCatapultComponent.StartCatapult]"
		});
		CharacterAnimationComponent component = ((EntityComponent)this).Entity.GetComponent<CharacterAnimationComponent>();
		component?.SetLocationAndRotatorWithModelBuffer(ActorComp.ActorLocationProxy.ToUeVector(false), CatapultUnit.GetEndRotator().ToUeRotator(), 200f, "Catapult Start");
		if (IsSuperCatapult)
		{
			UAnimMontage skillMontageInstance = ((EntityComponent)this).Entity.GetComponent<CharacterSkillComponent>().GetSkillMontageInstance(400107, 0);
			if (component?.MainAnimInstance != null && skillMontageInstance != null && ((UnrealObject)skillMontageInstance).IsValid())
			{
				float num = component.MainAnimInstance.Montage_GetPosition(skillMontageInstance);
				float num2 = (((UAnimSequenceBase)skillMontageInstance).SequenceLength - num) / CatapultUnit.RisingTime;
				component.MainAnimInstance.Montage_SetPlayRate(skillMontageInstance, num2);
			}
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("Actor", ((UnrealUObject)ActorComp.Actor).GetName());
		buffer[1] = ("CatapultUnit", CatapultUnit);
		buffer[2] = ("IsSuperCatapult", IsSuperCatapult);
		instance.Info((ELogModule)83, (ELogAuthor)6, "StartCatapult", (ReadOnlySpan<(string, object)>)buffer);
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		CharacterCatapultComponent characterCatapultComponent = (CharacterCatapultComponent)(object)componentTemplate;
		if (characterCatapultComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (characterCatapultComponent.MoveComp == null)
		{
			MoveComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MoveComp), "MoveComp"))
		{
			return false;
		}
		RunTime = characterCatapultComponent.RunTime;
		if (characterCatapultComponent.CatapultUnit == null)
		{
			CatapultUnit = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CatapultUnit), "CatapultUnit"))
		{
			return false;
		}
		LockRotator = characterCatapultComponent.LockRotator;
		IsSuperCatapult = characterCatapultComponent.IsSuperCatapult;
		return true;
	}
}
