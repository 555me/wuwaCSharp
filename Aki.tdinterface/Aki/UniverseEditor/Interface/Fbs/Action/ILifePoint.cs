using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ILifePoint : IFlatbufferObject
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

	public ILifePointColorBoard? ColorBoard
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(ILifePointColorBoard).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int StepLimit
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string TidDesc
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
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

	public bool CloseUiAfterCompletion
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

	public static ILifePoint GetRootAsILifePoint(ByteBuffer _bb)
	{
		return GetRootAsILifePoint(_bb, default);
	}

	public static ILifePoint GetRootAsILifePoint(ByteBuffer _bb, ILifePoint obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILifePoint __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTidDescBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetTidDescArray()
	{
		return __p.__vector_as_array<byte>(10);
	}

	public ILifePointMaxStepRewardRuleItem? MaxStepRewardRule(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(ILifePointMaxStepRewardRuleItem).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<ILifePoint> CreateILifePoint(FlatBufferBuilder builder, ESimpleGameplayType Type = ESimpleGameplayType.Cipher, Offset<ILifePointColorBoard> ColorBoardOffset = default(Offset<ILifePointColorBoard>), int StepLimit = 0, StringOffset TidDescOffset = default(StringOffset), VectorOffset MaxStepRewardRuleOffset = default(VectorOffset), bool CloseUiAfterCompletion = false, byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddMaxStepRewardRule(builder, MaxStepRewardRuleOffset);
		AddTidDesc(builder, TidDescOffset);
		AddStepLimit(builder, StepLimit);
		AddColorBoard(builder, ColorBoardOffset);
		AddNullMask(builder, NullMask);
		AddCloseUiAfterCompletion(builder, CloseUiAfterCompletion);
		AddType(builder, Type);
		return EndILifePoint(builder);
	}

	public static void StartILifePoint(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
	}

	public static void AddType(FlatBufferBuilder builder, ESimpleGameplayType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddColorBoard(FlatBufferBuilder builder, Offset<ILifePointColorBoard> colorBoardOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, colorBoardOffset.Value, 0);
	}

	public static void AddStepLimit(FlatBufferBuilder builder, int stepLimit)
	{
		builder.AddInt(2, stepLimit, 0);
	}

	public static void AddTidDesc(FlatBufferBuilder builder, StringOffset tidDescOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, tidDescOffset.Value, 0);
	}

	public static void AddMaxStepRewardRule(FlatBufferBuilder builder, VectorOffset maxStepRewardRuleOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, maxStepRewardRuleOffset.Value, 0);
	}

	public static VectorOffset CreateMaxStepRewardRuleVector(FlatBufferBuilder builder, Offset<ILifePointMaxStepRewardRuleItem>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateMaxStepRewardRuleVectorBlock(FlatBufferBuilder builder, Offset<ILifePointMaxStepRewardRuleItem>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<ILifePointMaxStepRewardRuleItem>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMaxStepRewardRuleVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ILifePointMaxStepRewardRuleItem>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<ILifePointMaxStepRewardRuleItem>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMaxStepRewardRuleVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<ILifePointMaxStepRewardRuleItem>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartMaxStepRewardRuleVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddCloseUiAfterCompletion(FlatBufferBuilder builder, bool closeUiAfterCompletion)
	{
		builder.AddBool(5, closeUiAfterCompletion, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(6, nullMask, (byte)0);
	}

	public static Offset<ILifePoint> EndILifePoint(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILifePoint>(builder.EndTable());
	}

	public ILifePointT UnPack()
	{
		ILifePointT lifePointT = new ILifePointT();
		UnPackTo(lifePointT);
		return lifePointT;
	}

	public void UnPackTo(ILifePointT _o)
	{
		_o.Type = Type;
		_o.ColorBoard = (ColorBoard.HasValue ? ColorBoard.Value.UnPack() : null);
		_o.StepLimit = StepLimit;
		_o.TidDesc = TidDesc;
		_o.MaxStepRewardRule = new List<ILifePointMaxStepRewardRuleItemT>();
		for (int i = 0; i < MaxStepRewardRuleLength; i++)
		{
			_o.MaxStepRewardRule.Add(MaxStepRewardRule(i).HasValue ? MaxStepRewardRule(i).Value.UnPack() : null);
		}
		_o.CloseUiAfterCompletion = CloseUiAfterCompletion;
		_o.NullMask = NullMask;
	}

	public static Offset<ILifePoint> Pack(FlatBufferBuilder builder, ILifePointT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<ILifePointColorBoard> colorBoardOffset = ((_o.ColorBoard == null) ? default(Offset<ILifePointColorBoard>) : ILifePointColorBoard.Pack(builder, _o.ColorBoard));
		StringOffset tidDescOffset = ((_o.TidDesc == null) ? default(StringOffset) : builder.CreateString(_o.TidDesc));
		VectorOffset maxStepRewardRuleOffset = default;
		if (_o.MaxStepRewardRule != null)
		{
			Offset<ILifePointMaxStepRewardRuleItem>[] array = new Offset<ILifePointMaxStepRewardRuleItem>[_o.MaxStepRewardRule.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = ILifePointMaxStepRewardRuleItem.Pack(builder, _o.MaxStepRewardRule[i]);
			}
			maxStepRewardRuleOffset = CreateMaxStepRewardRuleVector(builder, array);
		}
		return CreateILifePoint(builder, _o.Type, colorBoardOffset, _o.StepLimit, tidDescOffset, maxStepRewardRuleOffset, _o.CloseUiAfterCompletion, _o.NullMask);
	}
}
