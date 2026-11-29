using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITeleportTransitionWithEffect : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETeleportTransitionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETeleportTransitionType.PlayMp4;
			}
			return (ETeleportTransitionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string EffectDaPath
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

	public static ITeleportTransitionWithEffect GetRootAsITeleportTransitionWithEffect(ByteBuffer _bb)
	{
		return GetRootAsITeleportTransitionWithEffect(_bb, default);
	}

	public static ITeleportTransitionWithEffect GetRootAsITeleportTransitionWithEffect(ByteBuffer _bb, ITeleportTransitionWithEffect obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITeleportTransitionWithEffect __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetEffectDaPathBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetEffectDaPathArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<ITeleportTransitionWithEffect> CreateITeleportTransitionWithEffect(FlatBufferBuilder builder, ETeleportTransitionType Type = ETeleportTransitionType.PlayMp4, StringOffset EffectDaPathOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddEffectDaPath(builder, EffectDaPathOffset);
		AddType(builder, Type);
		return EndITeleportTransitionWithEffect(builder);
	}

	public static void StartITeleportTransitionWithEffect(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ETeleportTransitionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEffectDaPath(FlatBufferBuilder builder, StringOffset effectDaPathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, effectDaPathOffset.Value, 0);
	}

	public static Offset<ITeleportTransitionWithEffect> EndITeleportTransitionWithEffect(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITeleportTransitionWithEffect>(builder.EndTable());
	}

	public ITeleportTransitionWithEffectT UnPack()
	{
		ITeleportTransitionWithEffectT teleportTransitionWithEffectT = new ITeleportTransitionWithEffectT();
		UnPackTo(teleportTransitionWithEffectT);
		return teleportTransitionWithEffectT;
	}

	public void UnPackTo(ITeleportTransitionWithEffectT _o)
	{
		_o.Type = Type;
		_o.EffectDaPath = EffectDaPath;
	}

	public static Offset<ITeleportTransitionWithEffect> Pack(FlatBufferBuilder builder, ITeleportTransitionWithEffectT _o)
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
		StringOffset effectDaPathOffset = ((_o.EffectDaPath == null) ? default(StringOffset) : builder.CreateString(_o.EffectDaPath));
		return CreateITeleportTransitionWithEffect(builder, _o.Type, effectDaPathOffset);
	}
}
