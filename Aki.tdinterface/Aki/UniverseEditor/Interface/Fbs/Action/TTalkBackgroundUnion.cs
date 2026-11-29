using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TTalkBackgroundUnion
{
	public TTalkBackground Type { get; set; }

	public object Value { get; set; }

	public TTalkBackgroundUnion()
	{
		Type = TTalkBackground.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ITalkBackgroundCleanT AsITalkBackgroundClean()
	{
		return As<ITalkBackgroundCleanT>();
	}

	public static TTalkBackgroundUnion FromITalkBackgroundClean(ITalkBackgroundCleanT _italkbackgroundclean)
	{
		return new TTalkBackgroundUnion
		{
			Type = TTalkBackground.ITalkBackgroundClean,
			Value = _italkbackgroundclean
		};
	}

	public ITalkBackgroundIconT AsITalkBackgroundIcon()
	{
		return As<ITalkBackgroundIconT>();
	}

	public static TTalkBackgroundUnion FromITalkBackgroundIcon(ITalkBackgroundIconT _italkbackgroundicon)
	{
		return new TTalkBackgroundUnion
		{
			Type = TTalkBackground.ITalkBackgroundIcon,
			Value = _italkbackgroundicon
		};
	}

	public ITalkBackgroundImageT AsITalkBackgroundImage()
	{
		return As<ITalkBackgroundImageT>();
	}

	public static TTalkBackgroundUnion FromITalkBackgroundImage(ITalkBackgroundImageT _italkbackgroundimage)
	{
		return new TTalkBackgroundUnion
		{
			Type = TTalkBackground.ITalkBackgroundImage,
			Value = _italkbackgroundimage
		};
	}

	public ITalkBackgroundImageByMcGenderT AsITalkBackgroundImageByMcGender()
	{
		return As<ITalkBackgroundImageByMcGenderT>();
	}

	public static TTalkBackgroundUnion FromITalkBackgroundImageByMcGender(ITalkBackgroundImageByMcGenderT _italkbackgroundimagebymcgender)
	{
		return new TTalkBackgroundUnion
		{
			Type = TTalkBackground.ITalkBackgroundImageByMcGender,
			Value = _italkbackgroundimagebymcgender
		};
	}

	public ITalkBackgroundSpineImageT AsITalkBackgroundSpineImage()
	{
		return As<ITalkBackgroundSpineImageT>();
	}

	public static TTalkBackgroundUnion FromITalkBackgroundSpineImage(ITalkBackgroundSpineImageT _italkbackgroundspineimage)
	{
		return new TTalkBackgroundUnion
		{
			Type = TTalkBackground.ITalkBackgroundSpineImage,
			Value = _italkbackgroundspineimage
		};
	}

	public static int Pack(FlatBufferBuilder builder, TTalkBackgroundUnion _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TTalkBackground.ITalkBackgroundClean => ITalkBackgroundClean.Pack(builder, _o.AsITalkBackgroundClean()).Value, 
			TTalkBackground.ITalkBackgroundIcon => ITalkBackgroundIcon.Pack(builder, _o.AsITalkBackgroundIcon()).Value, 
			TTalkBackground.ITalkBackgroundImage => ITalkBackgroundImage.Pack(builder, _o.AsITalkBackgroundImage()).Value, 
			TTalkBackground.ITalkBackgroundImageByMcGender => ITalkBackgroundImageByMcGender.Pack(builder, _o.AsITalkBackgroundImageByMcGender()).Value, 
			TTalkBackground.ITalkBackgroundSpineImage => ITalkBackgroundSpineImage.Pack(builder, _o.AsITalkBackgroundSpineImage()).Value, 
			_ => 0, 
		};
	}
}
