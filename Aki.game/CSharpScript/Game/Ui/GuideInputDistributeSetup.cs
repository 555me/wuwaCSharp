using System;

namespace CSharpScript.Game.Ui;

public class GuideInputDistributeSetup : InputDistributeSetup
{
	public override bool OnRefresh()
	{
		if (GuideModel.Instance.IsGuideLockingInput)
		{
			Log.Instance.Info((ELogModule)31, (ELogAuthor)10, "[InputDistribute]引导遮罩中，则设置输入分发tag为 BlockAllInputTag", default(ReadOnlySpan<(string, object)>));
			SetInputDistributeTag("BlockAllInputTag");
			return true;
		}
		return false;
	}
}
