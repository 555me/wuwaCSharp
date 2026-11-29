using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ICastConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int CastAngularVelocity
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string CastCameraShake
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

	public int CastVelocity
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

	public static ICastConfig GetRootAsICastConfig(ByteBuffer _bb)
	{
		return GetRootAsICastConfig(_bb, default);
	}

	public static ICastConfig GetRootAsICastConfig(ByteBuffer _bb, ICastConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICastConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetCastCameraShakeBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetCastCameraShakeArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<ICastConfig> CreateICastConfig(FlatBufferBuilder builder, int CastAngularVelocity = 0, StringOffset CastCameraShakeOffset = default(StringOffset), int CastVelocity = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddCastVelocity(builder, CastVelocity);
		AddCastCameraShake(builder, CastCameraShakeOffset);
		AddCastAngularVelocity(builder, CastAngularVelocity);
		return EndICastConfig(builder);
	}

	public static void StartICastConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddCastAngularVelocity(FlatBufferBuilder builder, int castAngularVelocity)
	{
		builder.AddInt(0, castAngularVelocity, 0);
	}

	public static void AddCastCameraShake(FlatBufferBuilder builder, StringOffset castCameraShakeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, castCameraShakeOffset.Value, 0);
	}

	public static void AddCastVelocity(FlatBufferBuilder builder, int castVelocity)
	{
		builder.AddInt(2, castVelocity, 0);
	}

	public static Offset<ICastConfig> EndICastConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICastConfig>(builder.EndTable());
	}

	public ICastConfigT UnPack()
	{
		ICastConfigT castConfigT = new ICastConfigT();
		UnPackTo(castConfigT);
		return castConfigT;
	}

	public void UnPackTo(ICastConfigT _o)
	{
		_o.CastAngularVelocity = CastAngularVelocity;
		_o.CastCameraShake = CastCameraShake;
		_o.CastVelocity = CastVelocity;
	}

	public static Offset<ICastConfig> Pack(FlatBufferBuilder builder, ICastConfigT _o)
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
		StringOffset castCameraShakeOffset = ((_o.CastCameraShake == null) ? default(StringOffset) : builder.CreateString(_o.CastCameraShake));
		return CreateICastConfig(builder, _o.CastAngularVelocity, castCameraShakeOffset, _o.CastVelocity);
	}
}
