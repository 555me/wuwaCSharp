using System;
using System.Collections.Generic;
using CSharpScript.Game.Common;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class HonamiStoryMainButtonItem : UiPanelBase
{
	private enum EHonamiStoryMainButtonItemComponent
	{
		Button,
		ProgressText,
		RedDotItem
	}

	private int FunctionId;

	private Action? ClickCallBack;

	private Func<bool>? ShowCallback;

	private Action<UUIText?>? SetTextCallback;

	private Func<bool>? ShowRedDotCallback;

	public string? SpecialParamName;

	public string? SpecialSequenceName;

	private LevelSequencePlayer? LevelSequencePlayer;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnBtnClick)) };
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
	}

	public void SetConfigData(IHonamiStoryMainButtonConfig config)
	{
		if (config.FunctionId.HasValue)
		{
			int value = (int)config.FunctionId.Value;
			if (value != 0)
			{
				FunctionId = value;
			}
		}
		if (config.SetTextCallback != null)
		{
			SetTextCallback = (UUIText? text) =>
			{
				config.SetTextCallback(text);
			};
		}
		if (config.ShowRedDot != null)
		{
			ShowRedDotCallback = () => config.ShowRedDot();
		}
		if (config.ShowCallback != null)
		{
			ShowCallback = () => config.ShowCallback();
		}
		if (config.SpecialParamName != null)
		{
			SpecialParamName = config.SpecialParamName;
		}
		if (config.SpecialSequenceName != null)
		{
			SpecialSequenceName = config.SpecialSequenceName;
		}
	}

	public void SetClickCallback(Action callback)
	{
		ClickCallBack = callback;
	}

	public bool CheckIsSpecialSet()
	{
		if (ShowRedDotCallback != null && ShowRedDotCallback())
		{
			return SpecialSequenceName != null;
		}
		return false;
	}

	public void SetButtonState()
	{
		bool flag = FunctionModel.Instance.IsOpen(FunctionId);
		bool flag2 = ShowCallback == null || ShowCallback();
		if (!(flag & flag2))
		{
			SetUiActive(visibility: false);
			return;
		}
		SetUiActive(visibility: true);
		HashSet<int> player = LocalStorage.GetPlayer(ELocalStoragePlayerKey.HonamiStoryMainButtonUnlockSet, new HashSet<int>());
		if (!player.Contains(FunctionId))
		{
			LevelSequencePlayer.PlaySequencePurely("Start");
			player.Add(FunctionId);
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.HonamiStoryMainButtonUnlockSet, player);
		}
	}

	public void SetText()
	{
		if (SetTextCallback != null)
		{
			SetTextCallback(GetText(1));
		}
		else
		{
			GetText(1).SetText("", true);
		}
	}

	public void SetRedDot()
	{
		if (ShowRedDotCallback != null)
		{
			GetItem(2).SetUIActive(ShowRedDotCallback());
		}
		else
		{
			GetItem(2).SetUIActive(false);
		}
	}

	public void Clear()
	{
		ClickCallBack = null;
		SetTextCallback = null;
		ShowRedDotCallback = null;
		ShowCallback = null;
		SpecialParamName = null;
		SpecialSequenceName = null;
	}

	private void OnBtnClick()
	{
		ClickCallBack?.Invoke();
	}
}
