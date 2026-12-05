using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ITowardEntityConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string ReferenceActorKey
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

	public int TargetEntityId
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITowardEntityConfig GetRootAsITowardEntityConfig(ByteBuffer _bb)
	{
		return GetRootAsITowardEntityConfig(_bb, default);
	}

	public static ITowardEntityConfig GetRootAsITowardEntityConfig(ByteBuffer _bb, ITowardEntityConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITowardEntityConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetReferenceActorKeyBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetReferenceActorKeyArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public static Offset<ITowardEntityConfig> CreateITowardEntityConfig(FlatBufferBuilder builder, StringOffset ReferenceActorKeyOffset = default(StringOffset), int TargetEntityId = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddTargetEntityId(builder, TargetEntityId);
		AddReferenceActorKey(builder, ReferenceActorKeyOffset);
		return EndITowardEntityConfig(builder);
	}

	public static void StartITowardEntityConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddReferenceActorKey(FlatBufferBuilder builder, StringOffset referenceActorKeyOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, referenceActorKeyOffset.Value, 0);
	}

	public static void AddTargetEntityId(FlatBufferBuilder builder, int targetEntityId)
	{
		builder.AddInt(1, targetEntityId, 0);
	}

	public static Offset<ITowardEntityConfig> EndITowardEntityConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITowardEntityConfig>(builder.EndTable());
	}

	public ITowardEntityConfigT UnPack()
	{
		ITowardEntityConfigT towardEntityConfigT = new ITowardEntityConfigT();
		UnPackTo(towardEntityConfigT);
		return towardEntityConfigT;
	}

	public void UnPackTo(ITowardEntityConfigT _o)
	{
		_o.ReferenceActorKey = ReferenceActorKey;
		_o.TargetEntityId = TargetEntityId;
	}

	public static Offset<ITowardEntityConfig> Pack(FlatBufferBuilder builder, ITowardEntityConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset referenceActorKeyOffset = ((_o.ReferenceActorKey == null) ? default(StringOffset) : builder.CreateString(_o.ReferenceActorKey));
		return CreateITowardEntityConfig(builder, referenceActorKeyOffset, _o.TargetEntityId);
	}
}
