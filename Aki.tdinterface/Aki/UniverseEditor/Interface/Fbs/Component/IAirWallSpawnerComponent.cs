using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Actor;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IAirWallSpawnerComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int SplineEntity
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string WallName
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public float Thickness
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

	public float Height
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public EBiasDirection BiasDirection
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return EBiasDirection.Inner;
			}
			return (EBiasDirection)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool IsExtend
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool HasCover
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int WallActorsRefLength
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public IAirWallWholeSpawnMode? SpawnMode
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return null;
			}
			return default(IAirWallWholeSpawnMode).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(24);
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

	public static IAirWallSpawnerComponent GetRootAsIAirWallSpawnerComponent(ByteBuffer _bb)
	{
		return GetRootAsIAirWallSpawnerComponent(_bb, default);
	}

	public static IAirWallSpawnerComponent GetRootAsIAirWallSpawnerComponent(ByteBuffer _bb, IAirWallSpawnerComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAirWallSpawnerComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetWallNameBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetWallNameArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public IActorRef? WallActorsRef(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return null;
		}
		return default(IActorRef).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IAirWallSpawnerComponent> CreateIAirWallSpawnerComponent(FlatBufferBuilder builder, bool Disabled = false, int SplineEntity = 0, StringOffset WallNameOffset = default(StringOffset), float Thickness = 0f, float Height = 0f, EBiasDirection BiasDirection = EBiasDirection.Inner, bool IsExtend = false, bool HasCover = false, VectorOffset WallActorsRefOffset = default(VectorOffset), Offset<IAirWallWholeSpawnMode> SpawnModeOffset = default(Offset<IAirWallWholeSpawnMode>), byte NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(11);
		AddSpawnMode(builder, SpawnModeOffset);
		AddWallActorsRef(builder, WallActorsRefOffset);
		AddHeight(builder, Height);
		AddThickness(builder, Thickness);
		AddWallName(builder, WallNameOffset);
		AddSplineEntity(builder, SplineEntity);
		AddNullMask(builder, NullMask);
		AddHasCover(builder, HasCover);
		AddIsExtend(builder, IsExtend);
		AddBiasDirection(builder, BiasDirection);
		AddDisabled(builder, Disabled);
		return EndIAirWallSpawnerComponent(builder);
	}

	public static void StartIAirWallSpawnerComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(11);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddSplineEntity(FlatBufferBuilder builder, int splineEntity)
	{
		builder.AddInt(1, splineEntity, 0);
	}

	public static void AddWallName(FlatBufferBuilder builder, StringOffset wallNameOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, wallNameOffset.Value, 0);
	}

	public static void AddThickness(FlatBufferBuilder builder, float thickness)
	{
		builder.AddFloat(3, thickness, 0.0);
	}

	public static void AddHeight(FlatBufferBuilder builder, float height)
	{
		builder.AddFloat(4, height, 0.0);
	}

	public static void AddBiasDirection(FlatBufferBuilder builder, EBiasDirection biasDirection)
	{
		builder.AddByte(5, (byte)biasDirection, (byte)0);
	}

	public static void AddIsExtend(FlatBufferBuilder builder, bool isExtend)
	{
		builder.AddBool(6, isExtend, false);
	}

	public static void AddHasCover(FlatBufferBuilder builder, bool hasCover)
	{
		builder.AddBool(7, hasCover, false);
	}

	public static void AddWallActorsRef(FlatBufferBuilder builder, VectorOffset wallActorsRefOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(8, wallActorsRefOffset.Value, 0);
	}

	public static VectorOffset CreateWallActorsRefVector(FlatBufferBuilder builder, Offset<IActorRef>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateWallActorsRefVectorBlock(FlatBufferBuilder builder, Offset<IActorRef>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IActorRef>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateWallActorsRefVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IActorRef>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IActorRef>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateWallActorsRefVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IActorRef>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartWallActorsRefVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddSpawnMode(FlatBufferBuilder builder, Offset<IAirWallWholeSpawnMode> spawnModeOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(9, spawnModeOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(10, nullMask, (byte)0);
	}

	public static Offset<IAirWallSpawnerComponent> EndIAirWallSpawnerComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAirWallSpawnerComponent>(builder.EndTable());
	}

	public IAirWallSpawnerComponentT UnPack()
	{
		IAirWallSpawnerComponentT airWallSpawnerComponentT = new IAirWallSpawnerComponentT();
		UnPackTo(airWallSpawnerComponentT);
		return airWallSpawnerComponentT;
	}

	public void UnPackTo(IAirWallSpawnerComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.SplineEntity = SplineEntity;
		_o.WallName = WallName;
		_o.Thickness = Thickness;
		_o.Height = Height;
		_o.BiasDirection = BiasDirection;
		_o.IsExtend = IsExtend;
		_o.HasCover = HasCover;
		_o.WallActorsRef = new List<IActorRefT>();
		for (int i = 0; i < WallActorsRefLength; i++)
		{
			_o.WallActorsRef.Add(WallActorsRef(i).HasValue ? WallActorsRef(i).Value.UnPack() : null);
		}
		_o.SpawnMode = (SpawnMode.HasValue ? SpawnMode.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IAirWallSpawnerComponent> Pack(FlatBufferBuilder builder, IAirWallSpawnerComponentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset wallNameOffset = ((_o.WallName == null) ? default(StringOffset) : builder.CreateString(_o.WallName));
		VectorOffset wallActorsRefOffset = default;
		if (_o.WallActorsRef != null)
		{
			Offset<IActorRef>[] array = new Offset<IActorRef>[_o.WallActorsRef.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IActorRef.Pack(builder, _o.WallActorsRef[i]);
			}
			wallActorsRefOffset = CreateWallActorsRefVector(builder, array);
		}
		Offset<IAirWallWholeSpawnMode> spawnModeOffset = ((_o.SpawnMode == null) ? default(Offset<IAirWallWholeSpawnMode>) : IAirWallWholeSpawnMode.Pack(builder, _o.SpawnMode));
		return CreateIAirWallSpawnerComponent(builder, _o.Disabled, _o.SplineEntity, wallNameOffset, _o.Thickness, _o.Height, _o.BiasDirection, _o.IsExtend, _o.HasCover, wallActorsRefOffset, spawnModeOffset, _o.NullMask);
	}
}
