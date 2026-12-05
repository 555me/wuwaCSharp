using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public class NavigationPhantomManageConfigGridBig : NavigationButton
{
	public NavigationPhantomManageConfigGridBig(ULGUIBehaviour selectable, string type, List<string> paramList)
		: base(selectable, type, paramList)
	{
	}

	protected override void OnStart()
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		if (PanelHandle?.GetType() == ESpecialPanelHandleDefine.PhantomManageConfig)
		{
			PhantomManageConfigPanelHandle phantomManageConfigPanelHandle = PanelHandle as PhantomManageConfigPanelHandle;
			AActor val = Listener?.LayoutActor;
			TWeakObjectPtr<UUIItem> rootUIComp = Selectable.RootUIComp;
			if (phantomManageConfigPanelHandle != null && Listener != null && val != null)
			{
				phantomManageConfigPanelHandle.AddNavigationListener(val, Listener, TWeakObjectPtr<UUIItem>.op_Implicit(rootUIComp));
			}
		}
	}

	protected override void OnButtonClick()
	{
		PhantomManageConfigPanelHandle phantomManageConfigPanelHandle = PanelHandle as PhantomManageConfigPanelHandle;
		AActor val = Listener?.LayoutActor;
		if (phantomManageConfigPanelHandle != null && Listener != null && val != null)
		{
			phantomManageConfigPanelHandle.FindNextFocusListener(val, Listener);
		}
	}
}
