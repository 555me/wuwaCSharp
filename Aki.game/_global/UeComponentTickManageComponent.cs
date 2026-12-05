using System;
using System.Collections.Generic;
using UnrealEngine;

public class UeComponentTickManageComponent : EntityComponent
{
	private readonly List<TWeakObjectPtr<UClass>> Classes = new List<TWeakObjectPtr<UClass>>();

	private readonly List<UActorComponent> UeActorComps = new List<UActorComponent>();

	public override Type[] Dependencies => new Type[1] { typeof(BaseActorComponent) };

	public override bool NeedActivateInternal => true;

	public override bool NeedTickInternal => true;

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		object obj = args.GetP1<CreateEntityData>()?.GetParam<UeComponentTickManageComponent>();
		if (obj != null)
		{
			TWeakObjectPtr<UClass>[] array = obj as TWeakObjectPtr<UClass>[];
			for (int i = 0; i < array.Length; i++)
			{
				TWeakObjectPtr<UClass> item = array[i];
				if (item.IsValid(false, false))
				{
					Classes.Add(item);
				}
			}
		}
		return true;
	}

	protected override void OnActivate()
	{
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		BaseActorComponent component = ((EntityComponent)this).Entity.GetComponent<BaseActorComponent>();
		if (Classes.Count > 0)
		{
			foreach (TWeakObjectPtr<UClass> @class in Classes)
			{
				TArray<UActorComponent> val = component.Owner.K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(TWeakObjectPtrExtensions.GetClass<UClass>(@class)));
				int num = val.Num();
				for (int i = 0; i < num; i++)
				{
					UActorComponent val2 = val.Get(i);
					if (!(val2 is USkeletalMeshComponent) && val2.IsComponentTickEnabled())
					{
						UeActorComps.Add(val2);
						val2.SetComponentTickEnabled(false);
					}
				}
			}
			return;
		}
		TArray<UActorComponent> val3 = component.Owner.K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(UActorComponent.StaticClass()));
		int num2 = val3.Num();
		for (int j = 0; j < num2; j++)
		{
			UActorComponent val4 = val3.Get(j);
			if (!(val4 is USkeletalMeshComponent) && val4.IsComponentTickEnabled())
			{
				UeActorComps.Add(val4);
				val4.SetComponentTickEnabled(false);
			}
		}
	}

	protected override void OnTick(float delta)
	{
		float customTimeDilation = ((AActor)((EntityComponent)this).Entity.GetComponent<BaseCharacterComponent>().Actor).CustomTimeDilation;
		float num = delta * 0.001f * customTimeDilation;
		foreach (UActorComponent ueActorComp in UeActorComps)
		{
			ueActorComp.KuroTickComponentOutside(num);
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		UeComponentTickManageComponent ueComponentTickManageComponent = (UeComponentTickManageComponent)(object)componentTemplate;
		if (ueComponentTickManageComponent.Classes != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)Classes), "Classes"))
		{
			return false;
		}
		if (ueComponentTickManageComponent.UeActorComps != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)UeActorComps), "UeActorComps"))
		{
			return false;
		}
		return true;
	}
}
