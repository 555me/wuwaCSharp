namespace CSharpScript.Game.Ui;

public class ViewHotKeyHandleQuestView : ViewHotKeyHandle
{
	public override EUiViewName? ViewName
	{
		get
		{
			if (HonamiStoryUtil.CheckHonamiQuestOpen())
			{
				return EUiViewName.HonamiStoryQuestView;
			}
			return DefaultViewName;
		}
	}

	public ViewHotKeyHandleQuestView(IOpenAndCloseViewHotKey parameters)
		: base(parameters)
	{
	}

	protected override void OnOpenViewImplement()
	{
		if (HonamiStoryUtil.CheckHonamiQuestOpen())
		{
			UiManager.Instance.OpenView(EUiViewName.HonamiStoryQuestView);
		}
		else
		{
			base.OnOpenViewImplement();
		}
	}
}
