using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITeleportTransitionWithCustomScreen : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETeleportTransitionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETeleportTransitionType.PlayMp4;
			}
			return (ETeleportTransitionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TCustomScreen ScreenTypeType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TCustomScreen.NONE;
			}
			return (TCustomScreen)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IFadeBackgroundFadeInEffect? FadeInEffect
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IFadeBackgroundFadeInEffect).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IFadeBackgroundFadeOutEffect? FadeOutEffect
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(IFadeBackgroundFadeOutEffect).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public float KeepTime
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public ICustomShowUi? CustomShowUi
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return default(ICustomShowUi).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public string StartAkEvent
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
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

	public static ITeleportTransitionWithCustomScreen GetRootAsITeleportTransitionWithCustomScreen(ByteBuffer _bb)
	{
		return GetRootAsITeleportTransitionWithCustomScreen(_bb, default);
	}

	public static ITeleportTransitionWithCustomScreen GetRootAsITeleportTransitionWithCustomScreen(ByteBuffer _bb, ITeleportTransitionWithCustomScreen obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITeleportTransitionWithCustomScreen __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? ScreenType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ICustomScreenBackgroundImage ScreenTypeAsICustomScreenBackgroundImage()
	{
		return this.ScreenType<ICustomScreenBackgroundImage>().Value;
	}

	public ICustomScreenLoading ScreenTypeAsICustomScreenLoading()
	{
		return this.ScreenType<ICustomScreenLoading>().Value;
	}

	public ICustomScreenSpine ScreenTypeAsICustomScreenSpine()
	{
		return this.ScreenType<ICustomScreenSpine>().Value;
	}
}
