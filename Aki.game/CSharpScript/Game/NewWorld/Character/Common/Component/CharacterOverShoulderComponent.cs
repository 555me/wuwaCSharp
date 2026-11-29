using System;
using AkiClient.Game.Aki.Character.Role.Common.Data.Structure;
using CSharpScript.Game.Input;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Character.Common.Component;

public class CharacterOverShoulderComponent : EntityComponent
{
	private const string OVER_SHOULDER_CONFIG_PATH = "/Game/Aki/Character/Role/Common/Data/DA/DA_OverShoulderModeConfig.DA_OverShoulderModeConfig";

	public CharacterActorComponent? ActorComp;

	public CharacterInputComponent? InputComp;

	public CharacterUnifiedStateComponent? StateComp;

	public BaseTagComponent? TagComp;

	public RoleGaitComponent? GaitComp;

	private bool IsOverShoulderMode;

	private OverShoulderInputLayer? OverShoulderModeInputLayer;

	private OverShoulderModeConfig? OverShoulderConfig;

	private ITagTask? ChangeOverShoulderMode;

	public override Type[] Dependencies => new Type[3]
	{
		typeof(CharacterActorComponent),
		typeof(CharacterInputComponent),
		typeof(BaseTagComponent)
	};

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	protected override bool OnStart()
	{
		ActorComp = ((EntityComponent)this).Entity.GetComponent<CharacterActorComponent>();
		InputComp = ((EntityComponent)this).Entity.GetComponent<CharacterInputComponent>();
		StateComp = ((EntityComponent)this).Entity.GetComponent<CharacterUnifiedStateComponent>();
		TagComp = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>();
		GaitComp = ((EntityComponent)this).Entity.GetComponent<RoleGaitComponent>();
		AddChangeOverShoulderModeListener();
		return true;
	}

	protected override bool OnEnd()
	{
		RemoveChangeOverShoulderModeListener();
		return true;
	}

	private void AddChangeOverShoulderModeListener()
	{
		ChangeOverShoulderMode = TagComp?.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["功能.功能制作.越肩模式"], (int tagId, bool tagExists) =>
		{
			if (tagExists)
			{
				TryLoadAndInitFromOverShoulderConfigAsset();
			}
			else
			{
				ClearOverShoulderModeState();
			}
		});
	}

	private void RemoveChangeOverShoulderModeListener()
	{
		ClearOverShoulderModeState();
		OverShoulderConfig?.TryAddOrRemoveTags(((EntityComponent)this).Entity, isAdd: false);
		OverShoulderConfig = null;
		ChangeOverShoulderMode?.EndTask();
		ChangeOverShoulderMode = null;
	}

	private void CreateOverShoulderInputLayer()
	{
		if (OverShoulderModeInputLayer != null)
		{
			RemoveOverShoulderInputLayer();
		}
		OverShoulderModeInputLayer = InputController.Instance.CreateInputLayer(EInputLayer.OverShoulder) as OverShoulderInputLayer;
		OverShoulderModeInputLayer.Init(((EntityComponent)this).Entity);
		InputController.Instance.AddInputLayer(((ObjectBase)((EntityComponent)this).Entity).Id, OverShoulderModeInputLayer);
	}

	private void RemoveOverShoulderInputLayer()
	{
		if (OverShoulderModeInputLayer != null)
		{
			InputController.Instance.RemoveInputLayer(OverShoulderModeInputLayer);
			OverShoulderModeInputLayer.Clear();
			OverShoulderModeInputLayer = null;
		}
	}

	private void TryLoadAndInitFromOverShoulderConfigAsset()
	{
		ResourceSystem.Instance.LoadTypeAsync("BP_OverShoulderModeConfig_C", (Action)(() =>
		{
			ResourceSystem.Instance.LoadAsync<BP_OverShoulderModeConfig_C>("/Game/Aki/Character/Role/Common/Data/DA/DA_OverShoulderModeConfig.DA_OverShoulderModeConfig", (Action<BP_OverShoulderModeConfig_C, string>)((BP_OverShoulderModeConfig_C? asset, string _) =>
			{
				if (asset != null && ((UnrealObject)asset).IsValid())
				{
					OverShoulderModeConfig overShoulderModeConfig = new OverShoulderModeConfig();
					overShoulderModeConfig.InitFromAsset(asset);
					if (overShoulderModeConfig.IsValid())
					{
						OverShoulderConfig = overShoulderModeConfig;
						InitOverShoulderModeState();
					}
				}
			}), 100, "js_undefined");
		}), "js_undefined");
	}

	private void InitOverShoulderModeState()
	{
		if (!IsOverShoulderMode)
		{
			IsOverShoulderMode = true;
			Log.Instance.Info((ELogModule)86, (ELogAuthor)51, "[OverShoulderMode] 进入越肩模式", new ReadOnlySpan<(string, object)>(("EntityId", (object)((ObjectBase)((EntityComponent)this).Entity).Id)));
			OverShoulderConfig?.TryAddOrRemoveTags(((EntityComponent)this).Entity);
			CreateOverShoulderInputLayer();
			InputComp?.EnableOverShoulderMode(OverShoulderConfig);
			GaitComp?.EnableSprintStop(enable: false);
		}
	}

	private void ClearOverShoulderModeState()
	{
		if (IsOverShoulderMode)
		{
			IsOverShoulderMode = false;
			Log.Instance.Info((ELogModule)86, (ELogAuthor)51, "[OverShoulderMode] 退出越肩模式", new ReadOnlySpan<(string, object)>(("EntityId", (object)((ObjectBase)((EntityComponent)this).Entity).Id)));
			OverShoulderConfig?.TryAddOrRemoveTags(((EntityComponent)this).Entity, isAdd: false);
			StateComp?.SetDirectionState(ECharDirectionState.FaceDirection);
			Entity entity = ((EntityComponent)this).Entity;
			if (entity != null)
			{
				entity.GetComponent<BaseMoveComponent>()?.SetLockedRotation(@lock: false);
			}
			RemoveOverShoulderInputLayer();
			InputComp?.EnableOverShoulderMode(null);
			GaitComp?.EnableSprintStop(enable: true);
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		CharacterOverShoulderComponent characterOverShoulderComponent = (CharacterOverShoulderComponent)(object)componentTemplate;
		if (characterOverShoulderComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (characterOverShoulderComponent.InputComp == null)
		{
			InputComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)InputComp), "InputComp"))
		{
			return false;
		}
		if (characterOverShoulderComponent.StateComp == null)
		{
			StateComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)StateComp), "StateComp"))
		{
			return false;
		}
		if (characterOverShoulderComponent.TagComp == null)
		{
			TagComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComp), "TagComp"))
		{
			return false;
		}
		if (characterOverShoulderComponent.GaitComp == null)
		{
			GaitComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)GaitComp), "GaitComp"))
		{
			return false;
		}
		IsOverShoulderMode = characterOverShoulderComponent.IsOverShoulderMode;
		if (characterOverShoulderComponent.OverShoulderModeInputLayer == null)
		{
			OverShoulderModeInputLayer = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)OverShoulderModeInputLayer), "OverShoulderModeInputLayer"))
		{
			return false;
		}
		if (characterOverShoulderComponent.OverShoulderConfig == null)
		{
			OverShoulderConfig = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)OverShoulderConfig), "OverShoulderConfig"))
		{
			return false;
		}
		if (characterOverShoulderComponent.ChangeOverShoulderMode == null)
		{
			ChangeOverShoulderMode = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ChangeOverShoulderMode), "ChangeOverShoulderMode"))
		{
			return false;
		}
		return true;
	}
}
