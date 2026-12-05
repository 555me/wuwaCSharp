using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPlayDissolveEffectInActorPosConfig : IFlatbufferObject
{
	private Struct __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EAspectRatio AspectRatio => (EAspectRatio)__p.bb.Get(__p.bb_pos);

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Struct(_i, _bb);
	}

	public IPlayDissolveEffectInActorPosConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPlayDissolveEffectInActorPosConfig> CreateIPlayDissolveEffectInActorPosConfig(FlatBufferBuilder builder, EAspectRatio AspectRatio)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		builder.Prep(1, 1);
		builder.PutByte((byte)AspectRatio);
		return new Offset<IPlayDissolveEffectInActorPosConfig>(builder.Offset);
	}

	public IPlayDissolveEffectInActorPosConfigT UnPack()
	{
		IPlayDissolveEffectInActorPosConfigT playDissolveEffectInActorPosConfigT = new IPlayDissolveEffectInActorPosConfigT();
		UnPackTo(playDissolveEffectInActorPosConfigT);
		return playDissolveEffectInActorPosConfigT;
	}

	public void UnPackTo(IPlayDissolveEffectInActorPosConfigT _o)
	{
		_o.AspectRatio = AspectRatio;
	}

	public static Offset<IPlayDissolveEffectInActorPosConfig> Pack(FlatBufferBuilder builder, IPlayDissolveEffectInActorPosConfigT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPlayDissolveEffectInActorPosConfig(builder, _o.AspectRatio);
	}
}
