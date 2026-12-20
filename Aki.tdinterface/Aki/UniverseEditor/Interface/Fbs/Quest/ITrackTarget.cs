using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ITrackTarget : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TTrackType TrackTypeType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TTrackType.NONE;
			}
			return (TTrackType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ETrackViewMode TrackViewMode
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return ETrackViewMode.All;
			}
			return (ETrackViewMode)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float Range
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

	public float ViewRange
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

	public IZaxisViewRange? ZaxisViewRange
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(IZaxisViewRange).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ETrackEffect Effect
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return ETrackEffect.LongLightBeam;
			}
			return (ETrackEffect)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ITrackEffectAutoChange? EffectOption
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return default(ITrackEffectAutoChange).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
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

	public static ITrackTarget GetRootAsITrackTarget(ByteBuffer _bb)
	{
		return GetRootAsITrackTarget(_bb, default);
	}

	public static ITrackTarget GetRootAsITrackTarget(ByteBuffer _bb, ITrackTarget obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITrackTarget __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? TrackType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ITrackCaptureVisions TrackTypeAsITrackCaptureVisions()
	{
		return this.TrackType<ITrackCaptureVisions>().Value;
	}

	public ITrackEntities TrackTypeAsITrackEntities()
	{
		return this.TrackType<ITrackEntities>().Value;
	}

	public ITrackEntityGroup TrackTypeAsITrackEntityGroup()
	{
		return this.TrackType<ITrackEntityGroup>().Value;
	}

	public ITrackLevelPlay TrackTypeAsITrackLevelPlay()
	{
		return this.TrackType<ITrackLevelPlay>().Value;
	}

	public ITrackLocations TrackTypeAsITrackLocations()
	{
		return this.TrackType<ITrackLocations>().Value;
	}
}
