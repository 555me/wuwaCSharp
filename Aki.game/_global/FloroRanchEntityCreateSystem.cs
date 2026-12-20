using System;
using Aki.Protocol;

public class FloroRanchEntityCreateSystem
{
	public static FloroRanchEntityBase CreateFloroRanchEntity(FloroRanchPlayUnit entityData)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected I4, but got Unknown
		FloroRanchEntityCreateData floroRanchEntityComponentDefine = FloroRanchEntityDefine.GetFloroRanchEntityComponentDefine((EFloroRanchEntityType)entityData.Type);
		FloroRanchEntityBase floroRanchEntityBase = new FloroRanchEntityBase(entityData);
		(Type, Func<FloroRanchEntityComponentBase>)[] components = floroRanchEntityComponentDefine.Components;
		for (int i = 0; i < components.Length; i++)
		{
			(Type, Func<FloroRanchEntityComponentBase>) tuple = components[i];
			floroRanchEntityBase.AddComponent(tuple.Item1, tuple.Item2);
		}
		floroRanchEntityBase.Init();
		floroRanchEntityBase.RefreshEntityData(entityData);
		return floroRanchEntityBase;
	}
}
