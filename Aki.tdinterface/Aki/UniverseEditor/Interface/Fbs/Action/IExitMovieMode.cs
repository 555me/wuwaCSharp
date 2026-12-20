using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IExitMovieMode : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public float BorderAnimDuration
	{
		get
		{
			int num = __p.__offset(4);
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
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TEnterMovieModeDurationType.NONE;
			}
			return (TEnterMovieModeDurationType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IMovieModeFadeOutMaskConfig? FadeOutMaskConfig
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IMovieModeFadeOutMaskConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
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

	public static IExitMovieMode GetRootAsIExitMovieMode(ByteBuffer _bb)
	{
		return GetRootAsIExitMovieMode(_bb, default);
	}

	public static IExitMovieMode GetRootAsIExitMovieMode(ByteBuffer _bb, IExitMovieMode obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IExitMovieMode __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? DurationType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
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
