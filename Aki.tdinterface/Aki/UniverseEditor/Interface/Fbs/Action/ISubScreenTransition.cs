using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISubScreenTransition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public float TransitionDuration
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

	public string TransitionCurve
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISubScreenTransition GetRootAsISubScreenTransition(ByteBuffer _bb)
	{
		return GetRootAsISubScreenTransition(_bb, default);
	}

	public static ISubScreenTransition GetRootAsISubScreenTransition(ByteBuffer _bb, ISubScreenTransition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISubScreenTransition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTransitionCurveBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetTransitionCurveArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<ISubScreenTransition> CreateISubScreenTransition(FlatBufferBuilder builder, float TransitionDuration = 0f, StringOffset TransitionCurveOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddTransitionCurve(builder, TransitionCurveOffset);
		AddTransitionDuration(builder, TransitionDuration);
		return EndISubScreenTransition(builder);
	}

	public static void StartISubScreenTransition(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddTransitionDuration(FlatBufferBuilder builder, float transitionDuration)
	{
		builder.AddFloat(0, transitionDuration, 0.0);
	}

	public static void AddTransitionCurve(FlatBufferBuilder builder, StringOffset transitionCurveOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, transitionCurveOffset.Value, 0);
	}

	public static Offset<ISubScreenTransition> EndISubScreenTransition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISubScreenTransition>(builder.EndTable());
	}

	public ISubScreenTransitionT UnPack()
	{
		ISubScreenTransitionT subScreenTransitionT = new ISubScreenTransitionT();
		UnPackTo(subScreenTransitionT);
		return subScreenTransitionT;
	}

	public void UnPackTo(ISubScreenTransitionT _o)
	{
		_o.TransitionDuration = TransitionDuration;
		_o.TransitionCurve = TransitionCurve;
	}

	public static Offset<ISubScreenTransition> Pack(FlatBufferBuilder builder, ISubScreenTransitionT _o)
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
		StringOffset transitionCurveOffset = ((_o.TransitionCurve == null) ? default(StringOffset) : builder.CreateString(_o.TransitionCurve));
		return CreateISubScreenTransition(builder, _o.TransitionDuration, transitionCurveOffset);
	}
}
