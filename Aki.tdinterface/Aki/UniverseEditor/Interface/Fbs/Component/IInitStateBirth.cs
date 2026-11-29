using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IInitStateBirth : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EInitStateType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EInitStateType.Birth;
			}
			return (EInitStateType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string BirthTag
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IInitStateBirth GetRootAsIInitStateBirth(ByteBuffer _bb)
	{
		return GetRootAsIInitStateBirth(_bb, default);
	}

	public static IInitStateBirth GetRootAsIInitStateBirth(ByteBuffer _bb, IInitStateBirth obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IInitStateBirth __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetBirthTagBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetBirthTagArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IInitStateBirth> CreateIInitStateBirth(FlatBufferBuilder builder, EInitStateType Type = EInitStateType.Birth, StringOffset BirthTagOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddBirthTag(builder, BirthTagOffset);
		AddType(builder, Type);
		return EndIInitStateBirth(builder);
	}

	public static void StartIInitStateBirth(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EInitStateType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddBirthTag(FlatBufferBuilder builder, StringOffset birthTagOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, birthTagOffset.Value, 0);
	}

	public static Offset<IInitStateBirth> EndIInitStateBirth(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IInitStateBirth>(builder.EndTable());
	}

	public IInitStateBirthT UnPack()
	{
		IInitStateBirthT initStateBirthT = new IInitStateBirthT();
		UnPackTo(initStateBirthT);
		return initStateBirthT;
	}

	public void UnPackTo(IInitStateBirthT _o)
	{
		_o.Type = Type;
		_o.BirthTag = BirthTag;
	}

	public static Offset<IInitStateBirth> Pack(FlatBufferBuilder builder, IInitStateBirthT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset birthTagOffset = ((_o.BirthTag == null) ? default(StringOffset) : builder.CreateString(_o.BirthTag));
		return CreateIInitStateBirth(builder, _o.Type, birthTagOffset);
	}
}
