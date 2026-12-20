using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IMp4BackgroundColor : IFlatbufferObject
{
	private Struct __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EMp4BackgroundColor FadeIn => (EMp4BackgroundColor)__p.bb.Get(__p.bb_pos);

	public EMp4BackgroundColor FadeOut => (EMp4BackgroundColor)__p.bb.Get(__p.bb_pos + 1);

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Struct(_i, _bb);
	}

	public IMp4BackgroundColor __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
