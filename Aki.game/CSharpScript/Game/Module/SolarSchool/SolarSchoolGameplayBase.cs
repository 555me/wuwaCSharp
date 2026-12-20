using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.SolarSchool;

public abstract class SolarSchoolGameplayBase : SolarSchoolActionBase
{
	private bool Completed;

	private bool Detached;

	private bool GameplayEnded;

	private readonly Dictionary<string, Action> States = new Dictionary<string, Action>();

	private string EntryStateName = string.Empty;

	protected int GameplayId { get; private set; }

	private string GameplayName => GetType().Name;

	protected string CurrentStateName { get; private set; } = string.Empty;

	protected sealed override void OnParse(IReadOnlyDictionary<string, string> parameters)
	{
		int num = OnExParse(parameters);
		if (num != 0)
		{
			GameplayId = num;
			return;
		}
		using (IEnumerator<KeyValuePair<string, string>> enumerator = parameters.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				KeyValuePair<string, string> current = enumerator.Current;
				if (!int.TryParse(current.Value, out var result))
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer = default;
					buffer[0] = ("type", GameplayName);
					buffer[1] = ("key", current.Key);
					buffer[2] = ("value", current.Value);
					instance.Error((ELogModule)355, (ELogAuthor)38, "[SolarSchool] 玩法参数首位不是Id", (ReadOnlySpan<(string, object)>)buffer);
				}
				else
				{
					GameplayId = result;
				}
				return;
			}
		}
		Log.Instance.Error((ELogModule)355, (ELogAuthor)38, "[SolarSchool] 玩法缺少参数Id", new ReadOnlySpan<(string, object)>(("type", (object)GameplayName)));
	}

	protected virtual int OnExParse(IReadOnlyDictionary<string, string> parameters)
	{
		return 0;
	}

	protected sealed override void OnStart()
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("type", GameplayName);
		buffer[1] = ("configId", GameplayId);
		instance.Info((ELogModule)355, (ELogAuthor)38, "[SolarSchool] 玩法开始", (ReadOnlySpan<(string, object)>)buffer);
		OnGameplayStart();
		if (IsRunning() && EntryStateName != string.Empty)
		{
			GotoState(EntryStateName);
		}
	}

	protected sealed override void OnFinish()
	{
		if (GameplayEnded)
		{
			return;
		}
		if (Detached)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("type", GameplayName);
			buffer[1] = ("configId", GameplayId);
			instance.Info((ELogModule)355, (ELogAuthor)38, "[SolarSchool] 玩法提前交还 action，继续运行", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		if (!Completed)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("configId", GameplayId);
			buffer2[1] = ("type", GameplayName);
			instance2.Warn((ELogModule)355, (ELogAuthor)38, "[SolarSchool] 玩法未标记完成即结束", (ReadOnlySpan<(string, object)>)buffer2);
		}
		EndGameplay();
	}

	private void EndGameplay()
	{
		if (!GameplayEnded)
		{
			GameplayEnded = true;
			Detached = false;
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("type", GameplayName);
			buffer[1] = ("configId", GameplayId);
			instance.Info((ELogModule)355, (ELogAuthor)38, "[SolarSchool] 玩法结束", (ReadOnlySpan<(string, object)>)buffer);
			OnGameplayEnd();
		}
	}

	protected void AddState(string name, Action enter)
	{
		if (CurrentStateName != string.Empty)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("configId", GameplayId);
			buffer[1] = ("state", name);
			instance.Error((ELogModule)355, (ELogAuthor)38, "[SolarSchool] 玩法已在运行，禁止注册状态", (ReadOnlySpan<(string, object)>)buffer);
		}
		else if (!States.TryAdd(name, enter))
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("configId", GameplayId);
			buffer2[1] = ("state", name);
			instance2.Error((ELogModule)355, (ELogAuthor)38, "[SolarSchool] 状态重复注册", (ReadOnlySpan<(string, object)>)buffer2);
		}
		else if (EntryStateName == string.Empty)
		{
			EntryStateName = name;
		}
	}

	protected void GotoState(string name)
	{
		if (!GameplayEnded && (IsRunning() || Detached))
		{
			if (!States.TryGetValue(name, out Action value))
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer = default;
				buffer[0] = ("type", GameplayName);
				buffer[1] = ("configId", GameplayId);
				buffer[2] = ("from", CurrentStateName);
				buffer[3] = ("to", name);
				instance.Error((ELogModule)355, (ELogAuthor)38, "[SolarSchool] 切换到未注册状态", (ReadOnlySpan<(string, object)>)buffer);
			}
			else
			{
				CurrentStateName = name;
				value();
			}
		}
	}

	protected void FinishGameplay()
	{
		if (Detached)
		{
			EndGameplay();
		}
		else if (IsRunning())
		{
			Completed = true;
			MarkDone();
		}
	}

	protected void FinishActionEarly()
	{
		if (IsRunning())
		{
			Completed = true;
			Detached = true;
			MarkDone();
		}
	}

	protected abstract void OnGameplayStart();

	protected virtual void OnGameplayEnd()
	{
	}

	protected void CloseOpeningView(EUiViewName viewName)
	{
		UiViewBase viewByName = UiManager.Instance.GetViewByName(viewName);
		if (viewByName != null && viewByName.ClosePromise == null)
		{
			UiManager.Instance.CloseView(viewName);
		}
	}
}
