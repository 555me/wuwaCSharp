using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITraceTracing : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESimpleGameplayType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESimpleGameplayType.Cipher;
			}
			return (ESimpleGameplayType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ETraceTracingImageType ImageResourceType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return ETraceTracingImageType.None;
			}
			return (ETraceTracingImageType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ITraceTracingGridBoard? BoardConfig
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(ITraceTracingGridBoard).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int StepLimit
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int MaxStepRewardRuleLength
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public bool RemainUiAfterCompletion
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(16);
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

	public static ITraceTracing GetRootAsITraceTracing(ByteBuffer _bb)
	{
		return GetRootAsITraceTracing(_bb, default);
	}

	public static ITraceTracing GetRootAsITraceTracing(ByteBuffer _bb, ITraceTracing obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITraceTracing __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public ITraceTracingMaxStepRewardRuleItem? MaxStepRewardRule(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(ITraceTracingMaxStepRewardRuleItem).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<ITraceTracing> CreateITraceTracing(FlatBufferBuilder builder, ESimpleGameplayType Type = ESimpleGameplayType.Cipher, ETraceTracingImageType ImageResourceType = ETraceTracingImageType.None, Offset<ITraceTracingGridBoard> BoardConfigOffset = default(Offset<ITraceTracingGridBoard>), int StepLimit = 0, VectorOffset MaxStepRewardRuleOffset = default(VectorOffset), bool RemainUiAfterCompletion = false, byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddMaxStepRewardRule(builder, MaxStepRewardRuleOffset);
		AddStepLimit(builder, StepLimit);
		AddBoardConfig(builder, BoardConfigOffset);
		AddNullMask(builder, NullMask);
		AddRemainUiAfterCompletion(builder, RemainUiAfterCompletion);
		AddImageResourceType(builder, ImageResourceType);
		AddType(builder, Type);
		return EndITraceTracing(builder);
	}

	public static void StartITraceTracing(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
	}

	public static void AddType(FlatBufferBuilder builder, ESimpleGameplayType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddImageResourceType(FlatBufferBuilder builder, ETraceTracingImageType imageResourceType)
	{
		builder.AddByte(1, (byte)imageResourceType, (byte)0);
	}

	public static void AddBoardConfig(FlatBufferBuilder builder, Offset<ITraceTracingGridBoard> boardConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, boardConfigOffset.Value, 0);
	}

	public static void AddStepLimit(FlatBufferBuilder builder, int stepLimit)
	{
		builder.AddInt(3, stepLimit, 0);
	}

	public static void AddMaxStepRewardRule(FlatBufferBuilder builder, VectorOffset maxStepRewardRuleOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, maxStepRewardRuleOffset.Value, 0);
	}

	public static VectorOffset CreateMaxStepRewardRuleVector(FlatBufferBuilder builder, Offset<ITraceTracingMaxStepRewardRuleItem>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateMaxStepRewardRuleVectorBlock(FlatBufferBuilder builder, Offset<ITraceTracingMaxStepRewardRuleItem>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<ITraceTracingMaxStepRewardRuleItem>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMaxStepRewardRuleVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ITraceTracingMaxStepRewardRuleItem>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<ITraceTracingMaxStepRewardRuleItem>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMaxStepRewardRuleVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<ITraceTracingMaxStepRewardRuleItem>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartMaxStepRewardRuleVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddRemainUiAfterCompletion(FlatBufferBuilder builder, bool remainUiAfterCompletion)
	{
		builder.AddBool(5, remainUiAfterCompletion, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(6, nullMask, (byte)0);
	}

	public static Offset<ITraceTracing> EndITraceTracing(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITraceTracing>(builder.EndTable());
	}

	public ITraceTracingT UnPack()
	{
		ITraceTracingT traceTracingT = new ITraceTracingT();
		UnPackTo(traceTracingT);
		return traceTracingT;
	}

	public void UnPackTo(ITraceTracingT _o)
	{
		_o.Type = Type;
		_o.ImageResourceType = ImageResourceType;
		_o.BoardConfig = (BoardConfig.HasValue ? BoardConfig.Value.UnPack() : null);
		_o.StepLimit = StepLimit;
		_o.MaxStepRewardRule = new List<ITraceTracingMaxStepRewardRuleItemT>();
		for (int i = 0; i < MaxStepRewardRuleLength; i++)
		{
			_o.MaxStepRewardRule.Add(MaxStepRewardRule(i).HasValue ? MaxStepRewardRule(i).Value.UnPack() : null);
		}
		_o.RemainUiAfterCompletion = RemainUiAfterCompletion;
		_o.NullMask = NullMask;
	}

	public static Offset<ITraceTracing> Pack(FlatBufferBuilder builder, ITraceTracingT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<ITraceTracingGridBoard> boardConfigOffset = ((_o.BoardConfig == null) ? default(Offset<ITraceTracingGridBoard>) : ITraceTracingGridBoard.Pack(builder, _o.BoardConfig));
		VectorOffset maxStepRewardRuleOffset = default;
		if (_o.MaxStepRewardRule != null)
		{
			Offset<ITraceTracingMaxStepRewardRuleItem>[] array = new Offset<ITraceTracingMaxStepRewardRuleItem>[_o.MaxStepRewardRule.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = ITraceTracingMaxStepRewardRuleItem.Pack(builder, _o.MaxStepRewardRule[i]);
			}
			maxStepRewardRuleOffset = CreateMaxStepRewardRuleVector(builder, array);
		}
		return CreateITraceTracing(builder, _o.Type, _o.ImageResourceType, boardConfigOffset, _o.StepLimit, maxStepRewardRuleOffset, _o.RemainUiAfterCompletion, _o.NullMask);
	}
}
