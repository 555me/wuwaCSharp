using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISceneUiSubtitleStyleBase_UnionUnion
{
	public ISceneUiSubtitleStyleBase_Union Type { get; set; }

	public object Value { get; set; }

	public ISceneUiSubtitleStyleBase_UnionUnion()
	{
		Type = ISceneUiSubtitleStyleBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISceneUiSubtitleStyleBaseT AsISceneUiSubtitleStyleBase()
	{
		return As<ISceneUiSubtitleStyleBaseT>();
	}

	public static ISceneUiSubtitleStyleBase_UnionUnion FromISceneUiSubtitleStyleBase(ISceneUiSubtitleStyleBaseT _isceneuisubtitlestylebase)
	{
		return new ISceneUiSubtitleStyleBase_UnionUnion
		{
			Type = ISceneUiSubtitleStyleBase_Union.ISceneUiSubtitleStyleBase,
			Value = _isceneuisubtitlestylebase
		};
	}

	public ISceneUiSubtitleScatterT AsISceneUiSubtitleScatter()
	{
		return As<ISceneUiSubtitleScatterT>();
	}

	public static ISceneUiSubtitleStyleBase_UnionUnion FromISceneUiSubtitleScatter(ISceneUiSubtitleScatterT _isceneuisubtitlescatter)
	{
		return new ISceneUiSubtitleStyleBase_UnionUnion
		{
			Type = ISceneUiSubtitleStyleBase_Union.ISceneUiSubtitleScatter,
			Value = _isceneuisubtitlescatter
		};
	}

	public ISceneUiSubtitleAppearT AsISceneUiSubtitleAppear()
	{
		return As<ISceneUiSubtitleAppearT>();
	}

	public static ISceneUiSubtitleStyleBase_UnionUnion FromISceneUiSubtitleAppear(ISceneUiSubtitleAppearT _isceneuisubtitleappear)
	{
		return new ISceneUiSubtitleStyleBase_UnionUnion
		{
			Type = ISceneUiSubtitleStyleBase_Union.ISceneUiSubtitleAppear,
			Value = _isceneuisubtitleappear
		};
	}

	public static int Pack(FlatBufferBuilder builder, ISceneUiSubtitleStyleBase_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ISceneUiSubtitleStyleBase_Union.ISceneUiSubtitleStyleBase => ISceneUiSubtitleStyleBase.Pack(builder, _o.AsISceneUiSubtitleStyleBase()).Value, 
			ISceneUiSubtitleStyleBase_Union.ISceneUiSubtitleScatter => ISceneUiSubtitleScatter.Pack(builder, _o.AsISceneUiSubtitleScatter()).Value, 
			ISceneUiSubtitleStyleBase_Union.ISceneUiSubtitleAppear => ISceneUiSubtitleAppear.Pack(builder, _o.AsISceneUiSubtitleAppear()).Value, 
			_ => 0, 
		};
	}
}
