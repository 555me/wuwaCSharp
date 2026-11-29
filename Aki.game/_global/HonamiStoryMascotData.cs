using System;
using Aki.Config;
using CSharpScript.Game.Module.HonamiStory;

public class HonamiStoryMascotData
{
	private readonly int IdInternal;

	private EHonamiStoryCollectState StateInternal;

	public Nullable Config => HonamiStoryConfig.Instance.GetHonamiStoryMascotConfig(IdInternal);

	public EHonamiStoryCollectState State => StateInternal;

	public int Id => IdInternal;

	public string Name
	{
		get
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			HonamiStoryMascot value = Config.Value;
			return value.Name;
		}
	}

	public string FeatureDesc
	{
		get
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			HonamiStoryMascot value = Config.Value;
			return value.FeatureDesc;
		}
	}

	public string ClueDesc
	{
		get
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			HonamiStoryMascot value = Config.Value;
			return value.ClueDesc;
		}
	}

	public int DropId
	{
		get
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			HonamiStoryMascot value = Config.Value;
			return value.DropId;
		}
	}

	public int AreaId
	{
		get
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			HonamiStoryMascot value = Config.Value;
			return value.AreaId;
		}
	}

	public HonamiStoryMascotData(int configId)
	{
		IdInternal = configId;
	}

	public void UpdateState(EHonamiStoryCollectState state)
	{
		StateInternal = state;
	}
}
