using CSharpScript.Game.Module.Functional;

namespace CSharpScript.Game.Ui;

public class ViewHotKeyHandleBackpackView : ViewHotKeyHandle
{
	public override EUiViewName? ViewName
	{
		get
		{
			if (HonamiStoryUtil.CheckInHonamiStoryDungeon())
			{
				return EUiViewName.HonamiStoryBackpackView;
			}
			return DefaultViewName;
		}
	}

	public ViewHotKeyHandleBackpackView(IOpenAndCloseViewHotKey parameters)
		: base(parameters)
	{
	}

	protected override void OnOpenViewImplement()
	{
		if (HonamiStoryUtil.CheckInHonamiStoryDungeon())
		{
			if (FunctionModel.Instance.IsOpen(10102))
			{
				FunctionController.Instance.OpenFunctionRelateView(EFunctionType.HonamiStoryBackpack);
			}
		}
		else
		{
			base.OnOpenViewImplement();
		}
	}
}
