using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IMovieBackgroundFadeData : IFlatbufferObject
{
	private Struct __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EMovieBackgroundType FadeInBackgroundType => (EMovieBackgroundType)__p.bb.Get(__p.bb_pos);

	public EMovieBackgroundType FadeOutBackgroundType => (EMovieBackgroundType)__p.bb.Get(__p.bb_pos + 1);

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Struct(_i, _bb);
	}

	public IMovieBackgroundFadeData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IMovieBackgroundFadeData> CreateIMovieBackgroundFadeData(FlatBufferBuilder builder, EMovieBackgroundType FadeInBackgroundType, EMovieBackgroundType FadeOutBackgroundType)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		builder.Prep(1, 2);
		builder.PutByte((byte)FadeOutBackgroundType);
		builder.PutByte((byte)FadeInBackgroundType);
		return new Offset<IMovieBackgroundFadeData>(builder.Offset);
	}

	public IMovieBackgroundFadeDataT UnPack()
	{
		IMovieBackgroundFadeDataT movieBackgroundFadeDataT = new IMovieBackgroundFadeDataT();
		UnPackTo(movieBackgroundFadeDataT);
		return movieBackgroundFadeDataT;
	}

	public void UnPackTo(IMovieBackgroundFadeDataT _o)
	{
		_o.FadeInBackgroundType = FadeInBackgroundType;
		_o.FadeOutBackgroundType = FadeOutBackgroundType;
	}

	public static Offset<IMovieBackgroundFadeData> Pack(FlatBufferBuilder builder, IMovieBackgroundFadeDataT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIMovieBackgroundFadeData(builder, _o.FadeInBackgroundType, _o.FadeOutBackgroundType);
	}
}
