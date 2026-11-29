using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Character.Common.Component;

public class CharacterPhysicsAssetComponent : EntityComponent
{
	[StaticVariableRuleIgnore]
	private static readonly FName RagDoll = new FName("RagDoll");

	private bool IsStart;

	private PhysicsState? PhysicsStateInstance;

	private PhysicsAssetLoader? PhysicsLoader;

	private CharacterActorComponent? ActorComp;

	private BaseTagComponent? TagComp;

	private CharacterAnimationComponent? AnimComp;

	private readonly List<ITagTask> TagListeners = new List<ITagTask>();

	[StaticVariableRuleIgnore]
	private static readonly int[] ListenedTags = new int[1] { GameplayTagDefine.EGameplayTagId["行为状态.动作状态.受击.被抓取"] };

	private int ListenedTagsCount;

	private bool IsDebug;

	public override Type[] Dependencies => new Type[3]
	{
		typeof(CharacterActorComponent),
		typeof(BaseTagComponent),
		typeof(CharacterAnimationComponent)
	};

	public override bool NeedClearInternal => true;

	public override bool NeedStartInternal => true;

	private void OnStateInherit(Entity other, bool notInheritMoveAndAnim)
	{
		other.GetComponent<CharacterPhysicsAssetComponent>().PhysicsStateInstance.ClearAnimState();
	}

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		PhysicsStateInstance = new PhysicsState();
		PhysicsLoader = new PhysicsAssetLoader();
		return true;
	}

	protected override bool OnStart()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		ActorComp = ((EntityComponent)this).Entity.GetComponent<CharacterActorComponent>();
		if ((int)ActorComp.CreatureData.GetEntityType() == 0 && ActorComp.IsAutonomousProxy)
		{
			TagComp = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>();
			AnimComp = ((EntityComponent)this).Entity.GetComponent<CharacterAnimationComponent>();
			RoleInfo value = ActorComp.CreatureData.GetRoleConfig().Value;
			string roleBody = value.RoleBody;
			Nullable physicsAssetConfigByRoleBody = EntityPhysicsAssetConfig.Instance.GetPhysicsAssetConfigByRoleBody(roleBody);
			int[] listenedTags = ListenedTags;
			foreach (int tagId in listenedTags)
			{
				if (TagComp.HasTag(tagId))
				{
					ListenedTagsCount++;
				}
			}
			PhysicsStateInstance.InitBaseState(ListenedTagsCount > 0);
			IsStart = PhysicsLoader.SetDataAndLoadAsset(ActorComp, physicsAssetConfigByRoleBody.Value, () =>
			{
				SetPhysicsState(PhysicsStateInstance.Active, force: true);
			});
			if (!IsStart)
			{
				return true;
			}
			BaseTagComponent? tagComp = TagComp;
			if (tagComp != null && ((EntityComponent)tagComp).Valid)
			{
				listenedTags = ListenedTags;
				foreach (int num in listenedTags)
				{
					if (TagComp.HasTag(num))
					{
						ListenedTagsCount++;
					}
					ITagTask tagTask = TagComp.ListenForTagAddOrRemove(num, OnListenedTagChanged);
					if (tagTask != null)
					{
						TagListeners.Add(tagTask);
					}
				}
			}
			EventSystem.Instance.AddWithTarget<Entity, bool>(((EntityComponent)this).Entity, EEventName.RoleOnStateInherit, OnStateInherit);
			return true;
		}
		IsStart = false;
		ActorComp = null;
		return true;
	}

	protected override bool OnClear()
	{
		foreach (ITagTask tagListener in TagListeners)
		{
			tagListener.EndTask();
		}
		TagListeners.Clear();
		PhysicsLoader.ClearData();
		if (!IsStart)
		{
			return true;
		}
		EventSystem.Instance.RemoveWithTarget<Entity, bool>(((EntityComponent)this).Entity, EEventName.RoleOnStateInherit, OnStateInherit);
		return true;
	}

	private void OnListenedTagChanged(int tagId, bool tagExist)
	{
		if (tagExist)
		{
			ListenedTagsCount++;
		}
		else
		{
			ListenedTagsCount--;
		}
		if (ListenedTagsCount == 0)
		{
			SetPhysicsState(active: false);
		}
		else
		{
			SetPhysicsState(active: true);
		}
	}

	private void SetPhysicsState(bool active, bool force = false)
	{
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		if ((PhysicsStateInstance.Active == active && !force) || !PhysicsLoader.LoadSuccess)
		{
			return;
		}
		bool flag = true;
		if (active)
		{
			if (!ActorComp.SetMeshCollisionEnabled((ECollisionEnabled)2, "布娃娃效果"))
			{
				Log.Instance.Warn((ELogModule)29, (ELogAuthor)58, "角色物理资产模拟设置CollisionEnable失败", new ReadOnlySpan<(string, object)>(("Entity", (object)((ObjectBase)((EntityComponent)this).Entity).Id)));
				return;
			}
			if (!ActorComp.SetMeshCollisionObjectType((ECollisionChannel)5, "布娃娃效果"))
			{
				Log.Instance.Warn((ELogModule)29, (ELogAuthor)58, "角色物理资产模拟设置CollisionObjectType失败", new ReadOnlySpan<(string, object)>(("Entity", (object)((ObjectBase)((EntityComponent)this).Entity).Id)));
				return;
			}
			((ACharacter)ActorComp.Actor).Mesh.bEnableShearAnim = false;
			foreach (string boneName in PhysicsLoader.BoneNames)
			{
				USkeletalMeshComponent mesh = ((ACharacter)ActorComp.Actor).Mesh;
				FName val = FNameUtil.GetDynamicFName(boneName) ?? FName.NAME_None;
				mesh.SetAllBodiesBelowSimulatePhysics(ref val, true, false);
			}
			if (IsDebug)
			{
				Log.Instance.Info((ELogModule)29, (ELogAuthor)58, "角色开启物理资产模拟", new ReadOnlySpan<(string, object)>(("Entity", (object)((ObjectBase)((EntityComponent)this).Entity).Id)));
			}
		}
		else
		{
			if (!flag || !ActorComp.SetMeshCollisionEnabled((ECollisionEnabled)0, "布娃娃效果") || !ActorComp.SetMeshCollisionObjectType((ECollisionChannel)2, "布娃娃效果"))
			{
				Log.Instance.Warn((ELogModule)29, (ELogAuthor)58, "角色物理资产模拟重新设置Collision失败", new ReadOnlySpan<(string, object)>(("Entity", (object)((ObjectBase)((EntityComponent)this).Entity).Id)));
				return;
			}
			((UPrimitiveComponent)((ACharacter)ActorComp.Actor).Mesh).SetSimulatePhysics(false);
			((ACharacter)ActorComp.Actor).Mesh.bEnableShearAnim = true;
			if (IsDebug)
			{
				Log.Instance.Info((ELogModule)29, (ELogAuthor)58, "角色关闭物理资产模拟", new ReadOnlySpan<(string, object)>(("Entity", (object)((ObjectBase)((EntityComponent)this).Entity).Id)));
			}
			AnimComp.MainAnimInstance.SavePoseSnapshot(RagDoll);
		}
		PhysicsStateInstance.SetNewState(active);
	}

	public bool GetRagRollQuitState()
	{
		bool quitCache = PhysicsStateInstance.QuitCache;
		PhysicsStateInstance.QuitCache = false;
		return quitCache;
	}

	public void SetDebug(bool debug)
	{
		IsDebug = debug;
		if (IsDebug)
		{
			string text = $"\r\n            ------------------------角色物理资产管理组件开启Debug----------------------\r\n            -物理资产: {((USkinnedMeshComponent)((ACharacter)ActorComp.Actor).Mesh).PhysicsAssetOverride}\r\n            -驱动骨骼：{string.Join(", ", PhysicsLoader.BoneNames)}\r\n            -脚本组件管理状态 是否激活：{PhysicsStateInstance.Active}\r\n            -------------------------------------------------------------------------\r\n            ";
			Log.Instance.Info((ELogModule)29, (ELogAuthor)58, text, default(ReadOnlySpan<(string, object)>));
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		CharacterPhysicsAssetComponent characterPhysicsAssetComponent = (CharacterPhysicsAssetComponent)(object)componentTemplate;
		IsStart = characterPhysicsAssetComponent.IsStart;
		if (characterPhysicsAssetComponent.PhysicsStateInstance == null)
		{
			PhysicsStateInstance = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PhysicsStateInstance), "PhysicsStateInstance"))
		{
			return false;
		}
		if (characterPhysicsAssetComponent.PhysicsLoader == null)
		{
			PhysicsLoader = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PhysicsLoader), "PhysicsLoader"))
		{
			return false;
		}
		if (characterPhysicsAssetComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (characterPhysicsAssetComponent.TagComp == null)
		{
			TagComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComp), "TagComp"))
		{
			return false;
		}
		if (characterPhysicsAssetComponent.AnimComp == null)
		{
			AnimComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AnimComp), "AnimComp"))
		{
			return false;
		}
		if (characterPhysicsAssetComponent.TagListeners != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagListeners), "TagListeners"))
		{
			return false;
		}
		ListenedTagsCount = characterPhysicsAssetComponent.ListenedTagsCount;
		IsDebug = characterPhysicsAssetComponent.IsDebug;
		return true;
	}

	static CharacterPhysicsAssetComponent()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
	}
}
