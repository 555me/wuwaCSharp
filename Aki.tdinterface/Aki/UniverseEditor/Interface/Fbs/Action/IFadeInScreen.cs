using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IFadeInScreen : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EFadeUiOverride TypeOverride
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EFadeUiOverride.ShowTalkDialog;
			}
			return (EFadeUiOverride)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IEaseData? Ease
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IEaseData).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public EFadeInScreenShowType ScreenType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return EFadeInScreenShowType.White;
			}
			return (EFadeInScreenShowType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool KeepFadeAfterTreeEnd
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool KeepFadeAfterTreeRollBack
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public TFadeBackground FadeBackgroundType
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return TFadeBackground.NONE;
			}
			return (TFadeBackground)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool OnlyLowMemoryDeviceExecute
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IFadeInScreen GetRootAsIFadeInScreen(ByteBuffer _bb)
	{
		return GetRootAsIFadeInScreen(_bb, default);
	}

	public static IFadeInScreen GetRootAsIFadeInScreen(ByteBuffer _bb, IFadeInScreen obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFadeInScreen __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? FadeBackground<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IFadeBackgroundImage FadeBackgroundAsIFadeBackgroundImage()
	{
		return this.FadeBackground<IFadeBackgroundImage>().Value;
	}

	public IFadeBackgroundSpine FadeBackgroundAsIFadeBackgroundSpine()
	{
		return this.FadeBackground<IFadeBackgroundSpine>().Value;
	}

	public IFadeBackgroundUiPrefab FadeBackgroundAsIFadeBackgroundUiPrefab()
	{
		return this.FadeBackground<IFadeBackgroundUiPrefab>().Value;
	}
}
