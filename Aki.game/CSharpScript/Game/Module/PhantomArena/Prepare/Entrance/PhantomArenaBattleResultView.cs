using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Prepare.Entrance;

public class PhantomArenaBattleResultView : UiViewBase
{
	private class EComponent
	{
		public const int TextViewTitle = 0;

		public const int BtnClose = 1;

		public const int TextLevel = 2;

		public const int PanelLevelUp = 3;

		public const int TextLevelBofore = 4;

		public const int TextLevelAfter = 5;

		public const int PanelPlayerTitle = 6;

		public const int TextPlayerTitle = 7;

		public const int TextExpUp = 8;

		public const int TextExpAll = 9;

		public const int SpriteNextExp = 10;

		public const int PanelUnlock = 11;

		public const int TextUnlock = 12;

		public const int PanelPoints = 13;

		public const int TextPointsOld = 14;

		public const int TextPointsNew = 15;

		public const int SpriteCurrExp = 16;

		public const int SpriteAddExp = 17;

		public const int TextPointsAdd = 18;

		public const int ItemScorePanel = 19;

		public const int TextWinReason = 20;
	}

	private ExpTweenComponent? ExpTweenComponent;

	private PhantomBattleBoardSettleNotify? Result;

	private Action<bool>? CallbackOnClose;

