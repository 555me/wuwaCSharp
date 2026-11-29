using System;
using System.Collections.Generic;

namespace CSharpScript.Game.LevelGamePlay.ElementalCasket.ElementalField;

[Controller(0)]
public class ElementalFieldVolumeController : ControllerBase
{
	private readonly Dictionary<int, IElementalFieldVolumeProvider> ProviderMap = new Dictionary<int, IElementalFieldVolumeProvider>();

	private List<IActiveVolumeEntry> InternalActiveVolumes = new List<IActiveVolumeEntry>();

	private double LastRefreshTime = -1.0;

	private static ElementalFieldVolumeController? _Instance;

	public IReadOnlyList<IActiveVolumeEntry> ActiveVolumes => Instance.InternalActiveVolumes;

	public static ElementalFieldVolumeController Instance => _Instance;

	private void ClearAll()
	{
		ProviderMap.Clear();
		InternalActiveVolumes = new List<IActiveVolumeEntry>();
		LastRefreshTime = -1.0;
	}

	protected override bool OnLeaveLevel()
	{
		ClearAll();
		return true;
	}

	protected override bool OnClear()
	{
		ClearAll();
		return true;
	}

	public void RegisterProvider(int key, IElementalFieldVolumeProvider provider)
	{
		ProviderMap[key] = provider;
		MarkDirty();
	}

	public void UnregisterProvider(int key)
	{
		if (ProviderMap.Remove(key))
		{
			MarkDirty();
		}
	}

	public void MarkDirty()
	{
		LastRefreshTime = -1.0;
	}

	public bool IsLocationInAnyField(Vector location, Nullable elementalType = null)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		RefreshIfNeeded();
		foreach (IActiveVolumeEntry internalActiveVolume in InternalActiveVolumes)
		{
			if ((!elementalType.HasValue || internalActiveVolume.ElementalType == elementalType) && internalActiveVolume.Volume.ContainsPoint(location))
			{
				return true;
			}
		}
		return false;
	}

	public bool IsSegmentInAnyField(Vector a, Vector b, Nullable elementalType = null)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		RefreshIfNeeded();
		foreach (IActiveVolumeEntry internalActiveVolume in InternalActiveVolumes)
		{
			if ((!elementalType.HasValue || internalActiveVolume.ElementalType == elementalType) && internalActiveVolume.Volume.IntersectsSegment(a, b))
			{
				return true;
			}
		}
		return false;
	}

	public IReadOnlyList<IElementalFieldVolume> GetInternalActiveVolumes(Nullable elementalType = null)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		RefreshIfNeeded();
		List<IElementalFieldVolume> list = new List<IElementalFieldVolume>();
		foreach (IActiveVolumeEntry internalActiveVolume in InternalActiveVolumes)
		{
			if (!elementalType.HasValue || internalActiveVolume.ElementalType == elementalType)
			{
				list.Add(internalActiveVolume.Volume);
			}
		}
		return list;
	}

	public double ComputeDynamicSampleStep(double segmentLength, double featureSize)
	{
		if (featureSize <= 0.0)
		{
			return 64.0;
		}
		double num = featureSize * 0.5;
		double num2 = Math.Ceiling(segmentLength / num);
		return MathUtils.Instance.Clamp(num2, 8.0, 64.0);
	}

	private void RefreshIfNeeded()
	{
		double worldTime = Time.Instance.WorldTime;
		if (LastRefreshTime >= 0.0 && worldTime - LastRefreshTime < 200.0)
		{
			return;
		}
		LastRefreshTime = worldTime;
		InternalActiveVolumes = new List<IActiveVolumeEntry>();
		foreach (IElementalFieldVolumeProvider value in ProviderMap.Values)
		{
			if (value.IsEnabled())
			{
				IElementalFieldVolume elementalFieldVolume = value.GetVolume();
				if (elementalFieldVolume != null)
				{
					InternalActiveVolumes.Add(new ActiveVolumeEntry
					{
						ElementalType = value.GetElementalType(),
						Volume = elementalFieldVolume
					});
				}
			}
		}
	}

	public static ElementalFieldVolumeController GetOrCreateInstance()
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
		_Instance = new ElementalFieldVolumeController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ElementalFieldVolumeController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
