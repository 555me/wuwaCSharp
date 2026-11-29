using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.CsvData;

public struct TCsvLoopTeleportData : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Id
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

	public IConditionGroup? Conditions
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int ClientLogicTypeLength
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

	public int ClientLogicLength
	{
		get
		{
			int num = __p.__offset(10);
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

	public static TCsvLoopTeleportData GetRootAsTCsvLoopTeleportData(ByteBuffer _bb)
	{
		return GetRootAsTCsvLoopTeleportData(_bb, default);
	}

	public static TCsvLoopTeleportData GetRootAsTCsvLoopTeleportData(ByteBuffer _bb, TCsvLoopTeleportData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public TCsvLoopTeleportData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public ILoopTeleportClientLogicItemBase_Union ClientLogicType(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return ILoopTeleportClientLogicItemBase_Union.NONE;
		}
		return (ILoopTeleportClientLogicItemBase_Union)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<ILoopTeleportClientLogicItemBase_Union> GetClientLogicTypeBytes()
	{
		return __p.__vector_as_span<ILoopTeleportClientLogicItemBase_Union>(8, 1);
	}

	public ILoopTeleportClientLogicItemBase_Union[] GetClientLogicTypeArray()
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		ILoopTeleportClientLogicItemBase_Union[] array = new ILoopTeleportClientLogicItemBase_Union[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (ILoopTeleportClientLogicItemBase_Union)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public TTable? ClientLogic<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public static Offset<TCsvLoopTeleportData> CreateTCsvLoopTeleportData(FlatBufferBuilder builder, int Id = 0, Offset<IConditionGroup> ConditionsOffset = default(Offset<IConditionGroup>), VectorOffset ClientLogic_typeOffset = default(VectorOffset), VectorOffset ClientLogicOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddClientLogic(builder, ClientLogicOffset);
		AddClientLogicType(builder, ClientLogic_typeOffset);
		AddConditions(builder, ConditionsOffset);
		AddId(builder, Id);
		return EndTCsvLoopTeleportData(builder);
	}

	public static void StartTCsvLoopTeleportData(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(0, id, 0);
	}

	public static void AddConditions(FlatBufferBuilder builder, Offset<IConditionGroup> conditionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, conditionsOffset.Value, 0);
	}

	public static void AddClientLogicType(FlatBufferBuilder builder, VectorOffset clientLogicTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, clientLogicTypeOffset.Value, 0);
	}

	public static VectorOffset CreateClientLogicTypeVector(FlatBufferBuilder builder, ILoopTeleportClientLogicItemBase_Union[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateClientLogicTypeVectorBlock(FlatBufferBuilder builder, ILoopTeleportClientLogicItemBase_Union[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<ILoopTeleportClientLogicItemBase_Union>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateClientLogicTypeVectorBlock(FlatBufferBuilder builder, ArraySegment<ILoopTeleportClientLogicItemBase_Union> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<ILoopTeleportClientLogicItemBase_Union>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateClientLogicTypeVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<ILoopTeleportClientLogicItemBase_Union>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartClientLogicTypeVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddClientLogic(FlatBufferBuilder builder, VectorOffset clientLogicOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, clientLogicOffset.Value, 0);
	}

	public static VectorOffset CreateClientLogicVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateClientLogicVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateClientLogicVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateClientLogicVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartClientLogicVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<TCsvLoopTeleportData> EndTCsvLoopTeleportData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<TCsvLoopTeleportData>(builder.EndTable());
	}

	public TCsvLoopTeleportDataT UnPack()
	{
		TCsvLoopTeleportDataT tCsvLoopTeleportDataT = new TCsvLoopTeleportDataT();
		UnPackTo(tCsvLoopTeleportDataT);
		return tCsvLoopTeleportDataT;
	}

	public void UnPackTo(TCsvLoopTeleportDataT _o)
	{
		_o.Id = Id;
		_o.Conditions = (Conditions.HasValue ? Conditions.Value.UnPack() : null);
		_o.ClientLogic = new List<ILoopTeleportClientLogicItemBase_UnionUnion>();
		for (int i = 0; i < ClientLogicLength; i++)
		{
			ILoopTeleportClientLogicItemBase_UnionUnion loopTeleportClientLogicItemBase_UnionUnion = new ILoopTeleportClientLogicItemBase_UnionUnion();
			loopTeleportClientLogicItemBase_UnionUnion.Type = ClientLogicType(i);
			switch (ClientLogicType(i))
			{
			case ILoopTeleportClientLogicItemBase_Union.ILoopTeleportClientLogicItemBase:
				loopTeleportClientLogicItemBase_UnionUnion.Value = (this.ClientLogic<ILoopTeleportClientLogicItemBase>(i).HasValue ? this.ClientLogic<ILoopTeleportClientLogicItemBase>(i).Value.UnPack() : null);
				break;
			case ILoopTeleportClientLogicItemBase_Union.ILoopTeleportClientPlayEffectLogic:
				loopTeleportClientLogicItemBase_UnionUnion.Value = (this.ClientLogic<ILoopTeleportClientPlayEffectLogic>(i).HasValue ? this.ClientLogic<ILoopTeleportClientPlayEffectLogic>(i).Value.UnPack() : null);
				break;
			}
			_o.ClientLogic.Add(loopTeleportClientLogicItemBase_UnionUnion);
		}
	}

	public static Offset<TCsvLoopTeleportData> Pack(FlatBufferBuilder builder, TCsvLoopTeleportDataT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IConditionGroup> conditionsOffset = ((_o.Conditions == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.Conditions));
		VectorOffset clientLogic_typeOffset = default;
		if (_o.ClientLogic != null)
		{
			ILoopTeleportClientLogicItemBase_Union[] array = new ILoopTeleportClientLogicItemBase_Union[_o.ClientLogic.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = _o.ClientLogic[i].Type;
			}
			clientLogic_typeOffset = CreateClientLogicTypeVector(builder, array);
		}
		VectorOffset clientLogicOffset = default;
		if (_o.ClientLogic != null)
		{
			int[] array2 = new int[_o.ClientLogic.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = ILoopTeleportClientLogicItemBase_UnionUnion.Pack(builder, _o.ClientLogic[j]);
			}
			clientLogicOffset = CreateClientLogicVector(builder, array2);
		}
		return CreateTCsvLoopTeleportData(builder, _o.Id, conditionsOffset, clientLogic_typeOffset, clientLogicOffset);
	}
}
