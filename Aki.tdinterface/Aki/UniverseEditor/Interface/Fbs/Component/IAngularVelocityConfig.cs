using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IAngularVelocityConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IRangedRandom? X
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IRangedRandom).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IRangedRandom? Y
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IRangedRandom).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IRangedRandom? Z
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IRangedRandom).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IAngularVelocityConfig GetRootAsIAngularVelocityConfig(ByteBuffer _bb)
	{
		return GetRootAsIAngularVelocityConfig(_bb, default);
	}

	public static IAngularVelocityConfig GetRootAsIAngularVelocityConfig(ByteBuffer _bb, IAngularVelocityConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAngularVelocityConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IAngularVelocityConfig> CreateIAngularVelocityConfig(FlatBufferBuilder builder, Offset<IRangedRandom> XOffset = default(Offset<IRangedRandom>), Offset<IRangedRandom> YOffset = default(Offset<IRangedRandom>), Offset<IRangedRandom> ZOffset = default(Offset<IRangedRandom>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddZ(builder, ZOffset);
		AddY(builder, YOffset);
		AddX(builder, XOffset);
		return EndIAngularVelocityConfig(builder);
	}

	public static void StartIAngularVelocityConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddX(FlatBufferBuilder builder, Offset<IRangedRandom> xOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, xOffset.Value, 0);
	}

	public static void AddY(FlatBufferBuilder builder, Offset<IRangedRandom> yOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, yOffset.Value, 0);
	}

	public static void AddZ(FlatBufferBuilder builder, Offset<IRangedRandom> zOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, zOffset.Value, 0);
	}

	public static Offset<IAngularVelocityConfig> EndIAngularVelocityConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAngularVelocityConfig>(builder.EndTable());
	}

	public IAngularVelocityConfigT UnPack()
	{
		IAngularVelocityConfigT angularVelocityConfigT = new IAngularVelocityConfigT();
		UnPackTo(angularVelocityConfigT);
		return angularVelocityConfigT;
	}

	public void UnPackTo(IAngularVelocityConfigT _o)
	{
		_o.X = (X.HasValue ? X.Value.UnPack() : null);
		_o.Y = (Y.HasValue ? Y.Value.UnPack() : null);
		_o.Z = (Z.HasValue ? Z.Value.UnPack() : null);
	}

	public static Offset<IAngularVelocityConfig> Pack(FlatBufferBuilder builder, IAngularVelocityConfigT _o)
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
		Offset<IRangedRandom> xOffset = ((_o.X == null) ? default(Offset<IRangedRandom>) : IRangedRandom.Pack(builder, _o.X));
		Offset<IRangedRandom> yOffset = ((_o.Y == null) ? default(Offset<IRangedRandom>) : IRangedRandom.Pack(builder, _o.Y));
		Offset<IRangedRandom> zOffset = ((_o.Z == null) ? default(Offset<IRangedRandom>) : IRangedRandom.Pack(builder, _o.Z));
		return CreateIAngularVelocityConfig(builder, xOffset, yOffset, zOffset);
	}
}
