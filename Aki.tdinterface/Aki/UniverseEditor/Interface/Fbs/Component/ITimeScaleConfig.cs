using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ITimeScaleConfig : IFlatbufferObject
{
	private Struct __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool IgnoreGlobalTimeScale => __p.bb.Get(__p.bb_pos) != 0;

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Struct(_i, _bb);
	}

	public ITimeScaleConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITimeScaleConfig> CreateITimeScaleConfig(FlatBufferBuilder builder, bool IgnoreGlobalTimeScale)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		builder.Prep(1, 1);
		builder.PutBool(IgnoreGlobalTimeScale);
		return new Offset<ITimeScaleConfig>(builder.Offset);
	}

	public ITimeScaleConfigT UnPack()
	{
		ITimeScaleConfigT timeScaleConfigT = new ITimeScaleConfigT();
		UnPackTo(timeScaleConfigT);
		return timeScaleConfigT;
	}

	public void UnPackTo(ITimeScaleConfigT _o)
	{
		_o.IgnoreGlobalTimeScale = IgnoreGlobalTimeScale;
	}

	public static Offset<ITimeScaleConfig> Pack(FlatBufferBuilder builder, ITimeScaleConfigT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITimeScaleConfig(builder, _o.IgnoreGlobalTimeScale);
	}
}
