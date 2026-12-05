using Aki.Protocol;

public class FloroRanchEntityCreateSystem
{
	public static FloroRanchEntityBase CreateFloroRanchEntity(FloroRanchPlayUnit entityData)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected I4, but got Unknown
		FloroRanchEntityCreateData floroRanchEntityComponentDefine = FloroRanchEntityDefine.GetFloroRanchEntityComponentDefine((EFloroRanchEntityType)entityData.Type);
		FloroRanchEntityBase floroRanchEntityBase = new FloroRanchEntityBase(entityData);
		foreach (var component in floroRanchEntityComponentDefine.Components)
		{
			floroRanchEntityBase.AddComponent(component.ComponentType, component.Ctor);
		}
		floroRanchEntityBase.Init();
		floroRanchEntityBase.RefreshEntityData(entityData);
		return floroRanchEntityBase;
	}
}
