using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IQuestStatistics : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int StatisticsConfigTypeLength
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

	public int StatisticsConfigLength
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

	public int CalculationOnTriggeringStatisticsLength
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(10);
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

	public static IQuestStatistics GetRootAsIQuestStatistics(ByteBuffer _bb)
	{
		return GetRootAsIQuestStatistics(_bb, default);
	}

	public static IQuestStatistics GetRootAsIQuestStatistics(ByteBuffer _bb, IQuestStatistics obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IQuestStatistics __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TQuestStatistics StatisticsConfigType(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return TQuestStatistics.NONE;
		}
		return (TQuestStatistics)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<TQuestStatistics> GetStatisticsConfigTypeBytes()
	{
		return __p.__vector_as_span<TQuestStatistics>(4, 1);
	}

	public TQuestStatistics[] GetStatisticsConfigTypeArray()
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		TQuestStatistics[] array = new TQuestStatistics[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (TQuestStatistics)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public TTable? StatisticsConfig<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public ICommonCalculateVar? CalculationOnTriggeringStatistics(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(ICommonCalculateVar).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IQuestStatistics> CreateIQuestStatistics(FlatBufferBuilder builder, VectorOffset StatisticsConfig_typeOffset = default(VectorOffset), VectorOffset StatisticsConfigOffset = default(VectorOffset), VectorOffset CalculationOnTriggeringStatisticsOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddCalculationOnTriggeringStatistics(builder, CalculationOnTriggeringStatisticsOffset);
		AddStatisticsConfig(builder, StatisticsConfigOffset);
		AddStatisticsConfigType(builder, StatisticsConfig_typeOffset);
		AddNullMask(builder, NullMask);
		return EndIQuestStatistics(builder);
	}

	public static void StartIQuestStatistics(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddStatisticsConfigType(FlatBufferBuilder builder, VectorOffset statisticsConfigTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, statisticsConfigTypeOffset.Value, 0);
	}

	public static VectorOffset CreateStatisticsConfigTypeVector(FlatBufferBuilder builder, TQuestStatistics[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateStatisticsConfigTypeVectorBlock(FlatBufferBuilder builder, TQuestStatistics[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<TQuestStatistics>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateStatisticsConfigTypeVectorBlock(FlatBufferBuilder builder, ArraySegment<TQuestStatistics> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<TQuestStatistics>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateStatisticsConfigTypeVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<TQuestStatistics>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartStatisticsConfigTypeVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddStatisticsConfig(FlatBufferBuilder builder, VectorOffset statisticsConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, statisticsConfigOffset.Value, 0);
	}

	public static VectorOffset CreateStatisticsConfigVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateStatisticsConfigVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateStatisticsConfigVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateStatisticsConfigVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartStatisticsConfigVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddCalculationOnTriggeringStatistics(FlatBufferBuilder builder, VectorOffset calculationOnTriggeringStatisticsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, calculationOnTriggeringStatisticsOffset.Value, 0);
	}

	public static VectorOffset CreateCalculationOnTriggeringStatisticsVector(FlatBufferBuilder builder, Offset<ICommonCalculateVar>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateCalculationOnTriggeringStatisticsVectorBlock(FlatBufferBuilder builder, Offset<ICommonCalculateVar>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<ICommonCalculateVar>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateCalculationOnTriggeringStatisticsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ICommonCalculateVar>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<ICommonCalculateVar>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateCalculationOnTriggeringStatisticsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<ICommonCalculateVar>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartCalculationOnTriggeringStatisticsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IQuestStatistics> EndIQuestStatistics(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IQuestStatistics>(builder.EndTable());
	}

	public IQuestStatisticsT UnPack()
	{
		IQuestStatisticsT questStatisticsT = new IQuestStatisticsT();
		UnPackTo(questStatisticsT);
		return questStatisticsT;
	}

	public void UnPackTo(IQuestStatisticsT _o)
	{
		_o.StatisticsConfig = new List<TQuestStatisticsUnion>();
		for (int i = 0; i < StatisticsConfigLength; i++)
		{
			TQuestStatisticsUnion tQuestStatisticsUnion = new TQuestStatisticsUnion();
			tQuestStatisticsUnion.Type = StatisticsConfigType(i);
			switch (StatisticsConfigType(i))
			{
			case TQuestStatistics.IQuestMechaTrackScore:
				tQuestStatisticsUnion.Value = (this.StatisticsConfig<IQuestMechaTrackScore>(i).HasValue ? this.StatisticsConfig<IQuestMechaTrackScore>(i).Value.UnPack() : null);
				break;
			case TQuestStatistics.IQuestMonsterHealthScore:
				tQuestStatisticsUnion.Value = (this.StatisticsConfig<IQuestMonsterHealthScore>(i).HasValue ? this.StatisticsConfig<IQuestMonsterHealthScore>(i).Value.UnPack() : null);
				break;
			case TQuestStatistics.IQuestMonsterPoint:
				tQuestStatisticsUnion.Value = (this.StatisticsConfig<IQuestMonsterPoint>(i).HasValue ? this.StatisticsConfig<IQuestMonsterPoint>(i).Value.UnPack() : null);
				break;
			case TQuestStatistics.IQuestMonsterRemainingHealth:
				tQuestStatisticsUnion.Value = (this.StatisticsConfig<IQuestMonsterRemainingHealth>(i).HasValue ? this.StatisticsConfig<IQuestMonsterRemainingHealth>(i).Value.UnPack() : null);
				break;
			case TQuestStatistics.IQuestPlayerHitStatistics:
				tQuestStatisticsUnion.Value = (this.StatisticsConfig<IQuestPlayerHitStatistics>(i).HasValue ? this.StatisticsConfig<IQuestPlayerHitStatistics>(i).Value.UnPack() : null);
				break;
			case TQuestStatistics.IQuestStaticTimer:
				tQuestStatisticsUnion.Value = (this.StatisticsConfig<IQuestStaticTimer>(i).HasValue ? this.StatisticsConfig<IQuestStaticTimer>(i).Value.UnPack() : null);
				break;
			case TQuestStatistics.IQuestStatisticsCollect:
				tQuestStatisticsUnion.Value = (this.StatisticsConfig<IQuestStatisticsCollect>(i).HasValue ? this.StatisticsConfig<IQuestStatisticsCollect>(i).Value.UnPack() : null);
				break;
			case TQuestStatistics.IQuestStatisticsPlayerTriggerMotion:
				tQuestStatisticsUnion.Value = (this.StatisticsConfig<IQuestStatisticsPlayerTriggerMotion>(i).HasValue ? this.StatisticsConfig<IQuestStatisticsPlayerTriggerMotion>(i).Value.UnPack() : null);
				break;
			case TQuestStatistics.IQuestStatisticsUseSkill:
				tQuestStatisticsUnion.Value = (this.StatisticsConfig<IQuestStatisticsUseSkill>(i).HasValue ? this.StatisticsConfig<IQuestStatisticsUseSkill>(i).Value.UnPack() : null);
				break;
			case TQuestStatistics.IQuestStatisticsUseSkillNew:
				tQuestStatisticsUnion.Value = (this.StatisticsConfig<IQuestStatisticsUseSkillNew>(i).HasValue ? this.StatisticsConfig<IQuestStatisticsUseSkillNew>(i).Value.UnPack() : null);
				break;
			}
			_o.StatisticsConfig.Add(tQuestStatisticsUnion);
		}
		_o.CalculationOnTriggeringStatistics = new List<ICommonCalculateVarT>();
		for (int j = 0; j < CalculationOnTriggeringStatisticsLength; j++)
		{
			_o.CalculationOnTriggeringStatistics.Add(CalculationOnTriggeringStatistics(j).HasValue ? CalculationOnTriggeringStatistics(j).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IQuestStatistics> Pack(FlatBufferBuilder builder, IQuestStatisticsT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset statisticsConfig_typeOffset = default;
		if (_o.StatisticsConfig != null)
		{
			TQuestStatistics[] array = new TQuestStatistics[_o.StatisticsConfig.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = _o.StatisticsConfig[i].Type;
			}
			statisticsConfig_typeOffset = CreateStatisticsConfigTypeVector(builder, array);
		}
		VectorOffset statisticsConfigOffset = default;
		if (_o.StatisticsConfig != null)
		{
			int[] array2 = new int[_o.StatisticsConfig.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = TQuestStatisticsUnion.Pack(builder, _o.StatisticsConfig[j]);
			}
			statisticsConfigOffset = CreateStatisticsConfigVector(builder, array2);
		}
		VectorOffset calculationOnTriggeringStatisticsOffset = default;
		if (_o.CalculationOnTriggeringStatistics != null)
		{
			Offset<ICommonCalculateVar>[] array3 = new Offset<ICommonCalculateVar>[_o.CalculationOnTriggeringStatistics.Count];
			for (int k = 0; k < array3.Length; k++)
			{
				array3[k] = ICommonCalculateVar.Pack(builder, _o.CalculationOnTriggeringStatistics[k]);
			}
			calculationOnTriggeringStatisticsOffset = CreateCalculationOnTriggeringStatisticsVector(builder, array3);
		}
		return CreateIQuestStatistics(builder, statisticsConfig_typeOffset, statisticsConfigOffset, calculationOnTriggeringStatisticsOffset, _o.NullMask);
	}
}
