using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IControlElementalBoxTypeBase_UnionUnion
{
	public IControlElementalBoxTypeBase_Union Type { get; set; }

	public object Value { get; set; }

	public IControlElementalBoxTypeBase_UnionUnion()
	{
		Type = IControlElementalBoxTypeBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IControlElementalBoxTypeBaseT AsIControlElementalBoxTypeBase()
	{
		return As<IControlElementalBoxTypeBaseT>();
	}

	public static IControlElementalBoxTypeBase_UnionUnion FromIControlElementalBoxTypeBase(IControlElementalBoxTypeBaseT _icontrolelementalboxtypebase)
	{
		return new IControlElementalBoxTypeBase_UnionUnion
		{
			Type = IControlElementalBoxTypeBase_Union.IControlElementalBoxTypeBase,
			Value = _icontrolelementalboxtypebase
		};
	}

	public IControlElementalBoxCaptureT AsIControlElementalBoxCapture()
	{
		return As<IControlElementalBoxCaptureT>();
	}

	public static IControlElementalBoxTypeBase_UnionUnion FromIControlElementalBoxCapture(IControlElementalBoxCaptureT _icontrolelementalboxcapture)
	{
		return new IControlElementalBoxTypeBase_UnionUnion
		{
			Type = IControlElementalBoxTypeBase_Union.IControlElementalBoxCapture,
			Value = _icontrolelementalboxcapture
		};
	}

	public IControlElementalBoxReturnT AsIControlElementalBoxReturn()
	{
		return As<IControlElementalBoxReturnT>();
	}

	public static IControlElementalBoxTypeBase_UnionUnion FromIControlElementalBoxReturn(IControlElementalBoxReturnT _icontrolelementalboxreturn)
	{
		return new IControlElementalBoxTypeBase_UnionUnion
		{
			Type = IControlElementalBoxTypeBase_Union.IControlElementalBoxReturn,
			Value = _icontrolelementalboxreturn
		};
	}

	public static int Pack(FlatBufferBuilder builder, IControlElementalBoxTypeBase_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IControlElementalBoxTypeBase_Union.IControlElementalBoxTypeBase => IControlElementalBoxTypeBase.Pack(builder, _o.AsIControlElementalBoxTypeBase()).Value, 
			IControlElementalBoxTypeBase_Union.IControlElementalBoxCapture => IControlElementalBoxCapture.Pack(builder, _o.AsIControlElementalBoxCapture()).Value, 
			IControlElementalBoxTypeBase_Union.IControlElementalBoxReturn => IControlElementalBoxReturn.Pack(builder, _o.AsIControlElementalBoxReturn()).Value, 
			_ => 0, 
		};
	}
}
