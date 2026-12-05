using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Mechanics;

public static class LevelMechanicProvider
{
	public static IReadOnlyList<LevelMechanic> GetLevelMechanics(int level)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		List<LevelMechanic> list = new List<LevelMechanic>();
		RecycleSpecialPieceMechanic recycleSpecialPieceMechanic = null;
		RecycleSpecialPieceMechanic recycleSpecialPieceMechanic2 = null;
		Nullable gameplayConfig = MatchThreeConfig.Instance.GetGameplayConfig(level);
		if (!gameplayConfig.HasValue)
		{
			Log.Instance.Error((ELogModule)346, (ELogAuthor)88, "关卡机制缺失: MatchThreeGameplay", new ReadOnlySpan<(string, object)>(("Id", (object)level)));
			return list;
		}
		MatchThreeGameplay value = gameplayConfig.Value;
		for (int i = 0; i < value.EnviromentsLength; i++)
		{
			Nullable val = value.Enviroments(i);
			if (!val.HasValue)
			{
				continue;
			}
			DicIntInt value2 = val.Value;
			int key = value2.Key;
			value2 = val.Value;
			int value3 = value2.Value;
			Nullable enviromentConfig = MatchThreeConfig.Instance.GetEnviromentConfig(value3);
			if (!enviromentConfig.HasValue)
			{
				Log.Instance.Error((ELogModule)346, (ELogAuthor)88, "关卡机制缺失: MatchThreeEnviroment", new ReadOnlySpan<(string, object)>(("Id", (object)value3)));
				continue;
			}
			MatchThreeEnviroment value4 = enviromentConfig.Value;
			int[] paramsArray = value4.GetParamsArray();
			switch ((ELevelMechanicType)value4.Type)
			{
			case ELevelMechanicType.GenerateCharger:
			case ELevelMechanicType.GenerateHourglass:
			{
				if (paramsArray == null || paramsArray.Length < 2)
				{
					Log instance2 = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
					buffer2[0] = ("Id", value3);
					buffer2[1] = ("EnvType", value4.Type);
					buffer2[2] = ("参数数", paramsArray?.Length ?? 0);
					instance2.Error((ELogModule)346, (ELogAuthor)88, "关卡机制参数不足: 需 2 项", (ReadOnlySpan<(string, object)>)buffer2);
					break;
				}
				EPieceType targetType;
				CellZone[] zones2;
				if (value4.Type == 1)
				{
					targetType = EPieceType.Charger;
					zones2 = new CellZone[2]
					{
						new CellZone(1, 5, 1, 6),
						new CellZone(0, 6, 0, 7)
					};
				}
				else
				{
					targetType = EPieceType.Hourglass;
					zones2 = new CellZone[3]
					{
						new CellZone(0, 1, 1, 6),
						new CellZone(0, 3, 0, 7),
						new CellZone(0, 5, 0, 7)
					};
				}
				list.Add(new GenerateSpecialPieceMechanic(value3, key, paramsArray[0], paramsArray[1], targetType, zones2, value4.Tip));
				break;
			}
			case ELevelMechanicType.RecycleCharger:
			case ELevelMechanicType.RecycleHourglass:
			{
				EPieceType ePieceType = ((value4.Type == 3) ? EPieceType.Charger : EPieceType.Hourglass);
				CellZone[] zones = CreateGenerateZones(ePieceType);
				RecycleSpecialPieceMechanic candidate = new RecycleSpecialPieceMechanic(value3, key, ePieceType, zones, value4.Tip);
				if (ePieceType == EPieceType.Charger)
				{
					recycleSpecialPieceMechanic = SelectEarliestRecycleMechanic(level, recycleSpecialPieceMechanic, candidate);
				}
				else
				{
					recycleSpecialPieceMechanic2 = SelectEarliestRecycleMechanic(level, recycleSpecialPieceMechanic2, candidate);
				}
				break;
			}
			default:
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("Id", value3);
				buffer[1] = ("EnvType", value4.Type);
				instance.Error((ELogModule)346, (ELogAuthor)88, "未知关卡机制类型 EnvType", (ReadOnlySpan<(string, object)>)buffer);
				break;
			}
			}
		}
		if (recycleSpecialPieceMechanic != null)
		{
			list.Add(recycleSpecialPieceMechanic);
		}
		if (recycleSpecialPieceMechanic2 != null)
		{
			list.Add(recycleSpecialPieceMechanic2);
		}
		return list;
	}

	private static RecycleSpecialPieceMechanic SelectEarliestRecycleMechanic(int level, RecycleSpecialPieceMechanic? current, RecycleSpecialPieceMechanic candidate)
	{
		if (current == null)
		{
			return candidate;
		}
		RecycleSpecialPieceMechanic recycleSpecialPieceMechanic = current;
		RecycleSpecialPieceMechanic recycleSpecialPieceMechanic2 = candidate;
		if (candidate.MountRound < current.MountRound)
		{
			recycleSpecialPieceMechanic = candidate;
			recycleSpecialPieceMechanic2 = current;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray6<(string, object)> buffer = default;
		buffer[0] = ("Level", level);
		buffer[1] = ("TargetType", candidate.TargetType);
		buffer[2] = ("KeptEnvId", recycleSpecialPieceMechanic.EnvId);
		buffer[3] = ("KeptMountRound", recycleSpecialPieceMechanic.MountRound);
		buffer[4] = ("IgnoredEnvId", recycleSpecialPieceMechanic2.EnvId);
		buffer[5] = ("IgnoredMountRound", recycleSpecialPieceMechanic2.MountRound);
		instance.Error((ELogModule)346, (ELogAuthor)118, "[SelectEarliestRecycleMechanic] 同类型持续天气重复配置，忽略非最早挂载项", (ReadOnlySpan<(string, object)>)buffer);
		return recycleSpecialPieceMechanic;
	}

	private static CellZone[] CreateGenerateZones(EPieceType targetType)
	{
		if (targetType != EPieceType.Charger)
		{
			return new CellZone[3]
			{
				new CellZone(0, 1, 1, 6),
				new CellZone(0, 3, 0, 7),
				new CellZone(0, 5, 0, 7)
			};
		}
		return new CellZone[2]
		{
			new CellZone(1, 5, 1, 6),
			new CellZone(0, 6, 0, 7)
		};
	}
}
