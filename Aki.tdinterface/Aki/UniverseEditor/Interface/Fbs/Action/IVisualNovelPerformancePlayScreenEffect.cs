using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IVisualNovelPerformancePlayScreenEffect : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EVisualNovelPerformanceType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EVisualNovelPerformanceType.Enter;
			}
			return (EVisualNovelPerformanceType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float StartTime
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public TVisualNovelPlayScreenEffectConfig EffectConfigType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TVisualNovelPlayScreenEffectConfig.NONE;
			}
			return (TVisualNovelPlayScreenEffectConfig)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IVisualNovelPerformancePlayScreenEffect GetRootAsIVisualNovelPerformancePlayScreenEffect(ByteBuffer _bb)
	{
		return GetRootAsIVisualNovelPerformancePlayScreenEffect(_bb, default);
	}

	public static IVisualNovelPerformancePlayScreenEffect GetRootAsIVisualNovelPerformancePlayScreenEffect(ByteBuffer _bb, IVisualNovelPerformancePlayScreenEffect obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVisualNovelPerformancePlayScreenEffect __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? EffectConfig<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IVisualNovelPlayScreenEffectCustom EffectConfigAsIVisualNovelPlayScreenEffectCustom()
	{
		return this.EffectConfig<IVisualNovelPlayScreenEffectCustom>().Value;
	}

	public IVisualNovelPlayScreenEffectOneShot EffectConfigAsIVisualNovelPlayScreenEffectOneShot()
	{
		return this.EffectConfig<IVisualNovelPlayScreenEffectOneShot>().Value;
	}

	public IVisualNovelPlayScreenEffectPersistent EffectConfigAsIVisualNovelPlayScreenEffectPersistent()
	{
		return this.EffectConfig<IVisualNovelPlayScreenEffectPersistent>().Value;
	}
}
