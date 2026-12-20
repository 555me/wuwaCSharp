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
}
