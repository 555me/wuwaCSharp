using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.MovieMode;

namespace CSharpScript.Game.LevelGamePlay.Guarantee.GuaranteeActions;

public class GuaranteeActionExitMovieMode : GuaranteeActionBase
{
	protected override void OnExecute(ActionParams? @params = null)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		ExitMovieModeParams param = new ExitMovieModeParams
		{
			BlendTime = 1f
		};
		MovieModeController.Instance.ExitMovieMode(param);
		Log.Instance.Info((ELogModule)122, (ELogAuthor)88, "保底退出电影模式", default(ReadOnlySpan<(string, object)>));
	}

	protected override void OnUnregister(ActionParams? @params = null, GeneralContext? instigatorContext = null)
	{
		GeneralLogicTreeModel.Instance.AddGuaranteeActionsWhenLogicTreeRemove(EGuaranteeAction.ActionExitMovieMode, @params, instigatorContext);
	}
}
