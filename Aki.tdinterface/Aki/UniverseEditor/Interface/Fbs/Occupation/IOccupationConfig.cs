using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Occupation;

public struct IOccupationConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string Id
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

	public EOccupationType OccupationType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EOccupationType.Npc;
			}
			return (EOccupationType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string NameStringKey
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string Name
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public TOccupationData OccupationDataType
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return TOccupationData.NONE;
			}
			return (TOccupationData)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IOccupationConfig GetRootAsIOccupationConfig(ByteBuffer _bb)
	{
		return GetRootAsIOccupationConfig(_bb, default);
	}

	public static IOccupationConfig GetRootAsIOccupationConfig(ByteBuffer _bb, IOccupationConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IOccupationConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? OccupationData<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IAreaOccupationData OccupationDataAsIAreaOccupationData()
	{
		return this.OccupationData<IAreaOccupationData>().Value;
	}

	public IClosedSegmentOccupationData OccupationDataAsIClosedSegmentOccupationData()
	{
		return this.OccupationData<IClosedSegmentOccupationData>().Value;
	}

	public INpcOccupationData OccupationDataAsINpcOccupationData()
	{
		return this.OccupationData<INpcOccupationData>().Value;
	}

	public IScreenResourceOccupationData OccupationDataAsIScreenResourceOccupationData()
	{
		return this.OccupationData<IScreenResourceOccupationData>().Value;
	}

	public ISeasonRotationOccupationData OccupationDataAsISeasonRotationOccupationData()
	{
		return this.OccupationData<ISeasonRotationOccupationData>().Value;
	}

	public ISilentAreaOccupationData OccupationDataAsISilentAreaOccupationData()
	{
		return this.OccupationData<ISilentAreaOccupationData>().Value;
	}

	public ITimeOccupationData OccupationDataAsITimeOccupationData()
	{
		return this.OccupationData<ITimeOccupationData>().Value;
	}
}
