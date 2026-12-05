using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFadeBackgroundUiPrefabType_UnionUnion
{
	public IFadeBackgroundUiPrefabType_Union Type { get; set; }

	public object Value { get; set; }

	public IFadeBackgroundUiPrefabType_UnionUnion()
	{
		Type = IFadeBackgroundUiPrefabType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IFadeBackgroundUiPrefabTypeT AsIFadeBackgroundUiPrefabType()
	{
		return As<IFadeBackgroundUiPrefabTypeT>();
	}

	public static IFadeBackgroundUiPrefabType_UnionUnion FromIFadeBackgroundUiPrefabType(IFadeBackgroundUiPrefabTypeT _ifadebackgrounduiprefabtype)
	{
		return new IFadeBackgroundUiPrefabType_UnionUnion
		{
			Type = IFadeBackgroundUiPrefabType_Union.IFadeBackgroundUiPrefabType,
			Value = _ifadebackgrounduiprefabtype
		};
	}

	public IFadeBackgroundUiPrefabBlackScreenWhiteTextT AsIFadeBackgroundUiPrefabBlackScreenWhiteText()
	{
		return As<IFadeBackgroundUiPrefabBlackScreenWhiteTextT>();
	}

	public static IFadeBackgroundUiPrefabType_UnionUnion FromIFadeBackgroundUiPrefabBlackScreenWhiteText(IFadeBackgroundUiPrefabBlackScreenWhiteTextT _ifadebackgrounduiprefabblackscreenwhitetext)
	{
		return new IFadeBackgroundUiPrefabType_UnionUnion
		{
			Type = IFadeBackgroundUiPrefabType_Union.IFadeBackgroundUiPrefabBlackScreenWhiteText,
			Value = _ifadebackgrounduiprefabblackscreenwhitetext
		};
	}

	public static int Pack(FlatBufferBuilder builder, IFadeBackgroundUiPrefabType_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IFadeBackgroundUiPrefabType_Union.IFadeBackgroundUiPrefabType => IFadeBackgroundUiPrefabType.Pack(builder, _o.AsIFadeBackgroundUiPrefabType()).Value, 
			IFadeBackgroundUiPrefabType_Union.IFadeBackgroundUiPrefabBlackScreenWhiteText => IFadeBackgroundUiPrefabBlackScreenWhiteText.Pack(builder, _o.AsIFadeBackgroundUiPrefabBlackScreenWhiteText()).Value, 
			_ => 0, 
		};
	}
}
