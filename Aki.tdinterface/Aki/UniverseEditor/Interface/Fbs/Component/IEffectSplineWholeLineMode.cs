using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IEffectSplineWholeLineMode : IFlatbufferObject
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IEffectSplineWholeLineMode GetRootAsIEffectSplineWholeLineMode(ByteBuffer _bb)
	{
		return GetRootAsIEffectSplineWholeLineMode(_bb, default);
	}

	public static IEffectSplineWholeLineMode GetRootAsIEffectSplineWholeLineMode(ByteBuffer _bb, IEffectSplineWholeLineMode obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEffectSplineWholeLineMode __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IEffectSplineWholeLineMode> CreateIEffectSplineWholeLineMode(FlatBufferBuilder builder, EEffectSplineCreateMode Type = EEffectSplineCreateMode.WholeLine)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIEffectSplineWholeLineMode(builder);
	}

	public static void StartIEffectSplineWholeLineMode(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EEffectSplineCreateMode type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IEffectSplineWholeLineMode> EndIEffectSplineWholeLineMode(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEffectSplineWholeLineMode>(builder.EndTable());
	}

	public IEffectSplineWholeLineModeT UnPack()
	{
		IEffectSplineWholeLineModeT effectSplineWholeLineModeT = new IEffectSplineWholeLineModeT();
		UnPackTo(effectSplineWholeLineModeT);
		return effectSplineWholeLineModeT;
	}

	public void UnPackTo(IEffectSplineWholeLineModeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IEffectSplineWholeLineMode> Pack(FlatBufferBuilder builder, IEffectSplineWholeLineModeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIEffectSplineWholeLineMode(builder, _o.Type);
	}
}
