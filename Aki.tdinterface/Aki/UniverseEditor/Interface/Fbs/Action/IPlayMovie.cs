using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPlayMovie : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string VideoName
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public IMovieBackgroundFadeData? BackgroundFade
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IMovieBackgroundFadeData).__assign(num + __p.bb_pos, __p.bb);
		}
	}

	public TMp4ProgramSpecialConfig ProgramSpecialConfigType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TMp4ProgramSpecialConfig.NONE;
			}
			return (TMp4ProgramSpecialConfig)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int ProgramSpecialConfigsTypeLength
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int ProgramSpecialConfigsLength
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public float Mp4FadeOutTime
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float Mp4FadeInTime
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float BlackBorderFadeOutTime
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public int Mp4FrameEventsLength
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public ISetBlendAnim? Mp4BlendAnim
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return null;
			}
			return default(ISetBlendAnim).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IPlayMovieEndFadeInScreen? EndFadeInScreen
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return null;
			}
			return default(IPlayMovieEndFadeInScreen).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IPlayMovie GetRootAsIPlayMovie(ByteBuffer _bb)
	{
		return GetRootAsIPlayMovie(_bb, default);
	}

	public static IPlayMovie GetRootAsIPlayMovie(ByteBuffer _bb, IPlayMovie obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPlayMovie __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? ProgramSpecialConfig<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IMp4UiReplaceMaterial ProgramSpecialConfigAsIMp4UiReplaceMaterial()
	{
		return this.ProgramSpecialConfig<IMp4UiReplaceMaterial>().Value;
	}

	public INoPauseSeq ProgramSpecialConfigAsINoPauseSeq()
	{
		return this.ProgramSpecialConfig<INoPauseSeq>().Value;
	}

	public TMp4ProgramSpecialConfig ProgramSpecialConfigsType(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return TMp4ProgramSpecialConfig.NONE;
		}
		return (TMp4ProgramSpecialConfig)__p.bb.Get(__p.__vector(num) + j);
	}

	public TTable? ProgramSpecialConfigs<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public IMp4FrameEvent? Mp4FrameEvents(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return null;
		}
		return default(IMp4FrameEvent).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}
}
