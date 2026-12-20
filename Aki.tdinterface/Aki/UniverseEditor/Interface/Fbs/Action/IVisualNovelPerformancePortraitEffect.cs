using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IVisualNovelPerformancePortraitEffect : IFlatbufferObject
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

	public int WhoId
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public EVisualNovelPortraitEffectType EffectType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return EVisualNovelPortraitEffectType.Jump;
			}
			return (EVisualNovelPortraitEffectType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EVisualNovelAmplitude Amplitude
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return EVisualNovelAmplitude.Small;
			}
			return (EVisualNovelAmplitude)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IVisualNovelPerformancePortraitEffect GetRootAsIVisualNovelPerformancePortraitEffect(ByteBuffer _bb)
	{
		return GetRootAsIVisualNovelPerformancePortraitEffect(_bb, default);
	}

	public static IVisualNovelPerformancePortraitEffect GetRootAsIVisualNovelPerformancePortraitEffect(ByteBuffer _bb, IVisualNovelPerformancePortraitEffect obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVisualNovelPerformancePortraitEffect __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
