using Aki.UniverseEditor.Interface.Fbs.Common;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IWaterElementalMatch : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EElementalType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EElementalType.Fire;
			}
			return (EElementalType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool CanStagnate
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public IWaterStagnationActorConfig? StagnationActorConfig
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IWaterStagnationActorConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public float StagnationImmuneDurationAfterHit
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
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

	public static IWaterElementalMatch GetRootAsIWaterElementalMatch(ByteBuffer _bb)
	{
		return GetRootAsIWaterElementalMatch(_bb, default);
	}

	public static IWaterElementalMatch GetRootAsIWaterElementalMatch(ByteBuffer _bb, IWaterElementalMatch obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IWaterElementalMatch __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IWaterElementalMatch> CreateIWaterElementalMatch(FlatBufferBuilder builder, EElementalType Type = EElementalType.Fire, bool CanStagnate = false, Offset<IWaterStagnationActorConfig> StagnationActorConfigOffset = default(Offset<IWaterStagnationActorConfig>), float StagnationImmuneDurationAfterHit = 0f, byte NullMask = 0)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddStagnationImmuneDurationAfterHit(builder, StagnationImmuneDurationAfterHit);
		AddStagnationActorConfig(builder, StagnationActorConfigOffset);
		AddNullMask(builder, NullMask);
		AddCanStagnate(builder, CanStagnate);
		AddType(builder, Type);
		return EndIWaterElementalMatch(builder);
	}

	public static void StartIWaterElementalMatch(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, EElementalType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddCanStagnate(FlatBufferBuilder builder, bool canStagnate)
	{
		builder.AddBool(1, canStagnate, false);
	}

	public static void AddStagnationActorConfig(FlatBufferBuilder builder, Offset<IWaterStagnationActorConfig> stagnationActorConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, stagnationActorConfigOffset.Value, 0);
	}

	public static void AddStagnationImmuneDurationAfterHit(FlatBufferBuilder builder, float stagnationImmuneDurationAfterHit)
	{
		builder.AddFloat(3, stagnationImmuneDurationAfterHit, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IWaterElementalMatch> EndIWaterElementalMatch(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IWaterElementalMatch>(builder.EndTable());
	}

	public IWaterElementalMatchT UnPack()
	{
		IWaterElementalMatchT waterElementalMatchT = new IWaterElementalMatchT();
		UnPackTo(waterElementalMatchT);
		return waterElementalMatchT;
	}

	public void UnPackTo(IWaterElementalMatchT _o)
	{
		_o.Type = Type;
		_o.CanStagnate = CanStagnate;
		_o.StagnationActorConfig = (StagnationActorConfig.HasValue ? StagnationActorConfig.Value.UnPack() : null);
		_o.StagnationImmuneDurationAfterHit = StagnationImmuneDurationAfterHit;
		_o.NullMask = NullMask;
	}

	public static Offset<IWaterElementalMatch> Pack(FlatBufferBuilder builder, IWaterElementalMatchT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IWaterStagnationActorConfig> stagnationActorConfigOffset = ((_o.StagnationActorConfig == null) ? default(Offset<IWaterStagnationActorConfig>) : IWaterStagnationActorConfig.Pack(builder, _o.StagnationActorConfig));
		return CreateIWaterElementalMatch(builder, _o.Type, _o.CanStagnate, stagnationActorConfigOffset, _o.StagnationImmuneDurationAfterHit, _o.NullMask);
	}
}
