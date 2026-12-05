using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IChangeTimerUiConfig : IFlatbufferObject
{
	private Struct __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EChangeTimerUiType UiType => (EChangeTimerUiType)__p.bb.Get(__p.bb_pos);

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Struct(_i, _bb);
	}

	public IChangeTimerUiConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IChangeTimerUiConfig> CreateIChangeTimerUiConfig(FlatBufferBuilder builder, EChangeTimerUiType UiType)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		builder.Prep(1, 1);
		builder.PutByte((byte)UiType);
		return new Offset<IChangeTimerUiConfig>(builder.Offset);
	}

	public IChangeTimerUiConfigT UnPack()
	{
		IChangeTimerUiConfigT changeTimerUiConfigT = new IChangeTimerUiConfigT();
		UnPackTo(changeTimerUiConfigT);
		return changeTimerUiConfigT;
	}

	public void UnPackTo(IChangeTimerUiConfigT _o)
	{
		_o.UiType = UiType;
	}

	public static Offset<IChangeTimerUiConfig> Pack(FlatBufferBuilder builder, IChangeTimerUiConfigT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIChangeTimerUiConfig(builder, _o.UiType);
	}
}
