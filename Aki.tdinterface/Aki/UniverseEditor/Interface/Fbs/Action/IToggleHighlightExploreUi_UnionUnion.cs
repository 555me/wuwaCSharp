using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IToggleHighlightExploreUi_UnionUnion
{
	public IToggleHighlightExploreUi_Union Type { get; set; }

	public object Value { get; set; }

	public IToggleHighlightExploreUi_UnionUnion()
	{
		Type = IToggleHighlightExploreUi_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IToggleHighlightExploreUiT AsIToggleHighlightExploreUi()
	{
		return As<IToggleHighlightExploreUiT>();
	}

	public static IToggleHighlightExploreUi_UnionUnion FromIToggleHighlightExploreUi(IToggleHighlightExploreUiT _itogglehighlightexploreui)
	{
		return new IToggleHighlightExploreUi_UnionUnion
		{
			Type = IToggleHighlightExploreUi_Union.IToggleHighlightExploreUi,
			Value = _itogglehighlightexploreui
		};
	}

	public IShowHighlightExploreSkillIconT AsIShowHighlightExploreSkillIcon()
	{
		return As<IShowHighlightExploreSkillIconT>();
	}

	public static IToggleHighlightExploreUi_UnionUnion FromIShowHighlightExploreSkillIcon(IShowHighlightExploreSkillIconT _ishowhighlightexploreskillicon)
	{
		return new IToggleHighlightExploreUi_UnionUnion
		{
			Type = IToggleHighlightExploreUi_Union.IShowHighlightExploreSkillIcon,
			Value = _ishowhighlightexploreskillicon
		};
	}

	public IHideHighlightExploreSkillIconT AsIHideHighlightExploreSkillIcon()
	{
		return As<IHideHighlightExploreSkillIconT>();
	}

	public static IToggleHighlightExploreUi_UnionUnion FromIHideHighlightExploreSkillIcon(IHideHighlightExploreSkillIconT _ihidehighlightexploreskillicon)
	{
		return new IToggleHighlightExploreUi_UnionUnion
		{
			Type = IToggleHighlightExploreUi_Union.IHideHighlightExploreSkillIcon,
			Value = _ihidehighlightexploreskillicon
		};
	}

	public IToggleAndHighlightItemT AsIToggleAndHighlightItem()
	{
		return As<IToggleAndHighlightItemT>();
	}

	public static IToggleHighlightExploreUi_UnionUnion FromIToggleAndHighlightItem(IToggleAndHighlightItemT _itoggleandhighlightitem)
	{
		return new IToggleHighlightExploreUi_UnionUnion
		{
			Type = IToggleHighlightExploreUi_Union.IToggleAndHighlightItem,
			Value = _itoggleandhighlightitem
		};
	}

	public static int Pack(FlatBufferBuilder builder, IToggleHighlightExploreUi_UnionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IToggleHighlightExploreUi_Union.IToggleHighlightExploreUi => IToggleHighlightExploreUi.Pack(builder, _o.AsIToggleHighlightExploreUi()).Value, 
			IToggleHighlightExploreUi_Union.IShowHighlightExploreSkillIcon => IShowHighlightExploreSkillIcon.Pack(builder, _o.AsIShowHighlightExploreSkillIcon()).Value, 
			IToggleHighlightExploreUi_Union.IHideHighlightExploreSkillIcon => IHideHighlightExploreSkillIcon.Pack(builder, _o.AsIHideHighlightExploreSkillIcon()).Value, 
			IToggleHighlightExploreUi_Union.IToggleAndHighlightItem => IToggleAndHighlightItem.Pack(builder, _o.AsIToggleAndHighlightItem()).Value, 
			_ => 0, 
		};
	}
}
