using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Character.BaseCharacter.GameplayABP;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.NewWorld.Character.Common.Component;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Character.Role.Component;

public class RoleLinkedAnimInstComponent : CharacterLinkedAnimInstComponent
{
	public BaseTagComponent? TagComp;

	public CharacterMorphComponent? MorphComp;

	[StaticVariableRuleIgnore]
	private static bool GameplayABPMapInited;

	[StaticVariableRuleIgnore]
	public static Dictionary<int, EGameplayABPType>? PreloadMap;

	[StaticVariableRuleIgnore]
	public static Dictionary<int, EGameplayABPType>? ActivateMap;

	private EGameplayABPType CurrentPreload;

	private EGameplayABPType NextValidPreload;

	private UClass? LoadedClass;

	public override Type[] Dependencies => new Type[3]
	{
		typeof(CharacterActorComponent),
		typeof(BaseTagComponent),
		typeof(CharacterAnimationComponent)
	};

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	protected void OnPrevTagChanged(int tagId, bool tagExist)
	{
		if (!tagExist)
		{
			return;
		}
		EGameplayABPType gameplayABPType = PreloadMap[tagId];
		if (CurrentActivate == EGameplayABPType.None && CurrentPreload != gameplayABPType)
		{
			string path = GetGameplayABPAssetPath(gameplayABPType);
			if (path == "")
			{
				return;
			}
			NextValidPreload = gameplayABPType;
			ResourceSystem.Instance.LoadAsync<UClass>(path, (Action<UClass, string>)((UClass? generatedAnimClass, string _) =>
			{
				//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
				//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
				//IL_0115: Unknown result type (might be due to invalid IL or missing references)
				if (generatedAnimClass == null)
				{
					Log instance2 = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
					buffer2[0] = ("path", path);
					ref(string, object) reference2 = ref buffer2[1];
					CharacterAnimationComponent? animComp2 = AnimComp;
					object item2;
					if (animComp2 == null)
					{
						item2 = null;
					}
					else
					{
						TsBaseCharacter? actor2 = animComp2.Actor;
						item2 = ((actor2 != null) ? ((UnrealUObject)actor2).GetName() : null);
					}
					reference2 = ("Actor", item2);
					instance2.Error((ELogModule)65, (ELogAuthor)58, "Invalid LinkedAnim", (ReadOnlySpan<(string, object)>)buffer2);
				}
				else if (CurrentActivate == EGameplayABPType.None && NextValidPreload == gameplayABPType)
				{
					LoadedClass = generatedAnimClass;
					CurrentPreload = gameplayABPType;
					CharacterAnimationComponent? animComp3 = AnimComp;
					object obj;
					if (animComp3 == null)
					{
						obj = null;
					}
					else
					{
						TsBaseCharacter? actor3 = animComp3.Actor;
						obj = ((actor3 != null) ? ((ACharacter)actor3).Mesh : null);
					}
					USkeletalMeshComponent val = (USkeletalMeshComponent)obj;
					if (val != null)
					{
						val.LinkAnimGraphByTag(CharacterNameDefines.Instance.ABP_GAMEPLAY, TSubclassOf<UAnimInstance>.op_Implicit(generatedAnimClass));
						EventSystem.Instance.EmitWithTarget<UAnimInstance>(((EntityComponent)this).Entity, EEventName.OnRoleGameplayAnimInstChanged, val.GetLinkedAnimGraphInstanceByTag(CharacterNameDefines.Instance.ABP_GAMEPLAY));
					}
				}
			}), 100, "js_undefined");
		}
		else if (CurrentActivate != EGameplayABPType.None && CurrentActivate != gameplayABPType)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("CurrentActivate", CurrentActivate);
			buffer[1] = ("name", gameplayABPType);
			ref(string, object) reference = ref buffer[2];
			CharacterAnimationComponent? animComp = AnimComp;
			object item;
			if (animComp == null)
			{
				item = null;
			}
			else
			{
				TsBaseCharacter? actor = animComp.Actor;
				item = ((actor != null) ? ((UnrealUObject)actor).GetName() : null);
			}
			reference = ("Actor", item);
			instance.Warn((ELogModule)65, (ELogAuthor)6, "LinkedAnim: OnPrevTagChanged 与当前激活不同", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	protected void OnActivateTagChanged(int tagId, bool tagExist)
	{
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		if (!tagExist)
		{
			CurrentActivate = EGameplayABPType.None;
			return;
		}
		EGameplayABPType eGameplayABPType = ActivateMap[tagId];
		if (CurrentActivate == eGameplayABPType)
		{
			return;
		}
		if (CurrentPreload == eGameplayABPType)
		{
			CurrentActivate = eGameplayABPType;
			return;
		}
		if (CurrentPreload != EGameplayABPType.None)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("CurrentPreload", CurrentPreload);
			buffer[1] = ("name", eGameplayABPType);
			ref(string, object) reference = ref buffer[2];
			CharacterAnimationComponent? animComp = AnimComp;
			object item;
			if (animComp == null)
			{
				item = null;
			}
			else
			{
				TsBaseCharacter? actor = animComp.Actor;
				item = ((actor != null) ? ((UnrealUObject)actor).GetName() : null);
			}
			reference = ("Actor", item);
			instance.Warn((ELogModule)65, (ELogAuthor)6, "LinkedAnim: OnActivateTagChanged 没有预加载就使用", (ReadOnlySpan<(string, object)>)buffer);
		}
		CurrentActivate = eGameplayABPType;
		CurrentPreload = eGameplayABPType;
		string gameplayABPAssetPath = GetGameplayABPAssetPath(CurrentActivate);
		if (!(gameplayABPAssetPath == ""))
		{
			UClass val = (LoadedClass = ResourceSystem.Instance.Load<UClass>(gameplayABPAssetPath, "js_undefined"));
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("tag", GameplayTagUtils.GetNameByTagId(tagId));
			buffer2[1] = ("Path", gameplayABPAssetPath);
			ref(string, object) reference2 = ref buffer2[2];
			CharacterAnimationComponent? animComp2 = AnimComp;
			object item2;
			if (animComp2 == null)
			{
				item2 = null;
			}
			else
			{
				TsBaseCharacter? actor2 = animComp2.Actor;
				item2 = ((actor2 != null) ? ((UnrealUObject)actor2).GetName() : null);
			}
			reference2 = ("Actor", item2);
			instance2.Warn((ELogModule)65, (ELogAuthor)6, "LinkedAnim: OnActivateTagChanged 没有预加载", (ReadOnlySpan<(string, object)>)buffer2);
			CharacterAnimationComponent? animComp3 = AnimComp;
			object obj;
			if (animComp3 == null)
			{
				obj = null;
			}
			else
			{
				TsBaseCharacter? actor3 = animComp3.Actor;
				obj = ((actor3 != null) ? ((ACharacter)actor3).Mesh : null);
			}
			USkeletalMeshComponent val2 = (USkeletalMeshComponent)obj;
			if (val2 != null)
			{
				val2.LinkAnimGraphByTag(CharacterNameDefines.Instance.ABP_GAMEPLAY, TSubclassOf<UAnimInstance>.op_Implicit(val));
				EventSystem.Instance.EmitWithTarget<UAnimInstance>(((EntityComponent)this).Entity, EEventName.OnRoleGameplayAnimInstChanged, val2.GetLinkedAnimGraphInstanceByTag(CharacterNameDefines.Instance.ABP_GAMEPLAY));
			}
		}
	}

	private void OnCharacterMorphTypeChanged(Entity entity, EMorphType morphType, EMorphType oldMorphType)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		CharacterAnimationComponent? animComp = AnimComp;
		object obj;
		if (animComp == null)
		{
			obj = null;
		}
		else
		{
			TsBaseCharacter? actor = animComp.Actor;
			obj = ((actor != null) ? ((ACharacter)actor).Mesh : null);
		}
		USkeletalMeshComponent val = (USkeletalMeshComponent)obj;
		if (val == null || LoadedClass == null)
		{
			return;
		}
		CharacterMorphComponent? morphComp = MorphComp;
		if (morphComp != null && ((EntityComponent)morphComp).Valid && MorphComp.GetMorphType() == EMorphType.默认形态)
		{
			UAnimInstance linkedAnimGraphInstanceByTag = val.GetLinkedAnimGraphInstanceByTag(CharacterNameDefines.Instance.ABP_GAMEPLAY);
			if (linkedAnimGraphInstanceByTag == null || !(((UnrealUObject)linkedAnimGraphInstanceByTag).GetClass() == UClass.op_Implicit(LoadedClass)))
			{
				val.LinkAnimGraphByTag(CharacterNameDefines.Instance.ABP_GAMEPLAY, TSubclassOf<UAnimInstance>.op_Implicit(LoadedClass));
			}
		}
	}

