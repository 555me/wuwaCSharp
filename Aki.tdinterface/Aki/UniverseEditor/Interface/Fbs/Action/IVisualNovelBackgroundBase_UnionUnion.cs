using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVisualNovelBackgroundBase_UnionUnion
{
	public IVisualNovelBackgroundBase_Union Type { get; set; }

	public object Value { get; set; }

	public IVisualNovelBackgroundBase_UnionUnion()
	{
		Type = IVisualNovelBackgroundBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IVisualNovelBackgroundBaseT AsIVisualNovelBackgroundBase()
	{
		return As<IVisualNovelBackgroundBaseT>();
	}

	public static IVisualNovelBackgroundBase_UnionUnion FromIVisualNovelBackgroundBase(IVisualNovelBackgroundBaseT _ivisualnovelbackgroundbase)
	{
		return new IVisualNovelBackgroundBase_UnionUnion
		{
			Type = IVisualNovelBackgroundBase_Union.IVisualNovelBackgroundBase,
			Value = _ivisualnovelbackgroundbase
		};
	}

	public IVisualNovelBackgroundLoadT AsIVisualNovelBackgroundLoad()
	{
		return As<IVisualNovelBackgroundLoadT>();
	}

	public static IVisualNovelBackgroundBase_UnionUnion FromIVisualNovelBackgroundLoad(IVisualNovelBackgroundLoadT _ivisualnovelbackgroundload)
	{
		return new IVisualNovelBackgroundBase_UnionUnion
		{
			Type = IVisualNovelBackgroundBase_Union.IVisualNovelBackgroundLoad,
			Value = _ivisualnovelbackgroundload
		};
	}

	public IVisualNovelBackgroundCleanT AsIVisualNovelBackgroundClean()
	{
		return As<IVisualNovelBackgroundCleanT>();
	}

	public static IVisualNovelBackgroundBase_UnionUnion FromIVisualNovelBackgroundClean(IVisualNovelBackgroundCleanT _ivisualnovelbackgroundclean)
	{
		return new IVisualNovelBackgroundBase_UnionUnion
		{
			Type = IVisualNovelBackgroundBase_Union.IVisualNovelBackgroundClean,
			Value = _ivisualnovelbackgroundclean
		};
	}

	public static int Pack(FlatBufferBuilder builder, IVisualNovelBackgroundBase_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IVisualNovelBackgroundBase_Union.IVisualNovelBackgroundBase => IVisualNovelBackgroundBase.Pack(builder, _o.AsIVisualNovelBackgroundBase()).Value, 
			IVisualNovelBackgroundBase_Union.IVisualNovelBackgroundLoad => IVisualNovelBackgroundLoad.Pack(builder, _o.AsIVisualNovelBackgroundLoad()).Value, 
			IVisualNovelBackgroundBase_Union.IVisualNovelBackgroundClean => IVisualNovelBackgroundClean.Pack(builder, _o.AsIVisualNovelBackgroundClean()).Value, 
			_ => 0, 
		};
	}
}
