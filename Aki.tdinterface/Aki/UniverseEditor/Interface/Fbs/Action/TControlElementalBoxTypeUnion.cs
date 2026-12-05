using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TControlElementalBoxTypeUnion
{
	public TControlElementalBoxType Type { get; set; }

	public object Value { get; set; }

	public TControlElementalBoxTypeUnion()
	{
		Type = TControlElementalBoxType.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IControlElementalBoxCaptureT AsIControlElementalBoxCapture()
	{
		return As<IControlElementalBoxCaptureT>();
	}

	public static TControlElementalBoxTypeUnion FromIControlElementalBoxCapture(IControlElementalBoxCaptureT _icontrolelementalboxcapture)
	{
		return new TControlElementalBoxTypeUnion
		{
			Type = TControlElementalBoxType.IControlElementalBoxCapture,
			Value = _icontrolelementalboxcapture
		};
	}

	public IControlElementalBoxReturnT AsIControlElementalBoxReturn()
	{
		return As<IControlElementalBoxReturnT>();
	}

	public static TControlElementalBoxTypeUnion FromIControlElementalBoxReturn(IControlElementalBoxReturnT _icontrolelementalboxreturn)
	{
		return new TControlElementalBoxTypeUnion
		{
			Type = TControlElementalBoxType.IControlElementalBoxReturn,
			Value = _icontrolelementalboxreturn
		};
	}

	public static int Pack(FlatBufferBuilder builder, TControlElementalBoxTypeUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TControlElementalBoxType.IControlElementalBoxCapture => IControlElementalBoxCapture.Pack(builder, _o.AsIControlElementalBoxCapture()).Value, 
			TControlElementalBoxType.IControlElementalBoxReturn => IControlElementalBoxReturn.Pack(builder, _o.AsIControlElementalBoxReturn()).Value, 
			_ => 0, 
		};
	}
}
