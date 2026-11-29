using System;
using System.Collections.Generic;
using System.Text;
using UnrealEngine;

public class RedDotBase
{
	public ERedDotName? Name;

	private bool IsActive = true;

	private readonly Dictionary<int, RedDotData> DataMap = new Dictionary<int, RedDotData>();

	private Action<bool, int>? StateChangeCallback;

	private Stat? StatsObject;

	private Action? EventCheckAction0;

	private Tree<RedDotBase>? Tree => RedDotModel.Instance.GetRedDotTree(Name.Value);

	public void SetRedDotActiveByGm(bool bShow)
	{
		SetRedDotActive(bShow);
	}

	private void SetSelfAndChildActive(bool value)
	{
		IsActive = value;
		if (!value)
		{
			RemoveCheckEvent();
			foreach (RedDotData value2 in DataMap.Values)
			{
				value2.SetUIItemActive(value: false);
			}
		}
		else
		{
			AddCheckEvent();
		}
		if (Tree == null)
		{
			return;
		}
		foreach (RedDotBase key in Tree.ChildMap.Keys)
		{
			key.SetSelfAndChildActive(value);
		}
	}

	private bool CheckParentState(bool newState)
	{
		if (Tree?.Parent != null && (!Tree.Parent.Element.IsActive & newState))
		{
			return false;
		}
		return true;
	}

	private void SetRedDotActive(bool value)
	{
		if (value != IsActive && CheckParentState(value))
		{
			SetSelfAndChildActive(value);
			if (value)
			{
				CalculateStateCount();
			}
			if (Tree?.Parent != null)
			{
				Tree.Parent.Element.OnChildActiveChange(this, value);
			}
		}
	}

	public void Init(ERedDotName name)
	{
		Name = name;
		AddCheckEvent();
		AddActiveEvents();
		AddDisActiveEvents();
	}

	protected void OnActiveEvent()
	{
		SetRedDotActive(value: true);
	}

	protected void OnDisActiveEvent()
	{
		SetRedDotActive(value: false);
	}

	protected void EventCheck()
	{
		int uId = 0;
		if (!IsMultiple())
		{
			TryGenerateData(uId);
			PushToEventQueue(uId);
			return;
		}
		foreach (int key in DataMap.Keys)
		{
			PushToEventQueue(key);
		}
	}

	protected void EventCheckWithUid(int uId)
	{
		if (IsAllEventParamAsUId())
		{
			TryGenerateData(uId);
			PushToEventQueue(uId);
		}
		else
		{
			EventCheck();
		}
	}

	private void PushToEventQueue(int uId = 0)
	{
		RedDotSystem.Instance.PushToEventQueue(CheckSelf, uId, Name.Value);
	}

	private void CheckSelf(int uId = 0)
	{
		bool flag = OnCheck(uId);
		RedDotData data = GetData(uId);
		if (data == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Name", Name);
			buffer[1] = ("uId", uId);
			instance.Error((ELogModule)119, (ELogAuthor)16, "Check失败，红点数据未绑定到事件上！", (ReadOnlySpan<(string, object)>)buffer);
		}
		else if (data.TryChangeState(flag))
		{
			StateChangeCallback?.Invoke(data.State, uId);
			NotifyParentStateChange(flag, uId);
		}
	}

	private void OnChildActiveChange(RedDotBase child, bool newActiveState)
	{
		foreach (KeyValuePair<int, RedDotData> item in child.DataMap)
		{
			int key = item.Key;
			RedDotData value = item.Value;
			if (DataMap.TryGetValue(key, out RedDotData value2))
			{
				if (newActiveState)
				{
					value2.StateCount += value.StateCount;
				}
				else
				{
					value2.StateCount -= value.StateCount;
				}
				value2.UpdateRedDotUIActive();
			}
		}
		if (Tree?.Parent != null)
		{
			Tree.Parent.Element.OnChildActiveChange(child, newActiveState);
		}
	}

