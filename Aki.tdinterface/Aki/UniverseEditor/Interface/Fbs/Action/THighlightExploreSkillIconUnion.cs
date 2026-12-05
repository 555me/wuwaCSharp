using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class THighlightExploreSkillIconUnion
{
	public THighlightExploreSkillIcon Type { get; set; }

	public object Value { get; set; }

	public THighlightExploreSkillIconUnion()
	{
		Type = THighlightExploreSkillIcon.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IHideHighlightExploreSkillIconT AsIHideHighlightExploreSkillIcon()
	{
		return As<IHideHighlightExploreSkillIconT>();
	}

	public static THighlightExploreSkillIconUnion FromIHideHighlightExploreSkillIcon(IHideHighlightExploreSkillIconT _ihidehighlightexploreskillicon)
	{
		return new THighlightExploreSkillIconUnion
		{
			Type = THighlightExploreSkillIcon.IHideHighlightExploreSkillIcon,
			Value = _ihidehighlightexploreskillicon
		};
	}

	public IShowHighlightExploreSkillIconT AsIShowHighlightExploreSkillIcon()
	{
		return As<IShowHighlightExploreSkillIconT>();
	}

	public static THighlightExploreSkillIconUnion FromIShowHighlightExploreSkillIcon(IShowHighlightExploreSkillIconT _ishowhighlightexploreskillicon)
	{
		return new THighlightExploreSkillIconUnion
		{
			Type = THighlightExploreSkillIcon.IShowHighlightExploreSkillIcon,
			Value = _ishowhighlightexploreskillicon
		};
	}

	public IToggleAndHighlightItemT AsIToggleAndHighlightItem()
	{
		return As<IToggleAndHighlightItemT>();
	}

	public static THighlightExploreSkillIconUnion FromIToggleAndHighlightItem(IToggleAndHighlightItemT _itoggleandhighlightitem)
	{
		return new THighlightExploreSkillIconUnion
		{
			Type = THighlightExploreSkillIcon.IToggleAndHighlightItem,
			Value = _itoggleandhighlightitem
		};
	}

	public static int Pack(FlatBufferBuilder builder, THighlightExploreSkillIconUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			THighlightExploreSkillIcon.IHideHighlightExploreSkillIcon => IHideHighlightExploreSkillIcon.Pack(builder, _o.AsIHideHighlightExploreSkillIcon()).Value, 
			THighlightExploreSkillIcon.IShowHighlightExploreSkillIcon => IShowHighlightExploreSkillIcon.Pack(builder, _o.AsIShowHighlightExploreSkillIcon()).Value, 
			THighlightExploreSkillIcon.IToggleAndHighlightItem => IToggleAndHighlightItem.Pack(builder, _o.AsIToggleAndHighlightItem()).Value, 
			_ => 0, 
		};
	}
}
