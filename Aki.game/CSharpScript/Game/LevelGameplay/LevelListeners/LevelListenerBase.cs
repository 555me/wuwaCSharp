namespace CSharpScript.Game.LevelGamePlay.LevelListeners;

public class LevelListenerBase
{
	protected object? ListeningInfo;

	protected TListenerCallbackFunc? Callback;

	protected GeneralContext? Context;

	protected bool IsListeningInternal;

	public bool IsListening => IsListeningInternal;

	public void Listen(object listeningInfo, TListenerCallbackFunc callback, GeneralContext context, params object[] otherParams)
	{
		if (!IsListeningInternal)
		{
			IsListeningInternal = true;
			ListeningInfo = listeningInfo;
			Callback = callback;
			Context = context;
			OnListen(listeningInfo, callback, context, otherParams);
		}
	}

	protected virtual void OnListen(object listeningInfo, TListenerCallbackFunc callback, GeneralContext? context = null, params object[] otherParams)
	{
	}

	public void UnListen()
	{
		if (IsListeningInternal)
		{
			OnUnListen();
			IsListeningInternal = false;
			ListeningInfo = null;
			Callback = null;
			Context = null;
		}
	}

	protected virtual void OnUnListen()
	{
	}
}
