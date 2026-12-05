using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IEffectSplineEquidistantPointMode : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EEffectSplineCreateMode Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EEffectSplineCreateMode.WholeLine;
			}
			return (EEffectSplineCreateMode)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Space
	{
		get
		{
			int num = __p.__offset(6);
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

	public static IEffectSplineEquidistantPointMode GetRootAsIEffectSplineEquidistantPointMode(ByteBuffer _bb)
	{
		return GetRootAsIEffectSplineEquidistantPointMode(_bb, default);
	}

	public static IEffectSplineEquidistantPointMode GetRootAsIEffectSplineEquidistantPointMode(ByteBuffer _bb, IEffectSplineEquidistantPointMode obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEffectSplineEquidistantPointMode __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IEffectSplineEquidistantPointMode> CreateIEffectSplineEquidistantPointMode(FlatBufferBuilder builder, EEffectSplineCreateMode Type = EEffectSplineCreateMode.WholeLine, int Space = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddSpace(builder, Space);
		AddType(builder, Type);
		return EndIEffectSplineEquidistantPointMode(builder);
	}

	public static void StartIEffectSplineEquidistantPointMode(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EEffectSplineCreateMode type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddSpace(FlatBufferBuilder builder, int space)
	{
		builder.AddInt(1, space, 0);
	}

	public static Offset<IEffectSplineEquidistantPointMode> EndIEffectSplineEquidistantPointMode(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEffectSplineEquidistantPointMode>(builder.EndTable());
	}

	public IEffectSplineEquidistantPointModeT UnPack()
	{
		IEffectSplineEquidistantPointModeT effectSplineEquidistantPointModeT = new IEffectSplineEquidistantPointModeT();
		UnPackTo(effectSplineEquidistantPointModeT);
		return effectSplineEquidistantPointModeT;
	}

	public void UnPackTo(IEffectSplineEquidistantPointModeT _o)
	{
		_o.Type = Type;
		_o.Space = Space;
	}

	public static Offset<IEffectSplineEquidistantPointMode> Pack(FlatBufferBuilder builder, IEffectSplineEquidistantPointModeT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIEffectSplineEquidistantPointMode(builder, _o.Type, _o.Space);
	}
}
