using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.Kurotato.View.Shop;

public class KurotatoContentView : UiViewBase
{
	private const int ContentViewTimeoutMs = 5000;

	private TimerHandle? TimeoutHandle;

	public KurotatoContentView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnBeforeShow()
	{
		if (KurotatoModel.Instance.GetStep() == EKurotatoStep.Combat)
		{
			CloseMe();
		}
	}

	protected override void OnAfterShow()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		ClearTimeoutTimer();
		TimeoutHandle = TimerSystem.Instance.Delay((TTimerAction)OnTimeout, 5000f, (Stat)null, (string)null, true, 1f);
	}

	protected override void OnBeforeHide()
	{
		ClearTimeoutTimer();
	}

	private void OnTimeout(float delta)
	{
		TimeoutHandle = null;
		CloseMe();
	}

	private void ClearTimeoutTimer()
	{
		if (TimeoutHandle != null)
		{
			if (TimeoutHandle.Valid())
			{
				TimeoutHandle.Remove();
			}
			TimeoutHandle = null;
		}
	}
}
