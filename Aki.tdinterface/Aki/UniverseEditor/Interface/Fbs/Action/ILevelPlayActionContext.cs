using System;
using Aki.UniverseEditor.Interface.Fbs.Common;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ILevelPlayActionContext : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public EDecisionBtType DecisionBtType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EDecisionBtType.Bvb;
			}
			return (EDecisionBtType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(8);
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

	public static ILevelPlayActionContext GetRootAsILevelPlayActionContext(ByteBuffer _bb)
	{
		return GetRootAsILevelPlayActionContext(_bb, default);
	}

	public static ILevelPlayActionContext GetRootAsILevelPlayActionContext(ByteBuffer _bb, ILevelPlayActionContext obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILevelPlayActionContext __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTypeBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetTypeArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public static Offset<ILevelPlayActionContext> CreateILevelPlayActionContext(FlatBufferBuilder builder, StringOffset TypeOffset = default(StringOffset), EDecisionBtType DecisionBtType = EDecisionBtType.Bvb, byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddType(builder, TypeOffset);
		AddNullMask(builder, NullMask);
		AddDecisionBtType(builder, DecisionBtType);
		return EndILevelPlayActionContext(builder);
	}

	public static void StartILevelPlayActionContext(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, StringOffset typeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, typeOffset.Value, 0);
	}

	public static void AddDecisionBtType(FlatBufferBuilder builder, EDecisionBtType decisionBtType)
	{
		builder.AddByte(1, (byte)decisionBtType, (byte)0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<ILevelPlayActionContext> EndILevelPlayActionContext(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILevelPlayActionContext>(builder.EndTable());
	}

	public ILevelPlayActionContextT UnPack()
	{
		ILevelPlayActionContextT levelPlayActionContextT = new ILevelPlayActionContextT();
		UnPackTo(levelPlayActionContextT);
		return levelPlayActionContextT;
	}

	public void UnPackTo(ILevelPlayActionContextT _o)
	{
		_o.Type = Type;
		_o.DecisionBtType = DecisionBtType;
		_o.NullMask = NullMask;
	}

	public static Offset<ILevelPlayActionContext> Pack(FlatBufferBuilder builder, ILevelPlayActionContextT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset typeOffset = ((_o.Type == null) ? default(StringOffset) : builder.CreateString(_o.Type));
		return CreateILevelPlayActionContext(builder, typeOffset, _o.DecisionBtType, _o.NullMask);
	}
}
