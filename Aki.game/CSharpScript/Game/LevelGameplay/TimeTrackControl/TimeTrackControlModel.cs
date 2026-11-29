using System;
using System.Collections.Generic;
using Aki.Protocol;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.NewWorld.SceneItem.Common.Component;

namespace CSharpScript.Game.LevelGamePlay.TimeTrackControl;

[Model(0)]
public class TimeTrackControlModel : ModelBase
{
	private EntityHandle? CurTimeTrackControlEntity;

	private int? CurConfigIndex;

	private ITimelineControlGroup? CurConfig;

	private long CurCreatureDataId;

	private int CurControlPoint;

	private bool CanUpdate;

	private long CurStaticSceneRefEntityId;

	private long CurStaticSceneRefTrueEntityId;

	private IList<ControlPointData>? ControlPointsStates;

	private bool[]? ControlPointsUsable;

	private static TimeTrackControlModel? _Instance;

	public long CreatureDataId => CurCreatureDataId;

	public int ControlPoint => CurControlPoint;

	public bool CanUpdated
	{
		get
		{
			return CanUpdate;
		}
		set
		{
			CanUpdate = value;
		}
	}

	public long RefEntityId
	{
		get
		{
			return CurStaticSceneRefEntityId;
		}
		set
		{
			CurStaticSceneRefEntityId = value;
		}
	}

	public long RefTrueEntityId
	{
		get
		{
			return CurStaticSceneRefTrueEntityId;
		}
		set
		{
			CurStaticSceneRefTrueEntityId = value;
		}
	}

	public EntityHandle? ControllerEntity => CurTimeTrackControlEntity;

	public static TimeTrackControlModel Instance => _Instance;

	public void SetCurrentTimeTrackControl(long inEntityId, int index)
	{
		CurTimeTrackControlEntity = CreatureModel.Instance.GetEntity(inEntityId);
		CurConfigIndex = index;
		EntityHandle? curTimeTrackControlEntity = CurTimeTrackControlEntity;
		CurCreatureDataId = ((curTimeTrackControlEntity != null) ? ((Entity)curTimeTrackControlEntity.Entity).GetComponent<CreatureDataComponent>() : null)?.GetCreatureDataId() ?? 0;
		UpdateCurConfig();
		CanUpdate = true;
	}

	private void UpdateCurConfig()
	{
		if (CurTimeTrackControlEntity != null && CurConfigIndex.HasValue)
		{
			SceneItemTimeTrackControlComponent component = ((Entity)CurTimeTrackControlEntity.Entity).GetComponent<SceneItemTimeTrackControlComponent>();
			if (component != null)
			{
				CurConfig = component.GetTimeTrackControlConfig(CurConfigIndex.Value);
			}
		}
	}

	public int GetConfigStatesCounts()
	{
		if (CurConfig == null)
		{
			return 0;
		}
		using (List<ITimelineTrackControlData>.Enumerator enumerator = CurConfig.ControlConfigs.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				return ITimelineTrackControlDataExtensions.GetControlPoints(enumerator.Current)?.Count ?? 0;
			}
		}
		return 0;
	}

	public float GetConfigSegmentTime()
	{
		if (CurConfig == null)
		{
			return 0.5f;
		}
		return CurConfig.SegmentTime ?? 0.5f;
	}

	public void InitControlInfo(TimelineTraceStartResponse inInfo)
	{
		CurControlPoint = inInfo.ControlPoint;
		ControlPointsStates = (IList<ControlPointData>?)inInfo.PointDatas;
		UpdatePointsUsable();
	}

	public void UpdateControlInfo(int inIndex)
	{
		CurControlPoint = inIndex;
		UpdatePointsUsable();
	}

	public void UpdatePointsUsable()
	{
		int configStatesCounts = GetConfigStatesCounts();
		if (configStatesCounts == 0)
		{
			return;
		}
		if (ControlPointsUsable == null || ControlPointsUsable.Length != configStatesCounts)
		{
			ControlPointsUsable = new bool[configStatesCounts];
		}
		Array.Fill(ControlPointsUsable, value: false);
		ControlPointData val = ControlPointsStates[CurControlPoint];
		ControlPointsUsable[CurControlPoint] = val.LeftEnable || val.RightEnable;
		for (int num = CurControlPoint - 1; num >= 0; num--)
		{
			if (!val.LeftEnable || !ControlPointsUsable[num + 1])
			{
				ControlPointsUsable[num] = false;
			}
			else
			{
				ControlPointsUsable[num] = ControlPointsStates[num + 1].LeftEnable;
			}
		}
		for (int i = CurControlPoint + 1; i < configStatesCounts; i++)
		{
			if (!val.RightEnable || !ControlPointsUsable[i - 1])
			{
				ControlPointsUsable[i] = false;
			}
			else
			{
				ControlPointsUsable[i] = ControlPointsStates[i - 1].RightEnable;
			}
		}
	}

	public bool IsControlPointUsable(int index)
	{
		if (ControlPointsUsable == null || ControlPointsUsable.Length == 0)
		{
			return false;
		}
		if (index > ControlPointsUsable.Length - 1)
		{
			return false;
		}
		return ControlPointsUsable[index];
	}

	public static TimeTrackControlModel GetOrCreateInstance()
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
		_Instance = new TimeTrackControlModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static TimeTrackControlModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
