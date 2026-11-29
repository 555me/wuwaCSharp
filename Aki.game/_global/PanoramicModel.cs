using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;

[Model(0)]
public class PanoramicModel : ModelBase
{
	private PanoramicPointComponent? CurrentPanoramic;

	private Dictionary<long, PanoramicPointComponent>? AllPoints;

	private bool Activated;

	private bool Panoramic;

	private int MotorTag;

	private static PanoramicModel? _Instance;

	public bool IsPanoramic
	{
		get
		{
			return Panoramic;
		}
		set
		{
			Panoramic = value;
		}
	}

	public int PlayMoveMotorTag
	{
		get
		{
			return MotorTag;
		}
		set
		{
			MotorTag = value;
		}
	}

	public static PanoramicModel Instance => _Instance;

	protected override bool OnInit()
	{
		CurrentPanoramic = null;
		Activated = false;
		Panoramic = false;
		AllPoints = new Dictionary<long, PanoramicPointComponent>();
		return true;
	}

	protected override bool OnClear()
	{
		CurrentPanoramic = null;
		Activated = false;
		Panoramic = false;
		ClearPoint();
		return true;
	}

	protected override bool OnLeaveLevel()
	{
		CurrentPanoramic = null;
		Activated = false;
		Panoramic = false;
		ClearPoint();
		return true;
	}

	public void AddPoint(long num, PanoramicPointComponent comp)
	{
		if (AllPoints == null)
		{
			AllPoints = new Dictionary<long, PanoramicPointComponent>();
		}
		Dictionary<long, PanoramicPointComponent>? allPoints = AllPoints;
		if (allPoints != null && allPoints.ContainsKey(num))
		{
			Log.Instance.Info((ELogModule)310, (ELogAuthor)46, "[环视] AddPoint but already have", new ReadOnlySpan<(string, object)>(("Id", (object)num)));
		}
		if (AllPoints != null)
		{
			AllPoints[num] = comp;
		}
	}

	public void RemovePoint(long num)
	{
		Dictionary<long, PanoramicPointComponent>? allPoints = AllPoints;
		if (allPoints != null && allPoints.ContainsKey(num))
		{
			PanoramicPointComponent panoramicPointComponent = AllPoints?.GetValueOrDefault(num);
			if (CurrentPanoramic == panoramicPointComponent)
			{
				CurrentPanoramic = null;
			}
			AllPoints?.Remove(num);
		}
	}

	public void ClearPoint()
	{
		Log.Instance.Info((ELogModule)310, (ELogAuthor)46, "[环视] ClearPoint", default(ReadOnlySpan<(string, object)>));
		AllPoints?.Clear();
		AllPoints = null;
	}

	public PanoramicPointComponent? FindPoint(long num)
	{
		Dictionary<long, PanoramicPointComponent>? allPoints = AllPoints;
		if (allPoints == null || !allPoints.ContainsKey(num))
		{
			Log.Instance.Warn((ELogModule)310, (ELogAuthor)46, "[环视] FindPoint not find", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		return AllPoints?.GetValueOrDefault(num);
	}

	public Dictionary<long, PanoramicPointComponent>? GetPoint()
	{
		return AllPoints;
	}

	public int GetPointNum()
	{
		return AllPoints?.Count ?? 0;
	}

	public void SetCurrentPanoramic(PanoramicPointComponent? value, bool noUpdate = false)
	{
		if (value == null)
		{
			if (noUpdate)
			{
				CurrentPanoramic = null;
				return;
			}
			ChangeAllPanoramicType(EPanoramicType.Default);
			if (Activated)
			{
				Activated = false;
				EventSystem.Instance.Emit(EEventName.OnPanoramicDisable);
			}
			return;
		}
		if (!Activated)
		{
			Activated = true;
			EventSystem.Instance.Emit(EEventName.OnPanoramicActive);
		}
		if (value?.GetId() == CurrentPanoramic?.GetId())
		{
			CurrentPanoramic?.ChangeSpotType(EPanoramicType.Active);
			return;
		}
		ChangeAllPanoramicTypeExecptWhich(EPanoramicType.Default, value?.GetId());
		CurrentPanoramic = value;
		CurrentPanoramic?.ChangeSpotType(EPanoramicType.Active);
	}

	public PanoramicPointComponent? GetCurrentPanoramic()
	{
		return CurrentPanoramic;
	}

	public void ChangeAllPanoramicType(EPanoramicType type)
	{
		if (AllPoints == null)
		{
			return;
		}
		foreach (PanoramicPointComponent value in AllPoints.Values)
		{
			value.ChangeSpotType(type);
		}
	}

	public void ChangeAllPanoramicTypeExecptWhich(EPanoramicType type, long? id)
	{
		if (AllPoints == null)
		{
			return;
		}
		foreach (PanoramicPointComponent value in AllPoints.Values)
		{
			if (value.GetId() != id)
			{
				value.ChangeSpotType(type);
			}
		}
	}

	public static PanoramicModel GetOrCreateInstance()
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
		_Instance = new PanoramicModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static PanoramicModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
