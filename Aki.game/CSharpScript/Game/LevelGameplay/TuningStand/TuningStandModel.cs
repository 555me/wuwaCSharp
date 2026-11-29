using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay.TuningStand.Bubble;

namespace CSharpScript.Game.LevelGamePlay.TuningStand;

[Model(0)]
public class TuningStandModel : ModelBase
{
	protected ITuningStand? Config;

	protected List<TuningGridData> GridData = new List<TuningGridData>();

	protected int? CurIndex;

	protected int CurNodeIndex;

	protected bool IsPressing;

	protected TuningStandBubbleProxy? BubbleProxy;

	protected double PrevResetTime;

	protected int ResetTimes;

	protected List<string> EventList = new List<string>();

	protected double CurAkTime;

	private static TuningStandModel? _Instance;

	public static TuningStandModel Instance => _Instance;

	public void LoadData(ITuningStand config)
	{
		Config = config;
		ResetTimes = 0;
		InitGridData();
		InitTalkBubble();
		Log.Instance.Info((ELogModule)109, (ELogAuthor)78, "调律台资源开始加载", default(ReadOnlySpan<(string, object)>));
	}

	public bool GetIsPressing()
	{
		return IsPressing;
	}

	public int? GetCurIndex()
	{
		return CurIndex;
	}

	public List<TuningGridData> GetGridList()
	{
		return GridData;
	}