	public PhantomArenaBattleResultView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIText)),
			(5, typeof(UUIText)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIText)),
			(8, typeof(UUIText)),
			(9, typeof(UUIText)),
			(10, typeof(UUISprite)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIText)),
			(13, typeof(UUIItem)),
			(14, typeof(UUIText)),
			(15, typeof(UUIText)),
			(16, typeof(UUISprite)),
			(17, typeof(UUISprite)),
			(18, typeof(UUIText)),
			(19, typeof(UUIItem)),
			(20, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (1, new Action(OnClickClose)) };
	}

	protected override void OnStart()
	{
		BattleResultViewOpenParam battleResultViewOpenParam = OpenParam as BattleResultViewOpenParam;
		Result = battleResultViewOpenParam.Result;
		if (Result.Reward == null)
		{
			Log.Instance.Error((ELogModule)269, (ELogAuthor)76, "结算页数据为空", default(ReadOnlySpan<(string, object)>));
		}
		CallbackOnClose = battleResultViewOpenParam.CallbackOnClose;
		ExpTweenComponent = new ExpTweenComponent(GetSprite(16), GetSprite(10), GetSprite(17), null);
	}

	protected override void OnBeforeShow()
	{
		UUIItem? item = GetItem(19);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		RefreshAll();
	}

	protected override void OnAfterShow()
	{
		PhantomBattleBoardSettleNotify? result = Result;
		string sequenceName = ((result != null && result.IsWin) ? "Success" : "Fail");
		UiViewSequence.AddSequenceFinishEvent(sequenceName, OnSequenceShowFinish);
		RootActor.OnSequencePlayEvent.Bind((Action<string, string>)OnEventSequence);
		UiViewSequence.PlaySequence(sequenceName);
	}

	protected override void OnBeforeDestroy()
	{
		if (ExpTweenComponent != null)
		{
			ExpTweenComponent.Destroy();
		}
		((FScriptDelegate)RootActor.OnSequencePlayEvent).Unbind();
		PhantomBattleBoardSettleNotify? result = Result;
		string sequenceName = ((result != null && result.IsWin) ? "Success" : "Fail");
		UiViewSequence.RemoveSequenceFinishEvent(sequenceName, OnSequenceShowFinish);
	}

	private void RefreshAll()
	{
		RefreshViewTitle();
		RefreshLevelTitle();
		RefreshPointsSkill();
	}

	private void RefreshViewTitle()
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Invalid comparison between Unknown and I4
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Invalid comparison between Unknown and I4
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Invalid comparison between Unknown and I4
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Expected I4, but got Unknown
		PhantomBattleBoardSettleNotify? result = Result;
		string textStringId = ((result != null && result.IsWin) ? "GenericPromptTypes_3_GeneralText" : "GenericPromptTypes_4_GeneralText");
		LguiUtil.Instance.TrySetLocalTextNew(GetText(0), textStringId);
		bool flag = Result.IsWin && (int)Result.SettleType != 0 && (int)Result.SettleType != 3;
		UUIText? text = GetText(20);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(flag);
		}
		if (flag)
		{
			PhantomBattleBoardSettleType settleType = Result.SettleType;
			string text2 = null;
			if ((int)settleType == 0)
			{
				text2 = "PhantomBattle_1145";
			}
			else if ((int)settleType == 1)
			{
				text2 = "PhantomBattle_1146";
			}
			else if ((int)settleType == 2)
			{
				text2 = "PhantomBattle_1147";
			}
			if (text2 != null)
			{
				LguiUtil.Instance.SetLocalTextNew(GetText(20), text2);
			}
			else
			{
				Log.Instance.Error((ELogModule)269, (ELogAuthor)72, "声骸bvb结算类型不存在对应的结算文本", new ReadOnlySpan<(string, object)>(("settleType", (object)(int)settleType)));
			}
		}
	}

	private void RefreshLevelTitle()
	{
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		int beforeLv = Result.Reward.BeforeLv;
		int afterLv = Result.Reward.AfterLv;
		GetText(4).SetText(beforeLv.ToString(), true);
		GetText(5).SetText(afterLv.ToString(), true);
		GetItem(3).SetUIActive(beforeLv != afterLv);
		GetText(2).SetText(beforeLv.ToString(), true);
		int addExp = Result.Reward.AddExp;
		int totalExp = Result.Reward.TotalExp;
		string text = StringUtils.Format("EXP+{0}", new string[1] { addExp.ToString() });
		GetText(8).SetText(text, true);
		((UUIItem)GetText(8)).SetUIActive(addExp > 0);
		Nullable masterLevelConfig = PhantomArenaModel.Instance.GetMasterLevelConfig(beforeLv, Result.ActId);
		int num = Math.Max(totalExp - addExp, 0);
		PhantomBattleMasterLevel value = masterLevelConfig.Value;
		int num2 = num - value.ExpNeed;
		value = masterLevelConfig.Value;
		int expNext = value.ExpNext;
		GetSprite(16).SetFillAmount((float)num2 / (float)expNext);
		GetSprite(10).SetFillAmount(0f);
		GetSprite(17).SetFillAmount(0f);
		int masterTitleIdByLevel = PhantomArenaModel.Instance.GetMasterTitleIdByLevel(beforeLv, Result.ActId);
		PhantomBattleMasterTitle phantomBattleMasterTitleById = PhantomArenaConfig.Instance.GetPhantomBattleMasterTitleById(masterTitleIdByLevel);
		string name = phantomBattleMasterTitleById.Name;
		LguiUtil.Instance.TrySetLocalTextNew(GetText(7), name);
		int masterExpNextNeed = PhantomArenaModel.Instance.GetMasterExpNextNeed(Result.ActId);
		string text2 = StringUtils.Format("{0}/{1}", new string[2]
		{
			totalExp.ToString(),
			masterExpNextNeed.ToString()
		});
		GetText(9).SetText(text2, true);
	}

	private void RefreshPointsSkill()
	{
		int beforeLv = Result.Reward.BeforeLv;
		int afterLv = Result.Reward.AfterLv;
		int pointsItemId = PhantomArenaModel.Instance.GetPointsItemId(Result.ActId);
		int commonItemCount = InventoryModel.Instance.GetCommonItemCount(pointsItemId);
		int num = 0;
		foreach (PhantomBattleReward item in Result.Reward.Reward)
		{
			if (item.ItemId == pointsItemId)
			{
				num = item.Count;
			}
		}
		int num2 = commonItemCount - num;
		string text = ((num >= 0) ? ("+" + num) : num.ToString());
		GetText(14).SetText(num2.ToString(), true);
		GetText(18).SetText(text, true);
		GetText(15).SetText(commonItemCount.ToString(), true);
		GetItem(13).SetUIActive(num != 0);
		LguiUtil.Instance.TrySetLocalTextNew(GetText(12), "Text_ResultLevelSkillDesc_Text", new _003C_003Ez__ReadOnlySingleElementList<object>(afterLv));
		GetItem(11).SetUIActive(beforeLv != afterLv);
	}

	private void PlayExpTween()
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		if (Result.Reward.AddExp > 0)
		{
			int beforeLv = Result.Reward.BeforeLv;
			int afterLv = Result.Reward.AfterLv;
			Nullable masterLevelConfig = PhantomArenaModel.Instance.GetMasterLevelConfig(afterLv, Result.ActId);
			int totalExp = Result.Reward.TotalExp;
			PhantomBattleMasterLevel value = masterLevelConfig.Value;
			float num = totalExp - value.ExpNeed;
			value = masterLevelConfig.Value;
			float num2 = num / (float)value.ExpNext;
			int num3 = afterLv - beforeLv + 1;
			if (num3 > 2)
			{
				num3 = 2;
			}
			if (num2 >= 1f)
			{
				num3 = 1;
			}
			ExpTweenComponent.PlayExpTween(num3, num2, 0f, (LTweenEase)12);
		}
	}

	private void OnSequenceShowFinish(string _)
	{
		PlayExpTween();
		PlayUnlockSequence();
		PlayTitleSequence();
	}

	private void PlayUnlockSequence()
	{
		int beforeLv = Result.Reward.BeforeLv;
		int afterLv = Result.Reward.AfterLv;
		if (beforeLv != afterLv)
		{
			UiViewSequence.PlaySequence("Unlock");
		}
	}

	private void PlayTitleSequence()
	{
		int beforeLv = Result.Reward.BeforeLv;
		int afterLv = Result.Reward.AfterLv;
		int masterTitleIdByLevel = PhantomArenaModel.Instance.GetMasterTitleIdByLevel(beforeLv, Result.ActId);
		int masterTitleIdByLevel2 = PhantomArenaModel.Instance.GetMasterTitleIdByLevel(afterLv, Result.ActId);
		if (masterTitleIdByLevel != masterTitleIdByLevel2)
		{
			UiViewSequence.PlaySequence("NameChange");
		}
	}

	private void OnEventSequence(string sequenceName, string eventName)
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		int afterLv = Result.Reward.AfterLv;
		if (sequenceName == "Unlock".ToString() && eventName == "LevelChange")
		{
			GetText(2).SetText(afterLv.ToString(), true);
		}
		else if (sequenceName == "NameChange".ToString() && eventName == "NameChange")
		{
			int masterTitleIdByLevel = PhantomArenaModel.Instance.GetMasterTitleIdByLevel(afterLv, Result.ActId);
			PhantomBattleMasterTitle phantomBattleMasterTitleById = PhantomArenaConfig.Instance.GetPhantomBattleMasterTitleById(masterTitleIdByLevel);
			string name = phantomBattleMasterTitleById.Name;
			LguiUtil.Instance.TrySetLocalTextNew(GetText(7), name);
		}
	}

	private void OnClickClose()
	{
		CloseMe(CallbackOnClose);
	}
}
