using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ICheckSpringFestivalGuessJokerCompleted : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESpringFestivalGameplayType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESpringFestivalGameplayType.MixDrinks;
			}
			return (ESpringFestivalGameplayType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Id
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static ICheckSpringFestivalGuessJokerCompleted GetRootAsICheckSpringFestivalGuessJokerCompleted(ByteBuffer _bb)
	{
		return GetRootAsICheckSpringFestivalGuessJokerCompleted(_bb, default);
	}

	public static ICheckSpringFestivalGuessJokerCompleted GetRootAsICheckSpringFestivalGuessJokerCompleted(ByteBuffer _bb, ICheckSpringFestivalGuessJokerCompleted obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckSpringFestivalGuessJokerCompleted __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
