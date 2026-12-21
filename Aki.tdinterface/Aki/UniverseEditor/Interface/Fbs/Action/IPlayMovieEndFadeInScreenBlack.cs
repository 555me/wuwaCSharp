using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPlayMovieEndFadeInScreenBlack : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPlayMovieEndFadeInScreenType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPlayMovieEndFadeInScreenType.Black;
			}
			return (EPlayMovieEndFadeInScreenType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EFadeInScreenShowType ScreenType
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

	public static IPlayMovieEndFadeInScreenBlack GetRootAsIPlayMovieEndFadeInScreenBlack(ByteBuffer _bb)
	{
		return GetRootAsIPlayMovieEndFadeInScreenBlack(_bb, default);
	}

	public static IPlayMovieEndFadeInScreenBlack GetRootAsIPlayMovieEndFadeInScreenBlack(ByteBuffer _bb, IPlayMovieEndFadeInScreenBlack obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPlayMovieEndFadeInScreenBlack __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
