using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IOpenAirWall : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EToggleAirWall Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EToggleAirWall.Open;
			}
			return (EToggleAirWall)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string HitEffectData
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

	public float HitCd
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public string AirWallEffectData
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

	public string VectorArrayAirWallEffectData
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

	public int AirWallEffectSplineEntityId
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public float AirWallEffectHeight
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float AirWallEffectThickness
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public EAirWallCollisionPreset CollisionPreset
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return EAirWallCollisionPreset.Normal;
			}
			return (EAirWallCollisionPreset)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(22);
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

	public static IOpenAirWall GetRootAsIOpenAirWall(ByteBuffer _bb)
	{
		return GetRootAsIOpenAirWall(_bb, default);
	}

	public static IOpenAirWall GetRootAsIOpenAirWall(ByteBuffer _bb, IOpenAirWall obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IOpenAirWall __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetHitEffectDataBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetHitEffectDataArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public Span<byte> GetAirWallEffectDataBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetAirWallEffectDataArray()
	{
		return __p.__vector_as_array<byte>(10);
	}

	public Span<byte> GetVectorArrayAirWallEffectDataBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetVectorArrayAirWallEffectDataArray()
	{
		return __p.__vector_as_array<byte>(12);
	}

	public static Offset<IOpenAirWall> CreateIOpenAirWall(FlatBufferBuilder builder, EToggleAirWall Type = EToggleAirWall.Open, StringOffset HitEffectDataOffset = default(StringOffset), float HitCd = 0f, StringOffset AirWallEffectDataOffset = default(StringOffset), StringOffset VectorArrayAirWallEffectDataOffset = default(StringOffset), int AirWallEffectSplineEntityId = 0, float AirWallEffectHeight = 0f, float AirWallEffectThickness = 0f, EAirWallCollisionPreset CollisionPreset = EAirWallCollisionPreset.Normal, byte NullMask = 0)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(10);
		AddAirWallEffectThickness(builder, AirWallEffectThickness);
		AddAirWallEffectHeight(builder, AirWallEffectHeight);
		AddAirWallEffectSplineEntityId(builder, AirWallEffectSplineEntityId);
		AddVectorArrayAirWallEffectData(builder, VectorArrayAirWallEffectDataOffset);
		AddAirWallEffectData(builder, AirWallEffectDataOffset);
		AddHitCd(builder, HitCd);
		AddHitEffectData(builder, HitEffectDataOffset);
		AddNullMask(builder, NullMask);
		AddCollisionPreset(builder, CollisionPreset);
		AddType(builder, Type);
		return EndIOpenAirWall(builder);
	}

	public static void StartIOpenAirWall(FlatBufferBuilder builder)
	{
		builder.StartTable(10);
	}

	public static void AddType(FlatBufferBuilder builder, EToggleAirWall type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddHitEffectData(FlatBufferBuilder builder, StringOffset hitEffectDataOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, hitEffectDataOffset.Value, 0);
	}

	public static void AddHitCd(FlatBufferBuilder builder, float hitCd)
	{
		builder.AddFloat(2, hitCd, 0.0);
	}

	public static void AddAirWallEffectData(FlatBufferBuilder builder, StringOffset airWallEffectDataOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, airWallEffectDataOffset.Value, 0);
	}

	public static void AddVectorArrayAirWallEffectData(FlatBufferBuilder builder, StringOffset vectorArrayAirWallEffectDataOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, vectorArrayAirWallEffectDataOffset.Value, 0);
	}

	public static void AddAirWallEffectSplineEntityId(FlatBufferBuilder builder, int airWallEffectSplineEntityId)
	{
		builder.AddInt(5, airWallEffectSplineEntityId, 0);
	}

	public static void AddAirWallEffectHeight(FlatBufferBuilder builder, float airWallEffectHeight)
	{
		builder.AddFloat(6, airWallEffectHeight, 0.0);
	}

	public static void AddAirWallEffectThickness(FlatBufferBuilder builder, float airWallEffectThickness)
	{
		builder.AddFloat(7, airWallEffectThickness, 0.0);
	}

	public static void AddCollisionPreset(FlatBufferBuilder builder, EAirWallCollisionPreset collisionPreset)
	{
		builder.AddByte(8, (byte)collisionPreset, (byte)0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(9, nullMask, (byte)0);
	}

	public static Offset<IOpenAirWall> EndIOpenAirWall(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IOpenAirWall>(builder.EndTable());
	}

	public IOpenAirWallT UnPack()
	{
		IOpenAirWallT openAirWallT = new IOpenAirWallT();
		UnPackTo(openAirWallT);
		return openAirWallT;
	}

	public void UnPackTo(IOpenAirWallT _o)
	{
		_o.Type = Type;
		_o.HitEffectData = HitEffectData;
		_o.HitCd = HitCd;
		_o.AirWallEffectData = AirWallEffectData;
		_o.VectorArrayAirWallEffectData = VectorArrayAirWallEffectData;
		_o.AirWallEffectSplineEntityId = AirWallEffectSplineEntityId;
		_o.AirWallEffectHeight = AirWallEffectHeight;
		_o.AirWallEffectThickness = AirWallEffectThickness;
		_o.CollisionPreset = CollisionPreset;
		_o.NullMask = NullMask;
	}

	public static Offset<IOpenAirWall> Pack(FlatBufferBuilder builder, IOpenAirWallT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset hitEffectDataOffset = ((_o.HitEffectData == null) ? default(StringOffset) : builder.CreateString(_o.HitEffectData));
		StringOffset airWallEffectDataOffset = ((_o.AirWallEffectData == null) ? default(StringOffset) : builder.CreateString(_o.AirWallEffectData));
		StringOffset vectorArrayAirWallEffectDataOffset = ((_o.VectorArrayAirWallEffectData == null) ? default(StringOffset) : builder.CreateString(_o.VectorArrayAirWallEffectData));
		return CreateIOpenAirWall(builder, _o.Type, hitEffectDataOffset, _o.HitCd, airWallEffectDataOffset, vectorArrayAirWallEffectDataOffset, _o.AirWallEffectSplineEntityId, _o.AirWallEffectHeight, _o.AirWallEffectThickness, _o.CollisionPreset, _o.NullMask);
	}
}
