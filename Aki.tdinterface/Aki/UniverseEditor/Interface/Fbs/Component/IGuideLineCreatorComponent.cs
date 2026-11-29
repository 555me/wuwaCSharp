using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IGuideLineCreatorComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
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

	public IColorChangeStrategyOfRGB? ColorChangeOption
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IColorChangeStrategyOfRGB).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int SplineEntityId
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

	public IGuideLineCreatorScanOption? ScanOption
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IGuideLineCreatorScanOption).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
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

	public static IGuideLineCreatorComponent GetRootAsIGuideLineCreatorComponent(ByteBuffer _bb)
	{
		return GetRootAsIGuideLineCreatorComponent(_bb, default);
	}

	public static IGuideLineCreatorComponent GetRootAsIGuideLineCreatorComponent(ByteBuffer _bb, IGuideLineCreatorComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGuideLineCreatorComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IGuideLineCreatorComponent> CreateIGuideLineCreatorComponent(FlatBufferBuilder builder, bool Disabled = false, Offset<IColorChangeStrategyOfRGB> ColorChangeOptionOffset = default(Offset<IColorChangeStrategyOfRGB>), int SplineEntityId = 0, Offset<IGuideLineCreatorScanOption> ScanOptionOffset = default(Offset<IGuideLineCreatorScanOption>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddScanOption(builder, ScanOptionOffset);
		AddSplineEntityId(builder, SplineEntityId);
		AddColorChangeOption(builder, ColorChangeOptionOffset);
		AddNullMask(builder, NullMask);
		AddDisabled(builder, Disabled);
		return EndIGuideLineCreatorComponent(builder);
	}

	public static void StartIGuideLineCreatorComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddColorChangeOption(FlatBufferBuilder builder, Offset<IColorChangeStrategyOfRGB> colorChangeOptionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, colorChangeOptionOffset.Value, 0);
	}

	public static void AddSplineEntityId(FlatBufferBuilder builder, int splineEntityId)
	{
		builder.AddInt(2, splineEntityId, 0);
	}

	public static void AddScanOption(FlatBufferBuilder builder, Offset<IGuideLineCreatorScanOption> scanOptionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, scanOptionOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IGuideLineCreatorComponent> EndIGuideLineCreatorComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IGuideLineCreatorComponent>(builder.EndTable());
	}

	public IGuideLineCreatorComponentT UnPack()
	{
		IGuideLineCreatorComponentT guideLineCreatorComponentT = new IGuideLineCreatorComponentT();
		UnPackTo(guideLineCreatorComponentT);
		return guideLineCreatorComponentT;
	}

	public void UnPackTo(IGuideLineCreatorComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.ColorChangeOption = (ColorChangeOption.HasValue ? ColorChangeOption.Value.UnPack() : null);
		_o.SplineEntityId = SplineEntityId;
		_o.ScanOption = (ScanOption.HasValue ? ScanOption.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IGuideLineCreatorComponent> Pack(FlatBufferBuilder builder, IGuideLineCreatorComponentT _o)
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
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IColorChangeStrategyOfRGB> colorChangeOptionOffset = ((_o.ColorChangeOption == null) ? default(Offset<IColorChangeStrategyOfRGB>) : IColorChangeStrategyOfRGB.Pack(builder, _o.ColorChangeOption));
		Offset<IGuideLineCreatorScanOption> scanOptionOffset = ((_o.ScanOption == null) ? default(Offset<IGuideLineCreatorScanOption>) : IGuideLineCreatorScanOption.Pack(builder, _o.ScanOption));
		return CreateIGuideLineCreatorComponent(builder, _o.Disabled, colorChangeOptionOffset, _o.SplineEntityId, scanOptionOffset, _o.NullMask);
	}
}
