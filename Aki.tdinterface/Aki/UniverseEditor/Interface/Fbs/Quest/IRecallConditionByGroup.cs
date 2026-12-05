using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IRecallConditionByGroup : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ERecallConditionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ERecallConditionType.ByEntityType;
			}
			return (ERecallConditionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ERecallOperation Operation
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return ERecallOperation.Include;
			}
			return (ERecallOperation)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int GroupIdsLength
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

	public static IRecallConditionByGroup GetRootAsIRecallConditionByGroup(ByteBuffer _bb)
	{
		return GetRootAsIRecallConditionByGroup(_bb, default);
	}

	public static IRecallConditionByGroup GetRootAsIRecallConditionByGroup(ByteBuffer _bb, IRecallConditionByGroup obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRecallConditionByGroup __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int GroupIds(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetGroupIdsBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetGroupIdsArray()
	{
		return __p.__vector_as_array<int>(8);
	}

	public static Offset<IRecallConditionByGroup> CreateIRecallConditionByGroup(FlatBufferBuilder builder, ERecallConditionType Type = ERecallConditionType.ByEntityType, ERecallOperation Operation = ERecallOperation.Include, VectorOffset GroupIdsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddGroupIds(builder, GroupIdsOffset);
		AddOperation(builder, Operation);
		AddType(builder, Type);
		return EndIRecallConditionByGroup(builder);
	}

	public static void StartIRecallConditionByGroup(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ERecallConditionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddOperation(FlatBufferBuilder builder, ERecallOperation operation)
	{
		builder.AddByte(1, (byte)operation, (byte)0);
	}

	public static void AddGroupIds(FlatBufferBuilder builder, VectorOffset groupIdsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, groupIdsOffset.Value, 0);
	}

	public static VectorOffset CreateGroupIdsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateGroupIdsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateGroupIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateGroupIdsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartGroupIdsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IRecallConditionByGroup> EndIRecallConditionByGroup(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRecallConditionByGroup>(builder.EndTable());
	}

	public IRecallConditionByGroupT UnPack()
	{
		IRecallConditionByGroupT recallConditionByGroupT = new IRecallConditionByGroupT();
		UnPackTo(recallConditionByGroupT);
		return recallConditionByGroupT;
	}

	public void UnPackTo(IRecallConditionByGroupT _o)
	{
		_o.Type = Type;
		_o.Operation = Operation;
		_o.GroupIds = new List<int>();
		for (int i = 0; i < GroupIdsLength; i++)
		{
			_o.GroupIds.Add(GroupIds(i));
		}
	}

	public static Offset<IRecallConditionByGroup> Pack(FlatBufferBuilder builder, IRecallConditionByGroupT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset groupIdsOffset = default;
		if (_o.GroupIds != null)
		{
			int[] data = _o.GroupIds.ToArray();
			groupIdsOffset = CreateGroupIdsVector(builder, data);
		}
		return CreateIRecallConditionByGroup(builder, _o.Type, _o.Operation, groupIdsOffset);
	}
}
