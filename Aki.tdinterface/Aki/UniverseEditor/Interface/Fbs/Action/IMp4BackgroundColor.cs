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

	public static Offset<IMp4BackgroundColor> CreateIMp4BackgroundColor(FlatBufferBuilder builder, EMp4BackgroundColor FadeIn, EMp4BackgroundColor FadeOut)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		builder.Prep(1, 2);
		builder.PutByte((byte)FadeOut);
		builder.PutByte((byte)FadeIn);
		return new Offset<IMp4BackgroundColor>(builder.Offset);
	}

	public IMp4BackgroundColorT UnPack()
	{
		IMp4BackgroundColorT mp4BackgroundColorT = new IMp4BackgroundColorT();
		UnPackTo(mp4BackgroundColorT);
		return mp4BackgroundColorT;
	}

	public void UnPackTo(IMp4BackgroundColorT _o)
	{
		_o.FadeIn = FadeIn;
		_o.FadeOut = FadeOut;
	}

	public static Offset<IMp4BackgroundColor> Pack(FlatBufferBuilder builder, IMp4BackgroundColorT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIMp4BackgroundColor(builder, _o.FadeIn, _o.FadeOut);
	}
}
