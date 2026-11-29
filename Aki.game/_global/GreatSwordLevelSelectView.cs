using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class GreatSwordLevelSelectView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GreatSwordLevelSelectView _003C_003E4__this;

		private void MoveNext()
		{
			GreatSwordLevelSelectView greatSwordLevelSelectView = _003C_003E4__this;
			try
			{
				greatSwordLevelSelectView.TrialLevelLayout = new GenericLayout<GreatSwordTrialLevelItem, TrialSubChallenge>((UUILayoutBase)(object)greatSwordLevelSelectView.GetHorizontalLayout(3), greatSwordLevelSelectView.InitTrialLevelItem);
				greatSwordLevelSelectView.ChallengeGoalLayout = new GenericLayout<GreatSwordGoalItem, TrialSubChallenge>((UUILayoutBase)(object)greatSwordLevelSelectView.GetVerticalLayout(5), greatSwordLevelSelectView.InitPnlListItem);
				greatSwordLevelSelectView.ConfirmButton = new ButtonItem(greatSwordLevelSelectView.GetItem(8));
				greatSwordLevelSelectView.ConfirmButton.SetFunction(greatSwordLevelSelectView.OnClickStartChallenge);
				greatSwordLevelSelectView.ConfirmButton.SetLocalTextNew("BlackRaid_1_Start_1");
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private GenericLayout<GreatSwordTrialLevelItem, TrialSubChallenge>? TrialLevelLayout;

	private GenericLayout<GreatSwordGoalItem, TrialSubChallenge>? ChallengeGoalLayout;

	private List<GreatSwordTrialLevelItem> TrialLevelItems = new List<GreatSwordTrialLevelItem>();

	private ButtonItem? ConfirmButton;

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<IReadOnlyList<ITrialSubChallenge>>(EEventName.GreatSwordLevelRefreshUI, OnRefreshChallengeUI);
		EventSystem.Instance.Add<int, int>(EEventName.GreatSwordLevelSelectedComplete, OnChallengeConfirmed);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.GreatSwordLevelRefreshUI, (Delegate)new Action<IReadOnlyList<ITrialSubChallenge>>(OnRefreshChallengeUI));
		EventSystem.Instance.Remove(EEventName.GreatSwordLevelSelectedComplete, (Delegate)new Action<int, int>(OnChallengeConfirmed));
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUIText)),
			(2, typeof(UUIButtonComponent)),
			(3, typeof(UUIHorizontalLayout)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIVerticalLayout)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIText)),
			(8, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (2, new Action(OnClickClose)) };
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__8))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		BindStaticUiData();
	}

	protected override void OnBeforeShow()
	{
		RefreshView();
		int levelIndex = (GreatSwordChallengeModel.Instance.GetSubChallenges() ?? new List<TrialSubChallenge>()).FindAll((TrialSubChallenge subChallenge) => subChallenge.Unlocked).Count - 1;
		OnClickTrialLevelItem(levelIndex);
	}

	protected override void OnAfterDestroy()
	{
		GeneralLogicTreeController.Instance.OpenSystemBoardResultRequest(GreatSwordChallengeModel.Instance.GetIsStartChallenge() ? 2 : 0, GreatSwordChallengeModel.Instance.GetActionIncId());
		GreatSwordChallengeModel.Instance.ClearData();
	}

	private void RefreshView()
	{
		RefreshTrialLevels();
		RefreshChallengeGoals();
		RefreshTopDescription();
	}

	private void BindStaticUiData()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigBlackSwordChallengeById.GetConfig(GreatSwordChallengeModel.Instance.GetChallenge()?.BoardId ?? 0, true);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(1);
		object obj;
		BlackSwordChallenge valueOrDefault;
		if (!config.HasValue)
		{
			obj = null;
		}
		else
		{
			valueOrDefault = config.GetValueOrDefault();
			obj = valueOrDefault.Title;
		}
		if (obj == null)
		{
			obj = "";
		}
		instance.SetLocalTextNew(text, (string?)obj);
		object obj2;
		if (!config.HasValue)
		{
			obj2 = null;
		}
		else
		{
			valueOrDefault = config.GetValueOrDefault();
			obj2 = valueOrDefault.Icon;
		}
		if (obj2 == null)
		{
			obj2 = "";
		}
		string path = (string)obj2;
		UUISprite sprite = GetSprite(0);
		if (sprite != null)
		{
			SetSpriteByPath(path, sprite, setSize: false);
		}
	}

	private void RefreshTrialLevels()
	{
		TrialLevelItems = new List<GreatSwordTrialLevelItem>();
		List<TrialSubChallenge> data = GreatSwordChallengeModel.Instance.GetSubChallenges() ?? new List<TrialSubChallenge>();
		TrialLevelLayout?.RefreshByData(data);
	}

	private void RefreshChallengeGoals()
	{
		List<TrialSubChallenge> list = GreatSwordChallengeModel.Instance.GetSubChallenges() ?? new List<TrialSubChallenge>();
		int selectedIndex = GreatSwordChallengeModel.Instance.GetSelectedIndex();
		List<TrialSubChallenge> data = ((selectedIndex < list.Count) ? new List<TrialSubChallenge> { list[selectedIndex] } : new List<TrialSubChallenge>());
		ChallengeGoalLayout?.RefreshByData(data);
	}

	private void RefreshTopDescription()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		List<TrialSubChallenge> list = GreatSwordChallengeModel.Instance.GetSubChallenges() ?? new List<TrialSubChallenge>();
		int selectedIndex = GreatSwordChallengeModel.Instance.GetSelectedIndex();
		TrialSubChallenge trialSubChallenge = ((selectedIndex < list.Count) ? list[selectedIndex] : null);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(7);
		string textStringId;
		if (trialSubChallenge == null)
		{
			textStringId = "";
		}
		else
		{
			BlackSwordGameplay config = trialSubChallenge.Config;
			textStringId = config.RuleText;
		}
		instance.SetLocalTextNew(text, textStringId);
	}

	private void OnClickClose()
	{
		CloseMe();
	}

	private void OnRefreshChallengeUI(IReadOnlyList<ITrialSubChallenge> challenges)
	{
		RefreshView();
	}

	private void OnChallengeConfirmed(int boardId, int levelId)
	{
		CloseMe();
	}

	private void OnClickStartChallenge(int _)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigBlackSwordChallengeById.GetConfig(GreatSwordChallengeModel.Instance.GetChallenge()?.BoardId ?? 0, true);
		int num;
		if (!config.HasValue)
		{
			num = 0;
		}
		else
		{
			BlackSwordChallenge valueOrDefault = config.GetValueOrDefault();
			num = valueOrDefault.RelativeDungeonId;
		}
		int instId = num;
		int selectedIndex = GreatSwordChallengeModel.Instance.GetSelectedIndex();
		List<TrialSubChallenge> subChallenges = GreatSwordChallengeModel.Instance.GetSubChallenges();
		int num2;
		if (selectedIndex >= subChallenges.Count)
		{
			num2 = 0;
		}
		else
		{
			BlackSwordGameplay config2 = subChallenges[selectedIndex].Config;
			num2 = config2.Id;
		}
		int levelId = num2;
		GreatSwordController.Instance.RequestGreatSwordLevelSelected(instId, levelId);
	}

	private GreatSwordTrialLevelItem InitTrialLevelItem()
	{
		GreatSwordTrialLevelItem greatSwordTrialLevelItem = new GreatSwordTrialLevelItem();
		greatSwordTrialLevelItem.CanClickCallBack = CanClickItem;
		greatSwordTrialLevelItem.OnClickToggleCallBack = OnClickTrialLevelItem;
		TrialLevelItems.Add(greatSwordTrialLevelItem);
		return greatSwordTrialLevelItem;
	}

	private GreatSwordGoalItem InitPnlListItem()
	{
		return new GreatSwordGoalItem();
	}

	private bool CanClickItem(int levelIndex)
	{
		List<TrialSubChallenge> list = GreatSwordChallengeModel.Instance.GetSubChallenges() ?? new List<TrialSubChallenge>();
		TrialSubChallenge trialSubChallenge = ((levelIndex < list.Count) ? list[levelIndex] : null);
		if (trialSubChallenge == null || !trialSubChallenge.Unlocked)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("BlackSwordTips_LevelNotUnlocked");
			return false;
		}
		return true;
	}

	private void OnClickTrialLevelItem(int levelIndex)
	{
		if (CanClickItem(levelIndex))
		{
			for (int i = 0; i < TrialLevelItems.Count; i++)
			{
				TrialLevelItems[i].SetToggleState((EToggleState)((i == levelIndex) ? 1 : 0));
			}
			GreatSwordChallengeModel.Instance.SetSelectedIndex(levelIndex);
			RefreshChallengeGoals();
			RefreshTopDescription();
			UiViewSequence.StopSequenceByKey("Switch", needEvent: false, toLastFrame: true);
			UiViewSequence.PlaySequence("Switch");
		}
	}
}
