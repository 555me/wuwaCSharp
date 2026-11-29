using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ITetrisPlayModeMainLine : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETetrisPlayMode Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETetrisPlayMode.Normal;
			}
			return (ETetrisPlayMode)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int EntityId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string EntityState
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int FieldHeight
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(12);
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

	public static ITetrisPlayModeMainLine GetRootAsITetrisPlayModeMainLine(ByteBuffer _bb)
	{
		return GetRootAsITetrisPlayModeMainLine(_bb, default);
	}

	public static ITetrisPlayModeMainLine GetRootAsITetrisPlayModeMainLine(ByteBuffer _bb, ITetrisPlayModeMainLine obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITetrisPlayModeMainLine __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetEntityStateBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetEntityStateArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public static Offset<ITetrisPlayModeMainLine> CreateITetrisPlayModeMainLine(FlatBufferBuilder builder, ETetrisPlayMode Type = ETetrisPlayMode.Normal, int EntityId = 0, StringOffset EntityStateOffset = default(StringOffset), int FieldHeight = 0, byte NullMask = 0)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddFieldHeight(builder, FieldHeight);
		AddEntityState(builder, EntityStateOffset);
		AddEntityId(builder, EntityId);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndITetrisPlayModeMainLine(builder);
	}

	public static void StartITetrisPlayModeMainLine(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, ETetrisPlayMode type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(1, entityId, 0);
	}

	public static void AddEntityState(FlatBufferBuilder builder, StringOffset entityStateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, entityStateOffset.Value, 0);
	}

	public static void AddFieldHeight(FlatBufferBuilder builder, int fieldHeight)
	{
		builder.AddInt(3, fieldHeight, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<ITetrisPlayModeMainLine> EndITetrisPlayModeMainLine(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITetrisPlayModeMainLine>(builder.EndTable());
	}

	public ITetrisPlayModeMainLineT UnPack()
	{
		ITetrisPlayModeMainLineT tetrisPlayModeMainLineT = new ITetrisPlayModeMainLineT();
		UnPackTo(tetrisPlayModeMainLineT);
		return tetrisPlayModeMainLineT;
	}

	public void UnPackTo(ITetrisPlayModeMainLineT _o)
	{
		_o.Type = Type;
		_o.EntityId = EntityId;
		_o.EntityState = EntityState;
		_o.FieldHeight = FieldHeight;
		_o.NullMask = NullMask;
	}

	public static Offset<ITetrisPlayModeMainLine> Pack(FlatBufferBuilder builder, ITetrisPlayModeMainLineT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset entityStateOffset = ((_o.EntityState == null) ? default(StringOffset) : builder.CreateString(_o.EntityState));
		return CreateITetrisPlayModeMainLine(builder, _o.Type, _o.EntityId, entityStateOffset, _o.FieldHeight, _o.NullMask);
	}
}
