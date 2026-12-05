using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IRandomNpcRule : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ERefreshRule Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ERefreshRule.CD;
			}
			return (ERefreshRule)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int DateTimeListLength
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

	public IProbabilityRefreshGroup? ProbabilityRefreshGroup
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IProbabilityRefreshGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IRandomNpcRule GetRootAsIRandomNpcRule(ByteBuffer _bb)
	{
		return GetRootAsIRandomNpcRule(_bb, default);
	}

	public static IRandomNpcRule GetRootAsIRandomNpcRule(ByteBuffer _bb, IRandomNpcRule obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRandomNpcRule __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IFixedDateTime? DateTimeList(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IFixedDateTime).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IRandomNpcRule> CreateIRandomNpcRule(FlatBufferBuilder builder, ERefreshRule Type = ERefreshRule.CD, VectorOffset DateTimeListOffset = default(VectorOffset), Offset<IProbabilityRefreshGroup> ProbabilityRefreshGroupOffset = default(Offset<IProbabilityRefreshGroup>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddProbabilityRefreshGroup(builder, ProbabilityRefreshGroupOffset);
		AddDateTimeList(builder, DateTimeListOffset);
		AddType(builder, Type);
		return EndIRandomNpcRule(builder);
	}

	public static void StartIRandomNpcRule(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ERefreshRule type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddDateTimeList(FlatBufferBuilder builder, VectorOffset dateTimeListOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, dateTimeListOffset.Value, 0);
	}

	public static VectorOffset CreateDateTimeListVector(FlatBufferBuilder builder, Offset<IFixedDateTime>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateDateTimeListVectorBlock(FlatBufferBuilder builder, Offset<IFixedDateTime>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IFixedDateTime>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateDateTimeListVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IFixedDateTime>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IFixedDateTime>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateDateTimeListVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IFixedDateTime>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartDateTimeListVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddProbabilityRefreshGroup(FlatBufferBuilder builder, Offset<IProbabilityRefreshGroup> probabilityRefreshGroupOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, probabilityRefreshGroupOffset.Value, 0);
	}

	public static Offset<IRandomNpcRule> EndIRandomNpcRule(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRandomNpcRule>(builder.EndTable());
	}

	public IRandomNpcRuleT UnPack()
	{
		IRandomNpcRuleT randomNpcRuleT = new IRandomNpcRuleT();
		UnPackTo(randomNpcRuleT);
		return randomNpcRuleT;
	}

	public void UnPackTo(IRandomNpcRuleT _o)
	{
		_o.Type = Type;
		_o.DateTimeList = new List<IFixedDateTimeT>();
		for (int i = 0; i < DateTimeListLength; i++)
		{
			_o.DateTimeList.Add(DateTimeList(i).HasValue ? DateTimeList(i).Value.UnPack() : null);
		}
		_o.ProbabilityRefreshGroup = (ProbabilityRefreshGroup.HasValue ? ProbabilityRefreshGroup.Value.UnPack() : null);
	}

	public static Offset<IRandomNpcRule> Pack(FlatBufferBuilder builder, IRandomNpcRuleT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset dateTimeListOffset = default;
		if (_o.DateTimeList != null)
		{
			Offset<IFixedDateTime>[] array = new Offset<IFixedDateTime>[_o.DateTimeList.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IFixedDateTime.Pack(builder, _o.DateTimeList[i]);
			}
			dateTimeListOffset = CreateDateTimeListVector(builder, array);
		}
		Offset<IProbabilityRefreshGroup> probabilityRefreshGroupOffset = ((_o.ProbabilityRefreshGroup == null) ? default(Offset<IProbabilityRefreshGroup>) : IProbabilityRefreshGroup.Pack(builder, _o.ProbabilityRefreshGroup));
		return CreateIRandomNpcRule(builder, _o.Type, dateTimeListOffset, probabilityRefreshGroupOffset);
	}
}
