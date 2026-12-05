using System;

namespace CSharpScript.Game.Ui;

public class TUiTsInfo
{
	public readonly EUiViewName ViewName;

	public readonly string ResourceId;

	public readonly ESourceType SourceType;

	public TUiViewCtor? CreateUiView { get; }

	public TUiTsInfo(EUiViewName viewName, string resourceId, ESourceType sourceType = ESourceType.Normal)
	{
		ViewName = viewName;
		ResourceId = resourceId;
		SourceType = sourceType;
		CreateUiView = UiViewFactory.Create;
	}

	public TUiTsInfo(EUiViewName viewName, Type viewType, string resourceId, ESourceType sourceType = ESourceType.Normal, TUiViewCtor? ctor = null)
	{
		ViewName = viewName;
		ResourceId = resourceId;
		SourceType = sourceType;
		CreateUiView = ctor ?? UiViewFactory.ResolveLegacyFactory(viewType);
	}
}
