using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct IOtherVarRef : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EVar Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EVar.Boolean;
			}
			return (EVar)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EVarRefSource Source
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EVarRefSource.Constant;
			}
			return (EVarRefSource)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ERefType RefType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return ERefType.Entity;
			}
			return (ERefType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int RefId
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

	public string Name
	{
		get
		{
			int num = __p.__offset(12);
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

	public static IOtherVarRef GetRootAsIOtherVarRef(ByteBuffer _bb)
	{
		return GetRootAsIOtherVarRef(_bb, default);
	}

	public static IOtherVarRef GetRootAsIOtherVarRef(ByteBuffer _bb, IOtherVarRef obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IOtherVarRef __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(12);
	}

	public static Offset<IOtherVarRef> CreateIOtherVarRef(FlatBufferBuilder builder, EVar Type = EVar.Boolean, EVarRefSource Source = EVarRefSource.Constant, ERefType RefType = ERefType.Entity, int RefId = 0, StringOffset NameOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddName(builder, NameOffset);
		AddRefId(builder, RefId);
		AddRefType(builder, RefType);
		AddSource(builder, Source);
		AddType(builder, Type);
		return EndIOtherVarRef(builder);
	}

	public static void StartIOtherVarRef(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, EVar type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddSource(FlatBufferBuilder builder, EVarRefSource source)
	{
		builder.AddByte(1, (byte)source, (byte)0);
	}

	public static void AddRefType(FlatBufferBuilder builder, ERefType refType)
	{
		builder.AddByte(2, (byte)refType, (byte)0);
	}

	public static void AddRefId(FlatBufferBuilder builder, int refId)
	{
		builder.AddInt(3, refId, 0);
	}

	public static void AddName(FlatBufferBuilder builder, StringOffset nameOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, nameOffset.Value, 0);
	}

	public static Offset<IOtherVarRef> EndIOtherVarRef(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IOtherVarRef>(builder.EndTable());
	}

	public IOtherVarRefT UnPack()
	{
		IOtherVarRefT otherVarRefT = new IOtherVarRefT();
		UnPackTo(otherVarRefT);
		return otherVarRefT;
	}

	public void UnPackTo(IOtherVarRefT _o)
	{
		_o.Type = Type;
		_o.Source = Source;
		_o.RefType = RefType;
		_o.RefId = RefId;
		_o.Name = Name;
	}

	public static Offset<IOtherVarRef> Pack(FlatBufferBuilder builder, IOtherVarRefT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset nameOffset = ((_o.Name == null) ? default(StringOffset) : builder.CreateString(_o.Name));
		return CreateIOtherVarRef(builder, _o.Type, _o.Source, _o.RefType, _o.RefId, nameOffset);
	}
}
