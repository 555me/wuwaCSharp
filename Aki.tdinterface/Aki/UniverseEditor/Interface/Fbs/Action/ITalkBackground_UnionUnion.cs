using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITalkBackground_UnionUnion
{
	public ITalkBackground_Union Type { get; set; }

	public object Value { get; set; }

	public ITalkBackground_UnionUnion()
	{
		Type = ITalkBackground_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ITalkBackgroundT AsITalkBackground()
	{
		return As<ITalkBackgroundT>();
	}

	public static ITalkBackground_UnionUnion FromITalkBackground(ITalkBackgroundT _italkbackground)
	{
		return new ITalkBackground_UnionUnion
		{
			Type = ITalkBackground_Union.ITalkBackground,
			Value = _italkbackground
		};
	}

	public ITalkBackgroundCleanT AsITalkBackgroundClean()
	{
		return As<ITalkBackgroundCleanT>();
	}

	public static ITalkBackground_UnionUnion FromITalkBackgroundClean(ITalkBackgroundCleanT _italkbackgroundclean)
	{
		return new ITalkBackground_UnionUnion
		{
			Type = ITalkBackground_Union.ITalkBackgroundClean,
			Value = _italkbackgroundclean
		};
	}

	public ITalkBackgroundImageT AsITalkBackgroundImage()
	{
		return As<ITalkBackgroundImageT>();
	}

	public static ITalkBackground_UnionUnion FromITalkBackgroundImage(ITalkBackgroundImageT _italkbackgroundimage)
	{
		return new ITalkBackground_UnionUnion
		{
			Type = ITalkBackground_Union.ITalkBackgroundImage,
			Value = _italkbackgroundimage
		};
	}

	public ITalkBackgroundImageByMcGenderT AsITalkBackgroundImageByMcGender()
	{
		return As<ITalkBackgroundImageByMcGenderT>();
	}

	public static ITalkBackground_UnionUnion FromITalkBackgroundImageByMcGender(ITalkBackgroundImageByMcGenderT _italkbackgroundimagebymcgender)
	{
		return new ITalkBackground_UnionUnion
		{
			Type = ITalkBackground_Union.ITalkBackgroundImageByMcGender,
			Value = _italkbackgroundimagebymcgender
		};
	}

	public ITalkBackgroundSpineImageT AsITalkBackgroundSpineImage()
	{
		return As<ITalkBackgroundSpineImageT>();
	}

	public static ITalkBackground_UnionUnion FromITalkBackgroundSpineImage(ITalkBackgroundSpineImageT _italkbackgroundspineimage)
	{
		return new ITalkBackground_UnionUnion
		{
			Type = ITalkBackground_Union.ITalkBackgroundSpineImage,
			Value = _italkbackgroundspineimage
		};
	}

	public ITalkBackgroundIconT AsITalkBackgroundIcon()
	{
		return As<ITalkBackgroundIconT>();
	}

	public static ITalkBackground_UnionUnion FromITalkBackgroundIcon(ITalkBackgroundIconT _italkbackgroundicon)
	{
		return new ITalkBackground_UnionUnion
		{
			Type = ITalkBackground_Union.ITalkBackgroundIcon,
			Value = _italkbackgroundicon
		};
	}

	public static int Pack(FlatBufferBuilder builder, ITalkBackground_UnionUnion _o)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ITalkBackground_Union.ITalkBackground => ITalkBackground.Pack(builder, _o.AsITalkBackground()).Value, 
			ITalkBackground_Union.ITalkBackgroundClean => ITalkBackgroundClean.Pack(builder, _o.AsITalkBackgroundClean()).Value, 
			ITalkBackground_Union.ITalkBackgroundImage => ITalkBackgroundImage.Pack(builder, _o.AsITalkBackgroundImage()).Value, 
			ITalkBackground_Union.ITalkBackgroundImageByMcGender => ITalkBackgroundImageByMcGender.Pack(builder, _o.AsITalkBackgroundImageByMcGender()).Value, 
			ITalkBackground_Union.ITalkBackgroundSpineImage => ITalkBackgroundSpineImage.Pack(builder, _o.AsITalkBackgroundSpineImage()).Value, 
			ITalkBackground_Union.ITalkBackgroundIcon => ITalkBackgroundIcon.Pack(builder, _o.AsITalkBackgroundIcon()).Value, 
			_ => 0, 
		};
	}
}
