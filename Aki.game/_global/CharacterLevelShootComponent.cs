using System;
using System.Collections.Generic;
using CSharpScript.Game;
using CSharpScript.Game.LevelGamePlay.AimLine;
using CSharpScript.Game.NewWorld.SceneItem;
using CSharpScript.Game.NewWorld.SceneItem.Model;
using UnrealEngine;

public class CharacterLevelShootComponent : EntityComponent, IStaticVariableResetter
{
	private const string PROFILE_BULLECT_TRACK = "CharacterLevelShootComponent_PreCalculateBulletTrack";

	private const string DEMO_LEVEL_AIM_LINE_EFFECT_PATH = "/Game/Aki/Effect/EffectGroup/BigWorld/DA_Fx_Group_SignalSpline.DA_Fx_Group_SignalSpline";

	private const float REFLECT_START_OFFSET = 0.1f;

	private const string BULLET_FIRE_BONE_NAME = "WeaponProp01_2";

	private const int MAX_HIT_COUNT_ON_ONE = 10;

	private CharacterActorComponent? ActorComp;

	private BaseTagComponent? TagComp;

	private readonly int TrackLength = 5000;

	[StaticVariableRuleIgnore]
	private static readonly Vector FireBulletPositionOffset;

	private bool IsActive;

	private UTraceLineElement? BulletTraceElement;

	private List<Vector>? SplinePoints;

	private Vector? StartTrackLocation;

	private Vector? TrackDir;

	private Vector? EndTrackLocation;

	private Vector? TempVector;

	private Dictionary<int, List<Vector>>? HitReboundInfoMap;

	private static List<Vector>? _vectorPool;

	private static List<List<Vector>>? _vectorArrayPool;

	private ITagTask? OnArmFireBulletTask;

	private Vector? FireVector;

	private static List<Vector> VectorPool => _vectorPool;

	private static List<List<Vector>> VectorArrayPool => _vectorArrayPool;

	public override bool NeedActivateInternal => true;

	public override bool NeedTickInternal => true;

	static CharacterLevelShootComponent()
	{
		FireBulletPositionOffset = Vector.ForwardVectorProxy;
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		ActorComp = ((EntityComponent)this).Entity.GetComponent<CharacterActorComponent>();
		TagComp = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>();
		SplinePoints = new List<Vector>();
		StartTrackLocation = Vector.Create();
		TrackDir = Vector.Create();
		EndTrackLocation = Vector.Create();
		TempVector = Vector.Create();
		FireVector = Vector.Create();
		HitReboundInfoMap = new Dictionary<int, List<Vector>>();
		return true;
	}

