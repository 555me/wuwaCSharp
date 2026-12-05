using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Occupation;

public class IOccupationType_UnionUnion
{
	public IOccupationType_Union Type { get; set; }

	public object Value { get; set; }

	public IOccupationType_UnionUnion()
	{
		Type = IOccupationType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IOccupationTypeT AsIOccupationType()
	{
		return As<IOccupationTypeT>();
	}

	public static IOccupationType_UnionUnion FromIOccupationType(IOccupationTypeT _ioccupationtype)
	{
		return new IOccupationType_UnionUnion
		{
			Type = IOccupationType_Union.IOccupationType,
			Value = _ioccupationtype
		};
	}

	public INpcOccupationDataT AsINpcOccupationData()
	{
		return As<INpcOccupationDataT>();
	}

	public static IOccupationType_UnionUnion FromINpcOccupationData(INpcOccupationDataT _inpcoccupationdata)
	{
		return new IOccupationType_UnionUnion
		{
			Type = IOccupationType_Union.INpcOccupationData,
			Value = _inpcoccupationdata
		};
	}

	public IAreaOccupationDataT AsIAreaOccupationData()
	{
		return As<IAreaOccupationDataT>();
	}

	public static IOccupationType_UnionUnion FromIAreaOccupationData(IAreaOccupationDataT _iareaoccupationdata)
	{
		return new IOccupationType_UnionUnion
		{
			Type = IOccupationType_Union.IAreaOccupationData,
			Value = _iareaoccupationdata
		};
	}

	public ISilentAreaOccupationDataT AsISilentAreaOccupationData()
	{
		return As<ISilentAreaOccupationDataT>();
	}

	public static IOccupationType_UnionUnion FromISilentAreaOccupationData(ISilentAreaOccupationDataT _isilentareaoccupationdata)
	{
		return new IOccupationType_UnionUnion
		{
			Type = IOccupationType_Union.ISilentAreaOccupationData,
			Value = _isilentareaoccupationdata
		};
	}

	public IScreenResourceOccupationDataT AsIScreenResourceOccupationData()
	{
		return As<IScreenResourceOccupationDataT>();
	}

	public static IOccupationType_UnionUnion FromIScreenResourceOccupationData(IScreenResourceOccupationDataT _iscreenresourceoccupationdata)
	{
		return new IOccupationType_UnionUnion
		{
			Type = IOccupationType_Union.IScreenResourceOccupationData,
			Value = _iscreenresourceoccupationdata
		};
	}

	public ITimeOccupationDataT AsITimeOccupationData()
	{
		return As<ITimeOccupationDataT>();
	}

	public static IOccupationType_UnionUnion FromITimeOccupationData(ITimeOccupationDataT _itimeoccupationdata)
	{
		return new IOccupationType_UnionUnion
		{
			Type = IOccupationType_Union.ITimeOccupationData,
			Value = _itimeoccupationdata
		};
	}

	public IClosedSegmentOccupationDataT AsIClosedSegmentOccupationData()
	{
		return As<IClosedSegmentOccupationDataT>();
	}

	public static IOccupationType_UnionUnion FromIClosedSegmentOccupationData(IClosedSegmentOccupationDataT _iclosedsegmentoccupationdata)
	{
		return new IOccupationType_UnionUnion
		{
			Type = IOccupationType_Union.IClosedSegmentOccupationData,
			Value = _iclosedsegmentoccupationdata
		};
	}

	public ISeasonRotationOccupationDataT AsISeasonRotationOccupationData()
	{
		return As<ISeasonRotationOccupationDataT>();
	}

	public static IOccupationType_UnionUnion FromISeasonRotationOccupationData(ISeasonRotationOccupationDataT _iseasonrotationoccupationdata)
	{
		return new IOccupationType_UnionUnion
		{
			Type = IOccupationType_Union.ISeasonRotationOccupationData,
			Value = _iseasonrotationoccupationdata
		};
	}

	public static int Pack(FlatBufferBuilder builder, IOccupationType_UnionUnion _o)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IOccupationType_Union.IOccupationType => IOccupationType.Pack(builder, _o.AsIOccupationType()).Value, 
			IOccupationType_Union.INpcOccupationData => INpcOccupationData.Pack(builder, _o.AsINpcOccupationData()).Value, 
			IOccupationType_Union.IAreaOccupationData => IAreaOccupationData.Pack(builder, _o.AsIAreaOccupationData()).Value, 
			IOccupationType_Union.ISilentAreaOccupationData => ISilentAreaOccupationData.Pack(builder, _o.AsISilentAreaOccupationData()).Value, 
			IOccupationType_Union.IScreenResourceOccupationData => IScreenResourceOccupationData.Pack(builder, _o.AsIScreenResourceOccupationData()).Value, 
			IOccupationType_Union.ITimeOccupationData => ITimeOccupationData.Pack(builder, _o.AsITimeOccupationData()).Value, 
			IOccupationType_Union.IClosedSegmentOccupationData => IClosedSegmentOccupationData.Pack(builder, _o.AsIClosedSegmentOccupationData()).Value, 
			IOccupationType_Union.ISeasonRotationOccupationData => ISeasonRotationOccupationData.Pack(builder, _o.AsISeasonRotationOccupationData()).Value, 
			_ => 0, 
		};
	}
}
