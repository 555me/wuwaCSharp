using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IPasserbyNpcRandomGroup : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Weight
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int NpcCount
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

	public int StandPositionsLength
	{
		get
		{
			int num = __p.__offset(8);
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

	public static IPasserbyNpcRandomGroup GetRootAsIPasserbyNpcRandomGroup(ByteBuffer _bb)
	{
		return GetRootAsIPasserbyNpcRandomGroup(_bb, default);
	}

	public static IPasserbyNpcRandomGroup GetRootAsIPasserbyNpcRandomGroup(ByteBuffer _bb, IPasserbyNpcRandomGroup obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPasserbyNpcRandomGroup __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IPasserbyNpcStandPos? StandPositions(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(IPasserbyNpcStandPos).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IPasserbyNpcRandomGroup> CreateIPasserbyNpcRandomGroup(FlatBufferBuilder builder, int Weight = 0, int NpcCount = 0, VectorOffset StandPositionsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddStandPositions(builder, StandPositionsOffset);
		AddNpcCount(builder, NpcCount);
		AddWeight(builder, Weight);
		return EndIPasserbyNpcRandomGroup(builder);
	}

	public static void StartIPasserbyNpcRandomGroup(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddWeight(FlatBufferBuilder builder, int weight)
	{
		builder.AddInt(0, weight, 0);
	}

	public static void AddNpcCount(FlatBufferBuilder builder, int npcCount)
	{
		builder.AddInt(1, npcCount, 0);
	}

	public static void AddStandPositions(FlatBufferBuilder builder, VectorOffset standPositionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, standPositionsOffset.Value, 0);
	}

	public static VectorOffset CreateStandPositionsVector(FlatBufferBuilder builder, Offset<IPasserbyNpcStandPos>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateStandPositionsVectorBlock(FlatBufferBuilder builder, Offset<IPasserbyNpcStandPos>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IPasserbyNpcStandPos>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateStandPositionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IPasserbyNpcStandPos>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IPasserbyNpcStandPos>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateStandPositionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IPasserbyNpcStandPos>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartStandPositionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IPasserbyNpcRandomGroup> EndIPasserbyNpcRandomGroup(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPasserbyNpcRandomGroup>(builder.EndTable());
	}

	public IPasserbyNpcRandomGroupT UnPack()
	{
		IPasserbyNpcRandomGroupT passerbyNpcRandomGroupT = new IPasserbyNpcRandomGroupT();
		UnPackTo(passerbyNpcRandomGroupT);
		return passerbyNpcRandomGroupT;
	}

	public void UnPackTo(IPasserbyNpcRandomGroupT _o)
	{
		_o.Weight = Weight;
		_o.NpcCount = NpcCount;
		_o.StandPositions = new List<IPasserbyNpcStandPosT>();
		for (int i = 0; i < StandPositionsLength; i++)
		{
			_o.StandPositions.Add(StandPositions(i).HasValue ? StandPositions(i).Value.UnPack() : null);
		}
	}

	public static Offset<IPasserbyNpcRandomGroup> Pack(FlatBufferBuilder builder, IPasserbyNpcRandomGroupT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset standPositionsOffset = default;
		if (_o.StandPositions != null)
		{
			Offset<IPasserbyNpcStandPos>[] array = new Offset<IPasserbyNpcStandPos>[_o.StandPositions.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IPasserbyNpcStandPos.Pack(builder, _o.StandPositions[i]);
			}
			standPositionsOffset = CreateStandPositionsVector(builder, array);
		}
		return CreateIPasserbyNpcRandomGroup(builder, _o.Weight, _o.NpcCount, standPositionsOffset);
	}
}
