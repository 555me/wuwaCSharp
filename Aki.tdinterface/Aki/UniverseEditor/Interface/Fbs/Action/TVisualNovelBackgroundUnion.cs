using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TVisualNovelBackgroundUnion
{
	public TVisualNovelBackground Type { get; set; }

	public object Value { get; set; }

	public TVisualNovelBackgroundUnion()
	{
		Type = TVisualNovelBackground.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IVisualNovelBackgroundCleanT AsIVisualNovelBackgroundClean()
	{
		return As<IVisualNovelBackgroundCleanT>();
	}

	public static TVisualNovelBackgroundUnion FromIVisualNovelBackgroundClean(IVisualNovelBackgroundCleanT _ivisualnovelbackgroundclean)
	{
		return new TVisualNovelBackgroundUnion
		{
			Type = TVisualNovelBackground.IVisualNovelBackgroundClean,
			Value = _ivisualnovelbackgroundclean
		};
	}

	public IVisualNovelBackgroundLoadT AsIVisualNovelBackgroundLoad()
	{
		return As<IVisualNovelBackgroundLoadT>();
	}

	public static TVisualNovelBackgroundUnion FromIVisualNovelBackgroundLoad(IVisualNovelBackgroundLoadT _ivisualnovelbackgroundload)
	{
		return new TVisualNovelBackgroundUnion
		{
			Type = TVisualNovelBackground.IVisualNovelBackgroundLoad,
			Value = _ivisualnovelbackgroundload
		};
	}

	public static int Pack(FlatBufferBuilder builder, TVisualNovelBackgroundUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TVisualNovelBackground.IVisualNovelBackgroundClean => IVisualNovelBackgroundClean.Pack(builder, _o.AsIVisualNovelBackgroundClean()).Value, 
			TVisualNovelBackground.IVisualNovelBackgroundLoad => IVisualNovelBackgroundLoad.Pack(builder, _o.AsIVisualNovelBackgroundLoad()).Value, 
			_ => 0, 
		};
	}
}
