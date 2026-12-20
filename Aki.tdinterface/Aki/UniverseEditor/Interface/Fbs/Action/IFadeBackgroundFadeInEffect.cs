using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IFadeBackgroundFadeInEffect : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TFadeBackgroundFadeInEffect FadeInEffectType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TFadeBackgroundFadeInEffect.NONE;
			}
			return (TFadeBackgroundFadeInEffect)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IFadeBackgroundFadeInEffect GetRootAsIFadeBackgroundFadeInEffect(ByteBuffer _bb)
	{
		return GetRootAsIFadeBackgroundFadeInEffect(_bb, default);
	}

	public static IFadeBackgroundFadeInEffect GetRootAsIFadeBackgroundFadeInEffect(ByteBuffer _bb, IFadeBackgroundFadeInEffect obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFadeBackgroundFadeInEffect __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? FadeInEffect<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IFadeBackgroundFadeInEffectBlack FadeInEffectAsIFadeBackgroundFadeInEffectBlack()
	{
		return this.FadeInEffect<IFadeBackgroundFadeInEffectBlack>().Value;
	}

	public IFadeBackgroundFadeInEffectScreenEffect FadeInEffectAsIFadeBackgroundFadeInEffectScreenEffect()
	{
		return this.FadeInEffect<IFadeBackgroundFadeInEffectScreenEffect>().Value;
	}
}
