using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IFanEffectConfig : IFlatbufferObject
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

	public float DefaultEffectLength
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public string HitEffectPath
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFanEffectConfig GetRootAsIFanEffectConfig(ByteBuffer _bb)
	{
		return GetRootAsIFanEffectConfig(_bb, default);
	}

	public static IFanEffectConfig GetRootAsIFanEffectConfig(ByteBuffer _bb, IFanEffectConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFanEffectConfig __assign(int _i, ByteBuffer _bb)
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

	public Span<byte> GetHitEffectPathBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetHitEffectPathArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public static Offset<IFanEffectConfig> CreateIFanEffectConfig(FlatBufferBuilder builder, StringOffset EffectPathOffset = default(StringOffset), float DefaultEffectLength = 0f, StringOffset HitEffectPathOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddHitEffectPath(builder, HitEffectPathOffset);
		AddDefaultEffectLength(builder, DefaultEffectLength);
		AddEffectPath(builder, EffectPathOffset);
		return EndIFanEffectConfig(builder);
	}

	public static void StartIFanEffectConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddEffectPath(FlatBufferBuilder builder, StringOffset effectPathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, effectPathOffset.Value, 0);
	}

	public static void AddDefaultEffectLength(FlatBufferBuilder builder, float defaultEffectLength)
	{
		builder.AddFloat(1, defaultEffectLength, 0.0);
	}

	public static void AddHitEffectPath(FlatBufferBuilder builder, StringOffset hitEffectPathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, hitEffectPathOffset.Value, 0);
	}

	public static Offset<IFanEffectConfig> EndIFanEffectConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFanEffectConfig>(builder.EndTable());
	}

	public IFanEffectConfigT UnPack()
	{
		IFanEffectConfigT fanEffectConfigT = new IFanEffectConfigT();
		UnPackTo(fanEffectConfigT);
		return fanEffectConfigT;
	}

	public void UnPackTo(IFanEffectConfigT _o)
	{
		_o.EffectPath = EffectPath;
		_o.DefaultEffectLength = DefaultEffectLength;
		_o.HitEffectPath = HitEffectPath;
	}

	public static Offset<IFanEffectConfig> Pack(FlatBufferBuilder builder, IFanEffectConfigT _o)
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
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset effectPathOffset = ((_o.EffectPath == null) ? default(StringOffset) : builder.CreateString(_o.EffectPath));
		StringOffset hitEffectPathOffset = ((_o.HitEffectPath == null) ? default(StringOffset) : builder.CreateString(_o.HitEffectPath));
		return CreateIFanEffectConfig(builder, effectPathOffset, _o.DefaultEffectLength, hitEffectPathOffset);
	}
}
