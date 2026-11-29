using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ITimeScheduleFixedPositions : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETimeScheduleRefreshPositionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETimeScheduleRefreshPositionType.FixedPositions;
			}
			return (ETimeScheduleRefreshPositionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int PositionsLength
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

	public static ITimeScheduleFixedPositions GetRootAsITimeScheduleFixedPositions(ByteBuffer _bb)
	{
		return GetRootAsITimeScheduleFixedPositions(_bb, default);
	}

	public static ITimeScheduleFixedPositions GetRootAsITimeScheduleFixedPositions(ByteBuffer _bb, ITimeScheduleFixedPositions obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITimeScheduleFixedPositions __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IPosA? Positions(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IPosA).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<ITimeScheduleFixedPositions> CreateITimeScheduleFixedPositions(FlatBufferBuilder builder, ETimeScheduleRefreshPositionType Type = ETimeScheduleRefreshPositionType.FixedPositions, VectorOffset PositionsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddPositions(builder, PositionsOffset);
		AddType(builder, Type);
		return EndITimeScheduleFixedPositions(builder);
	}

	public static void StartITimeScheduleFixedPositions(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ETimeScheduleRefreshPositionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddPositions(FlatBufferBuilder builder, VectorOffset positionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, positionsOffset.Value, 0);
	}

	public static VectorOffset CreatePositionsVector(FlatBufferBuilder builder, Offset<IPosA>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreatePositionsVectorBlock(FlatBufferBuilder builder, Offset<IPosA>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IPosA>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePositionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IPosA>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IPosA>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePositionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IPosA>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartPositionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<ITimeScheduleFixedPositions> EndITimeScheduleFixedPositions(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITimeScheduleFixedPositions>(builder.EndTable());
	}

	public ITimeScheduleFixedPositionsT UnPack()
	{
		ITimeScheduleFixedPositionsT timeScheduleFixedPositionsT = new ITimeScheduleFixedPositionsT();
		UnPackTo(timeScheduleFixedPositionsT);
		return timeScheduleFixedPositionsT;
	}

	public void UnPackTo(ITimeScheduleFixedPositionsT _o)
	{
		_o.Type = Type;
		_o.Positions = new List<IPosAT>();
		for (int i = 0; i < PositionsLength; i++)
		{
			_o.Positions.Add(Positions(i).HasValue ? Positions(i).Value.UnPack() : null);
		}
	}

	public static Offset<ITimeScheduleFixedPositions> Pack(FlatBufferBuilder builder, ITimeScheduleFixedPositionsT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset positionsOffset = default;
		if (_o.Positions != null)
		{
			Offset<IPosA>[] array = new Offset<IPosA>[_o.Positions.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IPosA.Pack(builder, _o.Positions[i]);
			}
			positionsOffset = CreatePositionsVector(builder, array);
		}
		return CreateITimeScheduleFixedPositions(builder, _o.Type, positionsOffset);
	}
}
