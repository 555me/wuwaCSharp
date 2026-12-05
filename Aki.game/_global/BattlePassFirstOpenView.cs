using System;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;

public class BattlePassFirstOpenView : UiViewBase
{
	public BattlePassFirstOpenView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnBeforeShow()
	{
		BattlePassController.Instance.SetBattlePassEnter();
		PlaySequence("BpStart", () =>
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith<int?>(UiManager.Instance.OpenViewAsync(EUiViewName.BattlePassMainView), (Action<int?>)((int? _) =>
			{
				CloseMe();
			})));
		});
	}
}
