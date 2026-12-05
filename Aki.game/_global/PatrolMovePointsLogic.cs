using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.LevelGamePlay;
using Google.Protobuf;
using UnrealEngine;

public class PatrolMovePointsLogic
{
	private CharacterActorComponent? ActorComp;

	private bool IsLoop;

	private bool IsCircle;

	private bool InversePath;

	private int PreviousIndex = -1;

	public int TargetIndex;

	public MoveCharacterPoint? TargetPoint;

	public IList<MoveCharacterPoint> MovePoint = Array.Empty<MoveCharacterPoint>();

	private readonly Vector CacheVector = Vector.Create();

	private readonly Vector CacheVector2 = Vector.Create();

	private const float MAX_DISTANCE = 200f;

	public void Init(CharacterActorComponent actorComp)
	{
		ActorComp = actorComp;
	}

	public void Reset()
	{
		TargetIndex = 0;
		PreviousIndex = -1;
	}

	public bool CheckMoveLastPoint()
	{
		if (!IsLoop)
		{
			return TargetIndex == MovePoint.Count - 1;
		}
		return false;
	}

	public Vector? GetPreviousLocation()
	{
		if (PreviousIndex < 0)
		{
			return null;
		}
		return MovePoint[PreviousIndex].Position;
	}

	public void UpdateMovePoints(MoveCharacterConfig config)
	{
		IList<MoveCharacterPoint> list = ((!config.Points.IsT2) ? new MoveCharacterPoint[1] { config.Points.AsT1 } : config.Points.AsT2);
		bool flag = true;
		if (!IsPathEqual(MovePoint, list))
		{
			PreviousIndex = -1;
			if (config.Loop && config.CircleMove != true && config.StartWithInversePath.HasValue)
			{
				InversePath = config.StartWithInversePath.Value;
			}
		}
		else
		{
			flag = false;
		}
		MovePoint = list;
		IsLoop = config.Loop;
		IsCircle = config.CircleMove == true;
		if (config.StartIndex.HasValue && config.StartIndex >= 0 && config.StartIndex < MovePoint.Count)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("实体ID", ActorComp.CreatureData.GetPbDataId());
			buffer[1] = ("初始点Index", config.StartIndex);
			buffer[2] = ("TargetIndex", TargetIndex);
			instance.Info((ELogModule)95, (ELogAuthor)51, "使用起始点移动", (ReadOnlySpan<(string, object)>)buffer);
			UpdateMoveTarget(config.StartIndex.Value);
		}
		else if (config.UsePreviousIndex == true && PreviousIndex >= 0 && PreviousIndex < MovePoint.Count)
		{
			UpdateMoveTarget(PreviousIndex);
			if (GetNextPoint() < MovePoint.Count)
			{
				UpdateMoveTarget(GetNextPoint());
			}
		}
		else if ((config.UseNearestPoint == true) & flag)
		{
			UpdateNearestPoint();
		}
		else
		{
			UpdateMoveTarget(0);
		}
	}

	public bool ChangeToNextPoint()
	{
		return UpdateMoveIndex(GetNextPoint());
	}

	public int GetNextPoint()
	{
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Expected Obj, but got Unknown
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Expected Obj, but got Unknown
		int num = 0;
		if (IsLoop)
		{
			if (IsCircle)
			{
				num = (TargetIndex + 1) % MovePoint.Count;
			}
			else if (InversePath)
			{
				if (TargetIndex == 0)
				{
					InversePath = false;
					num = 0;
					Log.Instance.Info((ELogModule)95, (ELogAuthor)51, "往返式巡逻：回到起点", new ReadOnlySpan<(string, object)>(("PbDataID", (object)ActorComp.CreatureData.GetPbDataId())));
					EntityPatrolChangeDirRequest val = new EntityPatrolChangeDirRequest
					{
						EntityId = MathUtils.Instance.NumberToLong(ActorComp.CreatureData.GetCreatureDataId()),
						Dir = true
					};
					Net.Instance.Call((ERequestMessageId)16389, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? response, CallbackStatus? _) =>
					{
					}), 0);
				}
				else
				{
					num = TargetIndex - 1;
				}
			}
			else if (TargetIndex == MovePoint.Count - 1)
			{
				InversePath = true;
				num = MovePoint.Count - 2;
				Log.Instance.Info((ELogModule)95, (ELogAuthor)51, "往返式巡逻：走到终点", new ReadOnlySpan<(string, object)>(("PbDataID", (object)ActorComp.CreatureData.GetPbDataId())));
				EntityPatrolChangeDirRequest val2 = new EntityPatrolChangeDirRequest
				{
					EntityId = MathUtils.Instance.NumberToLong(ActorComp.CreatureData.GetCreatureDataId()),
					Dir = false
				};
				Net.Instance.Call((ERequestMessageId)16389, (IMessage)(object)val2, (Action<IMessage, CallbackStatus>)((IMessage? response, CallbackStatus? _) =>
				{
				}), 0);
			}
			else
			{
				num = TargetIndex + 1;
			}
		}
		else
		{
			num = TargetIndex + 1;
		}
		return num;
	}

	public void OnArriveMovePoint(MoveCharacterPoint? point = null)
	{
		MoveCharacterPoint moveCharacterPoint = point ?? TargetPoint;
		if (moveCharacterPoint == null || moveCharacterPoint.Index != -1)
		{
			if (moveCharacterPoint?.Actions != null && moveCharacterPoint.Actions.Count > 0)
			{
				LevelGeneralController.Instance.ExecuteActionsNew(moveCharacterPoint.Actions, EntityContext.Create(((ObjectBase)((EntityComponent)ActorComp).Entity).Id));
			}
			moveCharacterPoint?.Callback?.Invoke();
			if (moveCharacterPoint != null && moveCharacterPoint.IsHide == true)
			{
				SetMoveHide(moveCharacterPoint);
			}
		}
	}

	private void SetMoveHide(MoveCharacterPoint curPoint)
	{
		USkeletalMeshComponent? skeletalMesh = ActorComp.SkeletalMesh;
		if (skeletalMesh != null)
		{
			((USceneComponent)skeletalMesh).SetVisibility(curPoint.IsHide == false, false);
		}
		BaseTagComponent component = ((EntityComponent)ActorComp).Entity.GetComponent<BaseTagComponent>();
		if (component == null)
		{
			return;
		}
		int num = GameplayTagDefine.EGameplayTagId["怪物.common.状态标识.巡逻中隐身"];
		if (curPoint.IsHide == true)
		{
			if (!component.HasTag(num))
			{
				component.AddTag(num);
			}
		}
		else if (component.HasTag(num))
		{
			component.RemoveTag(num);
		}
	}

	public int UpdatePreIndex()
	{
		if (PreviousIndex < 0)
		{
			if (!InversePath)
			{
				PreviousIndex = Math.Max(0, TargetIndex - 1);
			}
			else
			{
				PreviousIndex = Math.Min(MovePoint.Count, TargetIndex + 1);
			}
		}
		return PreviousIndex;
	}

	private bool IsPointEqual(MoveCharacterPoint point, MoveCharacterPoint otherPoint)
	{
		if (point == otherPoint)
		{
			return true;
		}
		if (point == null || otherPoint == null)
		{
			return false;
		}
		if (point.Index != otherPoint.Index)
		{
			return false;
		}
		if (!point.Position.Equals(otherPoint.Position, 9.999999747378752E-05))
		{
			return false;
		}
		return true;
	}

	private bool IsPathEqual(IList<MoveCharacterPoint> path, IList<MoveCharacterPoint> otherPath)
	{
		if (path == otherPath)
		{
			return true;
		}
		if (path == null || otherPath == null)
		{
			return false;
		}
		if (path.Count != otherPath.Count)
		{
			return false;
		}
		int count = path.Count;
		for (int i = 0; i < count; i++)
		{
			if (!IsPointEqual(path[i], otherPath[i]))
			{
				return false;
			}
		}
		return true;
	}

	private bool UpdateMoveIndex(int newIndex)
	{
		PreviousIndex = TargetIndex;
		return UpdateMoveTarget(newIndex);
	}

	private bool UpdateMoveTarget(int newIndex)
	{
		TargetIndex = newIndex;
		if (TargetIndex < MovePoint.Count)
		{
			TargetPoint = MovePoint[TargetIndex];
			return true;
		}
		TargetPoint = null;
		return false;
	}

	private void UpdateNearestPoint()
	{
		int nearestPatrolPointIndex = GetNearestPatrolPointIndex();
		TargetIndex = ((nearestPatrolPointIndex - 1 >= 0) ? (nearestPatrolPointIndex - 1) : 0);
		UpdateMoveTarget(nearestPatrolPointIndex);
	}

	private int GetNearestPatrolPointIndex()
	{
		int num = 0;
		float num2 = float.MaxValue;
		Vector actorLocationProxy = ActorComp.ActorLocationProxy;
		for (int i = 0; i < MovePoint.Count; i++)
		{
			MoveCharacterPoint moveCharacterPoint = MovePoint[i];
			if (moveCharacterPoint.Index >= 0)
			{
				float num3 = (float)Vector.Dist(actorLocationProxy, moveCharacterPoint.Position);
				if (num3 < num2)
				{
					num2 = num3;
					num = i;
				}
			}
		}
		if (num == 0 || (num == MovePoint.Count - 1 && num2 < 200f && Vector.Dist(MovePoint[0].Position, MovePoint[MovePoint.Count - 1].Position) < 200.0))
		{
			return 0;
		}
		for (int j = 0; j < MovePoint.Count - 1; j++)
		{
			Vector position = MovePoint[j].Position;
			Vector position2 = MovePoint[j + 1].Position;
			CacheVector.Set(position2.X, position2.Y, position2.Z);
			CacheVector.Subtraction(position, CacheVector);
			float num4 = (float)CacheVector.Size();
			CacheVector2.Set(actorLocationProxy.X, actorLocationProxy.Y, actorLocationProxy.Z);
			CacheVector2.Subtraction(position2, CacheVector2);
			if (CacheVector.DotProduct(CacheVector2) > 0.0)
			{
				continue;
			}
			CacheVector2.Set(actorLocationProxy.X, actorLocationProxy.Y, actorLocationProxy.Z);
			CacheVector2.Subtraction(position, CacheVector2);
			if (!(CacheVector.DotProduct(CacheVector2) < 0.0))
			{
				CacheVector.CrossProduct(CacheVector2, CacheVector);
				float num5 = (float)CacheVector.Size() / num4;
				if (num5 < num2)
				{
					num2 = num5;
					num = (InversePath ? j : (j + 1));
				}
			}
		}
		return num;
	}

	public bool FindNearestPointOnPath(Vector outVector)
	{
		if (TargetIndex == -1)
		{
			return false;
		}
		if (PreviousIndex == -1)
		{
			outVector.DeepCopy(MovePoint[TargetIndex].Position);
			return true;
		}
		MovePoint[TargetIndex].Position.Subtraction(MovePoint[PreviousIndex].Position, CacheVector2);
		if (!CacheVector2.Normalize(9.99999993922529E-09))
		{
			outVector.DeepCopy(MovePoint[TargetIndex].Position);
			return true;
		}
		ActorComp.ActorLocationProxy.Subtraction(MovePoint[PreviousIndex].Position, CacheVector);
		CacheVector2.MultiplyEqual(CacheVector.DotProduct(CacheVector2));
		MovePoint[PreviousIndex].Position.Addition(CacheVector2, outVector);
		return true;
	}
}
