using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IQuestScheduleChildQuestCompletedCount : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EQuestScheduleType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EQuestScheduleType.None;
			}
			return (EQuestScheduleType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int AssociatedChildQuestIdsLength
	{
		get
		{
			int num = __p.__offset(6);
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

	public static IQuestScheduleChildQuestCompletedCount GetRootAsIQuestScheduleChildQuestCompletedCount(ByteBuffer _bb)
	{
		return GetRootAsIQuestScheduleChildQuestCompletedCount(_bb, default);
	}

	public static IQuestScheduleChildQuestCompletedCount GetRootAsIQuestScheduleChildQuestCompletedCount(ByteBuffer _bb, IQuestScheduleChildQuestCompletedCount obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IQuestScheduleChildQuestCompletedCount __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int AssociatedChildQuestIds(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetAssociatedChildQuestIdsBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetAssociatedChildQuestIdsArray()
	{
		return __p.__vector_as_array<int>(6);
	}

	public static Offset<IQuestScheduleChildQuestCompletedCount> CreateIQuestScheduleChildQuestCompletedCount(FlatBufferBuilder builder, EQuestScheduleType Type = EQuestScheduleType.None, VectorOffset AssociatedChildQuestIdsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddAssociatedChildQuestIds(builder, AssociatedChildQuestIdsOffset);
		AddType(builder, Type);
		return EndIQuestScheduleChildQuestCompletedCount(builder);
	}

	public static void StartIQuestScheduleChildQuestCompletedCount(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EQuestScheduleType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddAssociatedChildQuestIds(FlatBufferBuilder builder, VectorOffset associatedChildQuestIdsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, associatedChildQuestIdsOffset.Value, 0);
	}

	public static VectorOffset CreateAssociatedChildQuestIdsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateAssociatedChildQuestIdsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateAssociatedChildQuestIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateAssociatedChildQuestIdsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartAssociatedChildQuestIdsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IQuestScheduleChildQuestCompletedCount> EndIQuestScheduleChildQuestCompletedCount(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IQuestScheduleChildQuestCompletedCount>(builder.EndTable());
	}

	public IQuestScheduleChildQuestCompletedCountT UnPack()
	{
		IQuestScheduleChildQuestCompletedCountT questScheduleChildQuestCompletedCountT = new IQuestScheduleChildQuestCompletedCountT();
		UnPackTo(questScheduleChildQuestCompletedCountT);
		return questScheduleChildQuestCompletedCountT;
	}

	public void UnPackTo(IQuestScheduleChildQuestCompletedCountT _o)
	{
		_o.Type = Type;
		_o.AssociatedChildQuestIds = new List<int>();
		for (int i = 0; i < AssociatedChildQuestIdsLength; i++)
		{
			_o.AssociatedChildQuestIds.Add(AssociatedChildQuestIds(i));
		}
	}

	public static Offset<IQuestScheduleChildQuestCompletedCount> Pack(FlatBufferBuilder builder, IQuestScheduleChildQuestCompletedCountT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset associatedChildQuestIdsOffset = default;
		if (_o.AssociatedChildQuestIds != null)
		{
			int[] data = _o.AssociatedChildQuestIds.ToArray();
			associatedChildQuestIdsOffset = CreateAssociatedChildQuestIdsVector(builder, data);
		}
		return CreateIQuestScheduleChildQuestCompletedCount(builder, _o.Type, associatedChildQuestIdsOffset);
	}
}