	protected EGridCheckState CheckOpValidState(TuningGridData from, TuningGridData to)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		ITuningStateData curGridState = from.GetCurGridState();
		if (curGridState.State == EGridBelongType.Empty)
		{
			return EGridCheckState.Invalid;
		}
		if ((int)to.GridType == 0)
		{
			return EGridCheckState.EmptyGrid;
		}
		ITuningStateData curGridState2 = to.GetCurGridState();
		int[] gridLoc = from.GridLoc;
		int[] gridLoc2 = to.GridLoc;
		if (curGridState.State == curGridState2.State)
		{
			return EGridCheckState.SameTuneCut;
		}
		if (Math.Abs(gridLoc[0] - gridLoc2[0]) + Math.Abs(gridLoc[1] - gridLoc2[1]) > 1)
		{
			return EGridCheckState.EmptyGrid;
		}
		if (to.GridMainType == EGridMainType.Start)
		{
			return EGridCheckState.Invalid;
		}
		if (to.GridMainType == EGridMainType.End && !CheckEndValid(from, to))
		{
			return EGridCheckState.Invalid;
		}
		if (from.GridValue > to.GridValue)
		{
			return EGridCheckState.Invalid;
		}
		if (curGridState2.State != EGridBelongType.Empty)
		{
			return EGridCheckState.DiffTuneCut;
		}
		return EGridCheckState.Valid;
	}

	protected bool CheckEndValid(TuningGridData from, TuningGridData to)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I4
		ITuningStateData curGridState = from.GetCurGridState();
		if ((int)to.GridType == 2)
		{
			return curGridState.State == EGridBelongType.Type1;
		}
		return curGridState.State == EGridBelongType.Type2;
	}

	protected void InitGridData()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Invalid comparison between Unknown and I4
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Invalid comparison between Unknown and I4
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		GridData.Clear();
		CurIndex = null;
		CurNodeIndex = 0;
		CreateEventList();
		for (int i = 0; i < Config.BoardConfig.Grids.Count; i++)
		{
			TuningGridData tuningGridData = new TuningGridData();
			tuningGridData.Index = i;
			tuningGridData.GridType = Config.BoardConfig.Grids[i];
			if ((int)tuningGridData.GridType == 1)
			{
				tuningGridData.StaticState.State = EGridBelongType.Type1;
			}
			else if ((int)tuningGridData.GridType == 3)
			{
				tuningGridData.StaticState.State = EGridBelongType.Type2;
			}
			tuningGridData.GridValue = TuningStandDefine.gridValueMap[tuningGridData.GridType];
			tuningGridData.GridMainType = TuningStandDefine.gridMainTypeMap[tuningGridData.GridType];
			GridData.Add(tuningGridData);
		}
	}

	public void ResetGrid()
	{
		if (!(Time.Instance.Now - 3.0 < PrevResetTime))
		{
			TryStartBubbleFlow((ETuningStandBubbleTriggerType)6);
			PrevResetTime = Time.Instance.Now;
			ResetTimes++;
			if (ResetTimes == 3)
			{
				ProcessTooLong();
			}
			InitGridData();
		}
	}

	public void UnloadData()
	{
		Config = null;
		ResetTimes = 0;
		PrevResetTime = 0.0;
		DestroyBubble();
		GridData.Clear();
		CurIndex = null;
		CurNodeIndex = 0;
		EventList.Clear();
	}

	public void InitData(bool isPress)
	{
		IsPressing = isPress;
		CurIndex = null;
	}

	public void OnPress(TuningGridData data)
	{
		EGridMainType gridMainType = data.GridMainType;
		if (gridMainType != EGridMainType.End && gridMainType != EGridMainType.Empty && data.StaticState.State != EGridBelongType.Empty)
		{
			EventSystem.Instance.Emit(EEventName.TuningStandOnLinkMiss, p1: false);
			InitData(isPress: true);
			int index = data.Index;
			CurIndex = index;
			TryStartBubbleFlow((ETuningStandBubbleTriggerType)1);
			if (ClearAllNextPathStatic(index))
			{
				PlayAkEvent(isForward: false);
			}
			else
			{
				PlayStartEvent();
			}
		}
	}

	public void OnRelease(TuningGridData data)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		bool flag = (int)Config.VisualType == 0;
		int? curIndex = CurIndex;
		InitData(isPress: false);
		SaveDynamicGrid();
		EventSystem.Instance.Emit<int?>(EEventName.TuningStandUpdate, null);
		if (CheckAllClear())
		{
			EventSystem.Instance.Emit(EEventName.TuningStandSuccess);
			StartRevolving();
		}
		else
		{
			if (!curIndex.HasValue)
			{
				return;
			}
			int[] array = CheckEndCount();
			if ((GridData[curIndex.Value].GridMainType == EGridMainType.End) & flag)
			{
				if (array[0] == array[1])
				{
					EventSystem.Instance.Emit(EEventName.TuningStandOnLinkMiss, p1: true);
					AudioSystem.Instance.PostEvent("play_ui_tiaolvtai_attention2");
				}
				if (array[0] == 1 && array[1] != 1)
				{
					TryStartBubbleFlow((ETuningStandBubbleTriggerType)3);
				}
				else if (array[0] == array[1])
				{
					TryStartBubbleFlow((ETuningStandBubbleTriggerType)4);
				}
			}
		}
	}

	public EGridCheckReturnState OnHover(TuningGridData data)
	{
		if (!IsPressing)
		{
			return EGridCheckReturnState.Empty;
		}
		TuningGridData tuningGridData = GridData[CurIndex.Value];
		switch (CheckOpValidState(tuningGridData, data))
		{
		case EGridCheckState.EmptyGrid:
			return EGridCheckReturnState.Empty;
		case EGridCheckState.Invalid:
			AudioSystem.Instance.PostEvent("play_ui_tiaolvtai_attention3");
			return EGridCheckReturnState.Error;
		case EGridCheckState.DiffTuneCut:
			ClearAllNextPathDynamic(data.Index);
			break;
		case EGridCheckState.SameTuneCut:
			if (CurIndex != data.Index)
			{
				PlayAkEvent(isForward: false);
			}
			if (!ClearAllNextPathDynamic(data.Index))
			{
				tuningGridData.GetCurGridState().Next = null;
			}
			CurIndex = data.Index;
			return EGridCheckReturnState.Valid;
		}
		data.IsStatic = false;
		tuningGridData.GetCurGridState().Next = data.Index;
		data.DynamicState.State = tuningGridData.GetCurGridState().State;
		data.DynamicState.Prev = CurIndex;
		data.DynamicState.Next = null;
		CurIndex = data.Index;
		PlayAkEvent(isForward: true);
		return EGridCheckReturnState.Valid;
	}

	protected bool ClearAllNextPathStatic(int head)
	{
		TuningGridData tuningGridData = GridData[head];
		if (!tuningGridData.StaticState.Next.HasValue)
		{
			return false;
		}
		tuningGridData.IsStatic = true;
		int? next = tuningGridData.StaticState.Next;
		tuningGridData.StaticState.Next = null;
		while (next.HasValue)
		{
			TuningGridData tuningGridData2 = GridData[next.Value];
			next = tuningGridData2.StaticState.Next;
			tuningGridData2.IsStatic = true;
			tuningGridData2.StaticState.State = EGridBelongType.Empty;
			tuningGridData2.DynamicState.Next = null;
			tuningGridData2.DynamicState.Prev = null;
			tuningGridData2.StaticState.Next = null;
			tuningGridData2.StaticState.Prev = null;
		}
		EventSystem.Instance.Emit<int?>(EEventName.TuningStandUpdate, null);
		return true;
	}

	protected bool ClearAllNextPathDynamic(int head)
	{
		bool flag = false;
		TuningGridData tuningGridData = GridData[head];
		if (tuningGridData.IsStatic)
		{
			tuningGridData.IsStatic = false;
			tuningGridData.DynamicState.State = tuningGridData.StaticState.State;
			tuningGridData.DynamicState.Prev = tuningGridData.StaticState.Prev;
			tuningGridData.DynamicState.Next = tuningGridData.StaticState.Next;
		}
		ITuningStateData curGridState = tuningGridData.GetCurGridState();
		EGridBelongType state = curGridState.State;
		int? next = curGridState.Next;
		curGridState.Next = null;
		List<int> list = new List<int>();
		while (next.HasValue)
		{
			TuningGridData tuningGridData2 = GridData[next.Value];
			next = tuningGridData2.GetCurGridState().Next;
			if (tuningGridData2.GetCurGridState().State != state)
			{
				return false;
			}
			if (tuningGridData2.StaticState.State != state && tuningGridData2.StaticState.State != EGridBelongType.Empty)
			{
				int value = tuningGridData2.StaticState.Prev.Value;
				TuningGridData tuningGridData3 = GridData[value];
				if (tuningGridData3.GetCurGridState().State == tuningGridData3.StaticState.State)
				{
					flag = true;
					list.Add(tuningGridData2.Index);
					continue;
				}
				tuningGridData2.IsStatic = false;
				tuningGridData2.DynamicState.State = EGridBelongType.Empty;
				tuningGridData2.DynamicState.Next = null;
				tuningGridData2.DynamicState.Prev = null;
			}
			else
			{
				tuningGridData2.IsStatic = false;
				tuningGridData2.DynamicState.State = EGridBelongType.Empty;
				tuningGridData2.DynamicState.Next = null;
				tuningGridData2.DynamicState.Prev = null;
			}
		}
		if (flag)
		{
			int num = CheckRecoverLead(list);
			if (num != -1)
			{
				RecoverGrid(num);
			}
		}
		EventSystem.Instance.Emit<int?>(EEventName.TuningStandUpdate, null);
		return flag;
	}

	protected void SaveDynamicGrid()
	{
		foreach (TuningGridData gridDatum in GridData)
		{
			if (!gridDatum.IsStatic)
			{
				gridDatum.IsStatic = true;
				gridDatum.StaticState.State = gridDatum.DynamicState.State;
				gridDatum.StaticState.Next = gridDatum.DynamicState.Next;
				gridDatum.StaticState.Prev = gridDatum.DynamicState.Prev;
				gridDatum.DynamicState.State = EGridBelongType.Empty;
				gridDatum.DynamicState.Next = null;
				gridDatum.DynamicState.Prev = null;
			}
		}
		foreach (TuningGridData gridDatum2 in GridData)
		{
			int? next = gridDatum2.StaticState.Next;
			if (next.HasValue && GridData[next.Value].StaticState.State != gridDatum2.StaticState.State)
			{
				gridDatum2.StaticState.Next = null;
			}
		}
	}

	protected bool CheckAllClear()
	{
		foreach (TuningGridData gridDatum in GridData)
		{
			if (gridDatum.GridMainType != EGridMainType.Empty && gridDatum.StaticState.State == EGridBelongType.Empty)
			{
				return false;
			}
		}
		return true;
	}

	protected int[] CheckEndCount()
	{
		int[] array = new int[2];
		foreach (TuningGridData gridDatum in GridData)
		{
			if (gridDatum.GridMainType == EGridMainType.End)
			{
				array[1]++;
				if (gridDatum.StaticState.State != EGridBelongType.Empty)
				{
					array[0]++;
				}
			}
		}
		return array;
	}

	protected int CheckRecoverLead(List<int> recoverList)
	{
		int count = recoverList.Count;
		if (count == 1)
		{
			return recoverList[0];
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (int recover in recoverList)
		{
			dictionary[recover] = 0;
		}
		foreach (int recover2 in recoverList)
		{
			if (dictionary[recover2] == -1)
			{
				continue;
			}
			int? num = recover2;
			while (num.HasValue)
			{
				if (dictionary.ContainsKey(num.Value))
				{
					int num2 = dictionary[num.Value];
					if (num == recover2)
					{
						dictionary[recover2] = 1;
					}
					else
					{
						if (num2 != 0)
						{
							dictionary[recover2] = num2 + 1;
							break;
						}
						dictionary[num.Value] = -1;
						dictionary[recover2]++;
					}
				}
				num = GridData[num.Value].StaticState.Next;
			}
		}
		foreach (KeyValuePair<int, int> item in dictionary)
		{
			if (item.Value == count)
			{
				return item.Key;
			}
		}
		Log.Instance.Error((ELogModule)109, (ELogAuthor)78, "Check Recover Leading Error", new ReadOnlySpan<(string, object)>(("RecoverList", (object)recoverList)));
		return -1;
	}

	protected void RecoverGrid(int head)
	{
		TuningGridData tuningGridData = GridData[head];
		int? num = head;
		EGridBelongType state = tuningGridData.StaticState.State;
		while (num.HasValue)
		{
			TuningGridData tuningGridData2 = GridData[num.Value];
			if (head != num && tuningGridData2.GetCurGridState().State != EGridBelongType.Empty && tuningGridData2.GetCurGridState().State != state)
			{
				break;
			}
			num = tuningGridData2.StaticState.Next;
			tuningGridData2.IsStatic = true;
			tuningGridData2.DynamicState.Next = null;
			tuningGridData2.DynamicState.Prev = null;
		}
	}

	private void StartRevolving()
	{
		List<int> list = new List<int>();
		foreach (TuningGridData gridDatum in GridData)
		{
			if (gridDatum.GridMainType == EGridMainType.Start)
			{
				list.Add(gridDatum.Index);
			}
		}
		EventSystem.Instance.Emit(EEventName.TuningStandSuccessShowStart, (IReadOnlyList<int>)list);
	}

	protected void CreateEventList()
	{
		EventList.Clear();
		string[] array = Config.NoteSequence?.Split(',') ?? Array.Empty<string>();
		foreach (string node in array)
		{
			string text = TuningStandConfig.Instance?.GetEvent(node);
			if (text != null)
			{
				EventList.Add(text);
			}
		}
	}

	protected void PlayStartEvent()
	{
		if (!(CurAkTime + 0.05000000074505806 > Time.Instance.Now))
		{
			if (CurNodeIndex >= EventList.Count)
			{
				CurNodeIndex = 0;
			}
			AudioSystem.Instance.PostEvent(EventList[CurNodeIndex]);
			CurAkTime = Time.Instance.Now;
		}
	}

	protected void PlayAkEvent(bool isForward)
	{
		if (EventList.Count == 0 || CurAkTime + 0.05000000074505806 > Time.Instance.Now)
		{
			return;
		}
		if (isForward)
		{
			CurNodeIndex++;
			if (CurNodeIndex >= EventList.Count)
			{
				CurNodeIndex = 0;
			}
		}
		else
		{
			CurNodeIndex--;
			if (CurNodeIndex < 0)
			{
				CurNodeIndex = EventList.Count - 1;
			}
		}
		AudioSystem.Instance.PostEvent(EventList[CurNodeIndex]);
		CurAkTime = Time.Instance.Now;
	}

	protected void InitTalkBubble()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		if ((int)Config.VisualType == 1 || Config.BubbleConfig == null)
		{
			BubbleProxy = null;
		}
		else
		{
			BubbleProxy = new TuningStandBubbleProxy(Config.BubbleConfig);
		}
	}

	public bool TryStartBubbleFlow(ETuningStandBubbleTriggerType type)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		if (BubbleProxy == null)
		{
			return false;
		}
		return BubbleProxy.TryStartBubbleFlow(type);
	}

	public void ProcessTooLong()
	{
		TryStartBubbleFlow((ETuningStandBubbleTriggerType)7);
	}

	protected void DestroyBubble()
	{
		BubbleProxy?.Destroy();
		BubbleProxy = null;
	}

	public static TuningStandModel GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new TuningStandModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static TuningStandModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
