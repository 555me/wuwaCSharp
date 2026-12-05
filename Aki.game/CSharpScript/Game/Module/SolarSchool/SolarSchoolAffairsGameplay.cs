using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.SolarSchool;

public sealed class SolarSchoolAffairsGameplay : SolarSchoolGameplayBase, ISolarSchoolAffairsViewHandler
{
	private static class GameplayState
	{
		public const string Popup = "Popup";

		public const string OpenView = "OpenView";

		public const string WaitChoice = "WaitChoice";

		public const string Transition = "Transition";
	}

	private SolarSchoolAffairsView? View;

	private readonly List<int> AffairsIds = new List<int>();

	private int CurrentIndex;

	protected override int OnExParse(IReadOnlyDictionary<string, string> parameters)
	{
		using (IEnumerator<KeyValuePair<string, string>> enumerator = parameters.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				KeyValuePair<string, string> current = enumerator.Current;
				string[] array = current.Value.TrimStart('[').TrimEnd(']').Split(',', StringSplitOptions.RemoveEmptyEntries);
				for (int i = 0; i < array.Length; i++)
				{
					if (int.TryParse(array[i], out var result))
					{
						AffairsIds.Add(result);
						continue;
					}
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer = default;
					buffer[0] = ("ActionId", ActionId);
					buffer[1] = ("key", current.Key);
					buffer[2] = ("value", current.Value);
					instance.Error((ELogModule)352, (ELogAuthor)38, "[SolarSchool][Affairs] 政务Action参数违法", (ReadOnlySpan<(string, object)>)buffer);
				}
			}
		}
		if (AffairsIds.Count <= 0)
		{
			return 0;
		}
		return AffairsIds[0];
	}

	protected override void OnGameplayStart()
	{
		AddState("Popup", EnterPopup);
		AddState("OpenView", EnterOpenView);
		AddState("WaitChoice", EnterWaitChoice);
		AddState("Transition", EnterTransition);
	}

	protected override void OnGameplayEnd()
	{
		CloseView();
	}

	private void EnterPopup()
	{
		SolarSchoolEventPopupParam param = new SolarSchoolEventPopupParam
		{
			PopupId = ESolarSchoolPopupId.AffairsStart,
			OnCloseCallback = () =>
			{
				GotoState("OpenView");
			}
		};
		UiManager.Instance.OpenView(EUiViewName.SolarSchoolEventPopupView, param);
	}

	private void EnterOpenView()
	{
		UiManager.Instance.OpenView(EUiViewName.SolarSchoolAffairsView, this);
	}

	private void EnterWaitChoice()
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		int num = AffairsIds[CurrentIndex];
		Nullable affairs = SolarSchoolConfig.Instance.GetAffairs(num);
		if (!affairs.HasValue)
		{
			Log.Instance.Error((ELogModule)352, (ELogAuthor)38, "[SolarSchool][Affairs] 政务表缺行，跳过该政务", new ReadOnlySpan<(string, object)>(("affairsId", (object)num)));
			AdvanceOrFinish();
			return;
		}
		SolarSchoolConfig instance = SolarSchoolConfig.Instance;
		SolarSchoolAffairs value = affairs.Value;
		IReadOnlyList<SolarSchoolAffairsOption>? obj = instance.GetAffairsOptionList(value.OptionGroupId) ?? Array.Empty<SolarSchoolAffairsOption>();
		List<int> list = new List<int>(obj.Count);
		foreach (SolarSchoolAffairsOption item in obj)
		{
			SolarSchoolAffairsOption current = item;
			list.Add(current.Id);
		}
		if (list.Count == 0)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("affairsId", num);
			ref(string, object) reference = ref buffer[1];
			value = affairs.Value;
			reference = ("optionGroupId", value.OptionGroupId);
			instance2.Error((ELogModule)352, (ELogAuthor)38, "[SolarSchool][Affairs] 政务选项组为空，跳过该政务", (ReadOnlySpan<(string, object)>)buffer);
			AdvanceOrFinish();
		}
		else
		{
			View?.ShowAffairs(affairs.Value, list);
		}
	}

	private void EnterTransition()
	{
		GotoState("WaitChoice");
	}

	public void OnViewReady(SolarSchoolAffairsView view)
	{
		View = view;
		GotoState("WaitChoice");
	}

	public void OnChoiceSelected(int optionId)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		Nullable affairsOption = SolarSchoolConfig.Instance.GetAffairsOption(optionId);
		SolarSchoolRewardCenter instance = SolarSchoolRewardCenter.Instance;
		SolarSchoolAffairsOption value = affairsOption.Value;
		instance.TryGiveReward(value.Reward);
	}

	public void OnFinished()
	{
		AdvanceOrFinish();
	}

	public void OnViewClosed()
	{
		View = null;
	}

	private void AdvanceOrFinish()
	{
		CurrentIndex++;
		if (CurrentIndex < AffairsIds.Count)
		{
			GotoState("Transition");
			return;
		}
		CloseView();
		FinishGameplay();
	}

	private void CloseView()
	{
		if (View == null)
		{
			CloseOpeningView(EUiViewName.SolarSchoolAffairsView);
			return;
		}
		SolarSchoolAffairsView? view = View;
		View = null;
		view.CloseMe();
	}
}
