using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IFadeBackgroundFadeOutEffectBlack : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EFadeBackgroundFadeOutEffectType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EFadeBackgroundFadeOutEffectType.Black;
			}
			return (EFadeBackgroundFadeOutEffectType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EFadeInScreenShowType FadeColor
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EFadeInScreenShowType.White;
			}
			return (EFadeInScreenShowType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float FadeInTime
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float FadeOutTime
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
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

	public static IFadeBackgroundFadeOutEffectBlack GetRootAsIFadeBackgroundFadeOutEffectBlack(ByteBuffer _bb)
	{
		return GetRootAsIFadeBackgroundFadeOutEffectBlack(_bb, default);
	}

	public static IFadeBackgroundFadeOutEffectBlack GetRootAsIFadeBackgroundFadeOutEffectBlack(ByteBuffer _bb, IFadeBackgroundFadeOutEffectBlack obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFadeBackgroundFadeOutEffectBlack __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
