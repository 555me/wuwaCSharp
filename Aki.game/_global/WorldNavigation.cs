using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.Module.Map;
using Google.Protobuf;
using UnrealEngine;

public static class WorldNavigation
{
	private const int DEBUG_SPHERE_DEFAULT_RADIUS = 30;

	private const int DEBUG_SPHERE_DEFAULT_SEGMENTS = 30;

	private const int DEBUG_SPHERE_DEFAULT_DURATION = 180;

	[StaticVariableRuleIgnore]
	public static bool EnableDebug;

	public static void SetEnableDebug(bool enable)
	{
		EnableDebug = enable;
	}

	public static void FindPath(IWorldNavigationConfig config)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected Obj, but got Unknown
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Expected Obj, but got Unknown
		NavigationFindPathRequest val = NavigationFindPathRequest.Create();
		val.StartPos = new Vector
		{
			X = (float)config.SourcePosition.X,
			Y = (float)config.SourcePosition.Y,
			Z = (float)config.SourcePosition.Z
		};
		val.EndPos = new Vector
		{
			X = (float)config.DestPosition.X,
			Y = (float)config.DestPosition.Y,
			Z = (float)config.DestPosition.Z
		};
		val.MapId = config.MapId;
		Net.Instance.Call((ERequestMessageId)27225, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Invalid comparison between Unknown and I4
			NavigationFindPathResponse val2 = (NavigationFindPathResponse)msg;
			bool flag = val2 != null && (int)val2.ErrorCode == 0;
			if (flag)
			{
				DoFindPath(val2, config);
			}
			if (config.Callback != null)
			{
				config.Callback(flag);
			}
		}), 0);
	}

	private static void DoFindPath(NavigationFindPathResponse? data, IWorldNavigationConfig config)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected Obj, but got Unknown
		List<MoveCharacterPoint> list = new List<MoveCharacterPoint>();
		List<Vector> list2 = new List<Vector>();
		if (data != null)
		{
			for (int i = 0; i < data.PosList.Count; i++)
			{
				Vector val = data.PosList[i];
				Vector val2 = new Vector((double)val.X, (double)val.Y, (double)val.Z);
				MoveCharacterPoint item = new MoveCharacterPoint
				{
					Index = i,
					Position = val2
				};
				list.Add(item);
				list2.Add(val2);
			}
			DrawNavigationPoint(list2);
			GoNextPoint(config, list, 0, 3);
		}
	}

	private static void GoNextPoint(IWorldNavigationConfig config, List<MoveCharacterPoint> movePointList, int startIndex, int endIndex)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		List<MoveCharacterPoint> list = ((endIndex < movePointList.Count - 1) ? movePointList.GetRange(startIndex, endIndex - startIndex) : movePointList.GetRange(startIndex, movePointList.Count - startIndex));
		MoveCharacterConfig config2 = new MoveCharacterConfig
		{
			Points = OneOf<MoveCharacterPoint, IList<MoveCharacterPoint>>.op_Implicit((IList<MoveCharacterPoint>)list),
			Navigation = true,
			ReturnFalseWhenNavigationFailed = true,
			IsFly = false,
			DebugMode = true,
			Loop = false,
			Callback = (ELevelEventState state) =>
			{
				if (endIndex >= movePointList.Count)
				{
					CheckIsCloseEnoughToDest(config);
				}
				else
				{
					GoNextPoint(config, movePointList, endIndex, endIndex + 3);
				}
			}
		};
		config.MoveComponent?.MoveAlongPath(config2);
	}

	private static void CheckIsCloseEnoughToDest(IWorldNavigationConfig config)
	{
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Expected Obj, but got Unknown
		if (!config.DistanceThreshold.HasValue || !config.TryFindPathTimes.HasValue || config.TryFindPathTimes <= 0)
		{
			return;
		}
		config.TryFindPathTimes--;
		Nullable val = config.MoveComponent?.ActorComp?.ActorLocation;
		if (val.HasValue)
		{
			FVectorDouble value = val.Value;
			FVectorDouble val2 = config.DestPosition.ToUeVector(false);
			if (FVectorDouble.Dist(ref value, ref val2) > (double?)config.DistanceThreshold)
			{
				config.SourcePosition = new Vector(val.Value.X, val.Value.Y, val.Value.Z);
				FindPath(config);
			}
		}
	}

	public static void TestFindPath(Vector worldPosition, TWorldNavigationCallback callback)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Expected Obj, but got Unknown
		if (EnableDebug)
		{
			EntityHandle? getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
			object obj;
			if (getCurrentEntity == null)
			{
				obj = null;
			}
			else
			{
				WorldEntity? entity = getCurrentEntity.Entity;
				obj = ((entity != null) ? ((Entity)entity).GetComponent<BaseMoveComponent>() : null);
			}
			BaseMoveComponent moveComponent = (BaseMoveComponent)obj;
			EntityHandle? getCurrentEntity2 = SceneTeamModel.Instance.GetCurrentEntity;
			object obj2;
			if (getCurrentEntity2 == null)
			{
				obj2 = null;
			}
			else
			{
				WorldEntity? entity2 = getCurrentEntity2.Entity;
				obj2 = ((entity2 != null) ? ((Entity)entity2).GetComponent<CharacterActorComponent>() : null);
			}
			Nullable val = ((BaseActorComponent)obj2)?.ActorLocation;
			if (val.HasValue)
			{
				FindPath(new WorldNavigationConfig
				{
					SourcePosition = new Vector(val.Value.X, val.Value.Y, val.Value.Z),
					DestPosition = worldPosition,
					MapId = MapModel.Instance.CurrentWorldMapConfigId,
					MoveComponent = moveComponent,
					DistanceThreshold = 2000,
					TryFindPathTimes = 5,
					Callback = callback
				});
			}
		}
	}

	private static void DrawNavigationPoint(List<Vector> posList)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		int num = 30;
		int num2 = 180;
		FLinearColor value = new FLinearColor(1f, 0f, 0f, 0f);
		foreach (Vector pos in posList)
		{
			UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)GlobalData.World, pos.ToUeVector(false), (float)num, 30, (Nullable)value, (float)num2, 0f);
		}
	}
}
