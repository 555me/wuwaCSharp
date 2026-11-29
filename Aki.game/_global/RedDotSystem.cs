using System;
using System.Collections.Generic;
using CSharpScript.Typing;

public class RedDotSystem : Singleton, ITickable
{
	private readonly LinkedList<RedDotEventData> RedDotEventLinkedList = new LinkedList<RedDotEventData>(new RedDotEventData((int uId) =>
	{
	}, 0, ""));

	private readonly List<RedDotEventData> RedDotEventRecycleList = new List<RedDotEventData>();

	private readonly Dictionary<string, LinkedNode<RedDotEventData>> RedDotRepeatMap = new Dictionary<string, LinkedNode<RedDotEventData>>();

	private RedDotEventData? CurrentEventData;

	private float TICK_TOTAL_TIME = 500f;

	private double TickRemainingTime = 500.0;

	public bool IsOpenLogCallTime;

	private static RedDotSystem? _instance;

	public static RedDotSystem Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new RedDotSystem();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public void PushToEventQueue(TRedDotCheckEvent @event, int id, ERedDotName redDotName)
	{
		string key = redDotName.ToEnumString() + id;
		if (RedDotRepeatMap.ContainsKey(key))
		{
			return;
		}
		if (CurrentEventData?.RedDotName == redDotName.ToEnumString())
		{
			RedDotEventData? currentEventData = CurrentEventData;
			if (currentEventData != null && currentEventData.Id == id)
			{
				Log.Instance.Error((ELogModule)119, (ELogAuthor)70, "红点处理存在循环调用, 详情见堆栈", new ReadOnlySpan<(string, object)>(("红点名", (object)redDotName)));
				return;
			}
		}
		RedDotEventData redDotEventData = GetRedDotEventData(@event, id, redDotName.ToEnumString());
		LinkedNode<RedDotEventData> value = RedDotEventLinkedList.AddTail(redDotEventData);
		RedDotRepeatMap[key] = value;
	}

	public void PopRedDotEventData(int id, ERedDotName redDotName)
	{
		string key = redDotName.ToEnumString() + id;
		if (!RedDotRepeatMap.ContainsKey(key))
		{
			return;
		}
		if (CurrentEventData?.RedDotName == redDotName.ToEnumString())
		{
			RedDotEventData? currentEventData = CurrentEventData;
			if (currentEventData != null && currentEventData.Id == id)
			{
				Log.Instance.Error((ELogModule)119, (ELogAuthor)10, "红点处理存在在当前事件中移除自身", new ReadOnlySpan<(string, object)>(("红点名", (object)redDotName)));
				return;
			}
		}
		if (RedDotRepeatMap.TryGetValue(key, out LinkedNode<RedDotEventData> value))
		{
			RedDotEventLinkedList.RemoveNode(value);
			RedDotRepeatMap.Remove(key);
			RedDotEventRecycleList.Add(value.Element);
		}
	}

	private void HandleRedDotData()
	{
		LinkedNode<RedDotEventData> headNextNode = RedDotEventLinkedList.GetHeadNextNode();
		RedDotEventData redDotEventData = (CurrentEventData = headNextNode.Element);
		RedDotEventLinkedList.RemoveNode(headNextNode);
		RedDotRepeatMap.Remove(redDotEventData.RedDotName + redDotEventData.Id);
		redDotEventData.HandleEvent();
		CurrentEventData = null;
		RedDotEventRecycleList.Add(redDotEventData);
	}

	public void Tick(float deltaTime)
	{
		GameModeModel instance = GameModeModel.Instance;
		if (instance == null || instance.LoadingPhase != ELoadingPhase.Finished)
		{
			return;
		}
		int count = RedDotEventLinkedList.Count;
		if (count > 0)
		{
			int num = count;
			while (TickRemainingTime > 0.0 && num > 0)
			{
				double microseconds = KuroTime.GetMicroseconds64();
				HandleRedDotData();
				double num2 = KuroTime.GetMicroseconds64() - microseconds;
				TickRemainingTime -= num2;
				num--;
			}
			FKuroPerfSightHelper.PostValueFloat1("RedDot", "RedDotCostPerFrame", (float)(long)(((double)TICK_TOTAL_TIME - TickRemainingTime) / 1000.0));
			TickRemainingTime = TICK_TOTAL_TIME;
		}
	}

	public RedDotEventData GetRedDotEventData(TRedDotCheckEvent @event, int id, string redDotName)
	{
		if (RedDotEventRecycleList.Count > 0)
		{
			List<RedDotEventData> redDotEventRecycleList = RedDotEventRecycleList;
			RedDotEventData redDotEventData = redDotEventRecycleList[redDotEventRecycleList.Count - 1];
			RedDotEventRecycleList.RemoveAt(RedDotEventRecycleList.Count - 1);
			redDotEventData.Event = @event;
			redDotEventData.Id = id;
			redDotEventData.RedDotName = redDotName;
			return redDotEventData;
		}
		return new RedDotEventData(@event, id, redDotName);
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		RedDotSystem? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static RedDotSystem()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
