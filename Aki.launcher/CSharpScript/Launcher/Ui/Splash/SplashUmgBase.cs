namespace CSharpScript.Launcher.Ui.Splash;

public abstract class SplashUmgBase
{
	public void Init()
	{
		OnCreateWidget();
		OnShow();
	}

	public void Destroy()
	{
		OnDestroy();
	}

	protected abstract void OnCreateWidget();

	protected abstract void OnShow();

	protected abstract void OnDestroy();
}
