using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TSceneUiSubtitleStyleUnion
{
	public TSceneUiSubtitleStyle Type { get; set; }

	public object Value { get; set; }

	public TSceneUiSubtitleStyleUnion()
	{
		Type = TSceneUiSubtitleStyle.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISceneUiSubtitleAppearT AsISceneUiSubtitleAppear()
	{
		return As<ISceneUiSubtitleAppearT>();
	}

	public static TSceneUiSubtitleStyleUnion FromISceneUiSubtitleAppear(ISceneUiSubtitleAppearT _isceneuisubtitleappear)
	{
		return new TSceneUiSubtitleStyleUnion
		{
			Type = TSceneUiSubtitleStyle.ISceneUiSubtitleAppear,
			Value = _isceneuisubtitleappear
		};
	}

	public ISceneUiSubtitleScatterT AsISceneUiSubtitleScatter()
	{
		return As<ISceneUiSubtitleScatterT>();
	}

	public static TSceneUiSubtitleStyleUnion FromISceneUiSubtitleScatter(ISceneUiSubtitleScatterT _isceneuisubtitlescatter)
	{
		return new TSceneUiSubtitleStyleUnion
		{
			Type = TSceneUiSubtitleStyle.ISceneUiSubtitleScatter,
			Value = _isceneuisubtitlescatter
		};
	}

	public static int Pack(FlatBufferBuilder builder, TSceneUiSubtitleStyleUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TSceneUiSubtitleStyle.ISceneUiSubtitleAppear => ISceneUiSubtitleAppear.Pack(builder, _o.AsISceneUiSubtitleAppear()).Value, 
			TSceneUiSubtitleStyle.ISceneUiSubtitleScatter => ISceneUiSubtitleScatter.Pack(builder, _o.AsISceneUiSubtitleScatter()).Value, 
			_ => 0, 
		};
	}
}
