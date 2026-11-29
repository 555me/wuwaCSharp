using System;
using System.Collections.Generic;
using UnrealEngine;

public class CharacterWeaponMesh
{
	public const string WEAPON_HIDDEN_EFFECT = "/Game/Aki/Effect/EffectGroup/Common/DA_Fx_Group_WeaponEnd.DA_Fx_Group_WeaponEnd";

	private const int WEAPON_POOL_MAX_SIZE = 3;

	private readonly List<CharacterWeapon> Weapons = new List<CharacterWeapon>();

	private SkeletalMeshComponentPool? MeshPool;

	private TsBaseCharacter? Actor;

	public CharacterWeapon[] CharacterWeapons => Weapons.ToArray();

	public bool Init(List<USkeletalMeshComponent> components, USkeletalMeshComponent parentComponent, TsBaseCharacter actor, bool bInUsed)
	{
		MeshPool = new SkeletalMeshComponentPool();
		MeshPool.Init(3, (USceneComponent)(object)parentComponent, (AActor)(object)actor, components, bInUsed);
		Actor = actor;
		if (components.Count == 0)
		{
			return true;
		}
		int num = 0;
		foreach (USkeletalMeshComponent component in components)
		{
			Weapons.Add(new CharacterWeapon(num, (UMeshComponent)(object)component, actor.WeaponHideEffect, Actor.EntityId));
			num++;
		}
		return true;
	}

	public void Destroy()
	{
		foreach (CharacterWeapon weapon in Weapons)
		{
			weapon.Destroy();
		}
		Weapons.Clear();
		MeshPool = null;
	}

	public CharacterWeapon[] ChangeCharacterWeapons(int num)
	{
		int count = Weapons.Count;
		if (num > 3)
		{
			return Array.Empty<CharacterWeapon>();
		}
		List<USkeletalMeshComponent> list = MeshPool?.GetComponents(num);
		if (list == null)
		{
			return Array.Empty<CharacterWeapon>();
		}
		if (num < count)
		{
			int count2 = count - num;
			Weapons.RemoveRange(num, count2);
			for (int i = 0; i < num; i++)
			{
				Weapons[i].Mesh = (UMeshComponent)(object)list[i];
			}
		}
		else if (num > count)
		{
			int num2 = num - count;
			for (int j = 0; j < count; j++)
			{
				Weapons[j].Mesh = (UMeshComponent)(object)list[j];
			}
			for (int k = 0; k < num2; k++)
			{
				Weapons.Add(new CharacterWeapon(k + count, (UMeshComponent)(object)list[k + count], Actor.WeaponHideEffect, Actor.EntityId));
			}
		}
		return Weapons.ToArray();
	}

	public void Clean()
	{
		ChangeCharacterWeapons(0);
	}

	public void ShrinkPool()
	{
		MeshPool.Shrink();
	}

	public int GetUsedLength()
	{
		return MeshPool.GetUsedLength();
	}
}
