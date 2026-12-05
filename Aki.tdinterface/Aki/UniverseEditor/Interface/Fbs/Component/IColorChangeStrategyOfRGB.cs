using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IColorChangeStrategyOfRGB : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EColorChangeStrategyOfSplineEffect Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EColorChangeStrategyOfSplineEffect.RGB;
			}
			return (EColorChangeStrategyOfSplineEffect)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string BlueState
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

	public string YellowState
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

	public string RedState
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

	public static IColorChangeStrategyOfRGB GetRootAsIColorChangeStrategyOfRGB(ByteBuffer _bb)
	{
		return GetRootAsIColorChangeStrategyOfRGB(_bb, default);
	}

	public static IColorChangeStrategyOfRGB GetRootAsIColorChangeStrategyOfRGB(ByteBuffer _bb, IColorChangeStrategyOfRGB obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IColorChangeStrategyOfRGB __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetBlueStateBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetBlueStateArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public Span<byte> GetYellowStateBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetYellowStateArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public Span<byte> GetRedStateBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetRedStateArray()
	{
		return __p.__vector_as_array<byte>(10);
	}

	public static Offset<IColorChangeStrategyOfRGB> CreateIColorChangeStrategyOfRGB(FlatBufferBuilder builder, EColorChangeStrategyOfSplineEffect Type = EColorChangeStrategyOfSplineEffect.RGB, StringOffset BlueStateOffset = default(StringOffset), StringOffset YellowStateOffset = default(StringOffset), StringOffset RedStateOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddRedState(builder, RedStateOffset);
		AddYellowState(builder, YellowStateOffset);
		AddBlueState(builder, BlueStateOffset);
		AddType(builder, Type);
		return EndIColorChangeStrategyOfRGB(builder);
	}

	public static void StartIColorChangeStrategyOfRGB(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EColorChangeStrategyOfSplineEffect type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddBlueState(FlatBufferBuilder builder, StringOffset blueStateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, blueStateOffset.Value, 0);
	}

	public static void AddYellowState(FlatBufferBuilder builder, StringOffset yellowStateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, yellowStateOffset.Value, 0);
	}

	public static void AddRedState(FlatBufferBuilder builder, StringOffset redStateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, redStateOffset.Value, 0);
	}

	public static Offset<IColorChangeStrategyOfRGB> EndIColorChangeStrategyOfRGB(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IColorChangeStrategyOfRGB>(builder.EndTable());
	}

	public IColorChangeStrategyOfRGBT UnPack()
	{
		IColorChangeStrategyOfRGBT colorChangeStrategyOfRGBT = new IColorChangeStrategyOfRGBT();
		UnPackTo(colorChangeStrategyOfRGBT);
		return colorChangeStrategyOfRGBT;
	}

	public void UnPackTo(IColorChangeStrategyOfRGBT _o)
	{
		_o.Type = Type;
		_o.BlueState = BlueState;
		_o.YellowState = YellowState;
		_o.RedState = RedState;
	}

	public static Offset<IColorChangeStrategyOfRGB> Pack(FlatBufferBuilder builder, IColorChangeStrategyOfRGBT _o)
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
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset blueStateOffset = ((_o.BlueState == null) ? default(StringOffset) : builder.CreateString(_o.BlueState));
		StringOffset yellowStateOffset = ((_o.YellowState == null) ? default(StringOffset) : builder.CreateString(_o.YellowState));
		StringOffset redStateOffset = ((_o.RedState == null) ? default(StringOffset) : builder.CreateString(_o.RedState));
		return CreateIColorChangeStrategyOfRGB(builder, _o.Type, blueStateOffset, yellowStateOffset, redStateOffset);
	}
}
