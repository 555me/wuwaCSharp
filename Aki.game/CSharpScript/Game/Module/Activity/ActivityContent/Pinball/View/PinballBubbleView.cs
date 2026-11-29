using System;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View;

public class PinballBubbleView : UiViewBase
{
	private new CustomPromise? OpenParam
	{
		get
		{
			object? openParam = base.OpenParam;
			return (CustomPromise?)((openParam is CustomPromise) ? openParam : null);
		}
	}

	public PinballBubbleView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnStart()
	{
		RootActor.OnSequencePlayEvent.Bind((Action<string, string>)OnEventSequence);
		UiViewSequence?.AddSequenceFinishEvent("Bubble_In", (string _) =>
		{
			OnEndSequence();
		});
	}

	private void OnEndSequence()
	{
		CloseMe();
	}

	protected override void OnAfterShow()
	{
		UiViewSequence?.PlaySequence("Bubble_In");
	}

	private void OnEventSequence(string sequenceName, string eventName)
	{
		if (eventName == "Sequence_Bubble_Switch_In")
		{
			CustomPromise? openParam = OpenParam;
			if (openParam != null)
			{
				openParam.SetResult();
			}
		}
	}
}
