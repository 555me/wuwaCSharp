using Aki.TDConfigMgr.Component;
using AkiClient.Game.Aki.Data.Fight.Struct;
using CSharpScript.Core.Common;
using CSharpScript.Game.NewWorld.SceneItem;
using UnrealEngine;

public class AimPart
{
	[StaticVariableRuleIgnore]
	private static readonly Transform TmpTrans = Transform.Create();

	public FName BoneName = FNameUtil.NONE;

	public string BoneNameString = "";

	public Vector Offset = Vector.Create();

	public float RadiusIn;

	public float RadiusOut;

	public float RadiusOutOnStart;

	public float MobileCorrect;

	public float GamePadCorrect;

	public string IgnoreCollisionBoneName = "";

	public CharacterActorComponent? OwnerCharacter;

	public SceneItemHitComponent? SceneItemHit;

	public readonly BaseActorComponent OwnerBase;

	public AimPart(BaseActorComponent ownerBase)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		OwnerBase = ownerBase;
	}

	public void Init(SAimPart config)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		OwnerCharacter = OwnerBase as CharacterActorComponent;
		BoneNameString = config.BoneName;
		Vector offset = Offset;
		FVector offset2 = config.Offset;
		FVectorDouble val = FVectorDouble.op_Implicit(ref offset2);
		offset.DeepCopy(ref val);
		IgnoreCollisionBoneName = config.忽略的骨骼碰撞;
		BoneName = new FName(BoneNameString);
		RadiusIn = config.RadiusIn;
		RadiusOut = config.RadiusOut;
		RadiusOutOnStart = config.RadiusOutOnStart;
		MobileCorrect = config.MobileCorrect;
		GamePadCorrect = config.GamePadCorrect;
	}

	public void InitSceneItem(IAimPart config)
	{
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		SceneItemHit = ((EntityComponent)OwnerBase).Entity.GetComponent<SceneItemHitComponent>();
		BoneNameString = config.BoneName ?? "";
		Offset.X = config.Offset.X.GetValueOrDefault();
		Offset.Y = config.Offset.Y.GetValueOrDefault();
		Offset.Z = config.Offset.Z.GetValueOrDefault();
		BoneName = new FName(BoneNameString);
		RadiusIn = config.RadiusIn;
		RadiusOut = config.RadiusOut;
		RadiusOutOnStart = config.RadiusOutOnStart;
		MobileCorrect = config.MobileCorrect;
		GamePadCorrect = config.GamePadCorrect;
	}

	public float GetRadius(bool onStart)
	{
		float num = (onStart ? RadiusOutOnStart : RadiusOut);
		if (Info.Instance.IsInGamepad())
		{
			num *= GamePadCorrect;
		}
		else if (Info.Instance.IsInTouch())
		{
			num *= MobileCorrect;
		}
		return num;
	}

	public bool GetAimPointLocation(Vector @out)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		if (OwnerCharacter != null)
		{
			Transform tmpTrans = TmpTrans;
			FTransformDouble val = ((USceneComponent)((ACharacter)OwnerCharacter.Actor).Mesh).D_GetSocketTransform(BoneName, (ERelativeTransformSpace)0);
			tmpTrans.FromUeTransform(ref val);
		}
		else
		{
			if (SceneItemHit == null)
			{
				return false;
			}
			if (string.IsNullOrEmpty(BoneNameString))
			{
				AActor owner = OwnerBase.Owner;
				if (owner == null)
				{
					return false;
				}
				Transform tmpTrans2 = TmpTrans;
				FTransformDouble val = owner.D_GetTransform();
				tmpTrans2.FromUeTransform(ref val);
			}
			else
			{
				AActor val2 = (OwnerBase as SceneItemActorComponent)?.GetActorInSceneInteraction(BoneNameString);
				if (val2 == null)
				{
					val2 = OwnerBase.Owner;
					if (val2 == null)
					{
						return false;
					}
				}
				Transform tmpTrans3 = TmpTrans;
				FTransformDouble val = val2.D_GetTransform();
				tmpTrans3.FromUeTransform(ref val);
			}
		}
		TmpTrans.TransformPosition(Offset, @out);
		return true;
	}
}
