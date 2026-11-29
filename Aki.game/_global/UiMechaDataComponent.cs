using System;
using System.Collections.Generic;
using Aki.Config;

public class UiMechaDataComponent : UiModelComponentBase
{
	private UiModelDataComponent? ModelDataComponent;

	private int MechaConfigIdInternal;

	private readonly Dictionary<int, MechaPartLoadParam> PartMap = new Dictionary<int, MechaPartLoadParam>();

	public int MechaConfigId => MechaConfigIdInternal;

	protected override void OnInit()
	{
		ModelDataComponent = Owner.CheckGetComponent<UiModelDataComponent>();
	}

	public void SetLoadParam(MechaModelLoadParam param)
	{
		SetMechaConfigId(param.ModelId);
		PartMap.Clear();
		if (param.Parts != null)
		{
			for (int i = 0; i < param.Parts.Count; i++)
			{
				SetPart(param.Parts[i]);
			}
		}
	}

	public void SetMechaConfigId(int mechaConfigId)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		MechaConfigIdInternal = mechaConfigId;
		Nullable mechaModelConfig = MechaSystemConfig.Instance.GetMechaModelConfig(mechaConfigId);
		if (!mechaModelConfig.HasValue)
		{
			Log.Instance.Error((ELogModule)357, (ELogAuthor)98, "获取机甲模型配置失败", new ReadOnlySpan<(string, object)>(("MechaConfigId", (object)mechaConfigId)));
			return;
		}
		UiModelDataComponent? modelDataComponent = ModelDataComponent;
		MechaModel value = mechaModelConfig.Value;
		modelDataComponent.ModelConfigId = value.UiMeshId;
	}

	public IReadOnlyDictionary<int, MechaPartLoadParam> GetPartMap()
	{
		return PartMap;
	}

	public MechaPartLoadParam? GetPart(int partTypeId)
	{
		if (!PartMap.TryGetValue(partTypeId, out MechaPartLoadParam value))
		{
			return null;
		}
		return value;
	}

	public bool IsPartModelSame(int partTypeId, int partId)
	{
		if (PartMap.TryGetValue(partTypeId, out MechaPartLoadParam value))
		{
			return value.PartId == partId;
		}
		return false;
	}

	public void SetPart(MechaPartLoadParam param)
	{
		if (param.PartTypeId <= 0)
		{
			Log.Instance.Error((ELogModule)357, (ELogAuthor)98, "机甲部件缺少部位Id", new ReadOnlySpan<(string, object)>(("PartId", (object)param.PartId)));
		}
		else
		{
			PartMap[param.PartTypeId] = param;
		}
	}

	public void RemovePart(int partTypeId)
	{
		PartMap.Remove(partTypeId);
	}

	public void ClearPart()
	{
		PartMap.Clear();
	}
}
