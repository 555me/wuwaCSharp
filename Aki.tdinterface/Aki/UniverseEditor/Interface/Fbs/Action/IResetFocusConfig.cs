using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IResetFocusConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public float FadeInTime
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public IBaseCurve? FadeInCurve
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IBaseCurve).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IResetFocusConfig GetRootAsIResetFocusConfig(ByteBuffer _bb)
	{
		return GetRootAsIResetFocusConfig(_bb, default);
	}

	public static IResetFocusConfig GetRootAsIResetFocusConfig(ByteBuffer _bb, IResetFocusConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IResetFocusConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IResetFocusConfig> CreateIResetFocusConfig(FlatBufferBuilder builder, float FadeInTime = 0f, Offset<IBaseCurve> FadeInCurveOffset = default(Offset<IBaseCurve>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddFadeInCurve(builder, FadeInCurveOffset);
		AddFadeInTime(builder, FadeInTime);
		return EndIResetFocusConfig(builder);
	}

	public static void StartIResetFocusConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddFadeInTime(FlatBufferBuilder builder, float fadeInTime)
	{
		builder.AddFloat(0, fadeInTime, 0.0);
	}

	public static void AddFadeInCurve(FlatBufferBuilder builder, Offset<IBaseCurve> fadeInCurveOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, fadeInCurveOffset.Value, 0);
	}

	public static Offset<IResetFocusConfig> EndIResetFocusConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IResetFocusConfig>(builder.EndTable());
	}

	public IResetFocusConfigT UnPack()
	{
		IResetFocusConfigT resetFocusConfigT = new IResetFocusConfigT();
		UnPackTo(resetFocusConfigT);
		return resetFocusConfigT;
	}

	public void UnPackTo(IResetFocusConfigT _o)
	{
		_o.FadeInTime = FadeInTime;
		_o.FadeInCurve = (FadeInCurve.HasValue ? FadeInCurve.Value.UnPack() : null);
	}

	public static Offset<IResetFocusConfig> Pack(FlatBufferBuilder builder, IResetFocusConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IBaseCurve> fadeInCurveOffset = ((_o.FadeInCurve == null) ? default(Offset<IBaseCurve>) : IBaseCurve.Pack(builder, _o.FadeInCurve));
		return CreateIResetFocusConfig(builder, _o.FadeInTime, fadeInCurveOffset);
	}
}
