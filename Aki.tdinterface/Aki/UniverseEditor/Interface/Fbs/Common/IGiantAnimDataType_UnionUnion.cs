using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IGiantAnimDataType_UnionUnion
{
	public IGiantAnimDataType_Union Type { get; set; }

	public object Value { get; set; }

	public IGiantAnimDataType_UnionUnion()
	{
		Type = IGiantAnimDataType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IGiantAnimDataTypeT AsIGiantAnimDataType()
	{
		return As<IGiantAnimDataTypeT>();
	}

	public static IGiantAnimDataType_UnionUnion FromIGiantAnimDataType(IGiantAnimDataTypeT _igiantanimdatatype)
	{
		return new IGiantAnimDataType_UnionUnion
		{
			Type = IGiantAnimDataType_Union.IGiantAnimDataType,
			Value = _igiantanimdatatype
		};
	}

	public IGiantIdleAnimDataT AsIGiantIdleAnimData()
	{
		return As<IGiantIdleAnimDataT>();
	}

	public static IGiantAnimDataType_UnionUnion FromIGiantIdleAnimData(IGiantIdleAnimDataT _igiantidleanimdata)
	{
		return new IGiantAnimDataType_UnionUnion
		{
			Type = IGiantAnimDataType_Union.IGiantIdleAnimData,
			Value = _igiantidleanimdata
		};
	}

	public IGiantSpecialAnimDataT AsIGiantSpecialAnimData()
	{
		return As<IGiantSpecialAnimDataT>();
	}

	public static IGiantAnimDataType_UnionUnion FromIGiantSpecialAnimData(IGiantSpecialAnimDataT _igiantspecialanimdata)
	{
		return new IGiantAnimDataType_UnionUnion
		{
			Type = IGiantAnimDataType_Union.IGiantSpecialAnimData,
			Value = _igiantspecialanimdata
		};
	}

	public static int Pack(FlatBufferBuilder builder, IGiantAnimDataType_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IGiantAnimDataType_Union.IGiantAnimDataType => IGiantAnimDataType.Pack(builder, _o.AsIGiantAnimDataType()).Value, 
			IGiantAnimDataType_Union.IGiantIdleAnimData => IGiantIdleAnimData.Pack(builder, _o.AsIGiantIdleAnimData()).Value, 
			IGiantAnimDataType_Union.IGiantSpecialAnimData => IGiantSpecialAnimData.Pack(builder, _o.AsIGiantSpecialAnimData()).Value, 
			_ => 0, 
		};
	}
}