	protected override void OnActivate()
	{
		InitBulletTraceElement();
		OnArmFireBulletTask = TagComp.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["功能.功能制作.瞄准模式.射击通知"], OnArmShoot);
	}

	public override bool End()
	{
		ActorComp = null;
		TagComp = null;
		BulletTraceElement = null;
		SplinePoints = null;
		StartTrackLocation = null;
		TrackDir = null;
		EndTrackLocation = null;
		TempVector = null;
		OnArmFireBulletTask?.EndTask();
		OnArmFireBulletTask = null;
		FireVector = null;
		HitReboundInfoMap = null;
		return true;
	}

	private void InitBulletTraceElement()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (BulletTraceElement == null)
		{
			BulletTraceElement = new UTraceLineElement();
			((UTraceBaseElement)BulletTraceElement).bIsSingle = true;
			((UTraceBaseElement)BulletTraceElement).bIgnoreSelf = true;
			((UTraceBaseElement)BulletTraceElement).SetTraceTypeQuery(KuroTraceTypeQuery.Visible);
		}
		((UTraceBaseElement)BulletTraceElement).WorldContextObject = (UObject)(object)ActorComp.Owner;
	}

	public void OnEnterAimShoot()
	{
		if (TagComp.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.探索技能.显示射击轨迹"]) && !IsActive)
		{
			IsActive = true;
			LevelAimLineController.Instance.PlayEffect("/Game/Aki/Effect/EffectGroup/BigWorld/DA_Fx_Group_SignalSpline.DA_Fx_Group_SignalSpline");
		}
	}

	public void OnExitAimShoot()
	{
		if (IsActive)
		{
			IsActive = false;
			LevelAimLineController.Instance.StopEffect();
		}
	}

	private void OnArmShoot(int tagId, bool tagExist)
	{
	}

	protected override void OnTick(float delta)
	{
		if (IsActive)
		{
			UpdateAimInstructionSpline();
		}
	}

	public Vector GetEndPointPosition(Vector start, Vector dir)
	{
		dir.Multiply((double)TrackLength, EndTrackLocation);
		start.Addition(EndTrackLocation, EndTrackLocation);
		return EndTrackLocation;
	}

	private Vector GetVector()
	{
		if (VectorPool.Count < 1)
		{
			return Vector.Create();
		}
		List<Vector> vectorPool = VectorPool;
		Vector result = vectorPool[vectorPool.Count - 1];
		VectorPool.RemoveAt(VectorPool.Count - 1);
		return result;
	}

	private void ReleaseVector(Vector value)
	{
		value.Set(0.0, 0.0, 0.0);
		VectorPool.Add(value);
	}

	private List<Vector> GetVectorArray()
	{
		if (VectorArrayPool.Count < 1)
		{
			return new List<Vector>();
		}
		List<List<Vector>> vectorArrayPool = VectorArrayPool;
		List<Vector> result = vectorArrayPool[vectorArrayPool.Count - 1];
		VectorArrayPool.RemoveAt(VectorArrayPool.Count - 1);
		return result;
	}

	private void ReleaseVectorArray(List<Vector> value)
	{
		foreach (Vector item in value)
		{
			ReleaseVector(item);
		}
		value.Clear();
		VectorArrayPool.Add(value);
	}

	private void UpdateAimInstructionSpline()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
		FTransformDouble val = ((USceneComponent)ActorComp.SkeletalMesh).D_GetSocketTransform(new FName("WeaponProp01_2"), (ERelativeTransformSpace)0);
		APlayerCameraManager characterCameraManager = Global.CharacterCameraManager;
		Vector? trackDir = TrackDir;
		FVector actorForwardVector = ((AActor)characterCameraManager).GetActorForwardVector();
		trackDir.FromUeVector(ref actorForwardVector);
		TrackDir.Multiply(FireBulletPositionOffset, TempVector);
		Vector? startTrackLocation = StartTrackLocation;
		FVectorDouble val2 = characterCameraManager.D_GetCameraLocation();
		startTrackLocation.FromUeVector(ref val2);
		StartTrackLocation.Addition(TempVector, StartTrackLocation);
		EndTrackLocation = GetEndPointPosition(StartTrackLocation, TrackDir);
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)BulletTraceElement, (IVector)(object)StartTrackLocation);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)BulletTraceElement, (IVector)(object)EndTrackLocation);
		Vector? startTrackLocation2 = StartTrackLocation;
		val2 = val.GetLocation();
		startTrackLocation2.FromUeVector(ref val2);
		SplinePoints.Add(StartTrackLocation);
		bool flag = TraceElementCommon.Instance.LineTrace(BulletTraceElement, "CharacterLevelShootComponent_PreCalculateBulletTrack");
		bool flag2 = false;
		bool flag3 = false;
		if (flag)
		{
			UKuroHitResult hitResult = ((UTraceBaseElement)BulletTraceElement).HitResult;
			while (hitResult.GetHitCount() > 0)
			{
				Vector vector = GetVector();
				TraceElementCommon.Instance.GetImpactPoint(hitResult, 0, (IVector)(object)vector);
				SplinePoints.Add(vector);
				SplinePoints[SplinePoints.Count - 1].Subtraction(SplinePoints[SplinePoints.Count - 2], TrackDir);
				TrackDir.Normalize(9.99999993922529E-09);
				TWeakObjectPtr<AActor> val3 = hitResult.Actors.Get(0);
				EntityHandle entityByActor = SceneInteractionModel.Instance.GetEntityByActor(TWeakObjectPtr<AActor>.op_Implicit(val3));
				if (entityByActor == null)
				{
					flag2 = true;
					break;
				}
				SceneItemReboundComponent component = ((Entity)entityByActor.Entity).GetComponent<SceneItemReboundComponent>();
				if (component == null)
				{
					flag2 = true;
					break;
				}
				if (HitReboundInfoMap.ContainsKey(entityByActor.Id))
				{
					List<Vector> list = HitReboundInfoMap[entityByActor.Id];
					for (int i = 0; i < list.Count; i += 2)
					{
						Vector val4 = list[i];
						Vector val5 = list[i + 1];
						if (vector.Equals(val4, 9.999999747378752E-05) && TrackDir.Equals(val5, 9.999999747378752E-05))
						{
							flag3 = true;
							break;
						}
					}
					if (flag3)
					{
						break;
					}
					list.Add(vector);
					Vector vector2 = GetVector();
					vector2.DeepCopy(TrackDir);
					list.Add(vector2);
					if (list.Count > 10)
					{
						flag3 = true;
						break;
					}
				}
				else
				{
					List<Vector> vectorArray = GetVectorArray();
					vectorArray.Add(vector);
					Vector vector3 = GetVector();
					vector3.DeepCopy(TrackDir);
					vectorArray.Add(vector3);
					HitReboundInfoMap[entityByActor.Id] = vectorArray;
				}
				if (component.CalculateReflectDir(TrackDir, TrackDir, TWeakObjectPtr<AActor>.op_Implicit(val3)))
				{
					TrackDir.Multiply(0.10000000149011612, TempVector);
					vector.Addition(TempVector, TempVector);
					EndTrackLocation = GetEndPointPosition(vector, TrackDir);
					TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)BulletTraceElement, (IVector)(object)TempVector);
					TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)BulletTraceElement, (IVector)(object)EndTrackLocation);
					TraceElementCommon.Instance.LineTrace(BulletTraceElement, "CharacterLevelShootComponent_PreCalculateBulletTrack");
					continue;
				}
				flag2 = true;
				break;
			}
		}
		int num = -1;
		if (!flag2 && !flag3)
		{
			num = SplinePoints.Count;
			SplinePoints.Add(EndTrackLocation);
		}
		if (SplinePoints.Count > 1)
		{
			SplinePoints[1].Subtraction(SplinePoints[0], FireVector);
			FireVector.Normalize(9.99999993922529E-09);
			LevelAimLineController.Instance.UpdatePoints(SplinePoints, EAimLineType.Line);
		}
		else
		{
			Log.Instance.Warn((ELogModule)33, (ELogAuthor)37, "[LevelShoot]Length of SplinePoints less then 2", default(ReadOnlySpan<(string, object)>));
		}
		if (num > -1 && num < SplinePoints.Count)
		{
			SplinePoints.RemoveAt(num);
		}
		for (int j = 1; j < SplinePoints.Count; j++)
		{
			ReleaseVector(SplinePoints[j]);
		}
		foreach (List<Vector> value in HitReboundInfoMap.Values)
		{
			ReleaseVectorArray(value);
		}
		SplinePoints.Clear();
		HitReboundInfoMap.Clear();
	}

	public static void CreateStaticDefaultValue()
	{
		_vectorPool = new List<Vector>();
		_vectorArrayPool = new List<List<Vector>>();
	}

	public static void ResetStaticDefaultValue()
	{
		_vectorPool = null;
		_vectorArrayPool = null;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		CharacterLevelShootComponent characterLevelShootComponent = (CharacterLevelShootComponent)(object)componentTemplate;
		if (characterLevelShootComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (characterLevelShootComponent.TagComp == null)
		{
			TagComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComp), "TagComp"))
		{
			return false;
		}
		IsActive = characterLevelShootComponent.IsActive;
		if (characterLevelShootComponent.BulletTraceElement == null)
		{
			BulletTraceElement = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)BulletTraceElement), "BulletTraceElement"))
		{
			return false;
		}
		if (characterLevelShootComponent.SplinePoints == null)
		{
			SplinePoints = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SplinePoints), "SplinePoints"))
		{
			return false;
		}
		if (characterLevelShootComponent.StartTrackLocation == null)
		{
			StartTrackLocation = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)StartTrackLocation), "StartTrackLocation"))
		{
			return false;
		}
		if (characterLevelShootComponent.TrackDir == null)
		{
			TrackDir = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TrackDir), "TrackDir"))
		{
			return false;
		}
		if (characterLevelShootComponent.EndTrackLocation == null)
		{
			EndTrackLocation = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)EndTrackLocation), "EndTrackLocation"))
		{
			return false;
		}
		if (characterLevelShootComponent.TempVector == null)
		{
			TempVector = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TempVector), "TempVector"))
		{
			return false;
		}
		if (characterLevelShootComponent.HitReboundInfoMap == null)
		{
			HitReboundInfoMap = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)HitReboundInfoMap), "HitReboundInfoMap"))
		{
			return false;
		}
		if (characterLevelShootComponent.OnArmFireBulletTask == null)
		{
			OnArmFireBulletTask = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)OnArmFireBulletTask), "OnArmFireBulletTask"))
		{
			return false;
		}
		if (characterLevelShootComponent.FireVector == null)
		{
			FireVector = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)FireVector), "FireVector"))
		{
			return false;
		}
		return true;
	}
}
