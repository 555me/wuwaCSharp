using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Occupation;

public class TOccupationDataUnion
{
	public TOccupationData Type { get; set; }

	public object Value { get; set; }

	public TOccupationDataUnion()
	{
		Type = TOccupationData.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IAreaOccupationDataT AsIAreaOccupationData()
	{
		return As<IAreaOccupationDataT>();
	}

	public static TOccupationDataUnion FromIAreaOccupationData(IAreaOccupationDataT _iareaoccupationdata)
	{
		return new TOccupationDataUnion
		{
			Type = TOccupationData.IAreaOccupationData,
			Value = _iareaoccupationdata
		};
	}

	public IClosedSegmentOccupationDataT AsIClosedSegmentOccupationData()
	{
		return As<IClosedSegmentOccupationDataT>();
	}

	public static TOccupationDataUnion FromIClosedSegmentOccupationData(IClosedSegmentOccupationDataT _iclosedsegmentoccupationdata)
	{
		return new TOccupationDataUnion
		{
			Type = TOccupationData.IClosedSegmentOccupationData,
			Value = _iclosedsegmentoccupationdata
		};
	}

	public INpcOccupationDataT AsINpcOccupationData()
	{
		return As<INpcOccupationDataT>();
	}

	public static TOccupationDataUnion FromINpcOccupationData(INpcOccupationDataT _inpcoccupationdata)
	{
		return new TOccupationDataUnion
		{
			Type = TOccupationData.INpcOccupationData,
			Value = _inpcoccupationdata
		};
	}

	public IScreenResourceOccupationDataT AsIScreenResourceOccupationData()
	{
		return As<IScreenResourceOccupationDataT>();
	}

	public static TOccupationDataUnion FromIScreenResourceOccupationData(IScreenResourceOccupationDataT _iscreenresourceoccupationdata)
	{
		return new TOccupationDataUnion
		{
			Type = TOccupationData.IScreenResourceOccupationData,
			Value = _iscreenresourceoccupationdata
		};
	}

	public ISeasonRotationOccupationDataT AsISeasonRotationOccupationData()
	{
		return As<ISeasonRotationOccupationDataT>();
	}

	public static TOccupationDataUnion FromISeasonRotationOccupationData(ISeasonRotationOccupationDataT _iseasonrotationoccupationdata)
	{
		return new TOccupationDataUnion
		{
			Type = TOccupationData.ISeasonRotationOccupationData,
			Value = _iseasonrotationoccupationdata
		};
	}

	public ISilentAreaOccupationDataT AsISilentAreaOccupationData()
	{
		return As<ISilentAreaOccupationDataT>();
	}

	public static TOccupationDataUnion FromISilentAreaOccupationData(ISilentAreaOccupationDataT _isilentareaoccupationdata)
	{
		return new TOccupationDataUnion
		{
			Type = TOccupationData.ISilentAreaOccupationData,
			Value = _isilentareaoccupationdata
		};
	}

	public ITimeOccupationDataT AsITimeOccupationData()
	{
		return As<ITimeOccupationDataT>();
	}

	public static TOccupationDataUnion FromITimeOccupationData(ITimeOccupationDataT _itimeoccupationdata)
	{
		return new TOccupationDataUnion
		{
			Type = TOccupationData.ITimeOccupationData,
			Value = _itimeoccupationdata
		};
	}

	public static int Pack(FlatBufferBuilder builder, TOccupationDataUnion _o)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TOccupationData.IAreaOccupationData => IAreaOccupationData.Pack(builder, _o.AsIAreaOccupationData()).Value, 
			TOccupationData.IClosedSegmentOccupationData => IClosedSegmentOccupationData.Pack(builder, _o.AsIClosedSegmentOccupationData()).Value, 
			TOccupationData.INpcOccupationData => INpcOccupationData.Pack(builder, _o.AsINpcOccupationData()).Value, 
			TOccupationData.IScreenResourceOccupationData => IScreenResourceOccupationData.Pack(builder, _o.AsIScreenResourceOccupationData()).Value, 
			TOccupationData.ISeasonRotationOccupationData => ISeasonRotationOccupationData.Pack(builder, _o.AsISeasonRotationOccupationData()).Value, 
			TOccupationData.ISilentAreaOccupationData => ISilentAreaOccupationData.Pack(builder, _o.AsISilentAreaOccupationData()).Value, 
			TOccupationData.ITimeOccupationData => ITimeOccupationData.Pack(builder, _o.AsITimeOccupationData()).Value, 
			_ => 0, 
		};
	}
}
