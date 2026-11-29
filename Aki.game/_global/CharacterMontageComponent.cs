using System;
using AkiClient.Game.Aki.Character.BaseCharacter;
using UnrealEngine;

public class CharacterMontageComponent : BaseMontageComponent
{
	public CharacterAnimationComponent? AnimationComponent;

	public CharacterMorphComponent? MorphComponent;

	private bool HasMorphMontage;

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	protected override bool OnStart()
	{
		AnimationComponent = ((EntityComponent)this).Entity.CheckGetComponent<CharacterAnimationComponent>();
		if (!base.OnStart())
		{
			return false;
		}
		return true;
	}

	public override UAnimInstance? GetMainAnimInstance()
	{
		return AnimationComponent.GetAnimInstance();
	}

	public override void AddMontage(string name, UAnimMontage montage, string path)
	{
		if (HasMorphMontage)
		{
			MorphComponent = MorphComponent ?? ((EntityComponent)this).Entity.GetComponent<CharacterMorphComponent>();
			CharacterMorphComponent morphComponent = MorphComponent;
			if (morphComponent != null)
			{
				EMorphType montagePathMorphType = morphComponent.GetMontagePathMorphType(path);
				if (montagePathMorphType != EMorphType.默认形态)
				{
					morphComponent.AddMorphMontagePath(path, montagePathMorphType);
					if (montage == null)
					{
						Log.Instance.Error((ELogModule)35, (ELogAuthor)68, "添加的多形态蒙太奇不存在", new ReadOnlySpan<(string, object)>(("Name", (object)name)));
						return;
					}
					morphComponent.AddMontage(name, montage, path);
					UKuroStaticLibrary.SetMontageANIndex(montage);
					return;
				}
				if (IsBaseAnimPath(path) && MontagePathMapByName.TryGetValue(name, out string value) && !IsBaseAnimPath(value))
				{
					return;
				}
			}
		}
		base.AddMontage(name, montage, path);
	}

	public override UAnimMontage? GetMontageByName(string name, bool includeMorphMontage = true, bool replaceMorphMontage = false)
	{
		if (includeMorphMontage && HasMorphMontage)
		{
			CharacterMorphComponent morphComponent = MorphComponent;
			if (morphComponent != null && morphComponent.IsMorphing())
			{
				UAnimMontage montageByName = morphComponent.GetMontageByName(name);
				if ((montageByName == null) & replaceMorphMontage)
				{
					montageByName = base.GetMontageByName(name);
				}
				return montageByName;
			}
		}
		return base.GetMontageByName(name);
	}

	public override string? GetMontagePathByName(string name, bool includeMorphMontage = true, bool replaceMorphMontage = false)
	{
		if (includeMorphMontage && HasMorphMontage)
		{
			CharacterMorphComponent morphComponent = MorphComponent;
			if (morphComponent != null && morphComponent.IsMorphing())
			{
				string montagePathByName = morphComponent.GetMontagePathByName(name);
				if ((montagePathByName == null) & replaceMorphMontage)
				{
					montagePathByName = base.GetMontagePathByName(name);
				}
				return montagePathByName;
			}
		}
		return base.GetMontagePathByName(name);
	}

	public void SetHasMorphMontage(bool hasMorphMontage)
	{
		HasMorphMontage = hasMorphMontage;
	}

	private static bool IsBaseAnimPath(string path)
	{
		return path.Contains("/BaseAnim/");
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!base.ClearComponent(componentTemplate))
		{
			return false;
		}
		CharacterMontageComponent characterMontageComponent = (CharacterMontageComponent)(object)componentTemplate;
		if (characterMontageComponent.AnimationComponent == null)
		{
			AnimationComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AnimationComponent), "AnimationComponent"))
		{
			return false;
		}
		if (characterMontageComponent.MorphComponent == null)
		{
			MorphComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MorphComponent), "MorphComponent"))
		{
			return false;
		}
		HasMorphMontage = characterMontageComponent.HasMorphMontage;
		return true;
	}
}
