using System;
using CSharpScript.Game.Module.Plot;

namespace CSharpScript.Game.Ui;

public class PlotInputDistribute : InputDistributeSetup
{
	public override bool OnRefresh()
	{
		PlotModel instance = PlotModel.Instance;
		if (!PlotController.Instance.NeedInputRefresh())
		{
			return false;
		}
		if (instance.TimeLimitedOptionTag)
		{
			Log.Instance.Info((ELogModule)31, (ELogAuthor)27, "[InputDistribute] 剧情限时选项仅允许移动输入", default(ReadOnlySpan<(string, object)>));
			SetInputDistributeTags(new string[3] { "FightInputRoot.FightInput.AxisInput.CameraInput", "FightInputRoot.FightInput.AxisInput.MoveInput", "UiInputRoot.MouseInputTag" });
			return true;
		}
		if (instance.EntitySequenceInteractTag)
		{
			Log.Instance.Info((ELogModule)31, (ELogAuthor)27, "[InputDistribute] 实体剧情输入分发", default(ReadOnlySpan<(string, object)>));
			SetInputDistributeTags(new string[5] { "FightInputRoot.FightInput.AxisInput.CameraInput", "FightInputRoot.FightInput.AxisInput.MoveInput", "UiInputRoot.MouseInputTag", "UiInputRoot.Navigation", "UiInputRoot.ShortcutKeyTag" });
			return true;
		}
		if (instance.PlotConfig.DisableInput || PlotModel.Instance.IsBlendProcessing)
		{
			Log.Instance.Info((ELogModule)31, (ELogAuthor)10, "[InputDistribute]刷新剧情输入Tag时，除了视角旋转和鼠标输入,其他输入都会被禁止", default(ReadOnlySpan<(string, object)>));
			SetInputDistributeTags(new string[2] { "UiInputRoot.MouseInputTag", "UiInputRoot.Navigation" });
			return true;
		}
		return false;
	}
}
