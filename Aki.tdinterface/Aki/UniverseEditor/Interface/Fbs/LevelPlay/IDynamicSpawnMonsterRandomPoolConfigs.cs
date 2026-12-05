using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct IDynamicSpawnMonsterRandomPoolConfigs : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int PoolsLength
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IDynamicSpawnMonsterRandomPoolConfigs GetRootAsIDynamicSpawnMonsterRandomPoolConfigs(ByteBuffer _bb)
	{
		return GetRootAsIDynamicSpawnMonsterRandomPoolConfigs(_bb, default);
	}

	public static IDynamicSpawnMonsterRandomPoolConfigs GetRootAsIDynamicSpawnMonsterRandomPoolConfigs(ByteBuffer _bb, IDynamicSpawnMonsterRandomPoolConfigs obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDynamicSpawnMonsterRandomPoolConfigs __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IDynamicSpawnMonsterRandomPoolConfig? Pools(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return null;
		}
		return default(IDynamicSpawnMonsterRandomPoolConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IDynamicSpawnMonsterRandomPoolConfigs> CreateIDynamicSpawnMonsterRandomPoolConfigs(FlatBufferBuilder builder, VectorOffset PoolsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddPools(builder, PoolsOffset);
		return EndIDynamicSpawnMonsterRandomPoolConfigs(builder);
	}

	public static void StartIDynamicSpawnMonsterRandomPoolConfigs(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddPools(FlatBufferBuilder builder, VectorOffset poolsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, poolsOffset.Value, 0);
	}

	public static VectorOffset CreatePoolsVector(FlatBufferBuilder builder, Offset<IDynamicSpawnMonsterRandomPoolConfig>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreatePoolsVectorBlock(FlatBufferBuilder builder, Offset<IDynamicSpawnMonsterRandomPoolConfig>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IDynamicSpawnMonsterRandomPoolConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePoolsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IDynamicSpawnMonsterRandomPoolConfig>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IDynamicSpawnMonsterRandomPoolConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePoolsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IDynamicSpawnMonsterRandomPoolConfig>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartPoolsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IDynamicSpawnMonsterRandomPoolConfigs> EndIDynamicSpawnMonsterRandomPoolConfigs(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDynamicSpawnMonsterRandomPoolConfigs>(builder.EndTable());
	}

	public IDynamicSpawnMonsterRandomPoolConfigsT UnPack()
	{
		IDynamicSpawnMonsterRandomPoolConfigsT dynamicSpawnMonsterRandomPoolConfigsT = new IDynamicSpawnMonsterRandomPoolConfigsT();
		UnPackTo(dynamicSpawnMonsterRandomPoolConfigsT);
		return dynamicSpawnMonsterRandomPoolConfigsT;
	}

	public void UnPackTo(IDynamicSpawnMonsterRandomPoolConfigsT _o)
	{
		_o.Pools = new List<IDynamicSpawnMonsterRandomPoolConfigT>();
		for (int i = 0; i < PoolsLength; i++)
		{
			_o.Pools.Add(Pools(i).HasValue ? Pools(i).Value.UnPack() : null);
		}
	}

	public static Offset<IDynamicSpawnMonsterRandomPoolConfigs> Pack(FlatBufferBuilder builder, IDynamicSpawnMonsterRandomPoolConfigsT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset poolsOffset = default;
		if (_o.Pools != null)
		{
			Offset<IDynamicSpawnMonsterRandomPoolConfig>[] array = new Offset<IDynamicSpawnMonsterRandomPoolConfig>[_o.Pools.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IDynamicSpawnMonsterRandomPoolConfig.Pack(builder, _o.Pools[i]);
			}
			poolsOffset = CreatePoolsVector(builder, array);
		}
		return CreateIDynamicSpawnMonsterRandomPoolConfigs(builder, poolsOffset);
	}
}
