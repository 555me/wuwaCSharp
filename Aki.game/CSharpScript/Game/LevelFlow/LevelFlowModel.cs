using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelFlow.Action;
using CSharpScript.Game.LevelFlow.Section;

namespace CSharpScript.Game.LevelFlow;

public class LevelFlowModel : ModelBase
{
	public bool IsDebug;

	public bool IsIgnoreForceMove;

	private long TreeIncIdInternal;

	private int TreeNodeIdInternal;

	private LevelFlowData? SectionData;

	private int CurrentSectionIndex;

	private LevelFlowSection? CurrentSection;

	private bool IsEndInternal;

	private readonly HashSet<LevelFlowActionBase> DynamicActionSet = new HashSet<LevelFlowActionBase>();

	private Action<bool>? RollbackCompleteCallBack;

	private static LevelFlowModel? _Instance;

	public long TreeIncId => TreeIncIdInternal;

	public int TreeNodeId => TreeNodeIdInternal;

	public bool IsEnd => IsEndInternal;

	public static LevelFlowModel Instance => _Instance;

	public void InitTaskTreeInfo(long treeIncId, int treeNodeId)
	{
		TreeIncIdInternal = treeIncId;
		TreeNodeIdInternal = treeNodeId;
	}

	public void InitTiTanLevelFlowInfo()
	{
		SectionData = new LevelFlowTiTanData();
		SectionData.Init();
	}

	public void StartLevelFlow(int index)
	{
		if (SectionData.GetCapacity() > 0)
		{
			IsEndInternal = false;
			CurrentSectionIndex = index;
			LevelFlowSection section = SectionData.GetSection(CurrentSectionIndex);
			if (section != null)
			{
				CurrentSection = section;
				ExecuteSection(section);
			}
		}
	}

	public void OnTick(float delta)
	{
		if (CurrentSection == null)
		{
			return;
		}
		CurrentSection.Tick(delta);
		foreach (LevelFlowActionBase item in DynamicActionSet)
		{
			item.Tick(delta);
		}
	}

	private void ExecuteSection(LevelFlowSection section)
	{
		section.BindCompleteCallBack(OnSectionComplete);
		section.Enter();
	}

	public void ResetLevelFlow(bool isEnd = false)
	{
		IsEndInternal = isEnd;
		if (CurrentSection != null)
		{
			CurrentSection.BindResetCompleteCallBack(OnSectionResetComplete);
			CurrentSection.Reset();
		}
		foreach (LevelFlowActionBase item in DynamicActionSet)
		{
			item.Reset();
		}
		DynamicActionSet.Clear();
	}

	public void RollBackLevelFlow(Action<bool> rollbackCompleteCallBack)
	{
		if (CurrentSection == null)
		{
			rollbackCompleteCallBack(obj: true);
			return;
		}
		RollbackCompleteCallBack = rollbackCompleteCallBack;
		ResetLevelFlow(isEnd: true);
	}

	public void PushDynamicAction(LevelFlowActionBase action)
	{
		if (!IsEnd && CurrentSection != null)
		{
			DynamicActionSet.Add(action);
			action.BindCompleteCallBack(OnDynamicActionComplete);
			action.Execute();
		}
	}

	private void OnSectionComplete(LevelFlowSection section, bool isSuccess)
	{
		if (!isSuccess)
		{
			if (!IsDebug)
			{
				ResetLevelFlow();
			}
			return;
		}
		if (section.SectionId != CurrentSection.SectionId)
		{
			Log.Instance.Error((ELogModule)275, (ELogAuthor)59, "section回调异常", default(ReadOnlySpan<(string, object)>));
			return;
		}
		CurrentSection.Exit();
		CurrentSectionIndex++;
		if (CurrentSectionIndex < SectionData.GetCapacity())
		{
			LevelFlowSection section2 = SectionData.GetSection(CurrentSectionIndex);
			if (section2 != null)
			{
				CurrentSection = section2;
				ExecuteSection(section2);
			}
		}
		else
		{
			End();
			EventSystem.Instance.Emit(EEventName.OnLevelFlowFinished);
		}
	}

	private void End()
	{
		CurrentSection = null;
		LevelFlowResourceManager.Release();
	}

	private void OnSectionResetComplete(LevelFlowSection section, bool isSuccess)
	{
		if (IsEndInternal)
		{
			End();
			RollbackCompleteCallBack?.Invoke(isSuccess);
			RollbackCompleteCallBack = null;
		}
		else if (!isSuccess)
		{
			Log.Instance.Error((ELogModule)275, (ELogAuthor)59, "回退都失败了，怎么能成功呢", default(ReadOnlySpan<(string, object)>));
		}
		else if (section.SectionId != CurrentSection.SectionId)
		{
			Log.Instance.Error((ELogModule)275, (ELogAuthor)59, "section回调异常", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			CurrentSection.Enter();
		}
	}

	private void OnDynamicActionComplete(LevelFlowActionBase action, bool isSuccess)
	{
		if (isSuccess)
		{
			DynamicActionSet.Remove(action);
		}
	}

	public static LevelFlowModel GetOrCreateInstance()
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
		_Instance = new LevelFlowModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static LevelFlowModel()
	{
		StaticVariableRegister.RegisterAndExecute((System.Action)CreateStaticDefaultValue, (System.Action)ResetStaticDefaultValue);
	}
}
