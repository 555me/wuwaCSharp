using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TProceduralVisualUnion
{
	public TProceduralVisual Type { get; set; }

	public object Value { get; set; }

	public TProceduralVisualUnion()
	{
		Type = TProceduralVisual.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IProceduralVisualLookAtT AsIProceduralVisualLookAt()
	{
		return As<IProceduralVisualLookAtT>();
	}

	public static TProceduralVisualUnion FromIProceduralVisualLookAt(IProceduralVisualLookAtT _iproceduralvisuallookat)
	{
		return new TProceduralVisualUnion
		{
			Type = TProceduralVisual.IProceduralVisualLookAt,
			Value = _iproceduralvisuallookat
		};
	}

	public ISearchlightRotateT AsISearchlightRotate()
	{
		return As<ISearchlightRotateT>();
	}

	public static TProceduralVisualUnion FromISearchlightRotate(ISearchlightRotateT _isearchlightrotate)
	{
		return new TProceduralVisualUnion
		{
			Type = TProceduralVisual.ISearchlightRotate,
			Value = _isearchlightrotate
		};
	}

	public static int Pack(FlatBufferBuilder builder, TProceduralVisualUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TProceduralVisual.IProceduralVisualLookAt => IProceduralVisualLookAt.Pack(builder, _o.AsIProceduralVisualLookAt()).Value, 
			TProceduralVisual.ISearchlightRotate => ISearchlightRotate.Pack(builder, _o.AsISearchlightRotate()).Value, 
			_ => 0, 
		};
	}
}
