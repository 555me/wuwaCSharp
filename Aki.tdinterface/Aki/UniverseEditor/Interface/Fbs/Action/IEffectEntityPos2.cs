using System;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IEffectEntityPos2 : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPos2 Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPos2.Player;
			}
			return (EPos2)__p.bb.Get(num + __p.bb_pos);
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

	public IVectorInfo? Offset
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public string AttachSocket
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IEffectEntityPos2 GetRootAsIEffectEntityPos2(ByteBuffer _bb)
	{
		return GetRootAsIEffectEntityPos2(_bb, default);
	}

	public static IEffectEntityPos2 GetRootAsIEffectEntityPos2(ByteBuffer _bb, IEffectEntityPos2 obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEffectEntityPos2 __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetAttachSocketBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetAttachSocketArray()
	{
		return __p.__vector_as_array<byte>(10);
	}

	public static Offset<IEffectEntityPos2> CreateIEffectEntityPos2(FlatBufferBuilder builder, EPos2 Type = EPos2.Player, int EntityId = 0, Offset<IVectorInfo> OffsetOffset = default(Offset<IVectorInfo>), StringOffset AttachSocketOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddAttachSocket(builder, AttachSocketOffset);
		AddOffset(builder, OffsetOffset);
		AddEntityId(builder, EntityId);
		AddType(builder, Type);
		return EndIEffectEntityPos2(builder);
	}

	public static void StartIEffectEntityPos2(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EPos2 type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(1, entityId, 0);
	}

	public static void AddOffset(FlatBufferBuilder builder, Offset<IVectorInfo> offsetOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, offsetOffset.Value, 0);
	}

	public static void AddAttachSocket(FlatBufferBuilder builder, StringOffset attachSocketOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, attachSocketOffset.Value, 0);
	}

	public static Offset<IEffectEntityPos2> EndIEffectEntityPos2(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEffectEntityPos2>(builder.EndTable());
	}

	public IEffectEntityPos2T UnPack()
	{
		IEffectEntityPos2T effectEntityPos2T = new IEffectEntityPos2T();
		UnPackTo(effectEntityPos2T);
		return effectEntityPos2T;
	}

	public void UnPackTo(IEffectEntityPos2T _o)
	{
		_o.Type = Type;
		_o.EntityId = EntityId;
		_o.Offset = (Offset.HasValue ? Offset.Value.UnPack() : null);
		_o.AttachSocket = AttachSocket;
	}

	public static Offset<IEffectEntityPos2> Pack(FlatBufferBuilder builder, IEffectEntityPos2T _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVectorInfo> offsetOffset = ((_o.Offset == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Offset));
		StringOffset attachSocketOffset = ((_o.AttachSocket == null) ? default(StringOffset) : builder.CreateString(_o.AttachSocket));
		return CreateIEffectEntityPos2(builder, _o.Type, _o.EntityId, offsetOffset, attachSocketOffset);
	}
}
