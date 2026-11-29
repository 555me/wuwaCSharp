using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IColorStrategyOfSplineEffectType : IFlatbufferObject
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IColorStrategyOfSplineEffectType GetRootAsIColorStrategyOfSplineEffectType(ByteBuffer _bb)
	{
		return GetRootAsIColorStrategyOfSplineEffectType(_bb, default);
	}

	public static IColorStrategyOfSplineEffectType GetRootAsIColorStrategyOfSplineEffectType(ByteBuffer _bb, IColorStrategyOfSplineEffectType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IColorStrategyOfSplineEffectType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IColorStrategyOfSplineEffectType> CreateIColorStrategyOfSplineEffectType(FlatBufferBuilder builder, EColorChangeStrategyOfSplineEffect Type = EColorChangeStrategyOfSplineEffect.RGB)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIColorStrategyOfSplineEffectType(builder);
	}

	public static void StartIColorStrategyOfSplineEffectType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EColorChangeStrategyOfSplineEffect type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IColorStrategyOfSplineEffectType> EndIColorStrategyOfSplineEffectType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IColorStrategyOfSplineEffectType>(builder.EndTable());
	}

	public IColorStrategyOfSplineEffectTypeT UnPack()
	{
		IColorStrategyOfSplineEffectTypeT colorStrategyOfSplineEffectTypeT = new IColorStrategyOfSplineEffectTypeT();
		UnPackTo(colorStrategyOfSplineEffectTypeT);
		return colorStrategyOfSplineEffectTypeT;
	}

	public void UnPackTo(IColorStrategyOfSplineEffectTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IColorStrategyOfSplineEffectType> Pack(FlatBufferBuilder builder, IColorStrategyOfSplineEffectTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIColorStrategyOfSplineEffectType(builder, _o.Type);
	}
}