	protected override bool OnStart()
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		base.OnStart();
		TagComp = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>();
		MorphComp = ((EntityComponent)this).Entity.GetComponent<CharacterMorphComponent>();
		if (!GameplayABPMapInited)
		{
			GameplayABPMapInited = true;
			PreloadMap = new Dictionary<int, EGameplayABPType>();
			ActivateMap = new Dictionary<int, EGameplayABPType>();
			List<SGameplayABPConfig> dataTableAllRow = DataTableUtil.GetDataTableAllRow<SGameplayABPConfig>(EDataTable.GameplayABP);
			if (dataTableAllRow != null)
			{
				foreach (SGameplayABPConfig item in dataTableAllRow)
				{
					if (GameplayTagUtils.IsValidTag((Nullable)item.PreloadTag))
					{
						PreloadMap[GameplayTagExtensions.TagId(item.PreloadTag)] = TEnumAsByte<EGameplayABPType>.op_Implicit(item.Type);
					}
					if (GameplayTagUtils.IsValidTag((Nullable)item.ActiveTag))
					{
						ActivateMap[GameplayTagExtensions.TagId(item.ActiveTag)] = TEnumAsByte<EGameplayABPType>.op_Implicit(item.Type);
					}
				}
			}
		}
		if (TagComp != null)
		{
			foreach (KeyValuePair<int, EGameplayABPType> item2 in PreloadMap)
			{
				TagComp.AddTagAddOrRemoveListener(item2.Key, OnPrevTagChanged);
			}
			foreach (KeyValuePair<int, EGameplayABPType> item3 in ActivateMap)
			{
				TagComp.AddTagAddOrRemoveListener(item3.Key, OnActivateTagChanged);
			}
		}
		EventSystem.Instance.AddWithTarget((object)((EntityComponent)this).Entity, EEventName.OnCharacterMorphTypeChanged, (Delegate)new Action<Entity, EMorphType, EMorphType>(OnCharacterMorphTypeChanged));
		return true;
	}

	protected override bool OnEnd()
	{
		EventSystem.Instance.RemoveWithTarget((object)((EntityComponent)this).Entity, EEventName.OnCharacterMorphTypeChanged, (Delegate)new Action<Entity, EMorphType, EMorphType>(OnCharacterMorphTypeChanged));
		if (TagComp != null)
		{
			foreach (KeyValuePair<int, EGameplayABPType> item in PreloadMap)
			{
				TagComp.RemoveTagAddOrRemoveListener(item.Key, OnPrevTagChanged);
			}
			foreach (KeyValuePair<int, EGameplayABPType> item2 in ActivateMap)
			{
				TagComp.RemoveTagAddOrRemoveListener(item2.Key, OnActivateTagChanged);
			}
		}
		return ((EntityComponent)this).OnEnd();
	}

	public override bool SyncLinkGameplayAnimBlueprint(EGameplayABPType gameplayType)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (base.SyncLinkGameplayAnimBlueprint(gameplayType))
		{
			USkeletalMeshComponent mesh = ((ACharacter)AnimComp.Actor).Mesh;
			EventSystem.Instance.EmitWithTarget<UAnimInstance>(((EntityComponent)this).Entity, EEventName.OnRoleGameplayAnimInstChanged, mesh.GetLinkedAnimGraphInstanceByTag(CharacterNameDefines.Instance.ABP_GAMEPLAY));
			return true;
		}
		return false;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!base.ClearComponent(componentTemplate))
		{
			return false;
		}
		RoleLinkedAnimInstComponent roleLinkedAnimInstComponent = (RoleLinkedAnimInstComponent)(object)componentTemplate;
		if (roleLinkedAnimInstComponent.TagComp == null)
		{
			TagComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComp), "TagComp"))
		{
			return false;
		}
		if (roleLinkedAnimInstComponent.MorphComp == null)
		{
			MorphComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MorphComp), "MorphComp"))
		{
			return false;
		}
		CurrentPreload = roleLinkedAnimInstComponent.CurrentPreload;
		NextValidPreload = roleLinkedAnimInstComponent.NextValidPreload;
		if (roleLinkedAnimInstComponent.LoadedClass == null)
		{
			LoadedClass = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)LoadedClass), "LoadedClass"))
		{
			return false;
		}
		return true;
	}
}
