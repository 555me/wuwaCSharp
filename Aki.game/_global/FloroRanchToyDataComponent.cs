using System;
using Aki.Protocol;

[FloroRanchEntityComponent(EFloroRanchEntityComponent.FloroRanchToyDataComponent)]
public class FloroRanchToyDataComponent : FloroRanchEntityDataBaseComponent
{
	public FloroRanchToyData? ToyData;

	public int Level;

	public override void RefreshEntityData(FloroRanchPlayUnit entityData)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if ((int)entityData.Type != 2)
		{
			Log.Instance.Error((ELogModule)249, (ELogAuthor)59, "FloroRanchToyDataComponent刷新数据类型错误", new ReadOnlySpan<(string, object)>(("EntityType", (object)entityData.Type)));
			return;
		}
		FloroRanchToyData floroRanchToyData = FloroRanchModel.Instance.GetFloroRanchToyData(entityData.Id);
		ToyData = floroRanchToyData;
		Level = (int)MathUtils.Instance.LongToBigInt(entityData.ToyLv);
	}

	public void RefreshLevel(int level)
	{
		Level = level;
	}

	public override string Info()
	{
		return "Name:" + ToyData.Name;
	}

	public override string DebugInfo()
	{
		return $"{ToyData.Id}:{ToyData.Name}";
	}
}
