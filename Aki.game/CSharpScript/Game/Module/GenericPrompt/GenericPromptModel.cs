using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.GenericPrompt;

[Model(0)]
public class GenericPromptModel : ModelBase
{
	private readonly Queue<IPromptParamHub> WaitQueue = new Queue<IPromptParamHub>(4);

	private static GenericPromptModel? _Instance;

	public static GenericPromptModel Instance => _Instance;

	protected override bool OnInit()
	{
		EventSystem.Instance.Add(EEventName.OnFinishLoadingState, (Action)OnLoadingDone);
		return true;
	}

	protected override bool OnClear()
	{
		EventSystem.Instance.Remove(EEventName.OnFinishLoadingState, (Action)OnLoadingDone);
		WaitQueue.Clear();
		return true;
	}

	private void OnLoadingDone()
	{
		int i = 0;
		for (int size = WaitQueue.Size; i < size; i++)
		{
			ApplyPromptParamHub(WaitQueue.Pop());
		}
		if (!WaitQueue.Empty)
		{
			Log.Instance.Error((ELogModule)102, (ELogAuthor)10, "播放队列飘字异常,存在从队列中取出又被放回队列的情况", default(ReadOnlySpan<(string, object)>));
		}
	}

	private bool NeedAddToWaitQueue()
	{
		if (!LoadingModel.Instance.IsLoading)
		{
			return LoginModel.Instance.HasLoginPromise();
		}
		return true;
	}

	public void ApplyPromptParamHub(IPromptParamHub promptParamHub)
	{
		if (NeedAddToWaitQueue())
		{
			WaitQueue.Push(promptParamHub);
		}
		else
		{
			EventSystem.Instance.Emit(EEventName.InsertFloatTips, promptParamHub);
		}
	}

	public void RemovePromptParamHubByKey(string promptKey)
	{
		int size = WaitQueue.Size;
		for (int i = 0; i < size; i++)
		{
			IPromptParamHub promptParamHub = WaitQueue.Get(i);
			if (promptParamHub == null || promptParamHub.PromptKey == null || !(promptParamHub.PromptKey == promptKey))
			{
				continue;
			}
			List<IPromptParamHub> list = new List<IPromptParamHub>();
			for (int j = 0; j < size; j++)
			{
				if (j != i)
				{
					list.Add(WaitQueue.Get(j));
				}
			}
			WaitQueue.Clear();
			{
				foreach (IPromptParamHub item in list)
				{
					WaitQueue.Push(item);
				}
				return;
			}
		}
		EventSystem.Instance.Emit(EEventName.RemoveFloatTips, promptKey);
	}

	public static GenericPromptModel GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new GenericPromptModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static GenericPromptModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
