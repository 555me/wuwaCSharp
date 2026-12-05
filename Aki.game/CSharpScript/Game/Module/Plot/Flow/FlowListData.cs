using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.Module.Plot.Flow;

public class FlowListData : IStaticVariableResetter
{
	public Dictionary<int, IFlowInfo>? IdsMap;

	public static HashSet<string>? AudioCache;

	static FlowListData()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public void Init(IFlowListInfo flowList)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Invalid comparison between Unknown and I4
		IdsMap = new Dictionary<int, IFlowInfo>();
		if (flowList.Flows == null)
		{
			return;
		}
		foreach (IFlowInfo flow in flowList.Flows)
		{
			foreach (IStateInfo state in flow.States)
			{
				foreach (ActionInfo action in state.Actions)
				{
					if ((int)action.Name != 85)
					{
						continue;
					}
					ActionParams val = action.Params;
					ShowTalk val2 = (ShowTalk)(object)((val is ShowTalk) ? val : null);
					if (((val2 != null) ? val2.TalkItems : null) == null)
					{
						continue;
					}
					foreach (ITalkItem talkItem in val2.TalkItems)
					{
						if (AudioCache.Contains(talkItem.TidTalk))
						{
							talkItem.PlayVoice = true;
						}
					}
				}
			}
			IdsMap[flow.Id] = flow;
		}
	}

	public IFlowInfo? GetFlowInfo(int key)
	{
		if (IdsMap == null)
		{
			return null;
		}
		IdsMap.TryGetValue(key, out IFlowInfo value);
		return value;
	}

	public void UpdateTime()
	{
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		AudioCache = null;
	}
}
