using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.Common;
using CSharpScript.Game.Module.PhantomArena.Battle.Model;
using CSharpScript.Game.Module.PhantomArena.Battle.View.Panel;
using CSharpScript.Game.Module.Plot.Flow;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Battle.Dialog;

public class PhantomArenaBattleDialog : IStaticVariableResetter
{
	private static Dictionary<EBvbPlayDialogType, int> typeMap;

	protected PhantomArenaDialogItem OpponentDialogItem;

	protected PhantomArenaDialogItem OwnDialogItem;

	protected CommonFlowTextLogic<object> Logic = new CommonFlowTextLogic<object>();

	protected List<ITalkItem> TalkData = new List<ITalkItem>();

	protected int TalkIndex;

	protected int OwnSpeakId;

	protected int OpponentSpeakId;

	public PhantomArenaBattleDialog()
	{
		InitSpeakerId();
		InitLogic();
	}

	static PhantomArenaBattleDialog()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		typeMap = new Dictionary<EBvbPlayDialogType, int>
		{
			{
				(EBvbPlayDialogType)0,
				1
			},
			{
				(EBvbPlayDialogType)1,
				2
			},
			{
				(EBvbPlayDialogType)2,
				3
			},
			{
				(EBvbPlayDialogType)3,
				4
			},
			{
				(EBvbPlayDialogType)4,
				5
			}
		};
	}

	public static void ResetStaticDefaultValue()
	{
		typeMap = null;
	}

	protected void InitLogic()
	{
		CommonFlowTextLogicData<object> data = new CommonFlowTextLogicData<object>
		{
			GetTextComp = GetDialogText,
			TextAnimStartDelegate = TextAnimStartDelegate,
			TextAnimFinishDelegate = TextAnimFinishDelegate,
			ClearDelegate = ClearDelegate
		};
		Logic.InitData(data);
	}

	protected void InitSpeakerId()
	{
		OwnSpeakId = PhantomArenaConfig.Instance.GetPhantomArenaOwnSpeakerId();
		OpponentSpeakId = PhantomArenaConfig.Instance.GetPhantomArenaOpponentSpeakerId();
	}

	public void SetOpponentDialogItem(PhantomArenaDialogItem dialogItem)
	{
		OpponentDialogItem = dialogItem;
	}

	public void SetOwnDialogItem(PhantomArenaDialogItem dialogItem)
	{
		OwnDialogItem = dialogItem;
	}

	public void NotifyDialogType(EBvbPlayDialogType dialogType)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Invalid comparison between Unknown and I4
		TalkData = new List<ITalkItem>();
		TalkIndex = 0;
		int challengeId = PhantomArenaBattleModel.Instance.ChallengeId;
		PhantomBattleChallenge phantomBattleChallenge = PhantomArenaConfig.Instance.GetPhantomBattleChallenge(challengeId);
		phantomBattleChallenge.DialogMap().TryGetValue(typeMap[dialogType], out var value);
		if (value == 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("ChallengeId", challengeId);
			buffer[1] = ("DialogType", dialogType);
			instance.Info((ELogModule)269, (ELogAuthor)10, "找不到对应的对话配置", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		PhantomBattleDialog phantomBattleDialog = PhantomArenaConfig.Instance.GetPhantomBattleDialog(value);
		List<ActionInfo> flowStateActions = FlowConfig.Instance.GetFlowStateActions(phantomBattleDialog.PlotName, phantomBattleDialog.FlowId, phantomBattleDialog.StateId);
		if (flowStateActions == null)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("PlotName", phantomBattleDialog.PlotName);
			buffer2[1] = ("FlowId", phantomBattleDialog.FlowId);
			buffer2[2] = ("StateId", phantomBattleDialog.StateId);
			instance2.Error((ELogModule)269, (ELogAuthor)10, "找不到对应的剧本配置", (ReadOnlySpan<(string, object)>)buffer2);
			return;
		}
		foreach (ActionInfo item in flowStateActions)
		{
			if ((int)item.Name != 85)
			{
				continue;
			}
			ActionParams val = item.Params;
			ShowTalk val2 = (ShowTalk)(object)((val is ShowTalk) ? val : null);
			if (val2 == null)
			{
				continue;
			}
			foreach (ITalkItem talkItem in val2.TalkItems)
			{
				TalkData.Add(talkItem);
			}
		}
		Logic.PlayFlowText(TalkData[TalkIndex], null);
	}

	public void Clear()
	{
		Logic.Clear();
	}

	private UUIText GetDialogText(ITalkItem talkData)
	{
		if (talkData.WhoId == OwnSpeakId)
		{
			return OwnDialogItem?.GetDialog();
		}
		if (talkData.WhoId == OpponentSpeakId)
		{
			return OpponentDialogItem?.GetDialog();
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("编辑器配置ID", talkData.WhoId);
		buffer[1] = ("己方说话人ID", OwnSpeakId);
		buffer[2] = ("对方说话人ID", OpponentSpeakId);
		instance.Error((ELogModule)269, (ELogAuthor)10, "说话人配置错误", (ReadOnlySpan<(string, object)>)buffer);
		return null;
	}

	private void TextAnimStartDelegate(ITalkItem talkData, object _)
	{
		if (talkData.WhoId == OwnSpeakId)
		{
			OwnDialogItem?.SetDialogActive(active: true);
		}
		else if (talkData.WhoId == OpponentSpeakId)
		{
			OpponentDialogItem?.SetDialogActive(active: true);
		}
	}

	private void TextAnimFinishDelegate(ITalkItem talkData, object _)
	{
		if (talkData.WhoId == OwnSpeakId)
		{
			OwnDialogItem?.SetDialogActive(active: false);
		}
		else if (talkData.WhoId == OpponentSpeakId)
		{
			OpponentDialogItem?.SetDialogActive(active: false);
		}
		TalkIndex++;
		if (TalkIndex < TalkData.Count)
		{
			Logic.PlayFlowText(TalkData[TalkIndex], TalkIndex);
		}
	}

	private void ClearDelegate()
	{
		OwnDialogItem?.SetActive(visibility: false);
		OpponentDialogItem?.SetActive(visibility: false);
	}
}
