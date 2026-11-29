using System;
using System.Collections.Generic;
using Aki.Protocol;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeActionData
{
	private readonly List<RoverlikeChooseData> ChooseDataQueue = new List<RoverlikeChooseData>();

	private readonly Dictionary<int, RoverlikeChooseData> ChooseDataMap = new Dictionary<int, RoverlikeChooseData>();

	private readonly List<IRoverlikeGeneralObtainParam> ObtainParamQueue = new List<IRoverlikeGeneralObtainParam>();

	public void SetChooseData(RoverRogueChooseData proto)
	{
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		int bindId = proto.BindId;
		ChooseDataMap.TryGetValue(bindId, out RoverlikeChooseData value);
		RoverlikeChooseData roverlikeChooseData = new RoverlikeChooseData(proto);
		if (value != null)
		{
			roverlikeChooseData.SubViewIncId = value.SubViewIncId;
			int num = -1;
			for (int i = 0; i < ChooseDataQueue.Count; i++)
			{
				if (ChooseDataQueue[i].BindId == bindId)
				{
					num = i;
					break;
				}
			}
			if (num != -1)
			{
				ChooseDataQueue[num] = roverlikeChooseData;
			}
			ChooseDataMap[bindId] = roverlikeChooseData;
			Log.Instance.Info((ELogModule)342, (ELogAuthor)38, "[俯视角肉鸽] 更新ChooseData", new ReadOnlySpan<(string, object)>(("BindId", (object)bindId)));
			RoverlikeController.Instance.UpdateActionSubView(roverlikeChooseData.SubViewIncId);
		}
		else
		{
			ChooseDataQueue.Add(roverlikeChooseData);
			ChooseDataMap[bindId] = roverlikeChooseData;
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Index", ChooseDataQueue.Count - 1);
			buffer[1] = ("BindId", bindId);
			instance.Info((ELogModule)342, (ELogAuthor)38, "[俯视角肉鸽] 新增ChooseData", (ReadOnlySpan<(string, object)>)buffer);
			ERoverActionSubViewType type = RoverlikeActionSubViewFactory.ServerTypeToSubViewType(roverlikeChooseData.Type);
			int subViewIncId = RoverlikeController.Instance.OpenActionSubView(type, roverlikeChooseData.BindId);
			roverlikeChooseData.SubViewIncId = subViewIncId;
		}
	}

	public void RemoveChooseData(int bindId)
	{
		if (!ChooseDataMap.TryGetValue(bindId, out RoverlikeChooseData value))
		{
			return;
		}
		value.IsSelect = true;
		if (value.SubViewIncId > 0)
		{
			RoverlikeController.Instance.FinishActionSubView(value.SubViewIncId);
		}
		int num = -1;
		for (int i = 0; i < ChooseDataQueue.Count; i++)
		{
			if (ChooseDataQueue[i].BindId == bindId)
			{
				num = i;
				break;
			}
		}
		if (num != -1)
		{
			ChooseDataQueue.RemoveAt(num);
		}
		ChooseDataMap.Remove(bindId);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("Index", num);
		buffer[1] = ("BindId", bindId);
		instance.Info((ELogModule)342, (ELogAuthor)38, "[俯视角肉鸽] 删除ChooseData", (ReadOnlySpan<(string, object)>)buffer);
	}

	public RoverlikeChooseData? GetChooseDataByBindId(int bindId)
	{
		if (ChooseDataMap.TryGetValue(bindId, out RoverlikeChooseData value))
		{
			return value;
		}
		return null;
	}

	public List<RoverlikeChooseData> GetAllChooseData()
	{
		return new List<RoverlikeChooseData>(ChooseDataQueue);
	}

	public RoverlikeChooseData? GetCurrentChooseData()
	{
		if (ChooseDataQueue.Count == 0)
		{
			return null;
		}
		return ChooseDataQueue[ChooseDataQueue.Count - 1];
	}

	public bool IsCurrentChooseData(int bindId)
	{
		RoverlikeChooseData currentChooseData = GetCurrentChooseData();
		if (currentChooseData != null)
		{
			return currentChooseData.BindId == bindId;
		}
		return false;
	}

	public void Clear()
	{
		ChooseDataQueue.Clear();
		ChooseDataMap.Clear();
		ObtainParamQueue.Clear();
	}

	public void PushObtainParam(IRoverlikeGeneralObtainParam param)
	{
		ObtainParamQueue.Add(param);
	}

	public IRoverlikeGeneralObtainParam? PopObtainParam()
	{
		if (ObtainParamQueue.Count == 0)
		{
			return null;
		}
		IRoverlikeGeneralObtainParam result = ObtainParamQueue[0];
		ObtainParamQueue.RemoveAt(0);
		return result;
	}

	public bool HasObtainParam()
	{
		return ObtainParamQueue.Count > 0;
	}
}
