using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVisualNovelOptionGroupConfigBase_UnionUnion
{
	public IVisualNovelOptionGroupConfigBase_Union Type { get; set; }

	public object Value { get; set; }

	public IVisualNovelOptionGroupConfigBase_UnionUnion()
	{
		Type = IVisualNovelOptionGroupConfigBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IVisualNovelOptionGroupConfigBaseT AsIVisualNovelOptionGroupConfigBase()
	{
		return As<IVisualNovelOptionGroupConfigBaseT>();
	}

	public static IVisualNovelOptionGroupConfigBase_UnionUnion FromIVisualNovelOptionGroupConfigBase(IVisualNovelOptionGroupConfigBaseT _ivisualnoveloptiongroupconfigbase)
	{
		return new IVisualNovelOptionGroupConfigBase_UnionUnion
		{
			Type = IVisualNovelOptionGroupConfigBase_Union.IVisualNovelOptionGroupConfigBase,
			Value = _ivisualnoveloptiongroupconfigbase
		};
	}

	public IVisualNovelOptionGroupNormalT AsIVisualNovelOptionGroupNormal()
	{
		return As<IVisualNovelOptionGroupNormalT>();
	}

	public static IVisualNovelOptionGroupConfigBase_UnionUnion FromIVisualNovelOptionGroupNormal(IVisualNovelOptionGroupNormalT _ivisualnoveloptiongroupnormal)
	{
		return new IVisualNovelOptionGroupConfigBase_UnionUnion
		{
			Type = IVisualNovelOptionGroupConfigBase_Union.IVisualNovelOptionGroupNormal,
			Value = _ivisualnoveloptiongroupnormal
		};
	}

	public IVisualNovelOptionGroupFullScreenT AsIVisualNovelOptionGroupFullScreen()
	{
		return As<IVisualNovelOptionGroupFullScreenT>();
	}

	public static IVisualNovelOptionGroupConfigBase_UnionUnion FromIVisualNovelOptionGroupFullScreen(IVisualNovelOptionGroupFullScreenT _ivisualnoveloptiongroupfullscreen)
	{
		return new IVisualNovelOptionGroupConfigBase_UnionUnion
		{
			Type = IVisualNovelOptionGroupConfigBase_Union.IVisualNovelOptionGroupFullScreen,
			Value = _ivisualnoveloptiongroupfullscreen
		};
	}

	public static int Pack(FlatBufferBuilder builder, IVisualNovelOptionGroupConfigBase_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IVisualNovelOptionGroupConfigBase_Union.IVisualNovelOptionGroupConfigBase => IVisualNovelOptionGroupConfigBase.Pack(builder, _o.AsIVisualNovelOptionGroupConfigBase()).Value, 
			IVisualNovelOptionGroupConfigBase_Union.IVisualNovelOptionGroupNormal => IVisualNovelOptionGroupNormal.Pack(builder, _o.AsIVisualNovelOptionGroupNormal()).Value, 
			IVisualNovelOptionGroupConfigBase_Union.IVisualNovelOptionGroupFullScreen => IVisualNovelOptionGroupFullScreen.Pack(builder, _o.AsIVisualNovelOptionGroupFullScreen()).Value, 
			_ => 0, 
		};
	}
}
