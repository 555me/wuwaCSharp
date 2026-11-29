using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IProceduralVisualBase_UnionUnion
{
	public IProceduralVisualBase_Union Type { get; set; }

	public object Value { get; set; }

	public IProceduralVisualBase_UnionUnion()
	{
		Type = IProceduralVisualBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IProceduralVisualBaseT AsIProceduralVisualBase()
	{
		return As<IProceduralVisualBaseT>();
	}

	public static IProceduralVisualBase_UnionUnion FromIProceduralVisualBase(IProceduralVisualBaseT _iproceduralvisualbase)
	{
		return new IProceduralVisualBase_UnionUnion
		{
			Type = IProceduralVisualBase_Union.IProceduralVisualBase,
			Value = _iproceduralvisualbase
		};
	}

	public IProceduralVisualLookAtT AsIProceduralVisualLookAt()
	{
		return As<IProceduralVisualLookAtT>();
	}

	public static IProceduralVisualBase_UnionUnion FromIProceduralVisualLookAt(IProceduralVisualLookAtT _iproceduralvisuallookat)
	{
		return new IProceduralVisualBase_UnionUnion
		{
			Type = IProceduralVisualBase_Union.IProceduralVisualLookAt,
			Value = _iproceduralvisuallookat
		};
	}

	public ISearchlightRotateT AsISearchlightRotate()
	{
		return As<ISearchlightRotateT>();
	}

	public static IProceduralVisualBase_UnionUnion FromISearchlightRotate(ISearchlightRotateT _isearchlightrotate)
	{
		return new IProceduralVisualBase_UnionUnion
		{
			Type = IProceduralVisualBase_Union.ISearchlightRotate,
			Value = _isearchlightrotate
		};
	}

	public static int Pack(FlatBufferBuilder builder, IProceduralVisualBase_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IProceduralVisualBase_Union.IProceduralVisualBase => IProceduralVisualBase.Pack(builder, _o.AsIProceduralVisualBase()).Value, 
			IProceduralVisualBase_Union.IProceduralVisualLookAt => IProceduralVisualLookAt.Pack(builder, _o.AsIProceduralVisualLookAt()).Value, 
			IProceduralVisualBase_Union.ISearchlightRotate => ISearchlightRotate.Pack(builder, _o.AsISearchlightRotate()).Value, 
			_ => 0, 
		};
	}
}
