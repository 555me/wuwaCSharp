using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TVisualNovelOptionGroupConfigUnion
{
	public TVisualNovelOptionGroupConfig Type { get; set; }

	public object Value { get; set; }

	public TVisualNovelOptionGroupConfigUnion()
	{
		Type = TVisualNovelOptionGroupConfig.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IVisualNovelOptionGroupFullScreenT AsIVisualNovelOptionGroupFullScreen()
	{
		return As<IVisualNovelOptionGroupFullScreenT>();
	}

	public static TVisualNovelOptionGroupConfigUnion FromIVisualNovelOptionGroupFullScreen(IVisualNovelOptionGroupFullScreenT _ivisualnoveloptiongroupfullscreen)
	{
		return new TVisualNovelOptionGroupConfigUnion
		{
			Type = TVisualNovelOptionGroupConfig.IVisualNovelOptionGroupFullScreen,
			Value = _ivisualnoveloptiongroupfullscreen
		};
	}

	public IVisualNovelOptionGroupNormalT AsIVisualNovelOptionGroupNormal()
	{
		return As<IVisualNovelOptionGroupNormalT>();
	}

	public static TVisualNovelOptionGroupConfigUnion FromIVisualNovelOptionGroupNormal(IVisualNovelOptionGroupNormalT _ivisualnoveloptiongroupnormal)
	{
		return new TVisualNovelOptionGroupConfigUnion
		{
			Type = TVisualNovelOptionGroupConfig.IVisualNovelOptionGroupNormal,
			Value = _ivisualnoveloptiongroupnormal
		};
	}

	public static int Pack(FlatBufferBuilder builder, TVisualNovelOptionGroupConfigUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TVisualNovelOptionGroupConfig.IVisualNovelOptionGroupFullScreen => IVisualNovelOptionGroupFullScreen.Pack(builder, _o.AsIVisualNovelOptionGroupFullScreen()).Value, 
			TVisualNovelOptionGroupConfig.IVisualNovelOptionGroupNormal => IVisualNovelOptionGroupNormal.Pack(builder, _o.AsIVisualNovelOptionGroupNormal()).Value, 
			_ => 0, 
		};
	}
}
