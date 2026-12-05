using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.Plot.Sequence;
using CSharpScript.Game.Module.Plot.Sequence.NpcPerformState;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.FlowActions;

public class FlowActionSetNpcGroupPerform : FlowActionBase
{
	protected override void OnExecute()
	{
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		ActionParams val = ActionInfo.Params;
		FlowDefineNpcGroupPerform val2 = (FlowDefineNpcGroupPerform)(object)((val is FlowDefineNpcGroupPerform) ? val : null);
		if (val2 == null || ((val2 != null) ? val2.PerformType : null) == null)
		{
			Log.Instance.Error((ELogModule)112, (ELogAuthor)46, "FlowActionSetNpcGroupPerform", default(ReadOnlySpan<(string, object)>));
		}
		IFlowDefineNpcGroupPerformType val3 = ((val2 != null) ? val2.PerformType : null);
		IFlowDefineNpcHandInHandPerform val4 = (IFlowDefineNpcHandInHandPerform)(object)((val3 is IFlowDefineNpcHandInHandPerform) ? val3 : null);
		string text;
		if (val4 == null)
		{
			IFlowDefineNpcMotorcycleSharingPerform val5 = (IFlowDefineNpcMotorcycleSharingPerform)(object)((val3 is IFlowDefineNpcMotorcycleSharingPerform) ? val3 : null);
			if (val5 == null)
			{
				IFlowDefineNpcCancelMotorcycleSharingPerform val6 = (IFlowDefineNpcCancelMotorcycleSharingPerform)(object)((val3 is IFlowDefineNpcCancelMotorcycleSharingPerform) ? val3 : null);
				if (val6 == null)
				{
					IFlowDefineNpcSupportedWalkingPerform val7 = (IFlowDefineNpcSupportedWalkingPerform)(object)((val3 is IFlowDefineNpcSupportedWalkingPerform) ? val3 : null);
					if (val7 == null)
					{
						IFlowDefineNpcCancelSupportedWalkingPerform val8 = (IFlowDefineNpcCancelSupportedWalkingPerform)(object)((val3 is IFlowDefineNpcCancelSupportedWalkingPerform) ? val3 : null);
						text = ((val8 == null) ? "" : val8.Key);
					}
					else
					{
						text = val7.Key;
					}
				}
				else
				{
					text = val6.Key;
				}
			}
			else
			{
				text = val5.Key;
			}
		}
		else
		{
			text = val4.Key;
		}
		string text2 = text;
		FName val9 = new FName(text2);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("key", text2);
		buffer[1] = ("keyName", val9);
		instance.Info((ELogModule)112, (ELogAuthor)46, "FlowActionSetNpcGroupPerform", (ReadOnlySpan<(string, object)>)buffer);
		NpcRelation npcRelation = SeqNpcPerformStateManager.Instance.Capture(val2.PerformType.Type, text2);
		if (npcRelation == null)
		{
			FinishExecute(isSuccess: true);
			return;
		}
		SequenceModel.Instance.NpcGroupPerform.Add(val9);
		SequenceModel.Instance.NpcRelationMap[val9] = npcRelation;
		FinishExecute(isSuccess: true);
	}

	protected override void OnInterruptExecute()
	{
		OnExecute();
	}

	protected override void OnBackgroundExecute()
	{
		OnExecute();
	}
}
