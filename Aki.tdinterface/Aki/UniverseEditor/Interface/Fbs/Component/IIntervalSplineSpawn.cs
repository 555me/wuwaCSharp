using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IIntervalSplineSpawn : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPathDrivenActorSpawnType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPathDrivenActorSpawnType.IntervalSplineSpawn;
			}
			return (EPathDrivenActorSpawnType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string ActorBlueprintPath
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public IPathDrivenActorSplineMove? MoveMode
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IPathDrivenActorSplineMove).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public float SpawnInterval
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public int MaxActiveCount
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public float MaxSpawnInterval
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public IPathDrivenActorInitialSpawnConfig? InitialSpawnConfig
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return default(IPathDrivenActorInitialSpawnConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IIntervalSplineSpawnAllActorAudio? AudioConfig
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return default(IIntervalSplineSpawnAllActorAudio).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IIntervalSplineSpawn GetRootAsIIntervalSplineSpawn(ByteBuffer _bb)
	{
		return GetRootAsIIntervalSplineSpawn(_bb, default);
	}

	public static IIntervalSplineSpawn GetRootAsIIntervalSplineSpawn(ByteBuffer _bb, IIntervalSplineSpawn obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IIntervalSplineSpawn __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetActorBlueprintPathBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetActorBlueprintPathArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IIntervalSplineSpawn> CreateIIntervalSplineSpawn(FlatBufferBuilder builder, EPathDrivenActorSpawnType Type = EPathDrivenActorSpawnType.IntervalSplineSpawn, StringOffset ActorBlueprintPathOffset = default(StringOffset), Offset<IPathDrivenActorSplineMove> MoveModeOffset = default(Offset<IPathDrivenActorSplineMove>), float SpawnInterval = 0f, int MaxActiveCount = 0, float MaxSpawnInterval = 0f, Offset<IPathDrivenActorInitialSpawnConfig> InitialSpawnConfigOffset = default(Offset<IPathDrivenActorInitialSpawnConfig>), Offset<IIntervalSplineSpawnAllActorAudio> AudioConfigOffset = default(Offset<IIntervalSplineSpawnAllActorAudio>), byte NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(9);
		AddAudioConfig(builder, AudioConfigOffset);
		AddInitialSpawnConfig(builder, InitialSpawnConfigOffset);
		AddMaxSpawnInterval(builder, MaxSpawnInterval);
		AddMaxActiveCount(builder, MaxActiveCount);
		AddSpawnInterval(builder, SpawnInterval);
		AddMoveMode(builder, MoveModeOffset);
		AddActorBlueprintPath(builder, ActorBlueprintPathOffset);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndIIntervalSplineSpawn(builder);
	}

	public static void StartIIntervalSplineSpawn(FlatBufferBuilder builder)
	{
		builder.StartTable(9);
	}

	public static void AddType(FlatBufferBuilder builder, EPathDrivenActorSpawnType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddActorBlueprintPath(FlatBufferBuilder builder, StringOffset actorBlueprintPathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, actorBlueprintPathOffset.Value, 0);
	}

	public static void AddMoveMode(FlatBufferBuilder builder, Offset<IPathDrivenActorSplineMove> moveModeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, moveModeOffset.Value, 0);
	}

	public static void AddSpawnInterval(FlatBufferBuilder builder, float spawnInterval)
	{
		builder.AddFloat(3, spawnInterval, 0.0);
	}

	public static void AddMaxActiveCount(FlatBufferBuilder builder, int maxActiveCount)
	{
		builder.AddInt(4, maxActiveCount, 0);
	}

	public static void AddMaxSpawnInterval(FlatBufferBuilder builder, float maxSpawnInterval)
	{
		builder.AddFloat(5, maxSpawnInterval, 0.0);
	}

	public static void AddInitialSpawnConfig(FlatBufferBuilder builder, Offset<IPathDrivenActorInitialSpawnConfig> initialSpawnConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, initialSpawnConfigOffset.Value, 0);
	}

	public static void AddAudioConfig(FlatBufferBuilder builder, Offset<IIntervalSplineSpawnAllActorAudio> audioConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(7, audioConfigOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(8, nullMask, (byte)0);
	}

	public static Offset<IIntervalSplineSpawn> EndIIntervalSplineSpawn(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IIntervalSplineSpawn>(builder.EndTable());
	}

	public IIntervalSplineSpawnT UnPack()
	{
		IIntervalSplineSpawnT intervalSplineSpawnT = new IIntervalSplineSpawnT();
		UnPackTo(intervalSplineSpawnT);
		return intervalSplineSpawnT;
	}

	public void UnPackTo(IIntervalSplineSpawnT _o)
	{
		_o.Type = Type;
		_o.ActorBlueprintPath = ActorBlueprintPath;
		_o.MoveMode = (MoveMode.HasValue ? MoveMode.Value.UnPack() : null);
		_o.SpawnInterval = SpawnInterval;
		_o.MaxActiveCount = MaxActiveCount;
		_o.MaxSpawnInterval = MaxSpawnInterval;
		_o.InitialSpawnConfig = (InitialSpawnConfig.HasValue ? InitialSpawnConfig.Value.UnPack() : null);
		_o.AudioConfig = (AudioConfig.HasValue ? AudioConfig.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IIntervalSplineSpawn> Pack(FlatBufferBuilder builder, IIntervalSplineSpawnT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset actorBlueprintPathOffset = ((_o.ActorBlueprintPath == null) ? default(StringOffset) : builder.CreateString(_o.ActorBlueprintPath));
		Offset<IPathDrivenActorSplineMove> moveModeOffset = ((_o.MoveMode == null) ? default(Offset<IPathDrivenActorSplineMove>) : IPathDrivenActorSplineMove.Pack(builder, _o.MoveMode));
		Offset<IPathDrivenActorInitialSpawnConfig> initialSpawnConfigOffset = ((_o.InitialSpawnConfig == null) ? default(Offset<IPathDrivenActorInitialSpawnConfig>) : IPathDrivenActorInitialSpawnConfig.Pack(builder, _o.InitialSpawnConfig));
		Offset<IIntervalSplineSpawnAllActorAudio> audioConfigOffset = ((_o.AudioConfig == null) ? default(Offset<IIntervalSplineSpawnAllActorAudio>) : IIntervalSplineSpawnAllActorAudio.Pack(builder, _o.AudioConfig));
		return CreateIIntervalSplineSpawn(builder, _o.Type, actorBlueprintPathOffset, moveModeOffset, _o.SpawnInterval, _o.MaxActiveCount, _o.MaxSpawnInterval, initialSpawnConfigOffset, audioConfigOffset, _o.NullMask);
	}
}
