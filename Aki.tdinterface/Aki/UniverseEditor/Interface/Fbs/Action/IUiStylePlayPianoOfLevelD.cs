using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IUiStylePlayPianoOfLevelD : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EUiStyleTypeOfLevelD Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EUiStyleTypeOfLevelD.GiantSubtitle;
			}
			return (EUiStyleTypeOfLevelD)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IVector2? Position
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IVector2).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IVector2? TextBoxSize
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IVector2).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int FontSize
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public float Duration
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public EPlayPianoFadeInEffect FadeInEffect
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return EPlayPianoFadeInEffect.None;
			}
			return (EPlayPianoFadeInEffect)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EPlayPianoFadeOutEffect FadeOutEffect
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return EPlayPianoFadeOutEffect.None;
			}
			return (EPlayPianoFadeOutEffect)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IUiStylePlayPianoOfLevelD GetRootAsIUiStylePlayPianoOfLevelD(ByteBuffer _bb)
	{
		return GetRootAsIUiStylePlayPianoOfLevelD(_bb, default);
	}

	public static IUiStylePlayPianoOfLevelD GetRootAsIUiStylePlayPianoOfLevelD(ByteBuffer _bb, IUiStylePlayPianoOfLevelD obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IUiStylePlayPianoOfLevelD __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
