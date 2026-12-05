using System;

namespace CSharpScript.Game.Ui;

public class UiProhibitFightInputDistribute : InputDistributeSetup
{
	public override bool OnRefresh()
	{
		InputDistributeModel instance = InputDistributeModel.Instance;
		if (instance == null)
		{
			return false;
		}
		if (!instance.HasAnyNotAllowFightInputViewIsOpen())
		{
			return false;
		}
		string text = UiProhibitFightInputCenter.Instance.CheckExtraRefreshData();
		if (!StringUtils.IsBlank(text))
		{
			string[] distributeTags = UiProhibitFightInputCenter.Instance.GetExtraRefreshData(text).GetDistributeTags();
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("NotAllowFightInputViewNameSet", instance.GetNotAllowFightInputViewNameSet());
			buffer[1] = ("额外注册名字", text);
			instance2.Info((ELogModule)31, (ELogAuthor)10, "[InputDistribute]禁止战斗输入的界面的输入分发,检测到额外注册的刷新数据条件判断成功", (ReadOnlySpan<(string, object)>)buffer);
			SetInputDistributeTags(distributeTags);
			return true;
		}
		Log.Instance.Info((ELogModule)31, (ELogAuthor)10, "[InputDistribute]禁止战斗输入的界面的输入分发，有不允许战斗输入的界面打开", new ReadOnlySpan<(string, object)>(("NotAllowFightInputViewNameSet", (object)instance.GetNotAllowFightInputViewNameSet())));
		SetInputDistributeTags(new string[3] { "UiInputRoot.ShortcutKeyTag", "UiInputRoot.MouseInputTag", "UiInputRoot.Navigation" });
		return true;
	}
}
