using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IScaleUpSpiritPerformConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool IsInitHide
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public string AppearEffectDa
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

	public string ScaleUpEffectDa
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

	public int ScaleUpPerformTag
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

	public static IScaleUpSpiritPerformConfig GetRootAsIScaleUpSpiritPerformConfig(ByteBuffer _bb)
	{
		return GetRootAsIScaleUpSpiritPerformConfig(_bb, default);
	}

	public static IScaleUpSpiritPerformConfig GetRootAsIScaleUpSpiritPerformConfig(ByteBuffer _bb, IScaleUpSpiritPerformConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IScaleUpSpiritPerformConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetAppearEffectDaBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetAppearEffectDaArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public Span<byte> GetScaleUpEffectDaBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetScaleUpEffectDaArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public static Offset<IScaleUpSpiritPerformConfig> CreateIScaleUpSpiritPerformConfig(FlatBufferBuilder builder, bool IsInitHide = false, StringOffset AppearEffectDaOffset = default(StringOffset), StringOffset ScaleUpEffectDaOffset = default(StringOffset), int ScaleUpPerformTag = 0, byte NullMask = 0)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddScaleUpPerformTag(builder, ScaleUpPerformTag);
		AddScaleUpEffectDa(builder, ScaleUpEffectDaOffset);
		AddAppearEffectDa(builder, AppearEffectDaOffset);
		AddNullMask(builder, NullMask);
		AddIsInitHide(builder, IsInitHide);
		return EndIScaleUpSpiritPerformConfig(builder);
	}

	public static void StartIScaleUpSpiritPerformConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddIsInitHide(FlatBufferBuilder builder, bool isInitHide)
	{
		builder.AddBool(0, isInitHide, false);
	}

	public static void AddAppearEffectDa(FlatBufferBuilder builder, StringOffset appearEffectDaOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, appearEffectDaOffset.Value, 0);
	}

	public static void AddScaleUpEffectDa(FlatBufferBuilder builder, StringOffset scaleUpEffectDaOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, scaleUpEffectDaOffset.Value, 0);
	}

	public static void AddScaleUpPerformTag(FlatBufferBuilder builder, int scaleUpPerformTag)
	{
		builder.AddInt(3, scaleUpPerformTag, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IScaleUpSpiritPerformConfig> EndIScaleUpSpiritPerformConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IScaleUpSpiritPerformConfig>(builder.EndTable());
	}

	public IScaleUpSpiritPerformConfigT UnPack()
	{
		IScaleUpSpiritPerformConfigT scaleUpSpiritPerformConfigT = new IScaleUpSpiritPerformConfigT();
		UnPackTo(scaleUpSpiritPerformConfigT);
		return scaleUpSpiritPerformConfigT;
	}

	public void UnPackTo(IScaleUpSpiritPerformConfigT _o)
	{
		_o.IsInitHide = IsInitHide;
		_o.AppearEffectDa = AppearEffectDa;
		_o.ScaleUpEffectDa = ScaleUpEffectDa;
		_o.ScaleUpPerformTag = ScaleUpPerformTag;
		_o.NullMask = NullMask;
	}

	public static Offset<IScaleUpSpiritPerformConfig> Pack(FlatBufferBuilder builder, IScaleUpSpiritPerformConfigT _o)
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
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset appearEffectDaOffset = ((_o.AppearEffectDa == null) ? default(StringOffset) : builder.CreateString(_o.AppearEffectDa));
		StringOffset scaleUpEffectDaOffset = ((_o.ScaleUpEffectDa == null) ? default(StringOffset) : builder.CreateString(_o.ScaleUpEffectDa));
		return CreateIScaleUpSpiritPerformConfig(builder, _o.IsInitHide, appearEffectDaOffset, scaleUpEffectDaOffset, _o.ScaleUpPerformTag, _o.NullMask);
	}
}
