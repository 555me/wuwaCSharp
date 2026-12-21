using System;
using System.Collections.Generic;
using Aki.Config;

public class MechaTrialData : MechaBaseData
{
	private readonly int TrialId;

	public MechaTrialData(int trialId)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		Nullable trialMechaConfig = MechaSystemConfig.Instance.GetTrialMechaConfig(trialId);
		int modelId;
		if (!trialMechaConfig.HasValue)
		{
			modelId = 0;
		}
		else
		{
			TrialMecha valueOrDefault = trialMechaConfig.GetValueOrDefault();
			modelId = valueOrDefault.ModelId;
		}
		base._002Ector(modelId);
		TrialId = trialId;
	}

	public override bool IsTrialMecha()
	{
		return true;
	}

	public override int GetEntityRoleId()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		Nullable trialMechaConfig = MechaSystemConfig.Instance.GetTrialMechaConfig(TrialId);
		if (!trialMechaConfig.HasValue)
		{
			return 0;
		}
		TrialMecha valueOrDefault = trialMechaConfig.GetValueOrDefault();
		return valueOrDefault.BindToTrialRole;
	}

	public override int GetMechaId()
	{
		return TrialId;
	}

	public void RefreshFromConfig()
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		SuitData.Clear();
		AttributeData.Clear();
		Nullable trialMechaConfig = MechaSystemConfig.Instance.GetTrialMechaConfig(TrialId);
		if (!trialMechaConfig.HasValue)
		{
			Log.Instance.Error((ELogModule)357, (ELogAuthor)98, "试用机甲配置不存在", new ReadOnlySpan<(string, object)>(("试用Id", (object)TrialId)));
			return;
		}
		TrialMecha value = trialMechaConfig.Value;
		SetLevel(Math.Max(value.Level, 1));
		value = trialMechaConfig.Value;
		Nullable config = ConfigTrialRoleInfoById.GetConfig(value.BindToTrialRole, true);
		int num;
		if (!config.HasValue)
		{
			num = 0;
		}
		else
		{
			TrialRoleInfo valueOrDefault = config.GetValueOrDefault();
			num = valueOrDefault.Level;
		}
		int lv = num;
		AttributeData.FillAllLevelAttrFromConfig(ModelId, MechaSystemConfig.Instance.GetPropertyGrowthConfigByLv(lv));
		RefreshSkillLevels(trialMechaConfig.Value);
		RefreshSuit(trialMechaConfig.Value);
		Nullable mechaModelStuntInfo = MechaSystemConfig.Instance.GetMechaModelStuntInfo(ModelId);
		if (mechaModelStuntInfo.HasValue)
		{
			MechaModelStuntInfo valueOrDefault2 = mechaModelStuntInfo.GetValueOrDefault();
			StuntData.RefreshFreeStuntWheelSlots(valueOrDefault2.GetDefaultFreeStuntsArray());
			StuntData.RefreshDynamicStuntMap(valueOrDefault2.DefaultDynamicStuntsIter());
		}
	}

	private void RefreshSkillLevels(TrialMecha trialConfig)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		for (int i = 0; i < trialConfig.SkillLevelsLength; i++)
		{
			Nullable val = trialConfig.SkillLevels(i);
			if (val.HasValue)
			{
				DicIntInt valueOrDefault = val.GetValueOrDefault();
				dictionary[valueOrDefault.Key] = valueOrDefault.Value;
			}
		}
		SkillData.RefreshSkillLevels(dictionary);
	}

	public void RefreshSuit()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		Nullable trialMechaConfig = MechaSystemConfig.Instance.GetTrialMechaConfig(TrialId);
		if (trialMechaConfig.HasValue)
		{
			TrialMecha valueOrDefault = trialMechaConfig.GetValueOrDefault();
			RefreshSuit(valueOrDefault);
		}
	}

	private void RefreshSuit(TrialMecha trialConfig)
	{
		SuitData.Clear();
		if (trialConfig.UsePlayerDiy && MechaSystemModel.Instance.IsMechaOwned(ModelId))
		{
			RefreshSuitFromPlayer();
		}
		else
		{
			RefreshSuitFromConfig();
		}
	}

	private void RefreshSuitFromPlayer()
	{
		MechaSuitData suitData = MechaSystemModel.Instance.GetMechaData(ModelId).GetSuitData();
		for (int i = 1; i <= 5; i++)
		{
			int partId = suitData.GetPartId(i);
			MechaPartPaintData partPaint = suitData.GetPartPaint(partId);
			SuitData.SetAppearance(i, partId, partPaint?.GetChromaId() ?? 0, partPaint?.GetZoneColors());
		}
	}

	private void RefreshSuitFromConfig()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, TrialMechaPart> dictionary = new Dictionary<int, TrialMechaPart>();
		IReadOnlyList<TrialMechaPart> trialMechaPartConfigList = MechaSystemConfig.Instance.GetTrialMechaPartConfigList(TrialId);
		if (trialMechaPartConfigList != null)
		{
			for (int i = 0; i < trialMechaPartConfigList.Count; i++)
			{
				TrialMechaPart value = trialMechaPartConfigList[i];
				if (!dictionary.TryAdd(value.PartTypeId, value))
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray4<(string, object)> buffer = default;
					buffer[0] = ("试用Id", TrialId);
					buffer[1] = ("行Id", value.Id);
					buffer[2] = ("部位Id", value.PartTypeId);
					buffer[3] = ("部件Id", value.PartId);
					instance.Error((ELogModule)357, (ELogAuthor)98, "试用机甲同一部位配了多个部件，后一行已丢弃", (ReadOnlySpan<(string, object)>)buffer);
				}
			}
		}
		for (int j = 1; j <= 5; j++)
		{
			if (dictionary.TryGetValue(j, out var value2))
			{
				SuitData.SetAppearance(j, value2.PartId, value2.ChromaId, BuildDyeZoneColors(value2));
			}
			else
			{
				SuitData.SetAppearance(j, 0);
			}
		}
	}

	private static int[]? BuildDyeZoneColors(TrialMechaPart row)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		int[] array = null;
		int dyeZoneCount = MechaSystemUtil.GetDyeZoneCount();
		for (int i = 0; i < row.DyeZoneColorsLength; i++)
		{
			Nullable val = row.DyeZoneColors(i);
			if (!val.HasValue)
			{
				continue;
			}
			DicIntInt value = val.Value;
			int key = value.Key;
			if (key < 1 || key > dyeZoneCount)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("行Id", row.Id);
				buffer[1] = ("分区Id", key);
				ref(string, object) reference = ref buffer[2];
				value = val.Value;
				reference = ("染色Id", value.Value);
				instance.Error((ELogModule)357, (ELogAuthor)98, "试用机甲染色的分区Id越界，已丢弃", (ReadOnlySpan<(string, object)>)buffer);
			}
			else
			{
				if (array == null)
				{
					array = new int[dyeZoneCount];
				}
				int[] array2 = array;
				int num = key - 1;
				value = val.Value;
				array2[num] = value.Value;
			}
		}
		return array;
	}
}
