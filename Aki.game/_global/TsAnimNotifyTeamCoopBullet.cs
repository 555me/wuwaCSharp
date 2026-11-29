using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Core.Fight;
using AkiClient.Game.Aki.Data.Fight.Struct;
using CSharpScript.Game;
using CSharpScript.Game.Common.Event;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AnimNotify/TsAnimNotifyTeamCoopBullet.TsAnimNotifyTeamCoopBullet_C")]
public class TsAnimNotifyTeamCoopBullet : TsAnimNotifyBase, IStaticVariableResetter, IUnrealUObject, IUnrealObject
{
	private static Dictionary<(int RoleId, FName BulletName), string?>? MappingBulletIdCache;

	private Dictionary<int, Dictionary<int, HashSet<int>>>? SkillEndBulletIdsMap;

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AnimNotify/TsAnimNotifyTeamCoopBullet.TsAnimNotifyTeamCoopBullet_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_协同子弹映射表;

	private TSoftObjectPtr<UDataTable>? _协同子弹映射表;

	private static int __PropertyOffset_全遍历子弹表法;

	private static int __PropertyOffset_协同子弹名称;

	private static int __PropertyOffset_保底子弹名称;

	private static int __PropertyOffset_队友标签;

	private FGameplayTagContainer? _队友标签;

	private static int __PropertyOffset_槽位1设置;

	private SSkillBehaviorAction? _槽位1设置;

	private static int __PropertyOffset_槽位1旋转偏移;

	private static int __PropertyOffset_槽位2设置;

	private SSkillBehaviorAction? _槽位2设置;

	private static int __PropertyOffset_槽位2旋转偏移;

