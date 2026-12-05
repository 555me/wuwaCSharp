using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.NewWorld.SceneItem;

namespace CSharpScript.Game.NewWorld.Character.Common.Component;

[Model(0)]
public class ManipulateInteractModel : ModelBase
{
	private double StatueInteractCheckAngleInternal = -1.0;

	private double StatueInteractMoveSpeedInternal = -1.0;

	private double StatueInteractMaxMoveTimeInternal = -1.0;

	public readonly HashSet<SceneItemExploreInteractComponent> InRangePoints = new HashSet<SceneItemExploreInteractComponent>();

	public readonly HashSet<SceneItemExploreInteractComponent> ShootSwordInRangePoints = new HashSet<SceneItemExploreInteractComponent>();

	private static ManipulateInteractModel? _Instance;

	public double StatueInteractCheckAngle => StatueInteractCheckAngleInternal;

	public double StatueInteractMoveSpeed => StatueInteractMoveSpeedInternal;

	public double StatueInteractMaxMoveTime => StatueInteractMaxMoveTimeInternal;

	public static ManipulateInteractModel Instance => _Instance;

	protected override bool OnInit()
	{
		GetCommonValue();
		EventSystem.Instance.Add<bool, SceneItemExploreInteractComponent>(EEventName.OnOverlapSceneItemExploreInteractRange, OnOverlapSceneItemExploreInteractRange);
		return true;
	}

	private void GetCommonValue()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigGlobalConfigFromCsvByName.GetConfig("StatueInteract.CheckAngle", true);
		GlobalConfigFromCsv value;
		if (config.HasValue)
		{
			value = config.Value;
			StatueInteractCheckAngleInternal = double.Parse(value.Value);
		}
		config = ConfigGlobalConfigFromCsvByName.GetConfig("StatueInteract.MoveSpeed", true);
		if (config.HasValue)
		{
			value = config.Value;
			StatueInteractMoveSpeedInternal = int.Parse(value.Value);
		}
		config = ConfigGlobalConfigFromCsvByName.GetConfig("StatueInteract.MaxMoveTime", true);
		if (config.HasValue)
		{
			value = config.Value;
			StatueInteractMaxMoveTimeInternal = double.Parse(value.Value);
		}
	}

	protected override bool OnClear()
	{
		EventSystem.Instance.Remove<bool, SceneItemExploreInteractComponent>(EEventName.OnOverlapSceneItemExploreInteractRange, OnOverlapSceneItemExploreInteractRange);
		return true;
	}

	private void OnOverlapSceneItemExploreInteractRange(bool isEnter, SceneItemExploreInteractComponent exploreInteractComp)
	{
		HashSet<SceneItemExploreInteractComponent> hashSet = (exploreInteractComp.IsShootSwordInteractPoint ? ShootSwordInRangePoints : InRangePoints);
		if (isEnter)
		{
			hashSet.Add(exploreInteractComp);
		}
		else
		{
			hashSet.Remove(exploreInteractComp);
		}
	}

	public static ManipulateInteractModel GetOrCreateInstance()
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
		_Instance = new ManipulateInteractModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ManipulateInteractModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
