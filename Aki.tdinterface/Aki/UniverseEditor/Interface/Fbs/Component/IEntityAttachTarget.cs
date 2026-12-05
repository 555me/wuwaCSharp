using System;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IEntityAttachTarget : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EAttachType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EAttachType.Actor;
			}
			return (EAttachType)__p.bb.Get(num + __p.bb_pos);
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

	public string AttachPoint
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

	public IVectorInfo? PosOffset
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IEntityAttachTarget GetRootAsIEntityAttachTarget(ByteBuffer _bb)
	{
		return GetRootAsIEntityAttachTarget(_bb, default);
	}

	public static IEntityAttachTarget GetRootAsIEntityAttachTarget(ByteBuffer _bb, IEntityAttachTarget obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEntityAttachTarget __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetAttachPointBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetAttachPointArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public static Offset<IEntityAttachTarget> CreateIEntityAttachTarget(FlatBufferBuilder builder, EAttachType Type = EAttachType.Actor, int EntityId = 0, StringOffset AttachPointOffset = default(StringOffset), Offset<IVectorInfo> PosOffsetOffset = default(Offset<IVectorInfo>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddPosOffset(builder, PosOffsetOffset);
		AddAttachPoint(builder, AttachPointOffset);
		AddEntityId(builder, EntityId);
		AddType(builder, Type);
		return EndIEntityAttachTarget(builder);
	}

	public static void StartIEntityAttachTarget(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EAttachType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(1, entityId, 0);
	}

	public static void AddAttachPoint(FlatBufferBuilder builder, StringOffset attachPointOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, attachPointOffset.Value, 0);
	}

	public static void AddPosOffset(FlatBufferBuilder builder, Offset<IVectorInfo> posOffsetOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, posOffsetOffset.Value, 0);
	}

	public static Offset<IEntityAttachTarget> EndIEntityAttachTarget(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEntityAttachTarget>(builder.EndTable());
	}

	public IEntityAttachTargetT UnPack()
	{
		IEntityAttachTargetT entityAttachTargetT = new IEntityAttachTargetT();
		UnPackTo(entityAttachTargetT);
		return entityAttachTargetT;
	}

	public void UnPackTo(IEntityAttachTargetT _o)
	{
		_o.Type = Type;
		_o.EntityId = EntityId;
		_o.AttachPoint = AttachPoint;
		_o.PosOffset = (PosOffset.HasValue ? PosOffset.Value.UnPack() : null);
	}

	public static Offset<IEntityAttachTarget> Pack(FlatBufferBuilder builder, IEntityAttachTargetT _o)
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
		StringOffset attachPointOffset = ((_o.AttachPoint == null) ? default(StringOffset) : builder.CreateString(_o.AttachPoint));
		Offset<IVectorInfo> posOffsetOffset = ((_o.PosOffset == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.PosOffset));
		return CreateIEntityAttachTarget(builder, _o.Type, _o.EntityId, attachPointOffset, posOffsetOffset);
	}
}
