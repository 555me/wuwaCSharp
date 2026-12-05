using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Module.HonamiStory;

public class HonamiStoryAreaData
{
	private readonly int AreaId;

	private EHonamiStoryCollectState SecretStateInternal;

	private EHonamiStoryAreaState AreaStateInternal;

	public EHonamiStoryCollectState CollectMascotState => SecretStateInternal;

	public Nullable Config => HonamiStoryConfig.Instance.GetHonamiStoryAreaConfig(AreaId);

	public int Id => AreaId;

	public string Name
	{
		get
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			HonamiStoryArea value = Config.Value;
			return value.Name;
		}
	}

	public string Desc
	{
		get
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			HonamiStoryArea value = Config.Value;
			return value.Desc;
		}
	}

	public int DropId
	{
		get
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			HonamiStoryArea value = Config.Value;
			return value.DropId;
		}
	}

	public bool IsAreaUnlock => AreaStateInternal != EHonamiStoryAreaState.Lock;

	public EHonamiStoryAreaState GetAreaState => AreaStateInternal;

	public bool IsAreaCanEnter => AreaStateInternal != EHonamiStoryAreaState.Lock;

	public bool IsSecretFinished => SecretStateInternal == EHonamiStoryCollectState.Finished;

	public int LevelPlayId
	{
		get
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			HonamiStoryArea value = Config.Value;
			return value.MainBTId;
		}
	}

	public HonamiStoryAreaData(int areaId)
	{
		AreaId = areaId;
		AreaStateInternal = EHonamiStoryAreaState.Lock;
	}

	public void UpdateData(HonamiStoryAreaInfo areaInfo)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		SecretStateInternal = (EHonamiStoryCollectState)areaInfo.SecreteStatus;
		EHonamiStoryAreaState status = (EHonamiStoryAreaState)areaInfo.Status;
		if (AreaStateInternal == EHonamiStoryAreaState.Lock && status == EHonamiStoryAreaState.UnLock)
		{
			int areaId = AreaId;
			HonamiStoryArea value = Config.Value;
			if (value.UnLockTips.Length > 0)
			{
				Dictionary<int, bool> player = LocalStorage.GetPlayer(ELocalStoragePlayerKey.HonamiStorySelectLvAreaUnLockTips, new Dictionary<int, bool>());
				if (!player.ContainsKey(areaId))
				{
					player[areaId] = true;
					LocalStorage.SetPlayer(ELocalStoragePlayerKey.HonamiStorySelectLvAreaUnLockTips, player);
				}
			}
		}
		AreaStateInternal = status;
	}

	public void UpdateCollectMascotState(EHonamiStoryCollectState state)
	{
		SecretStateInternal = state;
	}
}
