using System;
using Aki.Protocol;

[FloroRanchEntityComponent(EFloroRanchEntityComponent.FloroRanchCardDataComponent)]
public class FloroRanchCardDataComponent : FloroRanchEntityDataBaseComponent
{
	public FloroRanchCardData? CardData;

	public FloroRanchEvolveData? EvolveData;

	public override void RefreshEntityData(FloroRanchPlayUnit entityData)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if ((int)entityData.Type != 1)
		{
			Log.Instance.Error((ELogModule)249, (ELogAuthor)59, "FloroRanchCardDataComponent刷新数据类型错误", new ReadOnlySpan<(string, object)>(("EntityType", (object)entityData.Type)));
			return;
		}
		FloroRanchCardData floroRanchCardData = FloroRanchModel.Instance.GetFloroRanchCardData(entityData.Id);
		CardData = floroRanchCardData;
		RefreshEvolveData(entityData.EvolveData);
	}

	public void RefreshEvolveData(FREvolveData? evolveData)
	{
		if (EvolveData == null)
		{
			if (evolveData != null)
			{
				EvolveData = new FloroRanchEvolveData(evolveData);
			}
		}
		else
		{
			EvolveData.Refresh(evolveData);
		}
	}

	public bool EvolveDataValid()
	{
		if (EvolveData != null)
		{
			return EvolveData.IsValid;
		}
		return false;
	}

	public override string Info()
	{
		return $"{CardData.Id}:{CardData.Name}";
	}

	public override string DebugInfo()
	{
		return $"{CardData.Id}:{CardData.Name}";
	}
}
