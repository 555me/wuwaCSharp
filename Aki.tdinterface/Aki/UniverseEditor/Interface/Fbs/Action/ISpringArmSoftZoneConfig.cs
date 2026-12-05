using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISpringArmSoftZoneConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ISingleAxisSpringArmSoftZoneConfig? LeftRightConfig
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(ISingleAxisSpringArmSoftZoneConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ISingleAxisSpringArmSoftZoneConfig? ForwardBackConfig
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(ISingleAxisSpringArmSoftZoneConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ISingleAxisSpringArmSoftZoneConfig? UpDownConfig
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(ISingleAxisSpringArmSoftZoneConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISpringArmSoftZoneConfig GetRootAsISpringArmSoftZoneConfig(ByteBuffer _bb)
	{
		return GetRootAsISpringArmSoftZoneConfig(_bb, default);
	}

	public static ISpringArmSoftZoneConfig GetRootAsISpringArmSoftZoneConfig(ByteBuffer _bb, ISpringArmSoftZoneConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISpringArmSoftZoneConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISpringArmSoftZoneConfig> CreateISpringArmSoftZoneConfig(FlatBufferBuilder builder, Offset<ISingleAxisSpringArmSoftZoneConfig> LeftRightConfigOffset = default(Offset<ISingleAxisSpringArmSoftZoneConfig>), Offset<ISingleAxisSpringArmSoftZoneConfig> ForwardBackConfigOffset = default(Offset<ISingleAxisSpringArmSoftZoneConfig>), Offset<ISingleAxisSpringArmSoftZoneConfig> UpDownConfigOffset = default(Offset<ISingleAxisSpringArmSoftZoneConfig>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddUpDownConfig(builder, UpDownConfigOffset);
		AddForwardBackConfig(builder, ForwardBackConfigOffset);
		AddLeftRightConfig(builder, LeftRightConfigOffset);
		return EndISpringArmSoftZoneConfig(builder);
	}

	public static void StartISpringArmSoftZoneConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddLeftRightConfig(FlatBufferBuilder builder, Offset<ISingleAxisSpringArmSoftZoneConfig> leftRightConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, leftRightConfigOffset.Value, 0);
	}

	public static void AddForwardBackConfig(FlatBufferBuilder builder, Offset<ISingleAxisSpringArmSoftZoneConfig> forwardBackConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, forwardBackConfigOffset.Value, 0);
	}

	public static void AddUpDownConfig(FlatBufferBuilder builder, Offset<ISingleAxisSpringArmSoftZoneConfig> upDownConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, upDownConfigOffset.Value, 0);
	}

	public static Offset<ISpringArmSoftZoneConfig> EndISpringArmSoftZoneConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISpringArmSoftZoneConfig>(builder.EndTable());
	}

	public ISpringArmSoftZoneConfigT UnPack()
	{
		ISpringArmSoftZoneConfigT springArmSoftZoneConfigT = new ISpringArmSoftZoneConfigT();
		UnPackTo(springArmSoftZoneConfigT);
		return springArmSoftZoneConfigT;
	}

	public void UnPackTo(ISpringArmSoftZoneConfigT _o)
	{
		_o.LeftRightConfig = (LeftRightConfig.HasValue ? LeftRightConfig.Value.UnPack() : null);
		_o.ForwardBackConfig = (ForwardBackConfig.HasValue ? ForwardBackConfig.Value.UnPack() : null);
		_o.UpDownConfig = (UpDownConfig.HasValue ? UpDownConfig.Value.UnPack() : null);
	}

	public static Offset<ISpringArmSoftZoneConfig> Pack(FlatBufferBuilder builder, ISpringArmSoftZoneConfigT _o)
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
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<ISingleAxisSpringArmSoftZoneConfig> leftRightConfigOffset = ((_o.LeftRightConfig == null) ? default(Offset<ISingleAxisSpringArmSoftZoneConfig>) : ISingleAxisSpringArmSoftZoneConfig.Pack(builder, _o.LeftRightConfig));
		Offset<ISingleAxisSpringArmSoftZoneConfig> forwardBackConfigOffset = ((_o.ForwardBackConfig == null) ? default(Offset<ISingleAxisSpringArmSoftZoneConfig>) : ISingleAxisSpringArmSoftZoneConfig.Pack(builder, _o.ForwardBackConfig));
		Offset<ISingleAxisSpringArmSoftZoneConfig> upDownConfigOffset = ((_o.UpDownConfig == null) ? default(Offset<ISingleAxisSpringArmSoftZoneConfig>) : ISingleAxisSpringArmSoftZoneConfig.Pack(builder, _o.UpDownConfig));
		return CreateISpringArmSoftZoneConfig(builder, leftRightConfigOffset, forwardBackConfigOffset, upDownConfigOffset);
	}
}
