using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISwing : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ELeisureInteract Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ELeisureInteract.CustomSkill;
			}
			return (ELeisureInteract)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string SwingDa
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

	public int EntityId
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISwing GetRootAsISwing(ByteBuffer _bb)
	{
		return GetRootAsISwing(_bb, default);
	}

	public static ISwing GetRootAsISwing(ByteBuffer _bb, ISwing obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISwing __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetSwingDaBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetSwingDaArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<ISwing> CreateISwing(FlatBufferBuilder builder, ELeisureInteract Type = ELeisureInteract.CustomSkill, StringOffset SwingDaOffset = default(StringOffset), int EntityId = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddEntityId(builder, EntityId);
		AddSwingDa(builder, SwingDaOffset);
		AddType(builder, Type);
		return EndISwing(builder);
	}

	public static void StartISwing(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ELeisureInteract type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddSwingDa(FlatBufferBuilder builder, StringOffset swingDaOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, swingDaOffset.Value, 0);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(2, entityId, 0);
	}

	public static Offset<ISwing> EndISwing(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISwing>(builder.EndTable());
	}

	public ISwingT UnPack()
	{
		ISwingT swingT = new ISwingT();
		UnPackTo(swingT);
		return swingT;
	}

	public void UnPackTo(ISwingT _o)
	{
		_o.Type = Type;
		_o.SwingDa = SwingDa;
		_o.EntityId = EntityId;
	}

	public static Offset<ISwing> Pack(FlatBufferBuilder builder, ISwingT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset swingDaOffset = ((_o.SwingDa == null) ? default(StringOffset) : builder.CreateString(_o.SwingDa));
		return CreateISwing(builder, _o.Type, swingDaOffset, _o.EntityId);
	}
}
