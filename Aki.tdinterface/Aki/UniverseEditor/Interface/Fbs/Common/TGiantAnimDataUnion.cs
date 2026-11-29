using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class TGiantAnimDataUnion
{
	public TGiantAnimData Type { get; set; }

	public object Value { get; set; }

	public TGiantAnimDataUnion()
	{
		Type = TGiantAnimData.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IGiantIdleAnimDataT AsIGiantIdleAnimData()
	{
		return As<IGiantIdleAnimDataT>();
	}

	public static TGiantAnimDataUnion FromIGiantIdleAnimData(IGiantIdleAnimDataT _igiantidleanimdata)
	{
		return new TGiantAnimDataUnion
		{
			Type = TGiantAnimData.IGiantIdleAnimData,
			Value = _igiantidleanimdata
		};
	}

	public IGiantSpecialAnimDataT AsIGiantSpecialAnimData()
	{
		return As<IGiantSpecialAnimDataT>();
	}

	public static TGiantAnimDataUnion FromIGiantSpecialAnimData(IGiantSpecialAnimDataT _igiantspecialanimdata)
	{
		return new TGiantAnimDataUnion
		{
			Type = TGiantAnimData.IGiantSpecialAnimData,
			Value = _igiantspecialanimdata
		};
	}

	public static int Pack(FlatBufferBuilder builder, TGiantAnimDataUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TGiantAnimData.IGiantIdleAnimData => IGiantIdleAnimData.Pack(builder, _o.AsIGiantIdleAnimData()).Value, 
			TGiantAnimData.IGiantSpecialAnimData => IGiantSpecialAnimData.Pack(builder, _o.AsIGiantSpecialAnimData()).Value, 
			_ => 0, 
		};
	}
}
