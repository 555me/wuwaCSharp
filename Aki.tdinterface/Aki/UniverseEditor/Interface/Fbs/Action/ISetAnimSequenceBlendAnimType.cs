using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetAnimSequenceBlendAnimType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EBlendAnimType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EBlendAnimType.StateMachine;
			}
			return (EBlendAnimType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string AnimSequence
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public float ProtectTime
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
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

	public static ISetAnimSequenceBlendAnimType GetRootAsISetAnimSequenceBlendAnimType(ByteBuffer _bb)
	{
		return GetRootAsISetAnimSequenceBlendAnimType(_bb, default);
	}

	public static ISetAnimSequenceBlendAnimType GetRootAsISetAnimSequenceBlendAnimType(ByteBuffer _bb, ISetAnimSequenceBlendAnimType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetAnimSequenceBlendAnimType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetAnimSequenceBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetAnimSequenceArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<ISetAnimSequenceBlendAnimType> CreateISetAnimSequenceBlendAnimType(FlatBufferBuilder builder, EBlendAnimType Type = EBlendAnimType.StateMachine, StringOffset AnimSequenceOffset = default(StringOffset), float ProtectTime = 0f, byte NullMask = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddProtectTime(builder, ProtectTime);
		AddAnimSequence(builder, AnimSequenceOffset);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndISetAnimSequenceBlendAnimType(builder);
	}

	public static void StartISetAnimSequenceBlendAnimType(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EBlendAnimType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddAnimSequence(FlatBufferBuilder builder, StringOffset animSequenceOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, animSequenceOffset.Value, 0);
	}

	public static void AddProtectTime(FlatBufferBuilder builder, float protectTime)
	{
		builder.AddFloat(2, protectTime, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<ISetAnimSequenceBlendAnimType> EndISetAnimSequenceBlendAnimType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISetAnimSequenceBlendAnimType>(builder.EndTable());
	}

	public ISetAnimSequenceBlendAnimTypeT UnPack()
	{
		ISetAnimSequenceBlendAnimTypeT setAnimSequenceBlendAnimTypeT = new ISetAnimSequenceBlendAnimTypeT();
		UnPackTo(setAnimSequenceBlendAnimTypeT);
		return setAnimSequenceBlendAnimTypeT;
	}

	public void UnPackTo(ISetAnimSequenceBlendAnimTypeT _o)
	{
		_o.Type = Type;
		_o.AnimSequence = AnimSequence;
		_o.ProtectTime = ProtectTime;
		_o.NullMask = NullMask;
	}

	public static Offset<ISetAnimSequenceBlendAnimType> Pack(FlatBufferBuilder builder, ISetAnimSequenceBlendAnimTypeT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset animSequenceOffset = ((_o.AnimSequence == null) ? default(StringOffset) : builder.CreateString(_o.AnimSequence));
		return CreateISetAnimSequenceBlendAnimType(builder, _o.Type, animSequenceOffset, _o.ProtectTime, _o.NullMask);
	}
}