	private void CalculateStateCount()
	{
		foreach (KeyValuePair<int, RedDotData> item in DataMap)
		{
			int key = item.Key;
			RedDotData value = item.Value;
			bool flag = (byte)(value.StateCount = (OnCheck(key) ? 1 : 0)) != 0;
			if (flag)
			{
				value.SetUIItemActive(value: true);
				NotifyParentStateChange(flag, key);
			}
		}
		if (Tree == null)
		{
			return;
		}
		foreach (RedDotBase key2 in Tree.ChildMap.Keys)
		{
			key2.CalculateStateCount();
		}
	}

	private void NotifyParentStateChange(bool result, int rawUniqueId = 0)
	{
		RedDotBase redDotBase = Tree?.Parent?.Element;
		if (redDotBase != null)
		{
			int num;
			if (!redDotBase.IsMultiple())
			{
				num = 0;
			}
			else
			{
				int parentCheckUid = GetParentCheckUid(rawUniqueId);
				num = ((parentCheckUid >= 0) ? parentCheckUid : rawUniqueId);
			}
			redDotBase.TryGenerateData(num);
			RedDotData data = redDotBase.GetData(num);
			if (data != null && data.OnChildrenStateChange(result))
			{
				redDotBase.StateChangeCallback?.Invoke(data.State, num);
				redDotBase.NotifyParentStateChange(result, num);
			}
		}
	}

	private RedDotData? GetData(int uId)
	{
		DataMap.TryGetValue(uId, out RedDotData value);
		return value;
	}

	private RedDotData TryGenerateData(int uId = 0)
	{
		if (!DataMap.TryGetValue(uId, out RedDotData value))
		{
			value = new RedDotData();
			DataMap[uId] = value;
			CheckSelf(uId);
		}
		return value;
	}

	public void BindUi(int uId = 0, UUIItem? uiItem = null, Action<bool, int>? stateChangeCallback = null)
	{
		TryGenerateData(uId);
		GetData(uId)?.SetUiItem(uiItem);
		StateChangeCallback = stateChangeCallback;
		UpdateState(uId);
	}

	public void UnBindGivenUi(int uId = 0, UUIItem? uiItem = null)
	{
		GetData(uId)?.DeleteUiItem(uiItem);
	}

	public void UnBindUi()
	{
		foreach (RedDotData value in DataMap.Values)
		{
			value.ClearUiItem();
		}
		StateChangeCallback = null;
	}

	public void UnBindGivenUiAndDeleteData(int uId = 0, UUIItem? uiItem = null)
	{
		RedDotData data = GetData(uId);
		if (data != null)
		{
			data.DeleteUiItem(uiItem);
			if (data.GetUiItemSet().Count <= 0)
			{
				RedDotSystem.Instance.PopRedDotEventData(uId, Name.Value);
				DataMap.Remove(uId);
			}
		}
	}

	public void UnBindUiAndClearData()
	{
		UnBindUi();
		foreach (int key in DataMap.Keys)
		{
			RedDotSystem.Instance.PopRedDotEventData(key, Name.Value);
		}
		DataMap.Clear();
	}

	public void UpdateState(int uId = 0)
	{
		RedDotData data = GetData(uId);
		data?.UpdateRedDotUIActive();
		StateChangeCallback?.Invoke(data?.State ?? false, uId);
	}

	public bool IsRedDotActive()
	{
		foreach (RedDotData value in DataMap.Values)
		{
			if (value.State)
			{
				return true;
			}
		}
		return false;
	}

	public ERedDotName? GetParentName()
	{
		return OnGetParentName();
	}

	protected virtual void AddCheckEvent()
	{
	}

	protected virtual void RemoveCheckEvent()
	{
	}

	protected virtual void AddActiveEvents()
	{
	}

	protected virtual void AddDisActiveEvents()
	{
	}

	protected virtual bool OnCheck(int uId = 0)
	{
		return false;
	}

	protected virtual bool IsMultiple()
	{
		return false;
	}

	protected virtual ERedDotName? OnGetParentName()
	{
		return null;
	}

	protected virtual int GetParentCheckUid(int uId)
	{
		return uId;
	}

	protected virtual bool IsAllEventParamAsUId()
	{
		return true;
	}

