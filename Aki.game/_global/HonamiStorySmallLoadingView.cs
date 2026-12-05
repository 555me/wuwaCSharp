using System;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;

public class HonamiStorySmallLoadingView : UiViewBase
{
	public HonamiStorySmallLoadingView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnStart()
	{
		bool needOpenMainView = OpenParam != null;
		int? viewId = null;
		TTimerAction val2 = default;
		UiViewSequence?.AddSequenceFinishEvent("Start", (string _) =>
		{
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Expected Obj, but got Unknown
			//IL_0074: Expected Obj, but got Unknown
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			if (needOpenMainView)
			{
				UniTaskExtensions.ContinueWith<int?>(UiManager.Instance.OpenViewAsync(EUiViewName.HonamiStoryMainView, OpenParam), (Action<int?>)((int? id) =>
				{
					if (id.HasValue)
					{
						viewId = id;
					}
					CloseMe();
				}));
			}
			else
			{
				TimerSystemInstance gameplayTimeInstance = TimerSystem.GameplayTimeInstance;
				TTimerAction val = val2;
				if (val == null)
				{
					val2 = (float num) =>
					{
						CloseMe();
					};
					TTimerAction val3 = val2;
					val2 = val2;
					val = val3;
				}
				gameplayTimeInstance.Next(val, (Stat)null, (string)null);
			}
		});
		UiViewSequence?.AddSequenceFinishEvent("Close", (string _) =>
		{
			if (viewId.HasValue)
			{
				UiViewBase view = UiManager.Instance.GetView(viewId.Value);
				if (view != null)
				{
					((HonamiStoryMainView)view).RefreshSpecialButtonsStates();
				}
			}
		});
	}
}