	private static int __PropertyOffset_伤害结算使用技能释放者;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TSoftObjectPtr<UDataTable> 协同子弹映射表
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _协同子弹映射表 ?? (_协同子弹映射表 = new TSoftObjectPtr<UDataTable>(((UnrealObject)this).NativePtr + __PropertyOffset_协同子弹映射表, (UnrealObject)(object)this));
		}
		set
		{
			FSoftObjectPtr.NativeCopy((value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, ((UnrealObject)this).NativePtr + __PropertyOffset_协同子弹映射表, 1);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool 全遍历子弹表法
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_全遍历子弹表法);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_全遍历子弹表法) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe FName 协同子弹名称
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_协同子弹名称));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_协同子弹名称), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe FName 保底子弹名称
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_保底子弹名称));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_保底子弹名称), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public FGameplayTagContainer 队友标签
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FGameplayTagContainer obj = _队友标签;
			if (obj == null)
			{
				FGameplayTagContainer val = new FGameplayTagContainer(((UnrealObject)this).NativePtr + __PropertyOffset_队友标签, (UnrealObject)(object)this);
				FGameplayTagContainer val2 = val;
				_队友标签 = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FGameplayTagContainer.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_队友标签, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public SSkillBehaviorAction 槽位1设置
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _槽位1设置 ?? (_槽位1设置 = new SSkillBehaviorAction(((UnrealObject)this).NativePtr + __PropertyOffset_槽位1设置, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SSkillBehaviorAction.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_槽位1设置, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe FRotator 槽位1旋转偏移
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FRotator>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_槽位1旋转偏移));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_槽位1旋转偏移), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public SSkillBehaviorAction 槽位2设置
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _槽位2设置 ?? (_槽位2设置 = new SSkillBehaviorAction(((UnrealObject)this).NativePtr + __PropertyOffset_槽位2设置, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SSkillBehaviorAction.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_槽位2设置, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe FRotator 槽位2旋转偏移
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FRotator>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_槽位2旋转偏移));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_槽位2旋转偏移), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool 伤害结算使用技能释放者
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_伤害结算使用技能释放者);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_伤害结算使用技能释放者) = value;
		}
	}

	static TsAnimNotifyTeamCoopBullet()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		MappingBulletIdCache = new Dictionary<(int, FName), string>();
	}

	public static void ResetStaticDefaultValue()
	{
		MappingBulletIdCache = null;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override bool K2_Notify(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAnimNotifyTeamCoopBullet) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_Notify"), StaticClass(), ref num, ref num2))
		{
			return K2_Notify_Implementation(meshComp, animation);
		}
		__K2_Notify_FunctionParams* ptr = (__K2_Notify_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__K2_Notify_FunctionParams)ptr).MeshComp = ((meshComp != null) ? ((UnrealObject)meshComp).NativePtr : 0);
		((__K2_Notify_FunctionParams)ptr).Animation = ((animation != null) ? ((UnrealObject)animation).NativePtr : 0);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		bool _Result = ((__K2_Notify_FunctionParams)ptr).__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected virtual bool K2_Notify_Implementation(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_061f: Unknown result type (might be due to invalid IL or missing references)
		if (!(((UActorComponent)meshComp).GetOwner() is TsBaseCharacter { CharacterActorComponent: { IsAutonomousProxy: not false } } tsBaseCharacter))
		{
			return false;
		}
		FName val = 协同子弹名称;
		FName val2 = 保底子弹名称;
		Nullable coopBulletName = (FNameUtil.IsNothing(val) ? FName.op_Implicit((string)null) : val);
		Nullable fallbackBulletName = (FNameUtil.IsNothing(val2) ? FName.op_Implicit((string)null) : val2);
		if (!coopBulletName.HasValue && !fallbackBulletName.HasValue)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("动画", ((UnrealUObject)animation).GetName());
			buffer[1] = ("角色", ((UnrealUObject)tsBaseCharacter).GetName());
			instance.Error((ELogModule)74, (ELogAuthor)115, "[TeamCoopBullet] 协同攻击未执行：协同和保底子弹名称均未填写，至少配置一个名称", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		if ((UnrealScriptStructProxy)(object)槽位1设置 == (UnrealScriptStructProxy)null || (UnrealScriptStructProxy)(object)槽位2设置 == (UnrealScriptStructProxy)null)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("动画", ((UnrealUObject)animation).GetName());
			buffer2[1] = ("槽位1设置有效", (UnrealScriptStructProxy)(object)槽位1设置 != (UnrealScriptStructProxy)null);
			buffer2[2] = ("槽位2设置有效", (UnrealScriptStructProxy)(object)槽位2设置 != (UnrealScriptStructProxy)null);
			instance2.Error((ELogModule)74, (ELogAuthor)115, "[TeamCoopBullet] 协同攻击未执行：槽位设置为空", (ReadOnlySpan<(string, object)>)buffer2);
			return false;
		}
		if (协同子弹映射表 == (TSoftObjectPtr<UDataTable>)null || !ObjectUtils.SoftObjectReferenceValid<UDataTable>(协同子弹映射表))
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
			buffer3[0] = ("动画", ((UnrealUObject)animation).GetName());
			ref(string, object) reference = ref buffer3[1];
			TSoftObjectPtr<UDataTable> val3 = 协同子弹映射表;
			reference = ("映射表", (val3 != null) ? ((FSoftObjectPtr)val3).ToAssetPathName() : null);
			instance3.Error((ELogModule)74, (ELogAuthor)115, "[TeamCoopBullet] 协同攻击未执行：协同子弹映射表未配置或引用无效", (ReadOnlySpan<(string, object)>)buffer3);
			return false;
		}
		Entity entityNoBlueprint = tsBaseCharacter.GetEntityNoBlueprint();
		if (entityNoBlueprint == null || !((ObjectBase)entityNoBlueprint).Valid)
		{
			Log instance4 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer4 = default;
			buffer4[0] = ("动画", ((UnrealUObject)animation).GetName());
			buffer4[1] = ("角色", ((UnrealUObject)tsBaseCharacter).GetName());
			instance4.Warn((ELogModule)74, (ELogAuthor)115, "[TeamCoopBullet] 协同攻击未执行：施法者实体无效", (ReadOnlySpan<(string, object)>)buffer4);
			return false;
		}
		BaseSkillComponent component = entityNoBlueprint.GetComponent<BaseSkillComponent>();
		Skill skill = component?.CurrentSkill;
		BaseBuffComponent component2 = entityNoBlueprint.GetComponent<BaseBuffComponent>();
		if (component == null || !((EntityComponent)component).Valid || skill == null || component2 == null || !((EntityComponent)component2).Valid)
		{
			Log instance5 = Log.Instance;
			_003C_003Ey__InlineArray5<(string, object)> buffer5 = default;
			buffer5[0] = ("动画", ((UnrealUObject)animation).GetName());
			buffer5[1] = ("施法者EntityId", ((ObjectBase)entityNoBlueprint).Id);
			buffer5[2] = ("技能组件有效", (component != null) ? new bool?(((EntityComponent)component).Valid) : ((bool?)null));
			buffer5[3] = ("当前技能Id", skill?.SkillId);
			buffer5[4] = ("Buff组件有效", (component2 != null) ? new bool?(((EntityComponent)component2).Valid) : ((bool?)null));
			instance5.Warn((ELogModule)74, (ELogAuthor)115, "[TeamCoopBullet] 协同攻击未执行：当前技能或技能/Buff组件无效", (ReadOnlySpan<(string, object)>)buffer5);
			return false;
		}
		long? num = component2.CreateAnimNotifyContent(((UnrealUObject)animation).GetName(), ((UKuroAnimNotify)this).exportIndex);
		if ((!num.HasValue || num.GetValueOrDefault() == 0L) ? true : false)
		{
			Log instance6 = Log.Instance;
			string text = ((((UKuroAnimNotify)this).exportIndex == -1) ? "[TeamCoopBullet] 协同攻击未执行：AN索引未初始化，PIE中修改通知后请保存并重新进入PIE" : "[TeamCoopBullet] 协同攻击未执行：创建AN战斗上下文失败，请检查对应技能和蒙太奇上下文日志");
			_003C_003Ey__InlineArray4<(string, object)> buffer6 = default;
			buffer6[0] = ("动画", ((UnrealUObject)animation).GetName());
			buffer6[1] = ("ANIndex", ((UKuroAnimNotify)this).exportIndex);
			buffer6[2] = ("施法者EntityId", ((ObjectBase)entityNoBlueprint).Id);
			buffer6[3] = ("当前技能Id", skill.SkillId);
			instance6.Error((ELogModule)74, (ELogAuthor)115, text, (ReadOnlySpan<(string, object)>)buffer6);
			return false;
		}
		int currentMontageCorrespondingSkillId = component.GetCurrentMontageCorrespondingSkillId();
		int skillId = ((currentMontageCorrespondingSkillId != 0) ? currentMontageCorrespondingSkillId : component.GetSkillIdWithGroupId(1));
		long? skillContextId = BulletUtil.GetSkillContextId(entityNoBlueprint, skillId);
		BeginSkillBehaviorActionParam actionParam = new BeginSkillBehaviorActionParam
		{
			Entity = entityNoBlueprint,
			SkillComponent = component,
			Skill = skill
		};
		long creatureDataId = entityNoBlueprint.GetComponent<CreatureDataComponent>().GetCreatureDataId();
		int roleId = entityNoBlueprint.GetComponent<CreatureDataComponent>().GetRoleId();
		List<SceneTeamItem> list = new List<SceneTeamItem>();
		if (coopBulletName.HasValue)
		{
			foreach (SceneTeamItem teamItem in SceneTeamModel.Instance.GetTeamItems(onlyMyRole: true))
			{
				if (teamItem.GetCreatureDataId() != creatureDataId)
				{
					list.Add(teamItem);
					if (list.Count == 2)
					{
						break;
					}
				}
			}
		}
		IEnumerable<int> enumerable2;
		if (coopBulletName.HasValue)
		{
			IEnumerable<int> enumerable = GameplayTagUtils.ConvertFromUeContainer(队友标签);
			enumerable2 = enumerable;
		}
		else
		{
			IEnumerable<int> enumerable = Array.Empty<int>();
			enumerable2 = enumerable;
		}
		IEnumerable<int> requiredTags = enumerable2;
		CreateSlotBullet(entityNoBlueprint, (list.Count > 0) ? list[0] : null, 1, 槽位1设置, 槽位1旋转偏移, actionParam, coopBulletName, fallbackBulletName, requiredTags, roleId, skillId, skillContextId, num.Value);
		CreateSlotBullet(entityNoBlueprint, (list.Count > 1) ? list[1] : null, 2, 槽位2设置, 槽位2旋转偏移, actionParam, coopBulletName, fallbackBulletName, requiredTags, roleId, skillId, skillContextId, num.Value);
		return true;
	}

	private void CreateSlotBullet(Entity sourceEntity, SceneTeamItem? teammateItem, int slotIndex, SSkillBehaviorAction action, FRotator rotationOffset, IBeginSkillBehaviorActionParam actionParam, Nullable coopBulletName, Nullable fallbackBulletName, IEnumerable<int> requiredTags, int sourceRoleId, int skillId, long? skillContextId, long contextId)
	{
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0481: Unknown result type (might be due to invalid IL or missing references)
		//IL_0486: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0377: Unknown result type (might be due to invalid IL or missing references)
		//IL_037c: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b6: Unknown result type (might be due to invalid IL or missing references)
		Entity val = null;
		string text = null;
		string item = null;
		bool flag = false;
		List<string> list = null;
		if (coopBulletName.HasValue)
		{
			if (teammateItem == null)
			{
				item = "槽位无对应队友";
			}
			else if (teammateItem.IsDead())
			{
				item = "队友已死亡";
			}
			else
			{
				WorldEntity worldEntity = teammateItem.EntityHandle?.Entity;
				if (worldEntity == null || !((ObjectBase)worldEntity).Valid)
				{
					item = "队友实体无效";
				}
				else
				{
					BaseTagComponent component = ((Entity)worldEntity).GetComponent<BaseTagComponent>();
					if (component == null || !((EntityComponent)component).Valid)
					{
						item = "队友Tag组件无效";
					}
					else if (!component.HasAllTag(requiredTags))
					{
						item = "队友未包含全部配置Tag";
						list = new List<string>();
						foreach (int requiredTag in requiredTags)
						{
							if (!component.HasTag(requiredTag))
							{
								list.Add($"{GameplayTagUtils.GetNameByTagId(requiredTag)}({requiredTag})");
							}
						}
					}
					else
					{
						text = FindBulletIdFromMappingTable(teammateItem.GetConfigId, coopBulletName.Value);
						if (text != null)
						{
							val = (Entity)(object)worldEntity;
						}
						else
						{
							item = "映射表未配置指定子弹名称";
							flag = true;
						}
					}
				}
			}
		}
		FVectorDouble val2 = CalculateSlotLocation(action, actionParam);
		FRotator val3 = UKismetMathLibrary.ComposeRotators(rotationOffset, SkillBehaviorAction.CalculateRotation(action, actionParam));
		FVector val4 = FVectorDouble.op_Implicit(ref Vector.OneVectorDouble);
		FTransformDouble transform = new FTransformDouble(ref val3, ref val2, ref val4);
		if (val != null && text != null && TryCreateSlotBullet(val, text, transform, actionParam, skillId, skillContextId, contextId, slotIndex))
		{
			return;
		}
		if (val != null && text != null)
		{
			item = "协同子弹配置校验或创建失败";
		}
		if (coopBulletName.HasValue && !flag)
		{
			Log instance = Log.Instance;
			string text2 = ((!fallbackBulletName.HasValue) ? "[TeamCoopBullet] 槽位未生成子弹：协同条件不满足或创建失败，且未配置保底子弹" : "[TeamCoopBullet] 协同攻击槽位改用保底子弹");
			_003C_003Ey__InlineArray10<(string, object)> buffer = default;
			buffer[0] = ("槽位", slotIndex);
			buffer[1] = ("原因", item);
			buffer[2] = ("配置TagId", string.Join(",", requiredTags));
			buffer[3] = ("缺失Tag", (list == null) ? "" : string.Join(",", list));
			buffer[4] = ("队友EntityId", (((ObjectBase)(teammateItem?.EntityHandle?.Entity?)).Id).GetValueOrDefault());
			buffer[5] = ("队友CreatureDataId", teammateItem?.GetCreatureDataId());
			buffer[6] = ("队友角色Id", teammateItem?.GetConfigId);
			buffer[7] = ("施法者角色Id", sourceRoleId);
			buffer[8] = ("协同子弹名称", coopBulletName.HasValue ? ((object)coopBulletName.GetValueOrDefault()/*cast due to constrained. prefix*/).ToString() : null);
			buffer[9] = ("保底子弹名称", fallbackBulletName.HasValue ? ((object)fallbackBulletName.GetValueOrDefault()/*cast due to constrained. prefix*/).ToString() : null);
			instance.Warn((ELogModule)74, (ELogAuthor)115, text2, (ReadOnlySpan<(string, object)>)buffer);
		}
		if (fallbackBulletName.HasValue)
		{
			string text3 = FindBulletIdFromMappingTable(sourceRoleId, fallbackBulletName.Value);
			if (text3 == null)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
				buffer2[0] = ("槽位", slotIndex);
				buffer2[1] = ("角色EntityId", ((ObjectBase)sourceEntity).Id);
				buffer2[2] = ("角色Id", sourceRoleId);
				buffer2[3] = ("子弹名称", ((object)fallbackBulletName.Value/*cast due to constrained. prefix*/).ToString());
				instance2.Error((ELogModule)74, (ELogAuthor)115, "[TeamCoopBullet] 槽位未生成子弹：未找到施法者保底子弹，请检查该角色的名称映射及前序查表日志", (ReadOnlySpan<(string, object)>)buffer2);
			}
			else
			{
				TryCreateSlotBullet(sourceEntity, text3, transform, actionParam, skillId, skillContextId, contextId, slotIndex);
			}
		}
	}

	private FVectorDouble CalculateSlotLocation(SSkillBehaviorAction action, IBeginSkillBehaviorActionParam actionParam)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		FVectorDouble val = SkillBehaviorAction.CalculateLocation(action, actionParam);
		if (!IsLocationCorrectionFailed(action, val))
		{
			return val;
		}
		bool bestSpot = action.BestSpot;
		int navigation = action.Navigation;
		try
		{
			action.BestSpot = false;
			action.Navigation = 0;
			return SkillBehaviorAction.CalculateLocation(action, actionParam);
		}
		finally
		{
			action.BestSpot = bestSpot;
			action.Navigation = navigation;
		}
	}

	private bool IsLocationCorrectionFailed(SSkillBehaviorAction action, FVectorDouble location)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		if (!action.BestSpot && action.Navigation <= 0)
		{
			return false;
		}
		if (TEnumAsByte<ESkillBehaviorBestSpotType>.op_Implicit(action.Strategy) == ESkillBehaviorBestSpotType.四向查询_前台角色不穿墙_QTE专用_)
		{
			FVectorDouble val = ((AActor)Global.BaseCharacter).D_K2_GetActorLocation();
			return location.Equals(ref val, 9.999999747378752E-05);
		}
		return location.Equals(ref Vector.ZeroVectorDouble, 9.999999747378752E-05);
	}

	private bool TryCreateSlotBullet(Entity bulletOwner, string bulletRowName, FTransformDouble transform, IBeginSkillBehaviorActionParam actionParam, int skillId, long? skillContextId, long contextId, int slotIndex)
	{
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		BulletDataMain bulletData = BulletConfig.Instance.GetBulletData(bulletOwner, bulletRowName, errorEnable: false);
		if (bulletData == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("槽位", slotIndex);
			buffer[1] = ("角色Id", bulletOwner.GetComponent<CreatureDataComponent>()?.GetRoleId());
			buffer[2] = ("角色EntityId", ((ObjectBase)bulletOwner).Id);
			buffer[3] = ("子弹Id", bulletRowName);
			instance.Error((ELogModule)74, (ELogAuthor)115, "[TeamCoopBullet] 子弹配置未找到：名称已映射到ID，但该角色可用子弹表中没有对应配置", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		if (bulletData.Base.BornPositionStandard != EPositionStandard.父子弹或外部位置)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray6<(string, object)> buffer2 = default;
			buffer2[0] = ("槽位", slotIndex);
			buffer2[1] = ("角色Id", bulletOwner.GetComponent<CreatureDataComponent>()?.GetRoleId());
			buffer2[2] = ("角色EntityId", ((ObjectBase)bulletOwner).Id);
			buffer2[3] = ("子弹Id", bulletRowName);
			buffer2[4] = ("当前出生位置基准", bulletData.Base.BornPositionStandard);
			buffer2[5] = ("要求出生位置基准", EPositionStandard.父子弹或外部位置);
			instance2.Error((ELogModule)74, (ELogAuthor)115, "[TeamCoopBullet] 子弹出生位置基准不匹配：基础设置的出生位置基准必须为父子弹或外部位置", (ReadOnlySpan<(string, object)>)buffer2);
			return false;
		}
		BulletEntity bulletEntity = BulletController.Instance.CreateBulletCustomTarget(bulletOwner, bulletRowName, transform, new BulletController.BulletCreateParams
		{
			SkillId = skillId,
			SkillContextId = skillContextId,
			SyncType = EBulletSyncType.SyncCreate,
			CreateOnAuthority = false,
			BattleContext = actionParam.Skill.BattleContext
		}, contextId);
		if (bulletEntity == null)
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray6<(string, object)> buffer3 = default;
			buffer3[0] = ("槽位", slotIndex);
			buffer3[1] = ("角色Id", bulletOwner.GetComponent<CreatureDataComponent>()?.GetRoleId());
			buffer3[2] = ("角色EntityId", ((ObjectBase)bulletOwner).Id);
			buffer3[3] = ("子弹Id", bulletRowName);
			buffer3[4] = ("技能Id", skillId);
			buffer3[5] = ("AN上下文Id", contextId);
			instance3.Error((ELogModule)74, (ELogAuthor)115, "[TeamCoopBullet] 子弹配置校验通过但创建失败，请检查Bullet创建链日志", (ReadOnlySpan<(string, object)>)buffer3);
			return false;
		}
		if (((ObjectBase)bulletOwner).Id != ((ObjectBase)actionParam.Entity).Id && (bulletData.Base.DestroyOnSkillEnd || bulletData.Move.IsDetachOnSkillEnd))
		{
			RegisterSkillEndBullet(actionParam.Entity, skillId, ((ObjectBase)bulletEntity).Id);
		}
		Log instance4 = Log.Instance;
		_003C_003Ey__InlineArray8<(string, object)> buffer4 = default;
		buffer4[0] = ("槽位", slotIndex);
		buffer4[1] = ("类型", (((ObjectBase)bulletOwner).Id == ((ObjectBase)actionParam.Entity).Id) ? "保底" : "协同");
		buffer4[2] = ("角色Id", bulletOwner.GetComponent<CreatureDataComponent>()?.GetRoleId());
		buffer4[3] = ("角色EntityId", ((ObjectBase)bulletOwner).Id);
		buffer4[4] = ("子弹Id", bulletRowName);
		buffer4[5] = ("子弹EntityId", ((ObjectBase)bulletEntity).Id);
		buffer4[6] = ("技能Id", skillId);
		buffer4[7] = ("AN上下文Id", contextId);
		instance4.Info((ELogModule)74, (ELogAuthor)115, "[TeamCoopBullet] 槽位子弹创建成功", (ReadOnlySpan<(string, object)>)buffer4);
		return true;
	}

	private void RegisterSkillEndBullet(Entity sourceEntity, int skillId, int bulletEntityId)
	{
		if (SkillEndBulletIdsMap == null)
		{
			SkillEndBulletIdsMap = new Dictionary<int, Dictionary<int, HashSet<int>>>();
		}
		if (!SkillEndBulletIdsMap.TryGetValue(((ObjectBase)sourceEntity).Id, out Dictionary<int, HashSet<int>> value))
		{
			if (SkillEndBulletIdsMap.Count == 0)
			{
				EventSystem.Instance.Add<int, int>(EEventName.OnSkillEnd, OnSourceSkillEnd);
			}
			value = new Dictionary<int, HashSet<int>>();
			SkillEndBulletIdsMap[((ObjectBase)sourceEntity).Id] = value;
		}
		if (!value.TryGetValue(skillId, out var value2))
		{
			value2 = (value[skillId] = new HashSet<int>());
		}
		value2.Add(bulletEntityId);
	}

	private void OnSourceSkillEnd(int entityId, int skillId)
	{
		if (SkillEndBulletIdsMap == null || !SkillEndBulletIdsMap.TryGetValue(entityId, out Dictionary<int, HashSet<int>> value) || !value.TryGetValue(skillId, out var value2))
		{
			return;
		}
		foreach (int item in value2)
		{
			BulletEntity bulletEntityById = BulletModel.Instance.GetBulletEntityById(item);
			if (bulletEntityById == null || !((ObjectBase)bulletEntityById).Valid || bulletEntityById.NeedDestroy)
			{
				continue;
			}
			BulletInfo bulletInfo = bulletEntityById.GetBulletInfo();
			BulletDataMain? bulletDataMain = bulletInfo.BulletDataMain;
			if (bulletDataMain.Move.IsDetachOnSkillEnd)
			{
				AActor? actor = bulletInfo.Actor;
				if (actor != null)
				{
					actor.K2_DetachFromActor((EDetachmentRule)1, (EDetachmentRule)1, (EDetachmentRule)1);
				}
			}
			if (bulletDataMain.Base.DestroyOnSkillEnd)
			{
				bulletInfo.IsDestroyByCharSkillEnd = true;
				BulletController.Instance.DestroyBullet(item, summonChild: false);
			}
		}
		value.Remove(skillId);
		if (value.Count <= 0)
		{
			SkillEndBulletIdsMap.Remove(entityId);
			if (SkillEndBulletIdsMap.Count == 0)
			{
				EventSystem.Instance.Remove<int, int>(EEventName.OnSkillEnd, OnSourceSkillEnd);
			}
		}
	}

	public string? FindBulletIdFromMappingTable(int roleId, string bulletName)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		return FindBulletIdFromMappingTable(roleId, new FName(bulletName));
	}

	private string? FindBulletIdFromMappingTable(int roleId, FName bulletName)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<(int, FName), string> dictionary = MappingBulletIdCache ?? (MappingBulletIdCache = new Dictionary<(int, FName), string>());
		(int, FName) key = (roleId, bulletName);
		if (dictionary.TryGetValue(key, out var value))
		{
			return value;
		}
		TSoftObjectPtr<UDataTable> val = 协同子弹映射表;
		UDataTable val2 = val.Get();
		if (val2 == null || !((UnrealObject)val2).IsValid())
		{
			val2 = ResourceSystem.Instance.Load<UDataTable>(((FSoftObjectPtr)val).ToAssetPathName(), "js_undefined");
		}
		if (val2 == null || !((UnrealObject)val2).IsValid())
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("路径", ((FSoftObjectPtr)val).ToAssetPathName());
			buffer[1] = ("角色Id", roleId);
			buffer[2] = ("子弹名称", ((object)bulletName/*cast due to constrained. prefix*/).ToString());
			instance.Error((ELogModule)74, (ELogAuthor)115, "[TeamCoopBullet] 加载协同子弹映射表失败", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		string text = roleId.ToString();
		STeamCoopBullet dataTableRow = DataTableUtil.GetDataTableRow<STeamCoopBullet>(val2, text);
		if ((UnrealScriptStructProxy)(object)dataTableRow == (UnrealScriptStructProxy)null)
		{
			if (UDataTableFunctionLibrary.DoesDataTableRowExist(val2, new FName(text)))
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
				buffer2[0] = ("映射表", ((FSoftObjectPtr)val).ToAssetPathName());
				buffer2[1] = ("角色Id", roleId);
				buffer2[2] = ("RowName", text);
				instance2.Error((ELogModule)74, (ELogAuthor)115, "[TeamCoopBullet] 协同子弹映射角色行存在，但读取失败", (ReadOnlySpan<(string, object)>)buffer2);
				return null;
			}
			dictionary[key] = null;
			return null;
		}
		Enumerator<STeamCoopBulletItem> enumerator = dataTableRow.子弹列表.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				STeamCoopBulletItem current = enumerator.Current;
				if (current.子弹命名 == bulletName && current.子弹Id != 0L)
				{
					return dictionary[key] = current.子弹Id.ToString();
				}
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		dictionary[key] = null;
		return null;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override string GetNotifyName()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAnimNotifyTeamCoopBullet) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("GetNotifyName"), StaticClass(), ref num, ref num2))
		{
			return ((UAnimNotify)this).GetNotifyName_Implementation();
		}
		__GetNotifyName_FunctionParams* ptr = (__GetNotifyName_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		string result = FString.ToString((void*)(&((__GetNotifyName_FunctionParams)ptr).__Result));
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return result;
	}

	protected override string GetNotifyName_Implementation()
	{
		return "后台角色协同子弹";
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AnimNotify/TsAnimNotifyTeamCoopBullet.TsAnimNotifyTeamCoopBullet_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsAnimNotifyTeamCoopBullet()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsAnimNotifyTeamCoopBullet(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsAnimNotifyTeamCoopBullet(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe virtual void __CPPCALL_K2_Notify_Implementation(__K2_Notify_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_Notify_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_Notify_FunctionParams)__Params).Animation);
		((__K2_Notify_FunctionParams)__Params).__Result = K2_Notify_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}

	protected unsafe virtual void __CPPCALL_GetNotifyName_Implementation(__GetNotifyName_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&((__GetNotifyName_FunctionParams)__Params).__Result), ((UAnimNotify)this).GetNotifyName_Implementation());
	}
}