	public string ToRedDotString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = new StringBuilder();
		StringBuilder stringBuilder3 = new StringBuilder();
		StringBuilder stringBuilder4;
		StringBuilder.AppendInterpolatedStringHandler handler;
		foreach (KeyValuePair<int, RedDotData> item in DataMap)
		{
			int key = item.Key;
			RedDotData value = item.Value;
			stringBuilder3.Clear();
			foreach (UUIItem item2 in value.GetUiItemSet())
			{
				stringBuilder4 = stringBuilder3;
				StringBuilder stringBuilder5 = stringBuilder4;
				handler = new StringBuilder.AppendInterpolatedStringHandler(2, 1, stringBuilder4);
				handler.AppendFormatted(item2.GetDisplayName());
				handler.AppendLiteral(", ");
				stringBuilder5.Append(ref handler);
			}
			stringBuilder4 = stringBuilder2;
			StringBuilder stringBuilder6 = stringBuilder4;
			handler = new StringBuilder.AppendInterpolatedStringHandler(30, 3, stringBuilder4);
			handler.AppendLiteral("{uid:");
			handler.AppendFormatted(key);
			handler.AppendLiteral(", stateCount:");
			handler.AppendFormatted(value.StateCount);
			handler.AppendLiteral(" uiItem:[");
			handler.AppendFormatted(stringBuilder3.ToString());
			handler.AppendLiteral("] }");
			stringBuilder6.Append(ref handler);
		}
		StringBuilder stringBuilder7 = new StringBuilder();
		if (Tree != null)
		{
			foreach (RedDotBase key2 in Tree.ChildMap.Keys)
			{
				stringBuilder4 = stringBuilder7;
				StringBuilder stringBuilder8 = stringBuilder4;
				handler = new StringBuilder.AppendInterpolatedStringHandler(2, 1, stringBuilder4);
				handler.AppendFormatted(key2.Name);
				handler.AppendLiteral(", ");
				stringBuilder8.Append(ref handler);
			}
		}
		stringBuilder4 = stringBuilder;
		StringBuilder stringBuilder9 = stringBuilder4;
		handler = new StringBuilder.AppendInterpolatedStringHandler(25, 4, stringBuilder4);
		handler.AppendLiteral("[红点:");
		handler.AppendFormatted(Name);
		handler.AppendLiteral(" 父红点:");
		handler.AppendFormatted(Tree?.Parent?.Element.Name);
		handler.AppendLiteral(" 子红点:");
		handler.AppendFormatted(stringBuilder7.ToString());
		handler.AppendLiteral("  数据:{ ");
		handler.AppendFormatted(stringBuilder2.ToString());
		handler.AppendLiteral(" }]\n");
		stringBuilder9.Append(ref handler);
		return stringBuilder.ToString();
	}

	public void PrintStateDebugString()
	{
		Log.Instance.Info((ELogModule)119, (ELogAuthor)70, "=======子红点状态打印开始=======：", new ReadOnlySpan<(string, object)>(("Name", (object)Name)));
		foreach (KeyValuePair<int, RedDotData> item in DataMap)
		{
			int key = item.Key;
			RedDotData value = item.Value;
			HashSet<UUIItem> uiItemSet = value.GetUiItemSet();
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("Uid", key);
			buffer[1] = ("State", value.State);
			buffer[2] = ("StateCount", value.StateCount);
			buffer[3] = ("UiItemSize", uiItemSet.Count);
			instance.Info((ELogModule)119, (ELogAuthor)70, "红点状态数据：", (ReadOnlySpan<(string, object)>)buffer);
			foreach (UUIItem item2 in uiItemSet)
			{
				Log.Instance.Info((ELogModule)119, (ELogAuthor)70, "受控制的UI对象", new ReadOnlySpan<(string, object)>(("UiItem", (object)item2.GetDisplayName())));
			}
		}
		Log.Instance.Info((ELogModule)119, (ELogAuthor)70, "=======子红点状态打印结束=======：", new ReadOnlySpan<(string, object)>(("Name", (object)Name)));
	}

	public void UpdateAllRedDotData()
	{
		foreach (int key in DataMap.Keys)
		{
			PushToEventQueue(key);
		}
	}
}
