using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IEnterMovieMode : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IMovieCameraConfig? MovieCameraConfig
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IMovieCameraConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IEnableFuncConfig? EnableFuncConfig
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IEnableFuncConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public float BorderAnimDuration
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

	public TEnterMovieModeDurationType DurationTypeType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return TEnterMovieModeDurationType.NONE;
			}
			return (TEnterMovieModeDurationType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool AutoExitInFlow
	{
		get
		{
			int num = __p.__offset(14);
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
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IEnterMovieMode GetRootAsIEnterMovieMode(ByteBuffer _bb)
	{
		return GetRootAsIEnterMovieMode(_bb, default);
	}

	public static IEnterMovieMode GetRootAsIEnterMovieMode(ByteBuffer _bb, IEnterMovieMode obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEnterMovieMode __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? DurationType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IWaitMovieModeBorderAnimFinished DurationTypeAsIWaitMovieModeBorderAnimFinished()
	{
		return this.DurationType<IWaitMovieModeBorderAnimFinished>().Value;
	}

	public IWaitMovieModeFixedTime DurationTypeAsIWaitMovieModeFixedTime()
	{
		return this.DurationType<IWaitMovieModeFixedTime>().Value;
	}
}
