using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IHoldingTrackTarget : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string EffectPath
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

	public int EffectLength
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

	public static IHoldingTrackTarget GetRootAsIHoldingTrackTarget(ByteBuffer _bb)
	{
		return GetRootAsIHoldingTrackTarget(_bb, default);
	}

	public static IHoldingTrackTarget GetRootAsIHoldingTrackTarget(ByteBuffer _bb, IHoldingTrackTarget obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHoldingTrackTarget __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetEffectPathBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetEffectPathArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public static Offset<IHoldingTrackTarget> CreateIHoldingTrackTarget(FlatBufferBuilder builder, StringOffset EffectPathOffset = default(StringOffset), int EffectLength = 0, int EntityId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddEntityId(builder, EntityId);
		AddEffectLength(builder, EffectLength);
		AddEffectPath(builder, EffectPathOffset);
		return EndIHoldingTrackTarget(builder);
	}

	public static void StartIHoldingTrackTarget(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddEffectPath(FlatBufferBuilder builder, StringOffset effectPathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, effectPathOffset.Value, 0);
	}

	public static void AddEffectLength(FlatBufferBuilder builder, int effectLength)
	{
		builder.AddInt(1, effectLength, 0);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(2, entityId, 0);
	}

	public static Offset<IHoldingTrackTarget> EndIHoldingTrackTarget(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IHoldingTrackTarget>(builder.EndTable());
	}

	public IHoldingTrackTargetT UnPack()
	{
		IHoldingTrackTargetT holdingTrackTargetT = new IHoldingTrackTargetT();
		UnPackTo(holdingTrackTargetT);
		return holdingTrackTargetT;
	}

	public void UnPackTo(IHoldingTrackTargetT _o)
	{
		_o.EffectPath = EffectPath;
		_o.EffectLength = EffectLength;
		_o.EntityId = EntityId;
	}

	public static Offset<IHoldingTrackTarget> Pack(FlatBufferBuilder builder, IHoldingTrackTargetT _o)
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
		StringOffset effectPathOffset = ((_o.EffectPath == null) ? default(StringOffset) : builder.CreateString(_o.EffectPath));
		return CreateIHoldingTrackTarget(builder, effectPathOffset, _o.EffectLength, _o.EntityId);
	}
}
