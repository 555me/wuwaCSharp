using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct IBvbCardFilterCheckHasBattleFactor : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EBvbCardFilterType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EBvbCardFilterType.CompareCost;
			}
			return (EBvbCardFilterType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int BattleFactorListLength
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

	public static IBvbCardFilterCheckHasBattleFactor GetRootAsIBvbCardFilterCheckHasBattleFactor(ByteBuffer _bb)
	{
		return GetRootAsIBvbCardFilterCheckHasBattleFactor(_bb, default);
	}

	public static IBvbCardFilterCheckHasBattleFactor GetRootAsIBvbCardFilterCheckHasBattleFactor(ByteBuffer _bb, IBvbCardFilterCheckHasBattleFactor obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBvbCardFilterCheckHasBattleFactor __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int BattleFactorList(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetBattleFactorListBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetBattleFactorListArray()
	{
		return __p.__vector_as_array<int>(6);
	}

	public static Offset<IBvbCardFilterCheckHasBattleFactor> CreateIBvbCardFilterCheckHasBattleFactor(FlatBufferBuilder builder, EBvbCardFilterType Type = EBvbCardFilterType.CompareCost, VectorOffset BattleFactorListOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddBattleFactorList(builder, BattleFactorListOffset);
		AddType(builder, Type);
		return EndIBvbCardFilterCheckHasBattleFactor(builder);
	}

	public static void StartIBvbCardFilterCheckHasBattleFactor(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EBvbCardFilterType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddBattleFactorList(FlatBufferBuilder builder, VectorOffset battleFactorListOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, battleFactorListOffset.Value, 0);
	}

	public static VectorOffset CreateBattleFactorListVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateBattleFactorListVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateBattleFactorListVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateBattleFactorListVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartBattleFactorListVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IBvbCardFilterCheckHasBattleFactor> EndIBvbCardFilterCheckHasBattleFactor(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBvbCardFilterCheckHasBattleFactor>(builder.EndTable());
	}

	public IBvbCardFilterCheckHasBattleFactorT UnPack()
	{
		IBvbCardFilterCheckHasBattleFactorT bvbCardFilterCheckHasBattleFactorT = new IBvbCardFilterCheckHasBattleFactorT();
		UnPackTo(bvbCardFilterCheckHasBattleFactorT);
		return bvbCardFilterCheckHasBattleFactorT;
	}

	public void UnPackTo(IBvbCardFilterCheckHasBattleFactorT _o)
	{
		_o.Type = Type;
		_o.BattleFactorList = new List<int>();
		for (int i = 0; i < BattleFactorListLength; i++)
		{
			_o.BattleFactorList.Add(BattleFactorList(i));
		}
	}

	public static Offset<IBvbCardFilterCheckHasBattleFactor> Pack(FlatBufferBuilder builder, IBvbCardFilterCheckHasBattleFactorT _o)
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
		VectorOffset battleFactorListOffset = default;
		if (_o.BattleFactorList != null)
		{
			int[] data = _o.BattleFactorList.ToArray();
			battleFactorListOffset = CreateBattleFactorListVector(builder, data);
		}
		return CreateIBvbCardFilterCheckHasBattleFactor(builder, _o.Type, battleFactorListOffset);
	}
}
