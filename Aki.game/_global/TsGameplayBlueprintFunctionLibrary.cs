using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using Aki.Config;
using Aki.Game.LevelGamePlay.SceneInteractExplore;
using Aki.Protocol;
using Aki.Protocol.Summon;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Character.BaseCharacter.Abilities.GA;
using AkiClient.Game.Aki.Character.Role.FemaleXL.Jiabeilina_FP.Data;
using AkiClient.Game.Aki.Character.Vision;
using AkiClient.Game.Aki.Core.Fight;
using AkiClient.Game.Aki.Core.World;
using AkiClient.Game.Aki.Data.Common.Struct;
using AkiClient.Game.Aki.Data.Fight.Struct;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;
using CSharpScript.Game;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelFlow;
using CSharpScript.Game.LevelFlow.Action;
using CSharpScript.Game.LevelGamePlay.SceneInteractMonsterSummon;
using CSharpScript.Game.LevelGamePlay.SplineMoveTask;
using CSharpScript.Game.LevelGamePlay.TempActorManager;
using CSharpScript.Game.Module.Activity.ActivityContent.Fishing;
using CSharpScript.Game.Module.Area;
using CSharpScript.Game.Module.Battle;
using CSharpScript.Game.Module.QuickHack;
using CSharpScript.Game.NewWorld.Character.Common.Component;
using CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.RemoveWait;
using CSharpScript.Game.NewWorld.Character.Common.Component.Explore;
using CSharpScript.Game.NewWorld.Character.Common.Component.Move;
using CSharpScript.Game.NewWorld.Character.Custom.Components;
using CSharpScript.Game.NewWorld.Common.Component;
using CSharpScript.Game.NewWorld.Pawn.Component;
using CSharpScript.Game.NewWorld.SceneItem.Common.Component;
using CSharpScript.Game.NewWorld.SceneItem.Controller;
using CSharpScript.Game.Utils.CombatDebug;
using CSharpScript.Game.World.RemoveWait;
using Cysharp.Threading.Tasks;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/NewWorld/Character/Common/Blueprint/Utils/TsGameplayBlueprintFunctionLibrary.TsGameplayBlueprintFunctionLibrary_C")]
public class TsGameplayBlueprintFunctionLibrary : UBlueprintFunctionLibrary, IStaticVariableResetter, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __ContainsTag_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public FGameplayTag tag;

		[FieldOffset(16)]
		public nint __WorldContext;

		[FieldOffset(24)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __AddTag_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public FGameplayTag tag;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __AddTagWithDuration_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public float duration;

		[FieldOffset(8)]
		public FGameplayTag tag;

		[FieldOffset(24)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __AddTagByName_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public FString tagName;

		[FieldOffset(24)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __RemoveTag_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public FGameplayTag tag;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __RemoveTagByName_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public FString tagName;

		[FieldOffset(24)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __AddCue_FunctionParams
	{
		[FieldOffset(0)]
		public int instigatorEntityId;

		[FieldOffset(4)]
		public int targetEntityId;

		[FieldOffset(8)]
		public long cueId;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __RemoveCue_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public long cueId;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __SetGameplayCueEffectForceRecycle_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public long cueId;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __IsLogicAutonomousProxy_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __SetRadiusAndHalfHeight_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public float radius;

		[FieldOffset(8)]
		public float halfHeight;

		[FieldOffset(12)]
		public bool updateOverlaps;

		[FieldOffset(13)]
		public bool fixLocation;

		[FieldOffset(16)]
		public nint __WorldContext;

		[FieldOffset(24)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __ResetCapsuleRadiusAndHeight_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public bool fixLocationOnSet;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __RemoveActiveGameplayEffect_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public byte handle;

		[FieldOffset(12)]
		public float stacksToRemove;

		[FieldOffset(16)]
		public nint __WorldContext;

		[FieldOffset(24)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __RemoveBuffByTag_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public FGameplayTag tag;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __AddPassiveSkill_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public long passiveSkillId;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __RemovePassiveSkill_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public long passiveSkillId;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __SetPassiveGaSkillId_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint callObject;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __AddBuffForDebug_FunctionParams
	{
		[FieldOffset(0)]
		public int instigatorEntityId;

		[FieldOffset(4)]
		public int targetEntityId;

		[FieldOffset(8)]
		public long buffId;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __SendCombatEventForDebug_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public FString tagName;

		[FieldOffset(24)]
		public bool needSave;

		[FieldOffset(25)]
		public bool isMainState;

		[FieldOffset(32)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __SendLevelEventForDebug_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public FString tagName;

		[FieldOffset(24)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 56)]
	protected ref struct __AddBuffFromGA_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint target;

		[FieldOffset(16)]
		public long buffId;

		[FieldOffset(24)]
		public FString skillId;

		[FieldOffset(40)]
		public int addCount;

		[FieldOffset(48)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __RemoveBuffById_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public long buffId;

		[FieldOffset(16)]
		public int stackCount;

		[FieldOffset(24)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __GetBuffCountById_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public long buffId;

		[FieldOffset(16)]
		public bool enforceOnGoingCheck;

		[FieldOffset(24)]
		public nint __WorldContext;

		[FieldOffset(32)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __AddGameplayCueLocal_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public float duration;

		[FieldOffset(8)]
		public long cueId;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetGeDebugString_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetTagDebugStrings_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __GetBuffDebugStrings_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public FString buffStr;

		[FieldOffset(24)]
		public nint __WorldContext;

		[FieldOffset(32)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __GetShieldDebugString_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public FString filterStr;

		[FieldOffset(24)]
		public nint __WorldContext;

		[FieldOffset(32)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetPassiveSkillDebugString_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetShieldValue_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public int shieldCid;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public float __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetAttributeDebugString_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetAllAttributeDebugStrings_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetServerBuffString_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetServerTagString_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetServerAttributeString_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetServerPartString_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetServerHateString_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetServerShieldString_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __ServerDebugInfoRequest_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetServerDebugInfoDirty_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetServerDebugInfoDirty_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public bool val;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __DebugResetBaseVal_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public float id;

		[FieldOffset(8)]
		public float val;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __DebugResetFormationValue_FunctionParams
	{
		[FieldOffset(0)]
		public int id;

		[FieldOffset(4)]
		public float val;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __Record_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public bool record;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __RefreshEntityListView_FunctionParams
	{
		[FieldOffset(0)]
		public nint listView;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __RefreshEntityComboBox_FunctionParams
	{
		[FieldOffset(0)]
		public nint comboBox;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __SetEntityComboBox_FunctionParams
	{
		[FieldOffset(0)]
		public nint comboBox;

		[FieldOffset(8)]
		public int entityId;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __SetDebugEntityId_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public FString channel;

		[FieldOffset(24)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetDebugEntityId_FunctionParams
	{
		[FieldOffset(0)]
		public FString channel;

		[FieldOffset(16)]
		public nint __WorldContext;

		[FieldOffset(24)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __IsDebugEntityIdPinned_FunctionParams
	{
		[FieldOffset(0)]
		public FString channel;

		[FieldOffset(16)]
		public nint __WorldContext;

		[FieldOffset(24)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __RefreshBuffListView_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint listView;

		[FieldOffset(16)]
		public FString filterStr;

		[FieldOffset(32)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetBuffIdByHandle_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public int handle;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public long __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetBuffServerIdByHandle_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public int handle;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetBuffDescByHandle_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public int handle;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetBuffActivateByHandle_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public int handle;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetBuffInstigatorStringByHandle_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public int handle;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetBuffPeriodStringByHandle_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public int handle;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetBuffDurationStringByHandle_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public int handle;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetBuffDurationProgress_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public int handle;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public float __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetBuffLivingStatusStringByHandle_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public int handle;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetBuffLevelStringByHandle_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public int handle;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetBuffStackStringByHandle_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public int handle;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetBuffDebugStringByHandle_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public int handle;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetDistance_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public float max;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetAllMovementHistory_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __ResetBaseValueLocal_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public int id;

		[FieldOffset(8)]
		public float val;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetAttributeCurrentValue_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public int attributeId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public float __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetAttributeBaseValue_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public int attributeId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public float __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetRageModeId_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public int id;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetHardnessModeId_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public int id;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 2296)]
	protected ref struct __OnHit_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public byte hitData;

		[FieldOffset(2288)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetBeHitIgnoreRotate_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public bool ignoreRotate;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __CheckHasPart_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetPartRemainedLife_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public FGameplayTag tag;

		[FieldOffset(16)]
		public nint __WorldContext;

		[FieldOffset(24)]
		public float __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __ResetPartLife_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public FGameplayTag tag;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __ActiveStiff_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __DeActiveStiff_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetAcceptedNewBeHitAndReset_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetEnterFkAndReset_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __IsStiff_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetRageModeId_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public float __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetHardnessModeId_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public float __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetBeHitBone_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public FName __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetToughDecreaseValue_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public float __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1168)]
	protected ref struct __GetCounterAttackInfoInternal_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 568)]
	protected ref struct __GetVisionCounterAttackInfoInternal_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetBeHitTime_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public float __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetBeHitAnim_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetEnterFk_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __GetBeHitDirect_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public FVectorDouble __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __GetBeHitLocation_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public FVectorDouble __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __AddCheckBuffList_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public SCounterAttackBuff addValue;

		[FieldOffset(24)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __ClearCheckBuffList_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __CounterAttackEnd_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __VisionCounterAttackEnd_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetCounterAttackEndTime_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public float baseTime;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __IsTriggerCounterAttack_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __ResetTarget_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __SetShowTarget_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint actor;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __ExitLockDirection_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __EnterLockDirection_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetCurrentTarget_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetLockOnDebugLine_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public bool isShow;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __ManipulateValid_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __ManipulateGetDrawTarget_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __ManipulateGetCastTarget_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __ManipulateGetDrawTargetChantTime_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public float __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __ManipulateChant_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint eventBinder;

		[FieldOffset(16)]
		public nint __WorldContext;

		[FieldOffset(24)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __ManipulateDraw_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __ManipulateCast_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public float direction;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __ManipulateReset_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __ManipulateChangeToProjectileState_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __ManipulateChangeToNormalState_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetHoldingActor_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __HasHoldingActor_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetDebugDraw_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public bool isActive;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __ExtraAction_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __SetQtePosition_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public float rotate;

		[FieldOffset(8)]
		public float length;

		[FieldOffset(12)]
		public float height;

		[FieldOffset(16)]
		public bool referenceTarget;

		[FieldOffset(17)]
		public bool adjustWithMonster;

		[FieldOffset(20)]
		public float addHeight;

		[FieldOffset(24)]
		public int qteType;

		[FieldOffset(32)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetGoBattleActor_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetDtSkillInfo_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 96)]
	protected ref struct __GetDtSkillInfoMapForDebug_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetLastActivateSkillTime_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public float __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetLastActivateSkillTime_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public float time;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetSkillElevationAngle_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public float __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetSkillElevationAngle_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public float angle;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __CurrentSkillId_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __CurrentPriority_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetCurrentPriority_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public int priority;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __HasAbility_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public FString skillId;

		[FieldOffset(24)]
		public nint __WorldContext;

		[FieldOffset(32)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 536)]
	protected ref struct __GetSkillInfo_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public FString skillId;

		[FieldOffset(24)]
		public nint __WorldContext;

		[FieldOffset(32)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __SetSkillPriority_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public FString skillId;

		[FieldOffset(24)]
		public float priority;

		[FieldOffset(32)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __EndSkill_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public FString skillId;

		[FieldOffset(24)]
		public bool isSyn;

		[FieldOffset(25)]
		public bool isNotEnd;

		[FieldOffset(32)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 64)]
	protected ref struct __BeginSkill_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public FName skillId;

		[FieldOffset(16)]
		public bool isSyn;

		[FieldOffset(24)]
		public nint target;

		[FieldOffset(32)]
		public FName socketName;

		[FieldOffset(48)]
		public nint __WorldContext;

		[FieldOffset(56)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 56)]
	protected ref struct __BeginSkillAsync_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public FName skillId;

		[FieldOffset(16)]
		public nint target;

		[FieldOffset(24)]
		public FName socketName;

		[FieldOffset(40)]
		public nint eventBinder;

		[FieldOffset(48)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 864)]
	protected ref struct __SkillBehaviorBegin_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint ga;

		[FieldOffset(16)]
		public byte action;

		[FieldOffset(856)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 888)]
	protected ref struct __GetLocationByAction_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint ga;

		[FieldOffset(16)]
		public byte action;

		[FieldOffset(856)]
		public nint __WorldContext;

		[FieldOffset(864)]
		public FVectorDouble __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 880)]
	protected ref struct __GetRotationByAction_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint ga;

		[FieldOffset(16)]
		public byte action;

		[FieldOffset(856)]
		public nint __WorldContext;

		[FieldOffset(864)]
		public FRotator __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 104)]
	protected ref struct __SkillBehaviorSatisfy_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint ga;

		[FieldOffset(16)]
		public byte condition;

		[FieldOffset(88)]
		public nint __WorldContext;

		[FieldOffset(96)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetSkillTarget_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __SetSkillTarget_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint target;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 56)]
	protected ref struct __LockOnTargetAndSetShow_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public byte config;

		[FieldOffset(48)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __IsHasInputDir_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetSkillIdWithGroupId_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public int groupId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetSkillAcceptInput_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetSkillAcceptInput_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public bool skillAcceptInput;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetCommonSkillCanBeInterrupt_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public bool canBeInterrupt;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetCommonSkillCanBeInterrupt_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __OnActivateAbility_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint ga;

		[FieldOffset(16)]
		public bool isCommitSuccess;

		[FieldOffset(24)]
		public nint __WorldContext;

		[FieldOffset(32)]
		public float __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __OnEndAbility_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint ga;

		[FieldOffset(16)]
		public bool wasCancelled;

		[FieldOffset(24)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __GetPriority_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public FString skillId;

		[FieldOffset(24)]
		public nint __WorldContext;

		[FieldOffset(32)]
		public float __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __GetActivePriority_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public FString skillId;

		[FieldOffset(24)]
		public nint __WorldContext;

		[FieldOffset(32)]
		public float __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __GetSkillMontageInstance_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public FString skillId;

		[FieldOffset(24)]
		public int index;

		[FieldOffset(32)]
		public nint __WorldContext;

		[FieldOffset(40)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __GetSkillNeedPlayMontageIndex_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public FString skillId;

		[FieldOffset(24)]
		public nint __WorldContext;

		[FieldOffset(32)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 64)]
	protected ref struct __CreateSpecifiedTagPlayMontageAndWaitAbilityTask_FunctionParams
	{
		[FieldOffset(0)]
		public nint gameplayAbility;

		[FieldOffset(8)]
		public bool checkHit;

		[FieldOffset(12)]
		public FGameplayTag skeletalMeshComponentTag;

		[FieldOffset(24)]
		public int montageIndex;

		[FieldOffset(28)]
		public FName startSection;

		[FieldOffset(40)]
		public float startTimeSeconds;

		[FieldOffset(44)]
		public bool needTick;

		[FieldOffset(48)]
		public float animRootMotionTranslationScale;

		[FieldOffset(56)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __SetSkillRotateLocation_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public FVectorDouble location;

		[FieldOffset(32)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __SetSkillRotateDirect_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public FVectorDouble direct;

		[FieldOffset(32)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __CallAnimBreakPoint_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __RollingGround_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __ActivateAbilityVision_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public byte visionType;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __EndAbilityVision_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public byte visionType;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __ActivateAbilityVisionPlayAudio_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public byte visionType;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetVisionIdList_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __ExitMultiSkillStateOfMorphVision_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetKeepMultiSkillState_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public bool keepOnMorphEnd;

		[FieldOffset(5)]
		public bool keepOnGoDown;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetEnableAttackInputActionOfMorphVision_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public bool bEnable;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetVisionLevelList_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetVisionSkillId_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public float visionId;

		[FieldOffset(8)]
		public float level;

		[FieldOffset(16)]
		public nint __WorldContext;

		[FieldOffset(24)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __InterruptSkill_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public FString skillId;

		[FieldOffset(24)]
		public bool isSyn;

		[FieldOffset(32)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __DeleteSkills_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetCurrentMontageCorrespondingSkillId_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __SetSocketName_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public FString socketName;

		[FieldOffset(24)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetSocketName_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 96)]
	protected ref struct __GetPointTransform_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public FString boneName;

		[FieldOffset(24)]
		public nint __WorldContext;

		[FieldOffset(32)]
		public FTransformDouble __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 64)]
	protected ref struct __PlaySkillMontage2Server_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public FString skillId;

		[FieldOffset(24)]
		public float montageIndex;

		[FieldOffset(28)]
		public float rate;

		[FieldOffset(32)]
		public FString startSection;

		[FieldOffset(48)]
		public float startTimeSeconds;

		[FieldOffset(56)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __EndSkillMontage_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public FString skillId;

		[FieldOffset(24)]
		public float montageIndex;

		[FieldOffset(32)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __BeginAddMoveByInputDirect_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public float maxSpeed;

		[FieldOffset(8)]
		public float accelerationTime;

		[FieldOffset(12)]
		public float decelerationTime;

		[FieldOffset(16)]
		public float delayTime;

		[FieldOffset(24)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __BeginAbsoluteTimeStop_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public float duration;

		[FieldOffset(8)]
		public bool stopMove;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __EndAbsoluteTimeStop_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __BeginTimeStopRequest_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public float duration;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __EndTimeStopRequest_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __EndAddMoveByInputDirect_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __CanActivateFixHook_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __FixHookTargetLocation_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public FVectorDouble __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __FixHookTargetPathways_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __FixHookTargetEnterPortalCapture_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __FixHookTargetActor_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __FixHookTargetIsSuiGuangType_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetHookTargetType_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __FixHookTargetForward_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public FVectorDouble __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __NextFixHookTargetLocation_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public FVectorDouble __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __FixHookTargetInheritSpeed_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __FixHookTargetIsClimb_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetIsHookEndByInterrupt_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public bool isInterrupt;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __FixHookIsSummitPoint_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __FixHookIsNormalPoint_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetHookOverrideSpeed_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __FixHookIsGravityPoint_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __KiteHookSupportSwitchMidway_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __FixHookTargetEntityId_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __SlashHookPointHasLookAtConfig_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __SlashHookPointCharacterLookAtPoint_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public FVectorDouble __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __SlashHookPointIsTakeOverCamera_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __SlashHookPointSafePointLoc_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public FVectorDouble __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __SlashHookPointSafePointRot_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public FRotator __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __StartChargeSlash_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __StopChargeSlash_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __IsSlashGameplayIsSuccess_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;

		[FieldOffset(8)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __GetGravityHookLockInfo_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public SGravityHookLockInfo __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __ChangeGravityByHook_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public int angleRangeMin;

		[FieldOffset(8)]
		public int angleRangeMax;

		[FieldOffset(12)]
		public float smoothSecondMin;

		[FieldOffset(16)]
		public float smoothSecondMax;

		[FieldOffset(20)]
		public bool isLerpCamera;

		[FieldOffset(24)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __SetIgnoreSocketName_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public FString socketName;

		[FieldOffset(24)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __DeleteIgnoreSocketName_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public FString socketName;

		[FieldOffset(24)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetToTargetSocketDistance_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public float __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 192)]
	protected ref struct __SetPredictProjectileInfo_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public bool returnValue;

		[FieldOffset(8)]
		public byte outPathPosition;

		[FieldOffset(24)]
		public FVector outLastTraceDestination;

		[FieldOffset(36)]
		public byte outHit;

		[FieldOffset(184)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetVisible_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public bool isShow;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetCharUnifiedMoveState_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetCharUnifiedPositionState_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __ExitHitState_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetDirectionState_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public byte newViewState;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetDirectionState_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetIsInGame_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SprintPress_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SprintRelease_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __StandPress_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SwingPress_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SwingRelease_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __CustomSetWalkOrRun_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public bool isWalk;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __EnterAimStatus_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public byte aimViewState;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __ExitAimStatus_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __EnableEntity_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public bool isEnable;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __UpdateAnimInfoHit_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint animLogicParams;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __UpdateAnimInfoFk_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint animLogicParams;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __UpdateAnimInfoUnifiedState_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint animLogicParams;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __UpdateAnimInfoUnifiedStateRoleNpc_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint animLogicParams;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetIsCharRotateWithCameraWhenManipulate_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetIsUseCatapultUpAnim_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetNextMultiSkillId_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public int skillId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public float __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetNextMultiSkillIdNew_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public int skillId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetManipulateInteractTargetCanInteract_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetHookInteractTargetCanInteract_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetHookInteractTargetIsIgnorePlayerCollision_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __StartManipulateInteract_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __EndManipulateInteract_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __StartStatueInteract_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __EndStatueInteract_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __StartCustomInteract_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __EndCustomInteract_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __TriggerMonsterSummonInteract_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __QuantumDiffusionInteract_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetShootSwordManipulateInteractActors_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __GetManipulateInteractLocation_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public FVectorDouble __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __EnvironmentInfoDetect_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public FVectorDouble location;

		[FieldOffset(32)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __LockOnSpecifyTarget_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public int targetEntityId;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __IsSkillInCd_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public int skillId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SendHookSkillUseLogData_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public bool hasTarget;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SendManipulateSkillUseLogData_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public bool hasTarget;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SendScanSkillUseLogData_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public bool hasTarget;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __DynamicAttachEntityToActor_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public int targetEntityId;

		[FieldOffset(8)]
		public FName socketName;

		[FieldOffset(24)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __SetEntityEnable_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public bool enable;

		[FieldOffset(8)]
		public nint callObject;

		[FieldOffset(16)]
		public FString reason;

		[FieldOffset(32)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __SetActorVisible_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public bool visible;

		[FieldOffset(5)]
		public bool collision;

		[FieldOffset(6)]
		public bool movable;

		[FieldOffset(8)]
		public FString reason;

		[FieldOffset(24)]
		public bool sync;

		[FieldOffset(32)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetSkillTargetDirection_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public byte direction;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __ChangeAiControllerDebugDraw_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public bool debug;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetBeHitAnimType_FunctionParams
	{
		[FieldOffset(0)]
		public int typeId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __StartInhalation_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public float strength;

		[FieldOffset(8)]
		public float distance;

		[FieldOffset(12)]
		public bool isPowerfulMode;

		[FieldOffset(16)]
		public float checkAngle;

		[FieldOffset(24)]
		public byte tag;

		[FieldOffset(40)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __StopInhalation_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __TryGetDebugMovementComp_FunctionParams
	{
		[FieldOffset(0)]
		public FString pbDataId;

		[FieldOffset(16)]
		public nint __WorldContext;

		[FieldOffset(24)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __TryPlayLinkAnim_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 96)]
	protected ref struct __TraceGround_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public FVectorDouble start;

		[FieldOffset(32)]
		public FVectorDouble end;

		[FieldOffset(56)]
		public bool draw;

		[FieldOffset(64)]
		public nint __WorldContext;

		[FieldOffset(72)]
		public FVectorDouble __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __ChangePhantomTeam_FunctionParams
	{
		[FieldOffset(0)]
		public int phantomFormationId;

		[FieldOffset(8)]
		public byte skillTriggerTags;

		[FieldOffset(24)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __RevertPhantomTeam_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetFormationAttribute_FunctionParams
	{
		[FieldOffset(0)]
		public int type;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public float __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetEntityDeltaMillisecond_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public float __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SyncTwoEntityLocationAndRotation_FunctionParams
	{
		[FieldOffset(0)]
		public int fromEntityId;

		[FieldOffset(4)]
		public int toEntityId;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetFishingBoat_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;

		[FieldOffset(8)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __FishingBoatSprint_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public float maxSpeedRatio;

		[FieldOffset(8)]
		public int exceedLimitDuration;

		[FieldOffset(12)]
		public int duration;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __FishingBoatSkill_FunctionParams
	{
		[FieldOffset(0)]
		public byte type;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetCharacterMorphType_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetCharacterMorphType_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public byte morphType;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __SetSpecialEnergyAttrValue_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public int attrId;

		[FieldOffset(8)]
		public int value;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetFuLuoLuoSpecialEnergyType_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public int index;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __StartBattleQte_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public int skillId;

		[FieldOffset(8)]
		public int battleQteId;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __StopGroup1Skill_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public FString reason;

		[FieldOffset(24)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 88)]
	protected ref struct __GetCharactersLocationNearBy_FunctionParams
	{
		[FieldOffset(0)]
		public FVectorDouble center;

		[FieldOffset(24)]
		public float distance;

		[FieldOffset(28)]
		public int maxCount;

		[FieldOffset(32)]
		public nint __WorldContext;

		[FieldOffset(40)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetCurrentPlayer_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;

		[FieldOffset(8)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __IsEnemy_FunctionParams
	{
		[FieldOffset(0)]
		public nint owner;

		[FieldOffset(8)]
		public nint other;

		[FieldOffset(16)]
		public nint __WorldContext;

		[FieldOffset(24)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetWalkOffLedge_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public bool walkOff;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetPerchWalkOffLedgeRecord_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public bool walkOff;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __StartFlyingFeather_FunctionParams
	{
		[FieldOffset(0)]
		public nint owner;

		[FieldOffset(8)]
		public FVectorDouble initLocation;

		[FieldOffset(32)]
		public nint config;

		[FieldOffset(40)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetFlyingFeatherTargetId_FunctionParams
	{
		[FieldOffset(0)]
		public nint owner;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __AddFlyingFeatherTargetTag_FunctionParams
	{
		[FieldOffset(0)]
		public FGameplayTag tag;

		[FieldOffset(16)]
		public FString entityId;

		[FieldOffset(32)]
		public nint __WorldContext;

		[FieldOffset(40)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 56)]
	protected ref struct __UpdateFlyingFeather_FunctionParams
	{
		[FieldOffset(0)]
		public nint owner;

		[FieldOffset(8)]
		public FString target;

		[FieldOffset(24)]
		public nint __WorldContext;

		[FieldOffset(32)]
		public FVectorDouble __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __EmitGlobalClientEvent_FunctionParams
	{
		[FieldOffset(0)]
		public FGameplayTag eventNameTag;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetDriverEntityId_FunctionParams
	{
		[FieldOffset(0)]
		public int vehicleEntityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __StartCableWayMove_FunctionParams
	{
		[FieldOffset(0)]
		public int id;

		[FieldOffset(8)]
		public nint eventBinder;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __StopCableWayMove_FunctionParams
	{
		[FieldOffset(0)]
		public int id;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetBuffInstigatorId_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public int buffId;

		[FieldOffset(8)]
		public bool getInstigatorSummoner;

		[FieldOffset(16)]
		public nint __WorldContext;

		[FieldOffset(24)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 104)]
	protected ref struct __SetSubMeshOrder_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public FString meshName;

		[FieldOffset(24)]
		public bool visible;

		[FieldOffset(32)]
		public nint charControllerData;

		[FieldOffset(40)]
		public byte effectDataAssetRef;

		[FieldOffset(88)]
		public float delayTime;

		[FieldOffset(96)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetPilotThrowSpeed_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;

		[FieldOffset(8)]
		public float __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetPilotThrowDirection_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;

		[FieldOffset(8)]
		public FVectorDouble __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetPilotThrowGravity_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;

		[FieldOffset(8)]
		public float __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetPilotThrowNeedMotorRide_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;

		[FieldOffset(8)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetPilotThrowIsDisableInterrupt_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;

		[FieldOffset(8)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __OpenPilotThrowGameplayCamera_FunctionParams
	{
		[FieldOffset(0)]
		public int targetEntityId;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetCurrentTargetPilotSkeletalMeshComponent_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetPilotCurrentInRangePoint_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;

		[FieldOffset(8)]
		public FVectorDouble __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetVehicleCatapultUnitRisingTime_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public float __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __GuessJokerNpcTurnToIdlePerform_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __LevelFlowDeadlySkeletonMeshCastToCharacter_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __LevelFlowAddBuff_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public int buffId;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __LevelFlowRemoveBuff_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public int buffId;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __LevelFlowCameraShake_FunctionParams
	{
		[FieldOffset(0)]
		public FString cameraShakeBp;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __LevelFlowPlayLevelSequence_FunctionParams
	{
		[FieldOffset(0)]
		public FString path;

		[FieldOffset(16)]
		public FString mark;

		[FieldOffset(32)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 928)]
	protected ref struct __BeginCodeAbility_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public FString abilityName;

		[FieldOffset(24)]
		public byte payload;

		[FieldOffset(904)]
		public int sourceSkillId;

		[FieldOffset(912)]
		public nint __WorldContext;

		[FieldOffset(920)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __EndCodeAbility_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public FString abilityName;

		[FieldOffset(24)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1816)]
	protected ref struct __CallSpecialSkillCodeFunction_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public FString functionName;

		[FieldOffset(24)]
		public byte payload;

		[FieldOffset(904)]
		public nint __WorldContext;

		[FieldOffset(912)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __XigelikaAddBean_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public FString bean;

		[FieldOffset(24)]
		public nint __WorldContext;

		[FieldOffset(32)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __XigelikaGetBeanResultant_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __XigelikaConsumeBean_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __XigelikaResetBean_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __OpenQuickHack_FunctionParams
	{
		[FieldOffset(0)]
		public int deviceId;

		[FieldOffset(4)]
		public int ownerEntityId;

		[FieldOffset(8)]
		public bool closeWhenInteractFinish;

		[FieldOffset(12)]
		public FGameplayTag interactFinishGameplayEventTag;

		[FieldOffset(24)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __CloseQuickHack_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __FunctionOpen_FunctionParams
	{
		[FieldOffset(0)]
		public int functionType;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 96)]
	protected ref struct __CreateTempActor_FunctionParams
	{
		[FieldOffset(0)]
		public int playerId;

		[FieldOffset(8)]
		public TSubclassOf<AActor> actorClass;

		[FieldOffset(16)]
		public FTransformDouble transform;

		[FieldOffset(80)]
		public nint __WorldContext;

		[FieldOffset(88)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __DestroyTempActor_FunctionParams
	{
		[FieldOffset(0)]
		public int playerId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __RegisterMontageRemoveWaitTask_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public FString montagePath;

		[FieldOffset(24)]
		public nint __WorldContext;

		[FieldOffset(32)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __UnRegisterMontageRemoveWaitTask_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public int taskToken;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __ChangeEntityPerformanceState_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public FGameplayTag tag;

		[FieldOffset(16)]
		public nint __WorldContext;

		[FieldOffset(24)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 64)]
	protected ref struct __EnableQuadrupedControl_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public byte config;

		[FieldOffset(48)]
		public nint __WorldContext;

		[FieldOffset(56)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __DisableQuadrupedControl_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	private static TimerHandle? FlyingFeatherHandle;

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/NewWorld/Character/Common/Blueprint/Utils/TsGameplayBlueprintFunctionLibrary.TsGameplayBlueprintFunctionLibrary_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	static TsGameplayBlueprintFunctionLibrary()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static bool ContainsTag(int entityId, FGameplayTag tag)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		BaseTagComponent component = EntitySystem.Instance.GetComponent<BaseTagComponent>(entityId);
		if (component == null || !((EntityComponent)component).Valid)
		{
			return false;
		}
		return component.HasTag(GameplayTagExtensions.TagId(tag));
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void AddTag(int entityId, FGameplayTag tag)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		BaseTagComponent component = EntitySystem.Instance.GetComponent<BaseTagComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			component.AddTag(GameplayTagExtensions.TagId(tag));
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void AddTagWithDuration(int entityId, float duration, FGameplayTag tag)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		CharacterBuffComponent component = EntitySystem.Instance.GetComponent<CharacterBuffComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid && !(duration <= 0f))
		{
			component.AddTagWithReturnHandle(new int[1] { GameplayTagExtensions.TagId(tag) }, duration);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void AddTagByName(int entityId, string tagName)
	{
		BaseTagComponent component = EntitySystem.Instance.GetComponent<BaseTagComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			int tagIdByName = GameplayTagUtils.GetTagIdByName(tagName);
			if (tagIdByName != 0)
			{
				component.AddTag(tagIdByName);
				long creatureDataId = CreatureModel.Instance.GetCreatureDataId(entityId);
				string p = StringUtils.Format("GmAddTag {0} {1} 1", new string[2]
				{
					creatureDataId.ToString(),
					tagIdByName.ToString()
				});
				EventSystem.Instance.Emit(EEventName.RunGm, p);
			}
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void RemoveTag(int entityId, FGameplayTag tag)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		BaseTagComponent component = EntitySystem.Instance.GetComponent<BaseTagComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			component.RemoveTag(GameplayTagExtensions.TagId(tag));
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void RemoveTagByName(int entityId, string tagName)
	{
		BaseTagComponent component = EntitySystem.Instance.GetComponent<BaseTagComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			int tagIdByName = GameplayTagUtils.GetTagIdByName(tagName);
			if (tagIdByName != 0)
			{
				component.RemoveTag(tagIdByName);
				long creatureDataId = CreatureModel.Instance.GetCreatureDataId(entityId);
				string p = StringUtils.Format("GmRemoveTag {0} {1}", new string[2]
				{
					creatureDataId.ToString(),
					tagIdByName.ToString()
				});
				EventSystem.Instance.Emit(EEventName.RunGm, p);
			}
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void AddCue(int instigatorEntityId, int targetEntityId, long cueId)
	{
		BaseGameplayCueComponent component = EntitySystem.Instance.GetComponent<BaseGameplayCueComponent>(targetEntityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			EntityHandle entityById = CreatureModel.Instance.GetEntityById((instigatorEntityId != 0) ? instigatorEntityId : targetEntityId);
			component.AddCue(cueId, new GameplayCueParam
			{
				Instigator = entityById
			});
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void RemoveCue(int entityId, long cueId)
	{
		BaseGameplayCueComponent component = EntitySystem.Instance.GetComponent<BaseGameplayCueComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			component.RemoveCue(cueId);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void SetGameplayCueEffectForceRecycle(int entityId, long cueId)
	{
		CharacterGameplayCueComponent component = EntitySystem.Instance.GetComponent<CharacterGameplayCueComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid && component.GetCueByCueId(cueId) is GameplayCueEffect gameplayCueEffect)
		{
			gameplayCueEffect.IsForceRecycle = true;
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static bool IsLogicAutonomousProxy(int entityId)
	{
		return EntitySystem.Instance.GetComponent<CharacterActorComponent>(entityId)?.IsAutonomousProxy ?? false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static int SetRadiusAndHalfHeight(int entityId, float radius, float halfHeight, bool updateOverlaps = true, bool fixLocation = false)
	{
		return EntitySystem.Instance.GetComponent<CharacterActorComponent>(entityId)?.SetRadiusAndHalfHeight(radius, halfHeight, updateOverlaps, fixLocation) ?? 0;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void ResetCapsuleRadiusAndHeight(int entityId, bool fixLocationOnSet = false)
	{
		EntitySystem.Instance.GetComponent<CharacterActorComponent>(entityId)?.ResetCapsuleRadiusAndHeight(fixLocationOnSet);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static bool RemoveActiveGameplayEffect(int entityId, FActiveGameplayEffectHandle handle, float stacksToRemove = -1f)
	{
		CharacterBuffComponent component = EntitySystem.Instance.GetComponent<CharacterBuffComponent>(entityId);
		if (component == null || !((EntityComponent)component).Valid)
		{
			return false;
		}
		return component.RemoveBuffByHandle(handle.Handle, (int)stacksToRemove) > 0;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void RemoveBuffByTag(int entityId, FGameplayTag tag)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		CharacterBuffComponent component = EntitySystem.Instance.GetComponent<CharacterBuffComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			component.RemoveBuffByTag(GameplayTagExtensions.TagId(tag), "蓝图通过Tag移除Buff");
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void AddPassiveSkill(int entityId, long passiveSkillId)
	{
		Log.Instance.Error((ELogModule)35, (ELogAuthor)20, "废弃接口已无效", default(ReadOnlySpan<(string, object)>));
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void RemovePassiveSkill(int entityId, long passiveSkillId)
	{
		CharacterPassiveSkillComponent component = EntitySystem.Instance.GetComponent<CharacterPassiveSkillComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			component.ForgetPassiveSkill(passiveSkillId);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void SetPassiveGaSkillId(int entityId, UObject callObject)
	{
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void AddBuffForDebug(int instigatorEntityId, int targetEntityId, long buffId)
	{
		long creatureDataId = CreatureModel.Instance.GetCreatureDataId(instigatorEntityId);
		BaseBuffComponent component = EntitySystem.Instance.GetComponent<BaseBuffComponent>(targetEntityId);
		if (component != null)
		{
			component.AddBuffForDebug(buffId, new AddBuffParam
			{
				InstigatorId = creatureDataId,
				Reason = "AddBuffForDebug"
			});
		}
		else
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("TargetEntityId", targetEntityId);
			buffer[1] = ("BuffId", buffId);
			instance.Warn((ELogModule)35, (ELogAuthor)20, "添加buff对象没有BuffComponent", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void SendCombatEventForDebug(int entityId, string tagName, bool needSave, bool isMainState)
	{
		int tagIdByName = GameplayTagUtils.GetTagIdByName(tagName);
		string text = (isMainState ? "GmSendMainBattleStateToFsm" : "GmSendSubBattleStateToFsm");
		long creatureDataId = CreatureModel.Instance.GetCreatureDataId(entityId);
		string p = StringUtils.Format("{0} {1} {2} {3}", new string[4]
		{
			text,
			creatureDataId.ToString(),
			tagIdByName.ToString(),
			needSave ? "1" : "0"
		});
		EventSystem.Instance.Emit(EEventName.RunGm, p);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void SendLevelEventForDebug(int entityId, string tagName)
	{
		int tagIdByName = GameplayTagUtils.GetTagIdByName(tagName);
		long creatureDataId = CreatureModel.Instance.GetCreatureDataId(entityId);
		string p = StringUtils.Format("GmFsmSendFsmNotifyLevelPlayEvent {0} {1}", new string[2]
		{
			creatureDataId.ToString(),
			tagIdByName.ToString()
		});
		EventSystem.Instance.Emit(EEventName.RunGm, p);
	}

	private static string GetSpecialBuffToSkillId(long buffId, string skillId)
	{
		if (skillId != "")
		{
			return skillId;
		}
		if (SpecialBuffToSkillIdMap.Values.TryGetValue(buffId, out var value))
		{
			return value.ToString();
		}
		return "";
	}

	private static Skill? TryGetSummonedEntitySkillInner(int entityId, int skillId, ESummonType type)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		Entity val = EntitySystem.Instance.Get(entityId);
		if (val == null)
		{
			return null;
		}
		WorldEntity? worldEntity = PhantomUtil.GetSummonedEntity(val, type)?.Entity;
		return ((worldEntity != null) ? ((Entity)worldEntity).GetComponent<CharacterSkillComponent>() : null)?.GetSkill(skillId);
	}

	private static Skill? TryGetSummonedEntitySkill(int entityId, int skillId)
	{
		Skill skill = TryGetSummonedEntitySkillInner(entityId, skillId, (ESummonType)2);
		if (skill == null)
		{
			skill = TryGetSummonedEntitySkillInner(entityId, skillId, (ESummonType)1);
		}
		if (skill == null)
		{
			skill = TryGetSummonedEntitySkillInner(entityId, skillId, (ESummonType)3);
		}
		return skill;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void AddBuffFromGA(int entityId, TsBaseCharacter target, long buffId, string skillId, int addCount)
	{
		string specialBuffToSkillId = GetSpecialBuffToSkillId(buffId, skillId);
		int num = -1;
		for (int i = 0; i < SpecialIgnoreGaBuff.Values.Length; i++)
		{
			if (SpecialIgnoreGaBuff.Values[i] == buffId)
			{
				num = i;
				break;
			}
		}
		if (specialBuffToSkillId == "" && num == -1)
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)36, "AddBuffFromGA的SkillId为空", new ReadOnlySpan<(string, object)>(("buffId", (object)buffId)));
			return;
		}
		long creatureDataId = CreatureModel.Instance.GetCreatureDataId(entityId);
		if (creatureDataId == 0L)
		{
			return;
		}
		Skill? skill = EntitySystem.Instance.GetComponent<BaseSkillComponent>(entityId)?.GetSkill(int.Parse(specialBuffToSkillId));
		long? preMessageId = skill?.CombatMessageId;
		object obj;
		if (skill == null)
		{
			obj = null;
		}
		else
		{
			UClass? abilityClass = skill.AbilityClass;
			obj = ((abilityClass != null) ? ((UnrealUObject)abilityClass).GetName() : null);
		}
		string value = (string)obj;
		if (!preMessageId.HasValue)
		{
			long summonerId = EntitySystem.Instance.GetComponent<CreatureDataComponent>(entityId).GetSummonerId();
			if (summonerId > 0)
			{
				WorldEntity? worldEntity = CreatureModel.Instance.GetEntity(summonerId)?.Entity;
				BaseSkillComponent obj2 = ((worldEntity != null) ? ((Entity)worldEntity).GetComponent<BaseSkillComponent>() : null);
				preMessageId = obj2?.GetSkill(int.Parse(specialBuffToSkillId))?.CombatMessageId;
				object obj3;
				if (obj2 == null)
				{
					obj3 = null;
				}
				else
				{
					Skill? skill2 = obj2.GetSkill(int.Parse(specialBuffToSkillId));
					if (skill2 == null)
					{
						obj3 = null;
					}
					else
					{
						UClass? abilityClass2 = skill2.AbilityClass;
						obj3 = ((abilityClass2 != null) ? ((UnrealUObject)abilityClass2).GetName() : null);
					}
				}
				value = (string)obj3;
			}
			else
			{
				Skill? skill3 = TryGetSummonedEntitySkill(entityId, int.Parse(specialBuffToSkillId));
				preMessageId = skill3?.CombatMessageId;
				object obj4;
				if (skill3 == null)
				{
					obj4 = null;
				}
				else
				{
					UClass? abilityClass3 = skill3.AbilityClass;
					obj4 = ((abilityClass3 != null) ? ((UnrealUObject)abilityClass3).GetName() : null);
				}
				value = (string)obj4;
			}
		}
		if (target != null)
		{
			CharacterBuffComponent characterBuffComponent = ((EntityComponent)target.CharacterActorComponent).Entity.CheckGetComponent<CharacterBuffComponent>();
			if (characterBuffComponent != null)
			{
				characterBuffComponent.AddBuff(buffId, new AddBuffParam
				{
					InstigatorId = creatureDataId,
					Reason = $"技能{specialBuffToSkillId}GA{value}的buff添加",
					PreMessageId = preMessageId,
					OuterStackCount = addCount
				});
			}
			else
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("Target", target);
				buffer[1] = ("BuffId", buffId);
				instance.Warn((ELogModule)35, (ELogAuthor)20, "添加buff对象没有BuffComponent", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void RemoveBuffById(int entityId, long buffId, int stackCount)
	{
		BaseBuffComponent component = EntitySystem.Instance.GetComponent<BaseBuffComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			component.RemoveBuff(buffId, stackCount, "从蓝图移除Buff");
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static int GetBuffCountById(int entityId, long buffId, bool enforceOnGoingCheck)
	{
		BaseBuffComponent component = EntitySystem.Instance.GetComponent<BaseBuffComponent>(entityId);
		if (component == null || !((EntityComponent)component).Valid)
		{
			return 0;
		}
		return component.GetBuffTotalStackById(buffId, enforceOnGoingCheck);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void AddGameplayCueLocal(int entityId, float duration, long cueId)
	{
		BaseBuffComponent component = EntitySystem.Instance.GetComponent<BaseBuffComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			long[] cueIds = new long[1] { cueId };
			component.AddGameplayCue(cueIds, duration, "蓝图AddGameplayCueLocal");
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static string? GetGeDebugString(int entityId)
	{
		return EntitySystem.Instance.GetComponent<CharacterGasDebugComponent>(entityId)?.GetGeDebugStrings() ?? "";
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static string? GetTagDebugStrings(int entityId)
	{
		return EntitySystem.Instance.GetComponent<CharacterGasDebugComponent>(entityId)?.GetTagDebugStrings() ?? "";
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static string GetBuffDebugStrings(int entityId, string buffStr)
	{
		return GetBuffDebugStringsNoBlueprint(entityId, buffStr);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static string GetShieldDebugString(int entityId, string filterStr = "")
	{
		return EntitySystem.Instance.GetComponent<CharacterGasDebugComponent>(entityId)?.GetShieldDebugString(filterStr).Trim() ?? "";
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static string GetPassiveSkillDebugString(int entityId)
	{
		return "";
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static float GetShieldValue(int entityId, int shieldCid)
	{
		return (int)(EntitySystem.Instance.GetComponent<CharacterShieldComponent>(entityId)?.GetShieldValue(shieldCid) ?? 0f);
	}

	public static string GetBuffDebugStringsNoBlueprint(int entityId, string buffStr = "")
	{
		CharacterBuffComponent component = EntitySystem.Instance.GetComponent<CharacterBuffComponent>(entityId);
		return string.Concat(str2: EntitySystem.Instance.GetComponent<CharacterGasDebugComponent>(entityId)?.GetShieldDebugString(), str0: component?.GetDebugBuffString(buffStr) ?? "未找到buff组件", str1: "\n");
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static string? GetAttributeDebugString(int entityId)
	{
		return EntitySystem.Instance.GetComponent<CharacterGasDebugComponent>(entityId)?.GetAttributeDebugStrings() ?? "";
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static string? GetAllAttributeDebugStrings(int entityId)
	{
		return EntitySystem.Instance.GetComponent<CharacterGasDebugComponent>(entityId)?.GetAllAttributeDebugStrings() ?? "";
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static string? GetServerBuffString(int entityId)
	{
		return EntitySystem.Instance.GetComponent<CharacterGasDebugComponent>(entityId)?.GetServerBuffString();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static string? GetServerTagString(int entityId)
	{
		return EntitySystem.Instance.GetComponent<CharacterGasDebugComponent>(entityId)?.GetServerTagString();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static string? GetServerAttributeString(int entityId)
	{
		return EntitySystem.Instance.GetComponent<CharacterGasDebugComponent>(entityId)?.GetServerAttributeString();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static string? GetServerPartString(int entityId)
	{
		return EntitySystem.Instance.GetComponent<CharacterGasDebugComponent>(entityId)?.GetServerPartString();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static string? GetServerHateString(int entityId)
	{
		return EntitySystem.Instance.GetComponent<CharacterGasDebugComponent>(entityId)?.GetServerHateString();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static string? GetServerShieldString(int entityId)
	{
		return EntitySystem.Instance.GetComponent<CharacterGasDebugComponent>(entityId)?.GetServerShieldString();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void ServerDebugInfoRequest(int entityId)
	{
		EntitySystem.Instance.GetComponent<CharacterGasDebugComponent>(entityId)?.ServerDebugInfoRequest();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static bool GetServerDebugInfoDirty(int entityId)
	{
		return EntitySystem.Instance.GetComponent<CharacterGasDebugComponent>(entityId)?.ServerDebugInfoDirty ?? false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void SetServerDebugInfoDirty(int entityId, bool val)
	{
		CharacterGasDebugComponent component = EntitySystem.Instance.GetComponent<CharacterGasDebugComponent>(entityId);
		if (component != null)
		{
			component.ServerDebugInfoDirty = val;
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void DebugResetBaseVal(int entityId, float id, float val)
	{
		CharacterGasDebugComponent component = EntitySystem.Instance.GetComponent<CharacterGasDebugComponent>(entityId);
		if (component != null)
		{
			component?.DebugResetBaseValue((int)id, val);
		}
		long creatureDataId = CreatureModel.Instance.GetCreatureDataId(entityId);
		string p = StringUtils.Format("GmSetAttribute {0} {1} {2}", new string[3]
		{
			creatureDataId.ToString(),
			((int)id).ToString(),
			val.ToString()
		});
		EventSystem.Instance.Emit(EEventName.RunGm, p);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void DebugResetFormationValue(int id, float val)
	{
		FormationAttributeController.Instance.SetValue((EFormationAttributeId)id, val);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static string Record(int entityId, bool record)
	{
		return "";
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void RefreshEntityListView(UListView listView)
	{
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Expected Obj, but got Unknown
		TArray<UObject> listItems = listView.GetListItems();
		HashSet<int> hashSet = new HashSet<int>();
		for (int num = listItems.Num() - 1; num >= 0; num--)
		{
			UObject val = listItems.Get(num);
			string[] array = ((UnrealUObject)val).GetName().Split(',');
			if (array.Length != 0 && int.TryParse(array[0], out var result))
			{
				if (!hashSet.Add(result))
				{
					listView.RemoveItem(val);
				}
			}
			else
			{
				listView.RemoveItem(val);
			}
		}
		IReadOnlyList<EntityHandle> allEntities = CreatureModel.Instance.GetAllEntities();
		if (allEntities == null)
		{
			return;
		}
		foreach (EntityHandle item in allEntities)
		{
			if (hashSet.Contains(item.Id))
			{
				continue;
			}
			object obj;
			if (item == null)
			{
				obj = null;
			}
			else
			{
				WorldEntity? entity = item.Entity;
				if (entity == null)
				{
					obj = null;
				}
				else
				{
					CharacterActorComponent component = ((Entity)entity).GetComponent<CharacterActorComponent>();
					if (component == null)
					{
						obj = null;
					}
					else
					{
						TsBaseCharacter actor = component.Actor;
						obj = ((actor != null) ? ((UnrealUObject)actor).GetName() : null);
					}
				}
			}
			string text = (string)obj;
			ULayer val2 = new ULayer((UnrealUObject)(object)listView, string.Concat(str2: (text == null) ? $"{item.GetType().Name}_{item.Id}" : $"{item.GetType().Name}_{item.Id}[{text}]", str0: item.Id.ToString(), str1: ","), (EObjectFlags)0);
			listView.AddItem((UObject)(object)val2);
		}
	}

	private static string? GetEntityActorName(Entity? entity)
	{
		if (entity == null)
		{
			return null;
		}
		if (entity.GetComponent<BaseBuffComponent>() != null && entity.GetComponent<BaseSkillComponent>() != null && entity.GetComponent<BaseActorComponent>() != null)
		{
			BaseActorComponent component = entity.GetComponent<BaseActorComponent>();
			if (component == null)
			{
				return null;
			}
			AActor? owner = component.Owner;
			if (owner == null)
			{
				return null;
			}
			return ((UnrealUObject)owner).GetName();
		}
		return null;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void RefreshEntityComboBox(UComboBoxString comboBox)
	{
		int optionCount = comboBox.GetOptionCount();
		HashSet<int> hashSet = new HashSet<int>();
		for (int num = optionCount - 1; num >= 0; num--)
		{
			string optionAtIndex = comboBox.GetOptionAtIndex(num);
			Match match = new Regex("^(?<actorName>.+?)_(?<handleId>\\d+)$").Match(optionAtIndex);
			int result = 0;
			if (match.Success && match.Groups["handleId"].Success)
			{
				int.TryParse(match.Groups["handleId"].Value, out result);
			}
			string text = ((match.Success && match.Groups["actorName"].Success) ? match.Groups["actorName"].Value : null);
			Entity val = EntitySystem.Instance.Get(result);
			if (result == 0 || hashSet.Contains(result) || val == null || text != GetEntityActorName(val))
			{
				comboBox.RemoveOption(optionAtIndex);
			}
			else
			{
				hashSet.Add(result);
			}
		}
		IReadOnlyList<EntityHandle> allEntities = CreatureModel.Instance.GetAllEntities();
		if (allEntities == null)
		{
			return;
		}
		foreach (EntityHandle item in allEntities)
		{
			if (!hashSet.Contains(item?.Id ?? 0))
			{
				string entityActorName = GetEntityActorName((Entity?)(object)item?.Entity);
				if (entityActorName != null)
				{
					comboBox.AddOption($"{entityActorName}_{item.Id}");
				}
			}
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void SetEntityComboBox(UComboBoxString comboBox, int entityId)
	{
		Entity val = EntitySystem.Instance.Get(entityId);
		string entityActorName = GetEntityActorName(val);
		string selectedOption = comboBox.GetSelectedOption();
		if (val == null || entityActorName == null)
		{
			if (!string.IsNullOrEmpty(selectedOption))
			{
				comboBox.ClearSelection();
			}
			return;
		}
		Match match = new Regex("_(?<entityId>\\d+)$").Match(selectedOption ?? "");
		int result = -1;
		if (match.Success && match.Groups["entityId"].Success)
		{
			int.TryParse(match.Groups["entityId"].Value, out result);
		}
		if (result != entityId)
		{
			string text = $"{entityActorName}_{entityId}";
			if (comboBox.FindOptionIndex(text) < 0)
			{
				comboBox.AddOption(text);
			}
			comboBox.SetSelectedOption(text);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void SetDebugEntityId(int entityId, string channel = "")
	{
		string text = channel.Trim();
		if (string.IsNullOrEmpty(text))
		{
			DebugEntitySelection.Instance.TogglePrimary(entityId);
		}
		else
		{
			DebugEntitySelection.Instance.Pin(text, entityId);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static int GetDebugEntityId(string channel = "")
	{
		return DebugEntitySelection.Instance.Get(channel);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static bool IsDebugEntityIdPinned(string channel)
	{
		return DebugEntitySelection.Instance.IsPinned(channel);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void RefreshBuffListView(int entityId, UListView listView, string filterStr = "")
	{
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Expected Obj, but got Unknown
		//IL_034c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0353: Expected Obj, but got Unknown
		MatchCollection matchCollection = new Regex("[0-9]+").Matches(filterStr);
		List<string> list = new List<string>();
		foreach (Match item in matchCollection)
		{
			if (item.Success)
			{
				list.Add(item.Value);
			}
		}
		Entity val = EntitySystem.Instance.Get(entityId);
		BaseBuffComponent baseBuffComponent = ((val != null) ? val.GetComponent<BaseBuffComponent>() : null);
		if (baseBuffComponent == null)
		{
			listView.ClearListItems();
			return;
		}
		PlayerBuffComponent playerBuffComponent = (baseBuffComponent as RoleBuffComponent)?.GetFormationBuffComp();
		TArray<UObject> listItems = listView.GetListItems();
		HashSet<int> hashSet = new HashSet<int>();
		for (int num = listItems.Num() - 1; num >= 0; num--)
		{
			UObject val2 = listItems.Get(num);
			string[] array = ((UnrealUObject)val2).GetName().Split(',');
			if (array.Length > 1 && int.TryParse(array[1], out var result))
			{
				IActiveBuff activeBuff = baseBuffComponent.GetBuffByHandle(result);
				if (activeBuff == null)
				{
					activeBuff = playerBuffComponent?.GetBuffByHandle(result);
				}
				bool flag = false;
				if (activeBuff == null || hashSet.Contains(activeBuff.Handle))
				{
					flag = true;
				}
				else if (list.Count > 0)
				{
					bool flag2 = false;
					foreach (string item2 in list)
					{
						if (activeBuff.Id.ToString().StartsWith(item2))
						{
							flag2 = true;
							break;
						}
					}
					if (!flag2)
					{
						flag = true;
					}
				}
				if (flag)
				{
					listView.RemoveItem(val2);
				}
				else
				{
					hashSet.Add(activeBuff.Handle);
				}
			}
			else
			{
				listView.RemoveItem(val2);
			}
		}
		IActiveBuff[] allBuffs = baseBuffComponent.GetAllBuffs();
		foreach (IActiveBuff activeBuff2 in allBuffs)
		{
			if (hashSet.Contains(activeBuff2.Handle))
			{
				continue;
			}
			if (list.Count > 0)
			{
				bool flag3 = false;
				foreach (string item3 in list)
				{
					if (activeBuff2.Id.ToString().StartsWith(item3))
					{
						flag3 = true;
						break;
					}
				}
				if (!flag3)
				{
					continue;
				}
			}
			ULayer val3 = new ULayer((UnrealUObject)(object)listView, $"{entityId},{activeBuff2.Handle}", (EObjectFlags)0);
			listView.AddItem((UObject)(object)val3);
		}
		if (playerBuffComponent == null)
		{
			return;
		}
		allBuffs = playerBuffComponent.GetAllBuffs();
		foreach (IActiveBuff activeBuff3 in allBuffs)
		{
			if (hashSet.Contains(activeBuff3.Handle))
			{
				continue;
			}
			if (list.Count > 0)
			{
				bool flag4 = false;
				foreach (string item4 in list)
				{
					if (activeBuff3.Id.ToString().StartsWith(item4))
					{
						flag4 = true;
						break;
					}
				}
				if (!flag4)
				{
					continue;
				}
			}
			ULayer val4 = new ULayer((UnrealUObject)(object)listView, $"{entityId},{activeBuff3.Handle}", (EObjectFlags)0);
			listView.AddItem((UObject)(object)val4);
		}
	}

	private static ActiveBuffInternal? GetDebugBuff(int entityId, int handle)
	{
		Entity val = EntitySystem.Instance.Get(entityId);
		BaseBuffComponent baseBuffComponent = ((val != null) ? val.GetComponent<BaseBuffComponent>() : null);
		IActiveBuff activeBuff = baseBuffComponent?.GetBuffByHandle(handle);
		if (activeBuff != null)
		{
			return activeBuff as ActiveBuffInternal;
		}
		if (activeBuff == null && baseBuffComponent is RoleBuffComponent roleBuffComponent)
		{
			return roleBuffComponent.GetFormationBuffComp()?.GetBuffByHandle(handle) as ActiveBuffInternal;
		}
		return null;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static long GetBuffIdByHandle(int entityId, int handle)
	{
		ActiveBuffInternal debugBuff = GetDebugBuff(entityId, handle);
		if (debugBuff != null)
		{
			_ = debugBuff.Id;
			return debugBuff.Id;
		}
		return -1L;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static int GetBuffServerIdByHandle(int entityId, int handle)
	{
		return GetDebugBuff(entityId, handle)?.ServerId ?? (-1);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static string GetBuffDescByHandle(int entityId, int handle)
	{
		ActiveBuffInternal? debugBuff = GetDebugBuff(entityId, handle);
		string text = debugBuff?.Config?.Desc ?? "Invalid";
		if (debugBuff?.GetOwnerBuffComponent() is PlayerBuffComponent)
		{
			return "【编队buff】\n" + text;
		}
		return text;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static bool GetBuffActivateByHandle(int entityId, int handle)
	{
		return GetDebugBuff(entityId, handle)?.IsActive() ?? false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static string GetBuffInstigatorStringByHandle(int entityId, int handle)
	{
		ActiveBuffInternal? debugBuff = GetDebugBuff(entityId, handle);
		object obj;
		if (debugBuff == null)
		{
			obj = null;
		}
		else
		{
			CharacterActorComponent? instigatorActorComponent = debugBuff.GetInstigatorActorComponent();
			obj = ((instigatorActorComponent != null) ? ((UnrealUObject)instigatorActorComponent.Actor).GetName() : null);
		}
		if (obj == null)
		{
			obj = "Invalid";
		}
		return (string)obj;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static string GetBuffPeriodStringByHandle(int entityId, int handle)
	{
		ActiveBuffInternal debugBuff = GetDebugBuff(entityId, handle);
		if (debugBuff == null || !(debugBuff.Period > 0f))
		{
			return "无";
		}
		return $"{debugBuff.GetRemainPeriod().Value:F1}/{debugBuff.Period:F1}";
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static string GetBuffDurationStringByHandle(int entityId, int handle)
	{
		ActiveBuffInternal debugBuff = GetDebugBuff(entityId, handle);
		if (debugBuff == null || !(debugBuff.Duration > 0f))
		{
			return "无限";
		}
		return $"{debugBuff.GetRemainDuration():F1}/{debugBuff.Duration:F1}";
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static float GetBuffDurationProgress(int entityId, int handle)
	{
		ActiveBuffInternal debugBuff = GetDebugBuff(entityId, handle);
		if (debugBuff == null || !(debugBuff.Duration > 0f))
		{
			return 1f;
		}
		return debugBuff.GetRemainDuration() / debugBuff.Duration;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static string GetBuffLivingStatusStringByHandle(int entityId, int handle)
	{
		ActiveBuffInternal debugBuff = GetDebugBuff(entityId, handle);
		return ((debugBuff == null || !debugBuff.IsValid()) ? "销毁" : (debugBuff.IsActive() ? "激活" : "失效")) ?? "";
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static string GetBuffLevelStringByHandle(int entityId, int handle)
	{
		return (GetDebugBuff(entityId, handle)?.Level.ToString() ?? "Invalid") ?? "";
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static string GetBuffStackStringByHandle(int entityId, int handle)
	{
		return (GetDebugBuff(entityId, handle)?.StackCount.ToString() ?? "Invalid") ?? "";
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static string GetBuffDebugStringByHandle(int entityId, int handle)
	{
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		string text = "";
		ActiveBuffInternal debugBuff = GetDebugBuff(entityId, handle);
		IBuffComponent buffComponent = debugBuff?.GetOwnerBuffComponent();
		if (debugBuff == null || buffComponent == null)
		{
			return text;
		}
		if (debugBuff.Config.GrantedTags != null)
		{
			int[] grantedTags = debugBuff.Config.GrantedTags;
			foreach (int num in grantedTags)
			{
				text = text + "附加标签 " + GameplayTagUtils.GetNameByTagId(num) + "\n";
			}
		}
		foreach (BuffEffect item in buffComponent.BuffEffectManager?.GetEffectsByHandle(debugBuff.Handle) ?? new List<BuffEffect>())
		{
			double value = buffComponent.GetBuffEffectCd(item.BuffId, item.Index) / 1000.0;
			text += $"持续效果 {item.GetDebugString()}(cd:{value:F1}s{buffComponent.GetTargetCdDebugStr(item.BuffId, item.Index)})\n";
		}
		if (debugBuff.Config.EffectInfos != null)
		{
			ExtraEffectParameters[] effectInfos = debugBuff.Config.EffectInfos;
			foreach (ExtraEffectParameters extraEffectParameters in effectInfos)
			{
				BuffExecution executionEffect = extraEffectParameters.ExecutionEffect;
				if (ExtraEffectIdSets.periodExecutionIds.Contains(extraEffectParameters.ExtraEffectId) && executionEffect != null)
				{
					text = text + "周期效果 " + executionEffect.GetDebugString() + "\n";
				}
			}
		}
		if (debugBuff.Config.Modifiers != null)
		{
			IBuffModifierData[] modifiers = debugBuff.Config.Modifiers;
			foreach (IBuffModifierData buffModifierData in modifiers)
			{
				float levelValue = AbilityUtils.GetLevelValue(buffModifierData.Value1, debugBuff.Level, 0f);
				float levelValue2 = AbilityUtils.GetLevelValue(buffModifierData.Value2, debugBuff.Level, 0f);
				string text2 = ((object)buffModifierData.AttributeId/*cast due to constrained. prefix*/).ToString();
				switch ((ECalculationPolicyType)buffModifierData.CalculationPolicy[0])
				{
				case ECalculationPolicyType.AddValue:
					text += $"属性{text2}增加{buffModifierData.Value1}\n";
					break;
				case ECalculationPolicyType.AddRate:
					text += $"属性{text2}增加{levelValue * 0.0001f * 100f:F1}%\n";
					break;
				case ECalculationPolicyType.AddFromAttr:
				case ECalculationPolicyType.OverrideFromAttr:
				{
					string[] array2 = new string[3] { "基础值", "当前值", "附加值" };
					string value3 = ((buffModifierData.CalculationPolicy[3] < array2.Length) ? array2[buffModifierData.CalculationPolicy[3]] : "");
					string name2 = Enum.GetName(typeof(EAttributeType), buffModifierData.CalculationPolicy[1]);
					text += $"属性{text2}{((buffModifierData.CalculationPolicy[0] == 2) ? "增加" : "覆盖为")}{((buffModifierData.CalculationPolicy[2] == 1) ? "施加者" : "持有者")}{name2}{value3}的{(double)levelValue * 0.01:F1}%+{levelValue2}{((buffModifierData.CalculationPolicy[4] != 0) ? "(快照)" : "")}";
					if (buffModifierData.CalculationPolicy[5] != 0)
					{
						text += $"，下限{buffModifierData.CalculationPolicy[5]}";
					}
					if (buffModifierData.CalculationPolicy[6] != 0)
					{
						text += $"，比例{buffModifierData.CalculationPolicy[6]}";
					}
					if (buffModifierData.CalculationPolicy[7] != 0)
					{
						text += $"，上限{buffModifierData.CalculationPolicy[7]}";
					}
					text += "\n";
					break;
				}
				case ECalculationPolicyType.AddFromAttrRate:
				{
					string[] array = new string[3] { "基础值", "当前值", "附加值" };
					string value2 = ((buffModifierData.CalculationPolicy[3] < array.Length) ? array[buffModifierData.CalculationPolicy[3]] : "");
					string name = Enum.GetName(typeof(EAttributeType), buffModifierData.CalculationPolicy[1]);
					text += $"属性{text2}以{name}{value2}的{levelValue * 0.0001f * 100f:F1}%为万分比增加/减少\n";
					break;
				}
				case ECalculationPolicyType.OverrideValue:
					text += $"属性{text2}覆盖为{buffModifierData.Value1}\n";
					break;
				default:
					text = text + "修改属性" + text2;
					break;
				}
			}
		}
		return text.TrimEnd();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void SetDistance(int entityId, float max)
	{
		CharacterGasDebugComponent.SetDistanceMax(max);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static string? GetAllMovementHistory(int entityId)
	{
		return EntitySystem.Instance.GetComponent<CharacterGasDebugComponent>(entityId)?.GetAllMovementHistory();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void ResetBaseValueLocal(int entityId, int id, float val)
	{
		EntitySystem.Instance.GetComponent<CharacterGasDebugComponent>(entityId)?.DebugResetBaseValue(id, val);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static float GetAttributeCurrentValue(int entityId, int attributeId)
	{
		return EntitySystem.Instance.GetComponent<BaseAttributeComponent>(entityId)?.GetCurrentValue((EAttributeType)attributeId) ?? 0f;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static float GetAttributeBaseValue(int entityId, int attributeId)
	{
		return EntitySystem.Instance.GetComponent<BaseAttributeComponent>(entityId)?.GetBaseValue((EAttributeType)attributeId) ?? 0f;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void SetRageModeId(int entityId, int id)
	{
		EntitySystem.Instance.GetComponent<CharacterHitComponent>(entityId)?.SetRageModeId(id);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void SetHardnessModeId(int entityId, int id)
	{
		EntitySystem.Instance.GetComponent<CharacterHitComponent>(entityId)?.SetHardnessModeId(id);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void OnHit(int entityId, SHitInformation hitData)
	{
		CharacterHitComponent component = EntitySystem.Instance.GetComponent<CharacterHitComponent>(entityId);
		HitInformation hitData2 = HitInformation.FromUeHitInformation(hitData);
		component?.OnHit(hitData2, null, addAttackerEnergy: false, haveGuaranteedHit: false);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void SetBeHitIgnoreRotate(int entityId, bool ignoreRotate)
	{
		EntitySystem.Instance.GetComponent<CharacterHitComponent>(entityId)?.SetBeHitIgnoreRotate(ignoreRotate);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static bool CheckHasPart(int entityId)
	{
		return EntitySystem.Instance.GetComponent<CharacterPartComponent>(entityId)?.IsMultiPart ?? false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static float GetPartRemainedLife(int entityId, FGameplayTag tag)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		CharacterPartComponent component = EntitySystem.Instance.GetComponent<CharacterPartComponent>(entityId);
		if (component != null && component.IsMultiPart)
		{
			return component.GetPartByTag(tag).RemainedLife();
		}
		return -1f;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void ResetPartLife(int entityId, FGameplayTag tag)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		CharacterPartComponent component = EntitySystem.Instance.GetComponent<CharacterPartComponent>(entityId);
		if (component != null && component.IsMultiPart)
		{
			component.GetPartByTag(tag).ResetLife();
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void ActiveStiff(int entityId)
	{
		EntitySystem.Instance.GetComponent<CharacterHitComponent>(entityId)?.ActiveStiff(1f);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void DeActiveStiff(int entityId)
	{
		EntitySystem.Instance.GetComponent<CharacterHitComponent>(entityId)?.DeActiveStiff("蓝图退出硬直");
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static bool GetAcceptedNewBeHitAndReset(int entityId)
	{
		return EntitySystem.Instance.GetComponent<CharacterHitComponent>(entityId)?.GetAcceptedNewBeHitAndReset() ?? false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static bool GetEnterFkAndReset(int entityId)
	{
		return EntitySystem.Instance.GetComponent<CharacterHitComponent>(entityId)?.GetEnterFkAndReset() ?? false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static bool IsStiff(int entityId)
	{
		return EntitySystem.Instance.GetComponent<CharacterHitComponent>(entityId)?.IsStiff() ?? false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static float GetRageModeId(int entityId)
	{
		return EntitySystem.Instance.GetComponent<CharacterHitComponent>(entityId)?.RageModeId ?? 0;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static float GetHardnessModeId(int entityId)
	{
		return EntitySystem.Instance.GetComponent<CharacterHitComponent>(entityId)?.HardnessModeId ?? 0;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static FName GetBeHitBone(int entityId)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		CharacterHitComponent component = EntitySystem.Instance.GetComponent<CharacterHitComponent>(entityId);
		if (component?.BeHitBones != null && component.BeHitBones.Length != 0)
		{
			return component.BeHitBones[0];
		}
		return FNameUtil.EMPTY;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static float GetToughDecreaseValue(int entityId)
	{
		return EntitySystem.Instance.GetComponent<CharacterHitComponent>(entityId)?.ToughDecreaseValue ?? 0f;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static SCounterAttack? GetCounterAttackInfoInternal(int entityId)
	{
		return EntitySystem.Instance.GetComponent<CharacterHitComponent>(entityId)?.CounterAttackInfoInternal;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static SVisionCounterAttack? GetVisionCounterAttackInfoInternal(int entityId)
	{
		return EntitySystem.Instance.GetComponent<CharacterHitComponent>(entityId)?.VisionCounterAttackInfoInternal;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static float GetBeHitTime(int entityId)
	{
		return EntitySystem.Instance.GetComponent<CharacterHitComponent>(entityId)?.BeHitTime ?? 0f;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static EHitAnim GetBeHitAnim(int entityId)
	{
		return EntitySystem.Instance.GetComponent<CharacterHitComponent>(entityId)?.BeHitAnim ?? EHitAnim.轻左;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static bool GetEnterFk(int entityId)
	{
		return EntitySystem.Instance.GetComponent<CharacterHitComponent>(entityId)?.EnterFk ?? false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static FVectorDouble GetBeHitDirect(int entityId)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		CharacterHitComponent component = EntitySystem.Instance.GetComponent<CharacterHitComponent>(entityId);
		if (component == null)
		{
			return default;
		}
		return component.BeHitDirect.ToUeVector(false);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static FVectorDouble GetBeHitLocation(int entityId)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		CharacterHitComponent component = EntitySystem.Instance.GetComponent<CharacterHitComponent>(entityId);
		if (component == null)
		{
			return default;
		}
		return component.BeHitLocation.ToUeVector(false);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void AddCheckBuffList(int entityId, SCounterAttackBuff addValue)
	{
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void ClearCheckBuffList(int entityId)
	{
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void CounterAttackEnd(int entityId)
	{
		EntitySystem.Instance.GetComponent<CharacterHitComponent>(entityId)?.CounterAttackEnd();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void VisionCounterAttackEnd(int entityId)
	{
		EntitySystem.Instance.GetComponent<CharacterHitComponent>(entityId)?.VisionCounterAttackEnd();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void SetCounterAttackEndTime(int entityId, float baseTime)
	{
		EntitySystem.Instance.GetComponent<CharacterHitComponent>(entityId)?.SetCounterAttackEndTime(baseTime);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static bool IsTriggerCounterAttack(int entityId)
	{
		return EntitySystem.Instance.GetComponent<CharacterHitComponent>(entityId)?.IsTriggerCounterAttack ?? false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void ResetTarget(int entityId)
	{
		EntitySystem.Instance.GetComponent<CharacterLockOnComponent>(entityId)?.ResetTarget();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void SetShowTarget(int entityId, AActor? actor)
	{
		CharacterLockOnComponent component = EntitySystem.Instance.GetComponent<CharacterLockOnComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			if (actor != null)
			{
				WorldEntity entity = ActorUtils.GetEntityByActor(actor)?.Entity;
				component.SetShowTarget(new EntityHandle(entity));
			}
			else
			{
				component.SetShowTarget(null);
			}
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void ExitLockDirection(int entityId)
	{
		CharacterLockOnComponent component = EntitySystem.Instance.GetComponent<CharacterLockOnComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			component.ExitLockDirection();
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void EnterLockDirection(int entityId)
	{
		CharacterLockOnComponent component = EntitySystem.Instance.GetComponent<CharacterLockOnComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			component.EnterLockDirection();
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static TsBaseCharacter? GetCurrentTarget(int entityId)
	{
		CharacterLockOnComponent component = EntitySystem.Instance.GetComponent<CharacterLockOnComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			EntityHandle? currentTarget = component.GetCurrentTarget();
			object obj;
			if (currentTarget == null)
			{
				obj = null;
			}
			else
			{
				WorldEntity? entity = currentTarget.Entity;
				obj = ((entity == null) ? null : ((Entity)entity).GetComponent<BaseActorComponent>()?.Owner);
			}
			return obj as TsBaseCharacter;
		}
		return null;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void SetLockOnDebugLine(int entityId, bool isShow)
	{
		LockOnDebug.IsShowDebugLine = isShow;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static bool ManipulateValid(int entityId)
	{
		CharacterManipulateComponent component = EntitySystem.Instance.GetComponent<CharacterManipulateComponent>(entityId);
		if (component == null)
		{
			return false;
		}
		return ((EntityComponent)component).Valid;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static AActor? ManipulateGetDrawTarget(int entityId)
	{
		CharacterManipulateComponent component = EntitySystem.Instance.GetComponent<CharacterManipulateComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			return component.GetDrawTarget();
		}
		return null;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static AActor? ManipulateGetCastTarget(int entityId)
	{
		CharacterManipulateComponent component = EntitySystem.Instance.GetComponent<CharacterManipulateComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			return component.GetCastTarget();
		}
		return null;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static float ManipulateGetDrawTargetChantTime(int entityId)
	{
		CharacterManipulateComponent component = EntitySystem.Instance.GetComponent<CharacterManipulateComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			return component.GetDrawTargetChantTime();
		}
		return 0f;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static bool ManipulateChant(int entityId, UKuroBooleanEventBinder eventBinder)
	{
		CharacterManipulateComponent component = EntitySystem.Instance.GetComponent<CharacterManipulateComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			return component.Chant(eventBinder);
		}
		return false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static bool ManipulateDraw(int entityId)
	{
		CharacterManipulateComponent component = EntitySystem.Instance.GetComponent<CharacterManipulateComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			return component.Draw();
		}
		return false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static bool ManipulateCast(int entityId, float direction)
	{
		CharacterManipulateComponent component = EntitySystem.Instance.GetComponent<CharacterManipulateComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			return component.Precast((int)direction);
		}
		return false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void ManipulateReset(int entityId)
	{
		CharacterManipulateComponent component = EntitySystem.Instance.GetComponent<CharacterManipulateComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			component.Reset();
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static bool ManipulateChangeToProjectileState(int entityId)
	{
		CharacterManipulateComponent component = EntitySystem.Instance.GetComponent<CharacterManipulateComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			return component.ChangeToProjectileState();
		}
		return false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static bool ManipulateChangeToNormalState(int entityId)
	{
		CharacterManipulateComponent component = EntitySystem.Instance.GetComponent<CharacterManipulateComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			return component.ChangeToNormalState();
		}
		return false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static AActor? GetHoldingActor(int entityId)
	{
		CharacterManipulateComponent component = EntitySystem.Instance.GetComponent<CharacterManipulateComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			return component.GetHoldingActor();
		}
		return null;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static bool HasHoldingActor(int entityId)
	{
		CharacterManipulateComponent component = EntitySystem.Instance.GetComponent<CharacterManipulateComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			return component.HasHoldingActor();
		}
		return false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void SetDebugDraw(int entityId, bool isActive)
	{
		CharacterManipulateComponent component = EntitySystem.Instance.GetComponent<CharacterManipulateComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			component.DebugDrawSphereAndArrow = isActive;
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void ExtraAction(int entityId)
	{
		CharacterManipulateComponent component = EntitySystem.Instance.GetComponent<CharacterManipulateComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			component.ExtraAction();
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void SetQtePosition(int entityId, float rotate, float length, float height, bool referenceTarget, bool adjustWithMonster, float addHeight, int qteType = 0)
	{
		EntitySystem.Instance.GetComponent<RoleQteComponent>(entityId)?.SetQtePosition(new IOffsetParam
		{
			Rotate = rotate,
			Length = length,
			Height = height,
			ReferenceTarget = referenceTarget,
			QteType = (EQteType)qteType
		});
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static TsBaseCharacter? GetGoBattleActor(int entityId)
	{
		return EntitySystem.Instance.GetComponent<RoleQteComponent>(entityId)?.GoBattleActor;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static UDataTable? GetDtSkillInfo(int entityId)
	{
		BaseSkillComponent component = EntitySystem.Instance.GetComponent<BaseSkillComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			return component.GetFightDataTable(EFightDataTableKind.Skill);
		}
		return null;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static TMap<ECharacterLoadType, UDataTable>? GetDtSkillInfoMapForDebug(int entityId)
	{
		BaseSkillComponent component = EntitySystem.Instance.GetComponent<BaseSkillComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			TMap<ECharacterLoadType, UDataTable> val = new TMap<ECharacterLoadType, UDataTable>();
			{
				foreach (KeyValuePair<ECharacterLoadType, UDataTable> debugFightDataTable in component.GetDebugFightDataTables(EFightDataTableKind.Skill))
				{
					val.Add(debugFightDataTable.Key, debugFightDataTable.Value);
				}
				return val;
			}
		}
		return null;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static float GetLastActivateSkillTime(int entityId)
	{
		CharacterSkillComponent component = EntitySystem.Instance.GetComponent<CharacterSkillComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			return component.LastActivateSkillTime;
		}
		return 0f;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void SetLastActivateSkillTime(int entityId, float time)
	{
		CharacterSkillComponent component = EntitySystem.Instance.GetComponent<CharacterSkillComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			component.SetLastActivateSkillTime(time);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static float GetSkillElevationAngle(int entityId)
	{
		CharacterSkillComponent component = EntitySystem.Instance.GetComponent<CharacterSkillComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			return component.SkillElevationAngle;
		}
		return 0f;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void SetSkillElevationAngle(int entityId, float angle)
	{
		CharacterSkillComponent component = EntitySystem.Instance.GetComponent<CharacterSkillComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			component.SetSkillElevationAngle(angle);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static string? CurrentSkillId(int entityId)
	{
		BaseSkillComponent component = EntitySystem.Instance.GetComponent<BaseSkillComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			return component.CurrentSkill?.SkillId.ToString();
		}
		return "";
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static int CurrentPriority(int entityId)
	{
		BaseSkillComponent component = EntitySystem.Instance.GetComponent<BaseSkillComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			return component.CurrentPriority;
		}
		return 0;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void SetCurrentPriority(int entityId, int priority)
	{
		BaseSkillComponent component = EntitySystem.Instance.GetComponent<BaseSkillComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			component.SetCurrentPriority(priority);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static bool HasAbility(int entityId, string skillId)
	{
		BaseSkillComponent component = EntitySystem.Instance.GetComponent<BaseSkillComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid && int.TryParse(skillId, out var result))
		{
			return component.HasAbility(result);
		}
		return false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static SSkillInfo? GetSkillInfo(int entityId, string skillId)
	{
		BaseSkillComponent component = EntitySystem.Instance.GetComponent<BaseSkillComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid && int.TryParse(skillId, out var result))
		{
			return component.GetSkillInfo(result);
		}
		return null;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void SetSkillPriority(int entityId, string skillId, float priority)
	{
		BaseSkillComponent component = EntitySystem.Instance.GetComponent<BaseSkillComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid && int.TryParse(skillId, out var result))
		{
			component.SetSkillPriority(result, (int)priority);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void EndSkill(int entityId, string skillId, bool isSyn, bool isNotEnd)
	{
		BaseSkillComponent component = EntitySystem.Instance.GetComponent<BaseSkillComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid && int.TryParse(skillId, out var result))
		{
			component.EndSkill(result, "TsGameplayBlueprintFunctionLibrary.EndSkill");
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static bool BeginSkill(int entityId, FName skillId, bool isSyn, AActor? target, FName socketName)
	{
		BaseSkillComponent component = EntitySystem.Instance.GetComponent<BaseSkillComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid && int.TryParse(((object)skillId/*cast due to constrained. prefix*/).ToString(), out var result))
		{
			return component.BeginSkill(result, new SkillParam
			{
				TargetActor = target,
				SocketName = ((object)socketName/*cast due to constrained. prefix*/).ToString(),
				Reason = "TsGameplayBlueprintFunctionLibrary.BeginSkill"
			});
		}
		return false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void BeginSkillAsync(int entityId, FName skillId, AActor? target, FName socketName, UKuroBooleanEventBinder eventBinder)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		BaseSkillComponent component = EntitySystem.Instance.GetComponent<BaseSkillComponent>(entityId);
		if (component == null || !((EntityComponent)component).Valid)
		{
			return;
		}
		try
		{
			UniTaskExtensions.ContinueWith<bool>(component.BeginSkillAsync(int.Parse(((object)skillId/*cast due to constrained. prefix*/).ToString()), new SkillParam
			{
				TargetActor = target,
				SocketName = ((object)socketName/*cast due to constrained. prefix*/).ToString(),
				Reason = "TsGameplayBlueprintFunctionLibrary.BeginSkillAsync"
			}), (Action<bool>)((bool result) =>
			{
				UKuroBooleanEventBinder val = eventBinder;
				if (((val != null) ? val.Callback : null) != null)
				{
					eventBinder.Callback.Broadcast(result);
				}
				else
				{
					Log instance2 = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
					buffer2[0] = ("entityId", entityId);
					buffer2[1] = ("skillId", ((object)skillId/*cast due to constrained. prefix*/).ToString());
					instance2.Warn((ELogModule)35, (ELogAuthor)29, "BeginSkillAsync eventBinder 无效，无法广播结果", (ReadOnlySpan<(string, object)>)buffer2);
				}
			}));
		}
		catch (Exception ex)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("entityId", entityId);
			buffer[1] = ("skillId", ((object)skillId/*cast due to constrained. prefix*/).ToString());
			buffer[2] = ("error", ex.ToString());
			instance.Error((ELogModule)35, (ELogAuthor)29, "BeginSkillAsync 异常", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void SkillBehaviorBegin(int entityId, GA_Base_C ga, SSkillBehaviorAction action)
	{
		Entity val = EntitySystem.Instance.Get(entityId);
		BaseSkillComponent baseSkillComponent = ((val != null) ? val.GetComponent<BaseSkillComponent>() : null);
		Skill skill = baseSkillComponent?.GetSkill(ga.SkillId);
		if (val != null && baseSkillComponent != null && ((EntityComponent)baseSkillComponent).Valid && skill != null)
		{
			BeginSkillBehaviorActionParam param = new BeginSkillBehaviorActionParam
			{
				Entity = val,
				SkillComponent = baseSkillComponent,
				Skill = skill
			};
			SkillBehaviorAction.Begin(action, param);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static FVectorDouble GetLocationByAction(int entityId, GA_Base_C ga, SSkillBehaviorAction action)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		Entity val = EntitySystem.Instance.Get(entityId);
		BaseSkillComponent baseSkillComponent = ((val != null) ? val.GetComponent<BaseSkillComponent>() : null);
		Skill skill = baseSkillComponent?.GetSkill(ga.SkillId);
		if (val != null && baseSkillComponent != null && ((EntityComponent)baseSkillComponent).Valid && skill != null)
		{
			BeginSkillBehaviorActionParam param = new BeginSkillBehaviorActionParam
			{
				Entity = val,
				SkillComponent = baseSkillComponent,
				Skill = skill
			};
			return SkillBehaviorAction.CalculateLocation(action, param);
		}
		return Vector.ZeroVectorDouble;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static FRotator GetRotationByAction(int entityId, GA_Base_C ga, SSkillBehaviorAction action)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		Entity val = EntitySystem.Instance.Get(entityId);
		BaseSkillComponent baseSkillComponent = ((val != null) ? val.GetComponent<BaseSkillComponent>() : null);
		Skill skill = baseSkillComponent?.GetSkill(ga.SkillId);
		if (val != null && baseSkillComponent != null && ((EntityComponent)baseSkillComponent).Valid && skill != null)
		{
			BeginSkillBehaviorActionParam param = new BeginSkillBehaviorActionParam
			{
				Entity = val,
				SkillComponent = baseSkillComponent,
				Skill = skill
			};
			return SkillBehaviorAction.CalculateRotation(action, param);
		}
		return Rotator.ZeroRotator;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static bool SkillBehaviorSatisfy(int entityId, GA_Base_C ga, SSkillBehaviorCondition condition)
	{
		Entity val = EntitySystem.Instance.Get(entityId);
		BaseSkillComponent baseSkillComponent = ((val != null) ? val.GetComponent<BaseSkillComponent>() : null);
		Skill skill = baseSkillComponent?.GetSkill(ga.SkillId);
		if (val != null && baseSkillComponent != null && ((EntityComponent)baseSkillComponent).Valid && skill != null)
		{
			BeginSkillBehaviorConditionParam param = new BeginSkillBehaviorConditionParam
			{
				Entity = val,
				SkillComponent = baseSkillComponent,
				Skill = skill
			};
			return SkillBehaviorCondition.Satisfy(condition, param);
		}
		return false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static AActor? GetSkillTarget(int entityId)
	{
		BaseSkillComponent component = EntitySystem.Instance.GetComponent<BaseSkillComponent>(entityId);
		if (component != null && component.SkillTarget?.Valid == true)
		{
			WorldEntity? entity = component.SkillTarget.Entity;
			if (entity == null)
			{
				return null;
			}
			return ((Entity)entity).GetComponent<BaseActorComponent>()?.Owner;
		}
		return null;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void SetSkillTarget(int entityId, AActor? target)
	{
		BaseSkillComponent component = EntitySystem.Instance.GetComponent<BaseSkillComponent>(entityId);
		if (component == null || !((EntityComponent)component).Valid)
		{
			return;
		}
		component.SkillTarget = null;
		if (target != null)
		{
			WorldEntity worldEntity = ActorUtils.GetEntityByActor(target)?.Entity;
			if (worldEntity != null)
			{
				component.SkillTarget = new EntityHandle(worldEntity);
			}
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void LockOnTargetAndSetShow(int entityId, SSkillTarget config)
	{
		BaseSkillComponent component = EntitySystem.Instance.GetComponent<BaseSkillComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			component.LockOnTargetAndSetShow(config);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static bool IsHasInputDir(int entityId)
	{
		CharacterSkillComponent component = EntitySystem.Instance.GetComponent<CharacterSkillComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			return component.IsHasInputDir();
		}
		return false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static string GetSkillIdWithGroupId(int entityId, int groupId)
	{
		BaseSkillComponent component = EntitySystem.Instance.GetComponent<BaseSkillComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			return component.GetSkillIdWithGroupId(groupId).ToString();
		}
		return "";
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static bool GetSkillAcceptInput(int entityId)
	{
		BaseSkillComponent component = EntitySystem.Instance.GetComponent<BaseSkillComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			return component.SkillAcceptInput;
		}
		return false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void SetSkillAcceptInput(int entityId, bool skillAcceptInput)
	{
		BaseSkillComponent component = EntitySystem.Instance.GetComponent<BaseSkillComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			component.SetSkillAcceptInput(skillAcceptInput);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void SetCommonSkillCanBeInterrupt(int entityId, bool canBeInterrupt)
	{
		BaseSkillComponent component = EntitySystem.Instance.GetComponent<BaseSkillComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			component.IsMainSkillReadyEnd = canBeInterrupt;
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static bool GetCommonSkillCanBeInterrupt(int entityId)
	{
		BaseSkillComponent component = EntitySystem.Instance.GetComponent<BaseSkillComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			return component.IsMainSkillReadyEnd;
		}
		return false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static float OnActivateAbility(int entityId, UGameplayAbility ga, bool isCommitSuccess)
	{
		BaseSkillComponent component = EntitySystem.Instance.GetComponent<BaseSkillComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			return component.OnActivateAbility(ga, isCommitSuccess);
		}
		return -1f;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void OnEndAbility(int entityId, UGameplayAbility ga, bool wasCancelled)
	{
		BaseSkillComponent component = EntitySystem.Instance.GetComponent<BaseSkillComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			component.OnEndAbility(ga, wasCancelled);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static float GetPriority(int entityId, string skillId)
	{
		BaseSkillComponent component = EntitySystem.Instance.GetComponent<BaseSkillComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid && int.TryParse(skillId, out var result))
		{
			return component.GetPriority(result);
		}
		return -1f;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static float GetActivePriority(int entityId, string skillId)
	{
		BaseSkillComponent component = EntitySystem.Instance.GetComponent<BaseSkillComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid && int.TryParse(skillId, out var result))
		{
			return component.GetActivePriority(result);
		}
		return -1f;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static UAnimMontage? GetSkillMontageInstance(int entityId, string skillId, int index)
	{
		BaseSkillComponent component = EntitySystem.Instance.GetComponent<BaseSkillComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid && int.TryParse(skillId, out var result))
		{
			return component.GetSkillMontageInstance(result, index);
		}
		return null;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static int GetSkillNeedPlayMontageIndex(int entityId, string skillId)
	{
		BaseSkillComponent component = EntitySystem.Instance.GetComponent<BaseSkillComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid && int.TryParse(skillId, out var result))
		{
			return component.GetSkillNeedPlayMontageIndex(result);
		}
		return -1;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void CreateSpecifiedTagPlayMontageAndWaitAbilityTask(GA_Base_C gameplayAbility, bool checkHit, FGameplayTag skeletalMeshComponentTag, int montageIndex, FName startSection, float startTimeSeconds, bool needTick, float animRootMotionTranslationScale = 1f)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Expected Obj, but got Unknown
		TsBaseCharacter 施法者 = new TsBaseCharacter();
		gameplayAbility.获取施法者(ref 施法者);
		int entityId = 施法者.EntityId;
		if (checkHit)
		{
			FGameplayTagContainer val = new FGameplayTagContainer();
			Nullable gameplayTagByName = GameplayTagUtils.GetGameplayTagByName("行为状态.动作状态.受击");
			if (gameplayTagByName.HasValue)
			{
				val.GameplayTags.Add(gameplayTagByName.Value);
				bool 是否存在 = false;
				gameplayAbility.是否拥有任意标签(施法者, val, ref 是否存在);
			}
			return;
		}
		ExitHitState(entityId);
		AActor owningActorFromActorInfo = ((UGameplayAbility)gameplayAbility).GetOwningActorFromActorInfo();
		if (owningActorFromActorInfo != null && ((UnrealObject)owningActorFromActorInfo).IsValid() && owningActorFromActorInfo is TsBaseCharacter tsBaseCharacter)
		{
			string 当前技能数据名 = "";
			gameplayAbility.获取当前GA的技能数据名(ref 当前技能数据名);
			float SpeedRatio = 1f;
			gameplayAbility.获取当前技能攻速(ref SpeedRatio);
			PlaySkillMontage2Server(tsBaseCharacter.EntityId, 当前技能数据名, montageIndex, SpeedRatio, ((object)startSection/*cast due to constrained. prefix*/).ToString(), startTimeSeconds);
			UAnimMontage 动画 = new UAnimMontage();
			gameplayAbility.获取技能动画(montageIndex, ref 动画);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void SetSkillRotateLocation(int entityId, FVectorDouble location)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		BaseSkillComponent component = EntitySystem.Instance.GetComponent<BaseSkillComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			Vector target = Vector.Create((IVector)(object)location);
			component.SetRotateTarget(target, ESkillRotateType.Location);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void SetSkillRotateDirect(int entityId, FVectorDouble direct)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		BaseSkillComponent component = EntitySystem.Instance.GetComponent<BaseSkillComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			Vector target = Vector.Create((IVector)(object)direct);
			component.SetRotateTarget(target, ESkillRotateType.Direct);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void CallAnimBreakPoint(int entityId)
	{
		BaseSkillComponent component = EntitySystem.Instance.GetComponent<BaseSkillComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			component.CallAnimBreakPoint();
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void RollingGround(int entityId)
	{
		CharacterSkillComponent component = EntitySystem.Instance.GetComponent<CharacterSkillComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			component.RollingGrounded();
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static bool ActivateAbilityVision(int entityId, EVisionType visionType)
	{
		CharacterVisionComponent component = EntitySystem.Instance.GetComponent<CharacterVisionComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			return component.ActivateAbilityVision(visionType);
		}
		return false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static bool EndAbilityVision(int entityId, EVisionType visionType)
	{
		CharacterVisionComponent component = EntitySystem.Instance.GetComponent<CharacterVisionComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			return component.EndAbilityVision(visionType);
		}
		return false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void ActivateAbilityVisionPlayAudio(int entityId, EVisionType visionType)
	{
		CharacterActorComponent component = EntitySystem.Instance.GetComponent<CharacterActorComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			switch (visionType)
			{
			case EVisionType.变身:
				RoleAudioController.Instance.PlayRoleAudio(((EntityComponent)component).Entity, ERoleAudioType.VisionMorph);
				break;
			case EVisionType.召唤:
				RoleAudioController.Instance.PlayRoleAudio(((EntityComponent)component).Entity, ERoleAudioType.VisionSummon);
				break;
			}
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static TArray<int> GetVisionIdList(int entityId)
	{
		TArray<int> val = new TArray<int>();
		CharacterVisionComponent component = EntitySystem.Instance.GetComponent<CharacterVisionComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			int visionId = component.GetVisionId();
			if (visionId != 0)
			{
				val.Add(visionId);
			}
		}
		return val;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void ExitMultiSkillStateOfMorphVision(int entityId)
	{
		EntityHandle? summonedEntityByOwnerId = PhantomUtil.GetSummonedEntityByOwnerId(entityId, (ESummonType)1);
		((summonedEntityByOwnerId != null) ? ((Entity)summonedEntityByOwnerId.Entity).GetComponent<VisionSkillComponent>() : null)?.ExitMultiSkillState();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void SetKeepMultiSkillState(int entityId, bool keepOnMorphEnd, bool keepOnGoDown)
	{
		EntityHandle? summonedEntityByOwnerId = PhantomUtil.GetSummonedEntityByOwnerId(entityId, (ESummonType)1);
		((summonedEntityByOwnerId != null) ? ((Entity)summonedEntityByOwnerId.Entity).GetComponent<VisionSkillComponent>() : null)?.SetKeepMultiSkillState(keepOnMorphEnd, keepOnGoDown);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void SetEnableAttackInputActionOfMorphVision(int entityId, bool bEnable)
	{
		EntityHandle? summonedEntityByOwnerId = PhantomUtil.GetSummonedEntityByOwnerId(entityId, (ESummonType)1);
		((summonedEntityByOwnerId != null) ? ((Entity)summonedEntityByOwnerId.Entity).GetComponent<VisionSkillComponent>() : null)?.SetEnableAttackInputAction(bEnable);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static TArray<int> GetVisionLevelList(int entityId)
	{
		return new TArray<int>();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static int GetVisionSkillId(int entityId, float visionId, float level)
	{
		return PhantomUtil.GetEntityVisionSkillId(entityId, (int)visionId);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void InterruptSkill(int entityId, string skillId, bool isSyn)
	{
		BaseSkillComponent component = EntitySystem.Instance.GetComponent<BaseSkillComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid && int.TryParse(skillId, out var result))
		{
			component.EndSkill(result, "TsGameplayBlueprintFunctionLibrary.InterruptSkill");
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void DeleteSkills(int entityId)
	{
		BaseSkillComponent component = EntitySystem.Instance.GetComponent<BaseSkillComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			component.StopAllSkills("TsGameplayBlueprintFunctionLibrary.DeleteSkills");
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static string GetCurrentMontageCorrespondingSkillId(int entityId)
	{
		BaseSkillComponent component = EntitySystem.Instance.GetComponent<BaseSkillComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			return component.GetCurrentMontageCorrespondingSkillId().ToString();
		}
		return "";
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void SetSocketName(int entityId, string socketName)
	{
		BaseSkillComponent component = EntitySystem.Instance.GetComponent<BaseSkillComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			component.SkillTargetSocket = socketName;
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static string GetSocketName(int entityId)
	{
		BaseSkillComponent component = EntitySystem.Instance.GetComponent<BaseSkillComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			return component.SkillTargetSocket;
		}
		return "";
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static FTransformDouble GetPointTransform(int entityId, string boneName)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		BaseActorComponent component = EntitySystem.Instance.GetComponent<BaseActorComponent>(entityId);
		if (component == null || !((EntityComponent)component).Valid)
		{
			return default;
		}
		Nullable dynamicFName = FNameUtil.GetDynamicFName(boneName);
		USkeletalMeshComponent skeletalMesh = component.SkeletalMesh;
		if (((skeletalMesh != null) ? new bool?(((USceneComponent)skeletalMesh).DoesSocketExist(dynamicFName.Value)) : ((bool?)null)) == true)
		{
			return ((USceneComponent)skeletalMesh).D_GetSocketTransform(dynamicFName.Value, (ERelativeTransformSpace)0);
		}
		return default;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void PlaySkillMontage2Server(int entityId, string skillId, float montageIndex, float rate, string startSection, float startTimeSeconds)
	{
		BaseSkillComponent component = EntitySystem.Instance.GetComponent<BaseSkillComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid && int.TryParse(skillId, out var result))
		{
			component.PlaySkillMontage2Server(result, (int)montageIndex, rate, startSection, startTimeSeconds);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void EndSkillMontage(int entityId, string skillId, float montageIndex)
	{
		BaseSkillComponent component = EntitySystem.Instance.GetComponent<BaseSkillComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid && int.TryParse(skillId, out var result))
		{
			component.EndSkillMontage(result, (int)montageIndex);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void BeginAddMoveByInputDirect(int entityId, float maxSpeed, float accelerationTime, float decelerationTime, float delayTime)
	{
		if (EntitySystem.Instance.GetComponent<CharacterSpecialSkillComponent>(entityId)?.SpecialSkill is SpecialSkillKanteleila specialSkillKanteleila)
		{
			specialSkillKanteleila.BeginAddMoveByInputDirect(maxSpeed, accelerationTime, decelerationTime, delayTime);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void BeginAbsoluteTimeStop(int entityId, float duration, bool stopMove = true)
	{
		SkillUtils.BeginAbsoluteTimeStop(entityId, duration, stopMove);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void EndAbsoluteTimeStop(int entityId)
	{
		SkillUtils.EndAbsoluteTimeStop(entityId);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void BeginTimeStopRequest(int entityId, float duration)
	{
		SkillUtils.BeginTimeStopRequest(entityId, duration);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void EndTimeStopRequest(int entityId)
	{
		SkillUtils.EndTimeStopRequest(entityId);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void EndAddMoveByInputDirect(int entityId)
	{
		(EntitySystem.Instance.GetComponent<CharacterSpecialSkillComponent>(entityId)?.SpecialSkill)?.EndAddMoveByInputDirect();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static bool CanActivateFixHook(int entityId)
	{
		BaseSceneInteractComponent component = EntitySystem.Instance.GetComponent<BaseSceneInteractComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			return component.CanActivateFixHook();
		}
		return false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static FVectorDouble FixHookTargetLocation(int entityId)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		BaseSceneInteractComponent component = EntitySystem.Instance.GetComponent<BaseSceneInteractComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			return component.GetCurrentTargetLocation().ToUeVector(false);
		}
		return default;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static TArray<FVectorDouble>? FixHookTargetPathways(int entityId)
	{
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		BaseSceneInteractComponent component = EntitySystem.Instance.GetComponent<BaseSceneInteractComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			List<(Vector, Vector)> currentPathways = component.GetCurrentPathways();
			if (currentPathways != null)
			{
				TArray<FVectorDouble> val = new TArray<FVectorDouble>();
				if (currentPathways.Count > 0)
				{
					foreach (var item in currentPathways)
					{
						val.Add(item.Item1.ToUeVector(false));
						val.Add(item.Item2.ToUeVector(false));
					}
				}
				else
				{
					val.Add(component.ActorComp.ActorLocationProxy.ToUeVector(false));
					val.Add(component.GetCurrentTargetLocation().ToUeVector(false));
				}
				return val;
			}
		}
		return null;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static AActor? FixHookTargetEnterPortalCapture(int entityId)
	{
		BaseSceneInteractComponent component = EntitySystem.Instance.GetComponent<BaseSceneInteractComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			return (AActor?)(object)component.GetCurrentTargetEnterPortalCapture();
		}
		return null;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static AActor? FixHookTargetActor(int entityId)
	{
		BaseSceneInteractComponent component = EntitySystem.Instance.GetComponent<BaseSceneInteractComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			return component.GetCurrentTargetActor();
		}
		return null;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static bool FixHookTargetIsSuiGuangType(int entityId)
	{
		BaseSceneInteractComponent component = EntitySystem.Instance.GetComponent<BaseSceneInteractComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			return component.GetTargetIsSuiGuangType();
		}
		return false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static EHookInteractTypeBp GetHookTargetType(int entityId)
	{
		BaseSceneInteractComponent component = EntitySystem.Instance.GetComponent<BaseSceneInteractComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			return component.GetTargetType();
		}
		return EHookInteractTypeBp.FixedPointHook;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static FVectorDouble FixHookTargetForward(int entityId)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		BaseSceneInteractComponent component = EntitySystem.Instance.GetComponent<BaseSceneInteractComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			return component.GetCurrentTargetForward();
		}
		return default;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static FVectorDouble NextFixHookTargetLocation(int entityId)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		BaseSceneInteractComponent component = EntitySystem.Instance.GetComponent<BaseSceneInteractComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			return component.GetNextTargetLocation();
		}
		return default;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static bool FixHookTargetInheritSpeed(int entityId)
	{
		BaseSceneInteractComponent component = EntitySystem.Instance.GetComponent<BaseSceneInteractComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			return component.GetInheritSpeed();
		}
		return false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static bool FixHookTargetIsClimb(int entityId)
	{
		BaseSceneInteractComponent component = EntitySystem.Instance.GetComponent<BaseSceneInteractComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			return component.GetIsClimb();
		}
		return false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void SetIsHookEndByInterrupt(int entityId, bool isInterrupt)
	{
		BaseSceneInteractComponent component = EntitySystem.Instance.GetComponent<BaseSceneInteractComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			component.SetIsHookEndByInterrupt(isInterrupt);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static bool FixHookIsSummitPoint(int entityId)
	{
		BaseSceneInteractComponent component = EntitySystem.Instance.GetComponent<BaseSceneInteractComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			return component.GetCurrentTarget()?.IsSummitPoint ?? false;
		}
		return false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static bool FixHookIsNormalPoint(int entityId)
	{
		BaseSceneInteractComponent component = EntitySystem.Instance.GetComponent<BaseSceneInteractComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			return component.GetCurrentTarget()?.IsNormalHookPoint ?? false;
		}
		return false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static int GetHookOverrideSpeed(int entityId)
	{
		BaseSceneInteractComponent component = EntitySystem.Instance.GetComponent<BaseSceneInteractComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			return (int)(component.GetCurrentTarget()?.HookOverrideSpeed ?? (-1f));
		}
		return -1;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static bool FixHookIsGravityPoint(int entityId)
	{
		BaseSceneInteractComponent component = EntitySystem.Instance.GetComponent<BaseSceneInteractComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			return component.GetCurrentTarget()?.IsGravityHookPoint ?? false;
		}
		return false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static bool KiteHookSupportSwitchMidway(int entityId)
	{
		BaseSceneInteractComponent component = EntitySystem.Instance.GetComponent<BaseSceneInteractComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			return component.GetCurrentTarget()?.SupportSwitchHookMidway ?? false;
		}
		return false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static int FixHookTargetEntityId(int entityId)
	{
		BaseExploreComponent component = EntitySystem.Instance.GetComponent<BaseExploreComponent>(entityId);
		object obj;
		if (component == null)
		{
			obj = null;
		}
		else
		{
			GrapplingHookPointComponent? interactingTarget = component.InteractingTarget;
			obj = ((interactingTarget != null) ? ((EntityComponent)interactingTarget).Entity : null);
		}
		return ((ObjectBase)(obj?)).Id ?? 0;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static bool SlashHookPointHasLookAtConfig(int entityId)
	{
		BaseSceneInteractComponent component = EntitySystem.Instance.GetComponent<BaseSceneInteractComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			return component.GetCurrentTarget()?.GetSlashHookCharacterLookAtPoint() != null;
		}
		return false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static FVectorDouble SlashHookPointCharacterLookAtPoint(int entityId)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		BaseSceneInteractComponent component = EntitySystem.Instance.GetComponent<BaseSceneInteractComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			return (component.GetCurrentTarget()?.GetSlashHookCharacterLookAtPoint() ?? Vector.ZeroVectorProxy).ToUeVector(false);
		}
		return Vector.ZeroVectorDouble;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static bool SlashHookPointIsTakeOverCamera(int entityId)
	{
		BaseSceneInteractComponent component = EntitySystem.Instance.GetComponent<BaseSceneInteractComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			return component.GetCurrentTarget()?.GetLevelPlayTakeOverCamera() ?? false;
		}
		return false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static FVectorDouble SlashHookPointSafePointLoc(int entityId)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		BaseSceneInteractComponent component = EntitySystem.Instance.GetComponent<BaseSceneInteractComponent>(entityId);
		Nullable val;
		if (component == null)
		{
			val = null;
		}
		else
		{
			GrapplingHookPointComponent? currentTarget = component.GetCurrentTarget();
			val = ((currentTarget != null) ? new Nullable(currentTarget.GetSafePointLocation().ToUeVector(false)) : ((Nullable)null));
		}
		return val ?? Vector.ZeroVectorDouble;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static FRotator SlashHookPointSafePointRot(int entityId)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		BaseSceneInteractComponent component = EntitySystem.Instance.GetComponent<BaseSceneInteractComponent>(entityId);
		Nullable val;
		if (component == null)
		{
			val = null;
		}
		else
		{
			GrapplingHookPointComponent? currentTarget = component.GetCurrentTarget();
			val = ((currentTarget != null) ? new Nullable(currentTarget.GetSafePointRotation().ToUeRotator()) : ((Nullable)null));
		}
		return val ?? Rotator.ZeroRotator;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void StartChargeSlash(int entityId)
	{
		GrapplingHookPointComponent component = EntitySystem.Instance.GetComponent<GrapplingHookPointComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			ChargeSlashGameplayController.Instance.StartChargeSlash(component);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void StopChargeSlash(int entityId)
	{
		GrapplingHookPointComponent component = EntitySystem.Instance.GetComponent<GrapplingHookPointComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			ChargeSlashGameplayController.Instance.StopChargeSlash(component);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static bool IsSlashGameplayIsSuccess()
	{
		return SlashGameplayController.Instance.CheckGroups();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static SGravityHookLockInfo GetGravityHookLockInfo(int entityId)
	{
		return GravityHookController.Instance.GetGravityHookLockInfo(entityId);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void ChangeGravityByHook(int entityId, int angleRangeMin, int angleRangeMax, float smoothSecondMin, float smoothSecondMax, bool isLerpCamera)
	{
		GravityHookController.Instance.ChangeGravity(entityId, angleRangeMin, angleRangeMax, smoothSecondMin, smoothSecondMax, isLerpCamera);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void SetIgnoreSocketName(int entityId, string socketName)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		BaseSkillComponent component = EntitySystem.Instance.GetComponent<BaseSkillComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			component.SetIgnoreSocketName(FNameUtil.GetDynamicFName(socketName).Value);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void DeleteIgnoreSocketName(int entityId, string socketName)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		BaseSkillComponent component = EntitySystem.Instance.GetComponent<BaseSkillComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			component.DeleteIgnoreSocketName(FNameUtil.GetDynamicFName(socketName).Value);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static float GetToTargetSocketDistance(int entityId)
	{
		BaseSkillComponent component = EntitySystem.Instance.GetComponent<BaseSkillComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			return (float)component.GetTargetDistance();
		}
		return -1f;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void SetPredictProjectileInfo(int entityId, bool returnValue, ref TArray<FVector> outPathPosition, FVector outLastTraceDestination, FHitResult outHit)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		CharacterThrowComponent component = EntitySystem.Instance.GetComponent<CharacterThrowComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			component.SetPredictProjectileInfo(returnValue, ref outPathPosition, outLastTraceDestination, outHit);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void SetVisible(int entityId, bool isShow)
	{
		CharacterThrowComponent component = EntitySystem.Instance.GetComponent<CharacterThrowComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			component.SetVisible(isShow);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static ECharState GetCharUnifiedMoveState(int entityId)
	{
		return (ECharState)(EntitySystem.Instance.GetComponent<BaseUnifiedStateComponent>(entityId)?.MoveState ?? ECharMoveState.Other);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static ECharParentMoveState GetCharUnifiedPositionState(int entityId)
	{
		return (ECharParentMoveState)(EntitySystem.Instance.GetComponent<BaseUnifiedStateComponent>(entityId)?.PositionState ?? ECharPositionState.Ground);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void ExitHitState(int entityId)
	{
		EntitySystem.Instance.GetComponent<CharacterUnifiedStateComponent>(entityId)?.ExitHitState();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void SetDirectionState(int entityId, ECharViewDirectionState newViewState)
	{
		EntitySystem.Instance.GetComponent<BaseUnifiedStateComponent>(entityId)?.SetDirectionState((ECharDirectionState)newViewState);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static ECharViewDirectionState GetDirectionState(int entityId)
	{
		return (ECharViewDirectionState)(EntitySystem.Instance.GetComponent<BaseUnifiedStateComponent>(entityId)?.DirectionState ?? ECharDirectionState.LockDirection);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static bool GetIsInGame(int entityId)
	{
		return EntitySystem.Instance.GetComponent<BaseUnifiedStateComponent>(entityId)?.IsInGame == true;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void SprintPress(int entityId)
	{
		EntitySystem.Instance.GetComponent<CharacterUnifiedStateComponent>(entityId)?.SprintPress();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void SprintRelease(int entityId)
	{
		EntitySystem.Instance.GetComponent<CharacterUnifiedStateComponent>(entityId)?.SprintRelease();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void StandPress(int entityId)
	{
		BaseUnifiedStateComponent component = EntitySystem.Instance.GetComponent<BaseUnifiedStateComponent>(entityId);
		if (component != null && component.PositionState == ECharPositionState.Ground)
		{
			CharacterActorComponent component2 = EntitySystem.Instance.GetComponent<CharacterActorComponent>(entityId);
			if (component2 != null && component2.CreatureData.IsRole())
			{
				component.SetMoveState(ECharMoveState.Stand);
			}
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void SwingPress(int entityId)
	{
		EntitySystem.Instance.GetComponent<CharacterUnifiedStateComponent>(entityId)?.SwingPress();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void SwingRelease(int entityId)
	{
		EntitySystem.Instance.GetComponent<CharacterUnifiedStateComponent>(entityId)?.SwingRelease();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void CustomSetWalkOrRun(int entityId, bool isWalk)
	{
		EntitySystem.Instance.GetComponent<CharacterUnifiedStateComponent>(entityId)?.CustomSetWalkOrRun(isWalk);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void EnterAimStatus(int entityId, EAimViewState aimViewState)
	{
		EntitySystem.Instance.GetComponent<CharacterUnifiedStateComponent>(entityId)?.EnterAimStatus(aimViewState);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void ExitAimStatus(int entityId)
	{
		EntitySystem.Instance.GetComponent<CharacterUnifiedStateComponent>(entityId)?.ExitAimStatus();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void EnableEntity(int entityId, bool isEnable)
	{
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void UpdateAnimInfoHit(int entityId, BP_ABPLogicParams_C animLogicParams)
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		CharacterAnimationComponent component = EntitySystem.Instance.GetComponent<CharacterAnimationComponent>(entityId);
		if (component == null || !((EntityComponent)component).Valid)
		{
			return;
		}
		CharacterHitComponent component2 = EntitySystem.Instance.GetComponent<CharacterHitComponent>(entityId);
		if (component2 != null)
		{
			AnimLogicParamsSetter animLogicParamsSetter = component.AnimLogicParamsSetter;
			bool acceptedNewBeHitAndReset = component2.GetAcceptedNewBeHitAndReset();
			if (animLogicParamsSetter.AcceptedNewBeHit != acceptedNewBeHitAndReset)
			{
				animLogicParamsSetter.AcceptedNewBeHit = acceptedNewBeHitAndReset;
				animLogicParams.AcceptedNewBeHitRef = acceptedNewBeHitAndReset;
			}
			EHitAnim beHitAnim = component2.BeHitAnim;
			if (animLogicParamsSetter.BeHitAnim != beHitAnim)
			{
				animLogicParamsSetter.BeHitAnim = beHitAnim;
				animLogicParams.BeHitAnimRef = TEnumAsByte<EHitAnim>.op_Implicit(beHitAnim);
			}
			acceptedNewBeHitAndReset = component2.GetEnterFkAndReset();
			if (animLogicParamsSetter.EnterFk != acceptedNewBeHitAndReset)
			{
				animLogicParamsSetter.EnterFk = acceptedNewBeHitAndReset;
				animLogicParams.EnterFkRef = acceptedNewBeHitAndReset;
			}
			acceptedNewBeHitAndReset = component2.GetDoubleHitInAir();
			if (animLogicParamsSetter.DoubleHitInAir != acceptedNewBeHitAndReset)
			{
				animLogicParamsSetter.DoubleHitInAir = acceptedNewBeHitAndReset;
				animLogicParams.DoubleHitInAirRef = acceptedNewBeHitAndReset;
			}
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void UpdateAnimInfoFk(int entityId, BP_ABPLogicParams_C animLogicParams)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		CharacterAnimationComponent component = EntitySystem.Instance.GetComponent<CharacterAnimationComponent>(entityId);
		if (component == null || !((EntityComponent)component).Valid)
		{
			return;
		}
		CharacterHitComponent component2 = EntitySystem.Instance.GetComponent<CharacterHitComponent>(entityId);
		if (component2 != null)
		{
			AnimLogicParamsSetter animLogicParamsSetter = component.AnimLogicParamsSetter;
			Vector beHitDirect = component2.BeHitDirect;
			if (!animLogicParamsSetter.BeHitDirect.Equals(beHitDirect, 9.999999747378752E-05))
			{
				animLogicParamsSetter.BeHitDirect.DeepCopy(beHitDirect);
				animLogicParams.BeHitDirectRef = beHitDirect.ToUeVectorOld();
			}
			beHitDirect = component2.BeHitLocation;
			if (!animLogicParamsSetter.BeHitLocation.Equals(beHitDirect, 9.999999747378752E-05))
			{
				animLogicParamsSetter.BeHitLocation.DeepCopy(beHitDirect);
				animLogicParams.BeHitLocationRef = beHitDirect.ToUeVectorOld();
			}
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void UpdateAnimInfoUnifiedState(int entityId, BP_ABPLogicParams_C animLogicParams)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		CharacterAnimationComponent component = EntitySystem.Instance.GetComponent<CharacterAnimationComponent>(entityId);
		if (component == null || !((EntityComponent)component).Valid)
		{
			return;
		}
		BaseUnifiedStateComponent component2 = EntitySystem.Instance.GetComponent<BaseUnifiedStateComponent>(entityId);
		if (component2 != null)
		{
			AnimLogicParamsSetter animLogicParamsSetter = component.AnimLogicParamsSetter;
			ECharMoveState moveState = component2.MoveState;
			if (animLogicParamsSetter.CharMoveState != moveState)
			{
				animLogicParamsSetter.CharMoveState = moveState;
				animLogicParams.CharMoveStateRef = TEnumAsByte<ECharState>.op_Implicit((ECharState)moveState);
			}
			ECharPositionState positionState = component2.PositionState;
			if (animLogicParamsSetter.CharPositionState != positionState)
			{
				animLogicParamsSetter.CharPositionState = positionState;
				animLogicParams.CharPositionStateRef = TEnumAsByte<ECharParentMoveState>.op_Implicit((ECharParentMoveState)positionState);
			}
			ECharDirectionState directionState = component2.DirectionState;
			if (animLogicParamsSetter.CharCameraState != directionState)
			{
				animLogicParamsSetter.CharCameraState = directionState;
				animLogicParams.CharCameraStateRef = TEnumAsByte<ECharViewDirectionState>.op_Implicit((ECharViewDirectionState)directionState);
			}
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void UpdateAnimInfoUnifiedStateRoleNpc(int entityId, BP_ABPLogicParams_C animLogicParams)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		CharacterAnimationComponent component = EntitySystem.Instance.GetComponent<CharacterAnimationComponent>(entityId);
		if (component == null || !((EntityComponent)component).Valid)
		{
			return;
		}
		BaseUnifiedStateComponent component2 = EntitySystem.Instance.GetComponent<BaseUnifiedStateComponent>(entityId);
		if (component2 != null)
		{
			AnimLogicParamsSetter animLogicParamsSetter = component.AnimLogicParamsSetter;
			ECharMoveState moveState = component2.MoveState;
			if (animLogicParamsSetter.CharMoveState != moveState)
			{
				animLogicParamsSetter.CharMoveState = moveState;
				animLogicParams.CharMoveStateRef = TEnumAsByte<ECharState>.op_Implicit((ECharState)moveState);
			}
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static bool GetIsCharRotateWithCameraWhenManipulate(int entityId)
	{
		CharacterManipulateComponent component = EntitySystem.Instance.GetComponent<CharacterManipulateComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			return component.GetIsCharRotateWithCameraWhenManipulate();
		}
		return false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static bool GetIsUseCatapultUpAnim(int entityId)
	{
		CharacterActionComponent component = EntitySystem.Instance.GetComponent<CharacterActionComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			return component.IsUseCatapultUpAnim;
		}
		return false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static float GetNextMultiSkillId(int entityId, int skillId)
	{
		CharacterSkillCdComponent component = EntitySystem.Instance.GetComponent<CharacterSkillCdComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			return component.GetNextMultiSkillId(skillId);
		}
		return 0f;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static int GetNextMultiSkillIdNew(int entityId, int skillId)
	{
		CharacterSkillCdComponent component = EntitySystem.Instance.GetComponent<CharacterSkillCdComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			return (int)component.GetNextMultiSkillId(skillId);
		}
		return 0;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static bool GetManipulateInteractTargetCanInteract(int entityId)
	{
		return EntitySystem.Instance.GetComponent<CharacterManipulateInteractComponent>(entityId)?.CheckCurrentTargetCanInteract() ?? true;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static bool GetHookInteractTargetCanInteract(int entityId)
	{
		return EntitySystem.Instance.GetComponent<BaseSceneInteractComponent>(entityId)?.CheckNextTargetCanInteract() ?? true;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static bool GetHookInteractTargetIsIgnorePlayerCollision(int entityId)
	{
		return EntitySystem.Instance.GetComponent<BaseSceneInteractComponent>(entityId)?.GetNextTargetIsIgnorePlayerCollision() ?? false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static bool StartManipulateInteract(int entityId)
	{
		return EntitySystem.Instance.GetComponent<CharacterManipulateInteractComponent>(entityId)?.StartPullGiantInteract() ?? false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void EndManipulateInteract(int entityId)
	{
		EntitySystem.Instance.GetComponent<CharacterManipulateInteractComponent>(entityId)?.EndPullGiantInteract();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static bool StartStatueInteract(int entityId)
	{
		return EntitySystem.Instance.GetComponent<CharacterManipulateInteractComponent>(entityId)?.StartStatueInteract() ?? false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void EndStatueInteract(int entityId)
	{
		EntitySystem.Instance.GetComponent<CharacterManipulateInteractComponent>(entityId)?.EndStatueInteract();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static bool StartCustomInteract(int entityId)
	{
		if (CustomExploreInteractController.Instance.Start(entityId))
		{
			return true;
		}
		return EntitySystem.Instance.GetComponent<CharacterManipulateInteractComponent>(entityId)?.StartCustomInteract() ?? false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void EndCustomInteract(int entityId)
	{
		if (!CustomExploreInteractController.Instance.End(entityId))
		{
			EntitySystem.Instance.GetComponent<CharacterManipulateInteractComponent>(entityId)?.EndCustomInteract();
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void TriggerMonsterSummonInteract(int entityId)
	{
		MonsterSummonInteractController.Instance.TryRequestMonsterSummonInteractAction();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void QuantumDiffusionInteract(int entityId)
	{
		EntitySystem.Instance.GetComponent<CharacterManipulateInteractComponent>(entityId)?.QuantumDiffusionInteract();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static TArray<AActor> GetShootSwordManipulateInteractActors(int entityId)
	{
		CharacterManipulateInteractComponent component = EntitySystem.Instance.GetComponent<CharacterManipulateInteractComponent>(entityId);
		TArray<AActor> val = new TArray<AActor>();
		component?.GetShootSwordManipulateInteractActors(val);
		return val;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static FVectorDouble GetManipulateInteractLocation(int entityId)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		CharacterManipulateInteractComponent component = EntitySystem.Instance.GetComponent<CharacterManipulateInteractComponent>(entityId);
		if (component != null)
		{
			return component.GetTargetLocation().ToUeVector(false);
		}
		return default;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void EnvironmentInfoDetect(int entityId, FVectorDouble location)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		CharacterActorComponent component = EntitySystem.Instance.GetComponent<CharacterActorComponent>(entityId);
		if (component != null)
		{
			WorldController.Instance.EnvironmentInfoUpdate(location, component.IsRoleAndCtrlByMe);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void LockOnSpecifyTarget(int entityId, int targetEntityId)
	{
		CharacterLockOnComponent component = EntitySystem.Instance.GetComponent<CharacterLockOnComponent>(entityId);
		WorldEntity worldEntity = EntitySystem.Instance.Get<WorldEntity>(targetEntityId);
		if (component != null && ((EntityComponent)component).Valid && worldEntity != null && ((ObjectBase)worldEntity).Valid)
		{
			component.LockOnSpecifyTarget(new EntityHandle(worldEntity));
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static bool IsSkillInCd(int entityId, int skillId)
	{
		CharacterSkillCdComponent component = EntitySystem.Instance.GetComponent<CharacterSkillCdComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			return component.IsSkillInCd(skillId);
		}
		return false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void SendHookSkillUseLogData(int entityId, bool hasTarget)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		HookSkillUseLogData hookSkillUseLogData = new HookSkillUseLogData();
		Vector actorLocationProxy = EntitySystem.Instance.GetComponent<BaseActorComponent>(entityId).ActorLocationProxy;
		Area value = AreaModel.Instance.AreaInfo.Value;
		hookSkillUseLogData.i_area_id = value.AreaId;
		value = AreaModel.Instance.AreaInfo.Value;
		hookSkillUseLogData.i_father_area_id = value.Father;
		hookSkillUseLogData.f_pos_x = (float)actorLocationProxy.X;
		hookSkillUseLogData.f_pos_y = (float)actorLocationProxy.Y;
		hookSkillUseLogData.f_pos_z = (float)actorLocationProxy.Z;
		hookSkillUseLogData.i_has_target = (hasTarget ? 1 : 0);
		LogReportController.Instance.UnitLogReport(hookSkillUseLogData);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void SendManipulateSkillUseLogData(int entityId, bool hasTarget)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		ManipulateSkillUseLogData manipulateSkillUseLogData = new ManipulateSkillUseLogData();
		Vector actorLocationProxy = EntitySystem.Instance.GetComponent<BaseActorComponent>(entityId).ActorLocationProxy;
		Area value = AreaModel.Instance.AreaInfo.Value;
		manipulateSkillUseLogData.i_area_id = value.AreaId;
		value = AreaModel.Instance.AreaInfo.Value;
		manipulateSkillUseLogData.i_father_area_id = value.Father;
		manipulateSkillUseLogData.f_pos_x = (float)actorLocationProxy.X;
		manipulateSkillUseLogData.f_pos_y = (float)actorLocationProxy.Y;
		manipulateSkillUseLogData.f_pos_z = (float)actorLocationProxy.Z;
		manipulateSkillUseLogData.i_has_target = (hasTarget ? 1 : 0);
		LogReportController.Instance.UnitLogReport(manipulateSkillUseLogData);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void SendScanSkillUseLogData(int entityId, bool hasTarget)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		ScanSkillUseLogData scanSkillUseLogData = new ScanSkillUseLogData();
		Vector actorLocationProxy = EntitySystem.Instance.GetComponent<CharacterActorComponent>(entityId).ActorLocationProxy;
		Area value = AreaModel.Instance.AreaInfo.Value;
		scanSkillUseLogData.i_area_id = value.AreaId;
		value = AreaModel.Instance.AreaInfo.Value;
		scanSkillUseLogData.i_father_area_id = value.Father;
		scanSkillUseLogData.f_pos_x = (float)actorLocationProxy.X;
		scanSkillUseLogData.f_pos_y = (float)actorLocationProxy.Y;
		scanSkillUseLogData.f_pos_z = (float)actorLocationProxy.Z;
		scanSkillUseLogData.i_has_target = (hasTarget ? 1 : 0);
		LogReportController.Instance.UnitLogReport(scanSkillUseLogData);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void DynamicAttachEntityToActor(int entityId, int targetEntityId, FName socketName)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		WorldEntity worldEntity = EntitySystem.Instance.Get<WorldEntity>(entityId);
		SceneItemDynamicAttachTargetComponent component = EntitySystem.Instance.GetComponent<SceneItemDynamicAttachTargetComponent>(entityId);
		if (worldEntity == null || component == null)
		{
			return;
		}
		FTransformDouble val = new FTransformDouble();
		WorldEntity worldEntity2 = EntitySystem.Instance.Get<WorldEntity>(targetEntityId);
		AActor val2 = ((worldEntity2 == null) ? null : ((Entity)worldEntity2).GetComponent<BaseActorComponent>()?.Owner);
		if (val2 == null)
		{
			return;
		}
		ACharacter val3 = (ACharacter)(object)((val2 is ACharacter) ? val2 : null);
		if (val3 != null)
		{
			if (((USceneComponent)val3.Mesh).DoesSocketExist(socketName))
			{
				val = ((USceneComponent)val3.Mesh).D_GetSocketTransform(socketName, (ERelativeTransformSpace)0);
			}
		}
		else
		{
			val = val2.D_GetTransform();
		}
		if (worldEntity != null)
		{
			BaseActorComponent component2 = ((Entity)worldEntity).GetComponent<BaseActorComponent>();
			if (component2 != null)
			{
				FVectorDouble location = val.GetLocation();
				FQuat rotation = val.GetRotation();
				component2.SetActorLocationAndRotation(location, rotation.Rotator());
			}
		}
		long? num = ((worldEntity2 == null) ? ((long?)null) : ((Entity)worldEntity2).GetComponent<CreatureDataComponent>()?.GetCreatureDataId());
		if (num.HasValue)
		{
			SceneItemDynamicAttachTargetComponent.AttachParam attachParam = new SceneItemDynamicAttachTargetComponent.AttachParam();
			attachParam.PosAttachType = SceneItemDynamicAttachTargetComponent.EAttachType.CalcUseCurrentRelation;
			attachParam.RotAttachType = SceneItemDynamicAttachTargetComponent.EAttachType.CalcUseCurrentRelation;
			component.RegEntityTargetByCreatureDataId(num.Value, null, attachParam, "DynamicAttachEntityToActor");
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void SetEntityEnable(int entityId, bool enable, UObject callObject, string reason)
	{
		if (callObject == null || !((UnrealObject)callObject).IsValid())
		{
			Log.Instance.Error((ELogModule)9, (ELogAuthor)29, "调用SetEntityEnable失败，因为callObject为空", default(ReadOnlySpan<(string, object)>));
			return;
		}
		string reason2 = "[蓝图:" + ((UnrealUObject)callObject).GetName() + "] " + reason;
		Entity val = EntitySystem.Instance.Get(entityId);
		if (val != null && ((ObjectBase)val).Valid)
		{
			CreatureController.Instance.SetEntityEnable(val, enable, reason2, sync: true);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void SetActorVisible(int entityId, bool visible, bool collision, bool movable, string reason, bool sync = false)
	{
		Entity val = EntitySystem.Instance.Get(entityId);
		if (val != null && ((ObjectBase)val).Valid)
		{
			CreatureController.Instance.SetActorVisible(val, visible, collision, movable, reason, sync);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void SetSkillTargetDirection(int entityId, ESkillTargetDirection direction)
	{
		CharacterSkillComponent component = EntitySystem.Instance.GetComponent<CharacterSkillComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			component.SetSkillTargetDirection(direction);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void ChangeAiControllerDebugDraw(int entityId, bool debug)
	{
		CharacterAiComponent component = EntitySystem.Instance.GetComponent<CharacterAiComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			component.SetDebugDraw(debug);
		}
		else
		{
			Log.Instance.Error((ELogModule)97, (ELogAuthor)43, "实体不含AiComp", new ReadOnlySpan<(string, object)>(("entityId", (object)entityId)));
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static EHitAnim GetBeHitAnimType(int typeId)
	{
		return (EHitAnim)typeId;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void StartInhalation(int entityId, float strength, float distance, bool isPowerfulMode, float checkAngle, ref TArray<FGameplayTag> tag)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		RoleInhalationComponent component = EntitySystem.Instance.GetComponent<RoleInhalationComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			List<FGameplayTag> list = new List<FGameplayTag>();
			for (int i = 0; i < tag.Num(); i++)
			{
				list.Add(tag.Get(i));
			}
			component.StartInhalation(strength, distance, isPowerfulMode, checkAngle, list.ToArray());
			component.StartInhalation(strength, distance, isPowerfulMode, checkAngle, list.ToArray());
			component.StartInhalation(strength, distance, isPowerfulMode, checkAngle, list.ToArray());
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void StopInhalation(int entityId)
	{
		RoleInhalationComponent component = EntitySystem.Instance.GetComponent<RoleInhalationComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			component.StopInhalation();
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static UKuroDebugMovementComponent? TryGetDebugMovementComp(string pbDataId)
	{
		int num = 0;
		try
		{
			num = int.Parse(pbDataId);
		}
		catch
		{
			Log.Instance.Error((ELogModule)97, (ELogAuthor)43, "添加监听输入的PbDataId转number异常", new ReadOnlySpan<(string, object)>(("pbDataId", (object)pbDataId)));
			return null;
		}
		if (num == 0)
		{
			return null;
		}
		List<EntityHandle> outEntities = new List<EntityHandle>();
		CreatureModel.Instance.GetEntitiesWithPbDataId(num, ref outEntities);
		if (outEntities.Count == 0)
		{
			return null;
		}
		EntityHandle entityHandle = outEntities[0];
		object obj2;
		if (entityHandle == null)
		{
			obj2 = null;
		}
		else
		{
			WorldEntity? entity = entityHandle.Entity;
			obj2 = ((entity != null) ? ((Entity)entity).GetComponent<CreatureDataComponent>() : null);
		}
		if (obj2 != null && ((CreatureDataComponent)obj2).IsVehicle())
		{
			EntityHandle entityHandle2 = outEntities[0];
			object obj3;
			if (entityHandle2 == null)
			{
				obj3 = null;
			}
			else
			{
				WorldEntity? entity2 = entityHandle2.Entity;
				obj3 = ((entity2 == null) ? null : ((Entity)entity2).GetComponent<VehicleActorComponent>()?.DebugMovementComp);
			}
			((ActorDebugMovementComponent)obj3)?.SetDebug(true);
			return ((ActorDebugMovementComponent)obj3)?.UeDebugComp;
		}
		EntityHandle entityHandle3 = outEntities[0];
		object obj4;
		if (entityHandle3 == null)
		{
			obj4 = null;
		}
		else
		{
			WorldEntity? entity3 = entityHandle3.Entity;
			obj4 = ((entity3 == null) ? null : ((Entity)entity3).GetComponent<CharacterActorComponent>()?.DebugMovementComp);
		}
		((ActorDebugMovementComponent)obj4)?.SetDebug(true);
		return ((ActorDebugMovementComponent)obj4)?.UeDebugComp;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void TryPlayLinkAnim()
	{
		BattleLinkController.Instance.TryPlaySplitScreen();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static FVectorDouble TraceGround(int entityId, FVectorDouble start, FVectorDouble end, bool draw)
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		Entity val = EntitySystem.Instance.Get(entityId);
		CharacterActorComponent characterActorComponent = ((val != null) ? val.GetComponent<CharacterActorComponent>() : null);
		if (characterActorComponent != null)
		{
			double num = FVectorDouble.Dist(ref start, ref end);
			(bool, Vector) tuple = SkillBehaviorMisc.TraceGroundWithGravity(characterActorComponent, Vector.Create((IVector)(object)start), draw, (float)num);
			if (tuple.Item1 && tuple.Item2 != null)
			{
				Vector item = tuple.Item2;
				return new FVectorDouble(item.X, item.Y, item.Z);
			}
		}
		return default;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void ChangePhantomTeam(int phantomFormationId, ref TArray<FGameplayTag> skillTriggerTags)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		List<FGameplayTag> list = new List<FGameplayTag>();
		for (int i = 0; i < skillTriggerTags.Num(); i++)
		{
			list.Add(skillTriggerTags.Get(i));
		}
		SceneTeamController.Instance.ChangePhantomTeam(phantomFormationId, list.ToArray());
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void RevertPhantomTeam()
	{
		SceneTeamController.Instance.RevertPhantomTeam();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static float GetFormationAttribute(int type)
	{
		return FormationAttributeModel.Instance?.GetValue((EFormationAttributeId)type) ?? 0f;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static float GetEntityDeltaMillisecond(int entityId)
	{
		Entity val = EntitySystem.Instance.Get(entityId);
		if (val != null)
		{
			return (int)(Time.Instance.DeltaTime * val.TimeDilation * (val.GetComponent<PawnTimeScaleComponent>()?.CurrentTimeScale ?? 1f));
		}
		return 1f;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void SyncTwoEntityLocationAndRotation(int fromEntityId, int toEntityId)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		EntityHandle entityHandle = CharacterModel.Instance?.GetHandle(fromEntityId);
		EntityHandle entityHandle2 = CharacterModel.Instance?.GetHandle(toEntityId);
		if (entityHandle != null && entityHandle.Valid && entityHandle2 != null && entityHandle2.Valid)
		{
			WorldEntity? entity = entityHandle.Entity;
			BaseActorComponent baseActorComponent = ((entity != null) ? ((Entity)entity).GetComponent<BaseActorComponent>() : null);
			WorldEntity? entity2 = entityHandle2.Entity;
			BaseActorComponent baseActorComponent2 = ((entity2 != null) ? ((Entity)entity2).GetComponent<BaseActorComponent>() : null);
			if (baseActorComponent != null)
			{
				baseActorComponent2?.SetActorLocationAndRotation(baseActorComponent.ActorLocation, baseActorComponent.ActorRotation, "SyncTwoEntityLocationAndRotation");
			}
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static AActor? GetFishingBoat()
	{
		WorldEntity worldEntity = FishingModel.Instance.GetShipData().GetEntityHandle()?.Entity;
		if (worldEntity != null && ((Entity)worldEntity).IsInit)
		{
			return ((Entity)worldEntity).GetComponent<BaseActorComponent>()?.Owner;
		}
		return null;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void FishingBoatSprint(int entityId, float maxSpeedRatio, int exceedLimitDuration, int duration)
	{
		FishingBoatPerformComponent component = EntitySystem.Instance.GetComponent<FishingBoatPerformComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			component.FishingBoatEnterSprint(maxSpeedRatio, exceedLimitDuration, duration);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void FishingBoatSkill(EFishingSkillType type)
	{
		FishingController.Instance.BeginFishingSkill(type);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static EMorphType GetCharacterMorphType(int entityId)
	{
		return EntitySystem.Instance.GetComponent<CharacterMorphComponent>(entityId)?.GetMorphType() ?? EMorphType.默认形态;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void SetCharacterMorphType(int entityId, EMorphType morphType)
	{
		EntitySystem.Instance.GetComponent<CharacterMorphComponent>(entityId)?.SetMorphType(morphType);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void SetSpecialEnergyAttrValue(int entityId, int attrId, int value)
	{
		AbilityUtils.SetSpecialEnergyAttrValue(entityId, attrId, value);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static int GetFuLuoLuoSpecialEnergyType(int entityId, int index)
	{
		Entity val = EntitySystem.Instance.Get(entityId);
		if (val != null && ((ObjectBase)val).Valid)
		{
			return AbilityUtils.GetFuLuoLuoSpecialEnergyType(val, index);
		}
		return 0;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void StartBattleQte(int entityId, int skillId, int battleQteId)
	{
		EntityHandle entityById = CreatureModel.Instance.GetEntityById(entityId);
		long? num = EntitySystem.Instance.GetComponent<CharacterSkillComponent>(entityId)?.GetSkill(skillId)?.CombatMessageId;
		if (entityById != null && num.HasValue)
		{
			BattleQteController.Instance.StartBattleQte(battleQteId, num.Value, entityById, EBattleQteSource.Gameplay);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void StopGroup1Skill(int entityId, string reason)
	{
		BaseSkillComponent component = EntitySystem.Instance.GetComponent<BaseSkillComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			component.StopGroup1Skill(reason);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static SCharacterLocationsAndRadius GetCharactersLocationNearBy(FVectorDouble center, float distance, int maxCount)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		return CreatureController.Instance.GetCharactersLocationNearBy(center, distance, maxCount);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static TsBaseCharacter GetCurrentPlayer()
	{
		return Global.BaseCharacter;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static bool IsEnemy(TsBaseCharacter owner, TsBaseCharacter other)
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		Entity entityNoBlueprint = other.GetEntityNoBlueprint();
		if (owner == null || (entityNoBlueprint != null && entityNoBlueprint.GetComponent<BaseTagComponent>()?.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.不被敌方子弹命中"]) == true))
		{
			return false;
		}
		Entity? entityNoBlueprint2 = owner.GetEntityNoBlueprint();
		CreatureDataComponent creatureDataComponent = ((entityNoBlueprint2 != null) ? entityNoBlueprint2.GetComponent<CreatureDataComponent>() : null);
		if (creatureDataComponent == null)
		{
			return false;
		}
		CreatureDataComponent creatureDataComponent2 = ((entityNoBlueprint != null) ? entityNoBlueprint.GetComponent<CreatureDataComponent>() : null);
		if (creatureDataComponent2 == null)
		{
			return false;
		}
		ECamp selfCamp = (((int)creatureDataComponent.GetEntityType() != 0) ? creatureDataComponent.GetEntityCamp() : ECamp.Player);
		ECamp targetCamp = (((int)creatureDataComponent2.GetEntityType() != 0) ? creatureDataComponent2.GetEntityCamp() : ECamp.Player);
		return 2 * (int)CampUtils.GetCampRelationship(selfCamp, targetCamp) == 4;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void SetWalkOffLedge(int entityId, bool walkOff)
	{
		BaseMoveComponent component = EntitySystem.Instance.GetComponent<BaseMoveComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			component.SetWalkOffLedgeRecord(walkOff);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void SetPerchWalkOffLedgeRecord(int entityId, bool walkOff)
	{
		BaseMoveComponent component = EntitySystem.Instance.GetComponent<BaseMoveComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			component.SetPerchWalkOffLedgeRecord(walkOff);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void StartFlyingFeather(TsBaseCharacter owner, FVectorDouble initLocation, BP_FlyingFeatherConfig_C config)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Expected Obj, but got Unknown
		if (owner == null)
		{
			return;
		}
		int entityId = owner.EntityId;
		long? contextId = BulletUtil.GetSkillContextId(owner.GetEntityNoBlueprint(), config.SkillId);
		if (TimerSystem.Instance.Has(FlyingFeatherHandle))
		{
			Log instance = Log.Instance;
			(string, object) reference = ("HandleId", FlyingFeatherHandle?.Id);
			instance.Warn((ELogModule)86, (ELogAuthor)43, "[FlyingFeather] 存在异常的飞雷神羽毛定时器，移除定时器", new ReadOnlySpan<(string, object)>(in reference));
			TimerSystem.Instance.Remove(FlyingFeatherHandle);
			FlyingFeatherHandle = null;
		}
		if (config.BulletDelayTime > 20 && config.BulletDelayTime < 180000)
		{
			FlyingFeatherHandle = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				//IL_000d: Unknown result type (might be due to invalid IL or missing references)
				FlyingFeatherHandle = null;
				EmitFeatherBullet(owner, initLocation, config, entityId, contextId);
			}), (float)config.BulletDelayTime, (Stat)null, (string)null, true, 1f);
		}
		else
		{
			EmitFeatherBullet(owner, initLocation, config, entityId, contextId);
		}
	}

	private static void EmitFeatherBullet(TsBaseCharacter owner, FVectorDouble initLocation, BP_FlyingFeatherConfig_C config, int entityId, long? contextId)
	{
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Expected Obj, but got Unknown
		if (owner == null)
		{
			return;
		}
		CharacterActorComponent? characterActorComponent = owner.CharacterActorComponent;
		if (characterActorComponent == null || !((ObjectBase)((EntityComponent)characterActorComponent).Entity).Valid)
		{
			return;
		}
		Vector vectorValueByEntity = BlackboardController.Instance.GetVectorValueByEntity(entityId, config.FeatherTarget);
		if (vectorValueByEntity != null)
		{
			MathUtils.Instance.CommonTempVector.Set((double)vectorValueByEntity.X, (double)vectorValueByEntity.Y, (double)vectorValueByEntity.Z);
		}
		else
		{
			MathUtils.Instance.CommonTempVector.DeepCopy(ref initLocation);
		}
		BulletController.BulletCreateParams bulletCreateParams = new BulletController.BulletCreateParams
		{
			SkillId = config.SkillId,
			SkillContextId = contextId,
			InitTargetLocation = MathUtils.Instance.CommonTempVector.ToUeVector(false)
		};
		int? bulletId = BulletController.Instance.CreateBulletCustomTarget(owner, config.BulletId, ((AActor)owner).D_GetTransform(), bulletCreateParams, contextId)?.GetBulletInfo().BulletEntityId;
		FlyingFeatherHandle = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			FlyingFeatherHandle = null;
			ChangeFlyingFeatherMove(entityId);
			CharacterActorComponent? characterActorComponent2 = owner.CharacterActorComponent;
			Entity val = ((characterActorComponent2 != null) ? ((EntityComponent)characterActorComponent2).Entity : null);
			if (val != null && EventSystem.Instance.HasWithTarget((object)val, EEventName.BulletDestroy, (Delegate)new Action<BulletInfo>(bulletDestroy)))
			{
				EventSystem.Instance.RemoveWithTarget((object)val, EEventName.BulletDestroy, (Delegate)new Action<BulletInfo>(bulletDestroy));
			}
		}), (float)MathUtils.Instance.Clamp(config.MaxChangeStateTime, 20, 180000), (Stat)null, (string)null, true, 1f);
		EventSystem.Instance.AddWithTarget((object)((EntityComponent)owner.CharacterActorComponent).Entity, EEventName.BulletDestroy, (Delegate)new Action<BulletInfo>(bulletDestroy));
		void bulletDestroy(BulletInfo bulletInfo)
		{
			if (bulletInfo.BulletEntityId == bulletId)
			{
				ChangeFlyingFeatherMove(entityId);
				if (TimerSystem.Instance.Has(FlyingFeatherHandle))
				{
					TimerSystem.Instance.Remove(FlyingFeatherHandle);
				}
				FlyingFeatherHandle = null;
				CharacterActorComponent? characterActorComponent2 = owner.CharacterActorComponent;
				Entity val = ((characterActorComponent2 != null) ? ((EntityComponent)characterActorComponent2).Entity : null);
				if (val != null)
				{
					EventSystem.Instance.RemoveWithTarget((object)val, EEventName.BulletDestroy, (Delegate)new Action<BulletInfo>(bulletDestroy));
				}
			}
		}
	}

	private static void ChangeFlyingFeatherMove(int? entityId)
	{
		if (entityId.HasValue)
		{
			BaseTagComponent component = EntitySystem.Instance.GetComponent<BaseTagComponent>(entityId.Value);
			BaseSceneInteractComponent component2 = EntitySystem.Instance.GetComponent<BaseSceneInteractComponent>(entityId.Value);
			if (component != null && component2 != null && component2.GetIsHooking() && !component.HasTag(GameplayTagDefine.EGameplayTagId["角色.FP_R2T1CalbrenaMd10011.技能.飞雷神移动中"]))
			{
				component.AddTag(GameplayTagDefine.EGameplayTagId["角色.FP_R2T1CalbrenaMd10011.技能.飞雷神移动中"]);
			}
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static string? GetFlyingFeatherTargetId(TsBaseCharacter owner)
	{
		if (owner == null)
		{
			return null;
		}
		int entityId = owner.EntityId;
		BaseSceneInteractComponent component = EntitySystem.Instance.GetComponent<BaseSceneInteractComponent>(entityId);
		int? num = component?.GetCurrentTarget()?.GetHookBindEntityConfig();
		if (component == null || !num.HasValue)
		{
			return null;
		}
		return (CreatureModel.Instance?.GetEntityByPbDataId(num.Value))?.Id.ToString();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static AActor? AddFlyingFeatherTargetTag(FGameplayTag tag, string entityId)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		EntityHandle entityHandle = CreatureModel.Instance?.GetEntityById(int.Parse(entityId));
		if (entityHandle == null)
		{
			return null;
		}
		WorldEntity? entity = entityHandle.Entity;
		BaseTagComponent baseTagComponent = ((entity != null) ? ((Entity)entity).GetComponent<BaseTagComponent>() : null);
		if (baseTagComponent == null || !baseTagComponent.HasTag(GameplayTagExtensions.TagId(tag)))
		{
			baseTagComponent?.AddTag(GameplayTagExtensions.TagId(tag));
		}
		WorldEntity? entity2 = entityHandle.Entity;
		return ((entity2 != null) ? ((Entity)entity2).GetComponent<BaseActorComponent>() : null)?.Owner;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static FVectorDouble UpdateFlyingFeather(TsBaseCharacter owner, string target)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		if (owner == null)
		{
			return default;
		}
		int entityId = owner.EntityId;
		BaseSceneInteractComponent component = EntitySystem.Instance.GetComponent<BaseSceneInteractComponent>(entityId);
		AActor val = component?.GetCurrentTargetActor();
		if (component == null || val == null)
		{
			return default;
		}
		Vector actorLocationProxy = owner.CharacterActorComponent.ActorLocationProxy;
		FVectorDouble val2 = val.D_K2_GetActorLocation();
		BlackboardController.Instance.SetVectorValueByEntity(entityId, target, (float)val2.X, (float)val2.Y, (float)val2.Z);
		string flyingFeatherTargetId = GetFlyingFeatherTargetId(owner);
		if (flyingFeatherTargetId != null)
		{
			EntityHandle? entityHandle = CreatureModel.Instance?.GetEntityById(int.Parse(flyingFeatherTargetId));
			object obj;
			if (entityHandle == null)
			{
				obj = null;
			}
			else
			{
				WorldEntity? entity = entityHandle.Entity;
				obj = ((entity != null) ? ((Entity)entity).GetComponent<BaseActorComponent>() : null);
			}
			BaseActorComponent baseActorComponent = (BaseActorComponent)obj;
			if (baseActorComponent != null)
			{
				MathUtils.Instance.CommonTempVector.DeepCopy(baseActorComponent.ActorLocationProxy);
				MathUtils.Instance.CommonTempVector.SubtractionEqual(actorLocationProxy);
				double num = MathUtils.Instance.CommonTempVector.Size();
				MathUtils.Instance.CommonTempVector.Normalize(9.99999993922529E-09);
				MathUtils.Instance.CommonTempVector.MultiplyEqual(Math.Max(0.0, num - (double)baseActorComponent.GetRadius()));
				MathUtils.Instance.CommonTempVector.AdditionEqual(actorLocationProxy);
				return MathUtils.Instance.CommonTempVector.ToUeVector(false);
			}
		}
		return val2;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void EmitGlobalClientEvent(FGameplayTag eventNameTag)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		EventSystem.Instance.Emit<FGameplayTag>(EEventName.CheckClientEvent, eventNameTag);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static int GetDriverEntityId(int vehicleEntityId)
	{
		return ((ObjectBase)((EntitySystem.Instance.GetComponent<BaseVehiclePerformComponent>(vehicleEntityId)?.Driver)?)).Id ?? 0;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void StartCableWayMove(int id, UKuroBooleanEventBinder eventBinder)
	{
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Invalid comparison between Unknown and I4
		Entity entity = EntitySystem.Instance.Get(id);
		EntityHandle? handleByEntity = CharacterModel.Instance.GetHandleByEntity(entity);
		if (handleByEntity == null || !handleByEntity.Valid)
		{
			Log.Instance.Error((ELogModule)9, (ELogAuthor)32, "开始索道移动失败，实体无效", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			return;
		}
		int? num = Global.BaseCharacter?.GetEntityIdNoBlueprint();
		if (!num.HasValue || id != num.Value)
		{
			Log.Instance.Error((ELogModule)9, (ELogAuthor)32, "开始索道移动失败，实体为非主控角色", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			return;
		}
		GrapplingHookPointComponent grapplingHookPointComponent = EntitySystem.Instance.GetComponent<BaseSceneInteractComponent>(id)?.GetCurrentTarget();
		if (grapplingHookPointComponent == null || (int)grapplingHookPointComponent.GetHookInteractType().GetValueOrDefault() != 12)
		{
			Log.Instance.Error((ELogModule)9, (ELogAuthor)32, "开始索道移动失败，当前目标不是索道", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			return;
		}
		IHookInteractType? hookInteractConfig = grapplingHookPointComponent.GetHookInteractConfig();
		int splineEntityId = ((ICableWay)((hookInteractConfig is ICableWay) ? hookInteractConfig : null)).SplineEntityId;
		if (SplineMoveTaskController.Instance.GetEntityCurSplineMoveTask(id) != null)
		{
			Log.Instance.Warn((ELogModule)9, (ELogAuthor)32, "开始索道移动时，角色还有样条任务未结束，清理旧任务", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			SplineMoveTaskController.Instance.EndEntityTasks(id);
		}
		Entity val = entity;
		if (val != null)
		{
			val.GetComponent<BaseTagComponent>()?.AddTag(GameplayTagDefine.EGameplayTagId["关卡.关卡运动.关卡运动类型.滑轨UI.隐藏跳跃按键"]);
		}
		Entity val2 = entity;
		((val2 != null) ? val2.GetComponent<CharacterRailSlideComponent>() : null)?.StartRailSlide(splineEntityId, "/Game/Aki/Data/Level/RailSlide/DA_Strop.DA_Strop", (bool isInterrupt) =>
		{
			Log.Instance.Info((ELogModule)9, (ELogAuthor)32, "索道移动结束", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			Entity val3 = entity;
			if (val3 != null)
			{
				val3.GetComponent<BaseTagComponent>()?.RemoveTag(GameplayTagDefine.EGameplayTagId["关卡.关卡运动.关卡运动类型.滑轨UI.隐藏跳跃按键"]);
			}
			eventBinder.Callback.Broadcast(isInterrupt);
		});
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void StopCableWayMove(int id)
	{
		Entity val = EntitySystem.Instance.Get(id);
		EntityHandle? handleByEntity = CharacterModel.Instance.GetHandleByEntity(val);
		if (handleByEntity == null || !handleByEntity.Valid)
		{
			Log.Instance.Error((ELogModule)9, (ELogAuthor)32, "结束索道移动失败，实体无效", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			return;
		}
		int? num = Global.BaseCharacter?.GetEntityIdNoBlueprint();
		if (!num.HasValue || id != num.Value)
		{
			Log.Instance.Error((ELogModule)9, (ELogAuthor)32, "结束索道移动失败，实体为非主控角色", new ReadOnlySpan<(string, object)>(("id", (object)id)));
		}
		else
		{
			((val != null) ? val.GetComponent<CharacterRailSlideComponent>() : null)?.SetExitSplineRailSlide("GA主动停止");
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static int GetBuffInstigatorId(int entityId, int buffId, bool getInstigatorSummoner)
	{
		Entity val = EntitySystem.Instance.Get(entityId);
		Entity val2 = (((val != null) ? val.GetComponent<BaseBuffComponent>() : null)?.GetBuffById(buffId))?.GetInstigator();
		if (val2 == null)
		{
			return -1;
		}
		if (!getInstigatorSummoner)
		{
			return ((ObjectBase)val2).Id;
		}
		long? num = val2.GetComponent<CreatureDataComponent>()?.GetSummonerId();
		if (num.HasValue)
		{
			WorldEntity worldEntity = CreatureModel.Instance.GetEntity(num.Value)?.Entity;
			if (worldEntity != null)
			{
				return ((ObjectBase)worldEntity).Id;
			}
		}
		return ((ObjectBase)val2).Id;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void SetSubMeshOrder(int entityId, string meshName, bool visible, PD_CharacterControllerData_C? charControllerData, TSoftObjectPtr<UEffectModelBase>? effectDataAssetRef, float delayTime)
	{
		SubMeshComponent component = EntitySystem.Instance.GetComponent<SubMeshComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			component.SetSubMeshOrder(meshName, visible, charControllerData, effectDataAssetRef, delayTime * 1000f);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static float GetPilotThrowSpeed()
	{
		return PilotThrowModel.Instance.LaunchSpeed;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static FVectorDouble GetPilotThrowDirection()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		return PilotThrowModel.Instance.LaunchDirection.ToUeVector(false);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static float GetPilotThrowGravity()
	{
		return PilotThrowModel.Instance.LaunchGravity;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static bool GetPilotThrowNeedMotorRide()
	{
		return PilotThrowModel.Instance.NeedMotorRide;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static bool GetPilotThrowIsDisableInterrupt()
	{
		return PilotThrowModel.Instance.DisableInterrupt;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void OpenPilotThrowGameplayCamera(int targetEntityId)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Invalid comparison between Unknown and I4
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		GrapplingHookPointComponent component = EntitySystem.Instance.GetComponent<GrapplingHookPointComponent>(targetEntityId);
		if (component == null || !((EntityComponent)component).Valid)
		{
			Log.Instance.Error((ELogModule)109, (ELogAuthor)80, "[TsExploreComponentBlueprintFunctionLibrary]开启铁驭玩法相机失败", new ReadOnlySpan<(string, object)>(("TargetEntityId", (object)targetEntityId)));
			return;
		}
		IHookInteractType val = component?.GetHookInteractConfig();
		if (val == null || (int)val.Type != 10)
		{
			Log instance = Log.Instance;
			(string, object) reference = ("EHookInteractType", (val != null) ? new Nullable(val.Type) : ((Nullable)null));
			instance.Error((ELogModule)9, (ELogAuthor)32, "开启铁驭玩法相机失败, 当前探索组件正在交互的目标交互类型不合法", new ReadOnlySpan<(string, object)>(in reference));
			return;
		}
		IPilotThrow val2 = (IPilotThrow)(object)((val is IPilotThrow) ? val : null);
		if (val2 == null)
		{
			Log.Instance.Error((ELogModule)9, (ELogAuthor)32, "开启铁驭玩法相机失败, PilotThrow配置无效", new ReadOnlySpan<(string, object)>(("TargetEntityId", (object)targetEntityId)));
			return;
		}
		PilotThrowController.Instance.EnterInteractHookPoint(component.EntityConfigId, val2.TitanEntityId, val2.TargetList);
		CameraController.Instance.MainModel.FightCamera.LogicComponent.EnterSpecialGameplayCamera(1);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static USkeletalMeshComponent? GetCurrentTargetPilotSkeletalMeshComponent(int entityId)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Invalid comparison between Unknown and I4
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		Entity entity = EntitySystem.Instance.Get(entityId);
		EntityHandle? handleByEntity = CharacterModel.Instance.GetHandleByEntity(entity);
		if (handleByEntity == null || !handleByEntity.Valid)
		{
			Log.Instance.Error((ELogModule)9, (ELogAuthor)32, "获取当前钩锁目标铁驭Actor失败，实体无效", new ReadOnlySpan<(string, object)>(("id", (object)entityId)));
			return null;
		}
		GrapplingHookPointComponent grapplingHookPointComponent = EntitySystem.Instance.GetComponent<BaseSceneInteractComponent>(entityId)?.GetCurrentTarget();
		if (grapplingHookPointComponent == null || (int)grapplingHookPointComponent.GetHookInteractType().GetValueOrDefault() != 10)
		{
			Log.Instance.Error((ELogModule)9, (ELogAuthor)32, "获取当前钩锁目标铁驭Actor失败，当前目标不是铁驭钩锁", new ReadOnlySpan<(string, object)>(("id", (object)entityId)));
			return null;
		}
		IHookInteractType? hookInteractConfig = grapplingHookPointComponent.GetHookInteractConfig();
		IPilotThrow val = (IPilotThrow)(object)((hookInteractConfig is IPilotThrow) ? hookInteractConfig : null);
		WorldEntity worldEntity = CreatureModel.Instance.GetEntityByPbDataId((val != null) ? val.TitanEntityId : 0)?.Entity;
		if (worldEntity == null || !((ObjectBase)worldEntity).Valid)
		{
			Log.Instance.Error((ELogModule)9, (ELogAuthor)32, "获取当前钩锁目标铁驭Actor失败，当前目标不是铁驭", new ReadOnlySpan<(string, object)>(("id", (object)entityId)));
			return null;
		}
		AActor val2 = ((Entity)worldEntity).GetComponent<BaseActorComponent>()?.Owner;
		if (val2 == null || !((UnrealObject)val2).IsValid())
		{
			Log.Instance.Error((ELogModule)9, (ELogAuthor)32, "获取当前钩锁目标铁驭Actor失败，铁驭Actor无效", new ReadOnlySpan<(string, object)>(("id", (object)entityId)));
			return null;
		}
		UActorComponent componentInChildren = ULGUIBPLibrary.GetComponentInChildren(val2, TSubclassOf<UActorComponent>.op_Implicit(USkeletalMeshComponent.StaticClass()), false);
		return (USkeletalMeshComponent?)(object)((componentInChildren is USkeletalMeshComponent) ? componentInChildren : null);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static FVectorDouble GetPilotCurrentInRangePoint()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		Vector? currentInRangePoint = PilotThrowModel.Instance.CurrentInRangePoint;
		if (currentInRangePoint == null)
		{
			return Vector.ZeroVectorDouble;
		}
		return currentInRangePoint.ToUeVector(false);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static float GetVehicleCatapultUnitRisingTime(int entityId)
	{
		return (EntitySystem.Instance.GetComponent<VehicleCatapultComponent>(entityId)?.GetCatapultUnit())?.RisingTime ?? 0f;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void GuessJokerNpcTurnToIdlePerform()
	{
		GuessJokerGamePlayModel instance = GuessJokerGamePlayModel.Instance;
		if (instance != null && instance.InGame)
		{
			GuessJokerGamePlayModel.Instance.PushPlotActions(new GuessJokerPlotAction[1]
			{
				new GuessJokerPlotAction(EGuessJokerPlayerType.Ai, EGuessJokerPlotTiming.AiIdlePerformance)
			});
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void LevelFlowDeadlySkeletonMeshCastToCharacter()
	{
		LevelFlowModel.Instance.ResetLevelFlow();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void LevelFlowAddBuff(int entityId, int buffId)
	{
		LevelFlowModel.Instance.PushDynamicAction(new LevelFlowAddBuffAction().Init(entityId, new List<long> { buffId }));
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void LevelFlowRemoveBuff(int entityId, int buffId)
	{
		LevelFlowModel.Instance.PushDynamicAction(new LevelFlowRemoveBuffAction().Init(entityId, new List<long> { buffId }));
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void LevelFlowCameraShake(string cameraShakeBp)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected Obj, but got Unknown
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected Obj, but got Unknown
		LevelFlowModel.Instance.PushDynamicAction(new LevelFlowCameraShake().Init(new TriggerCameraShake
		{
			CameraShakeConfig = new ICameraShakeConfig
			{
				Type = (ECameraShakeType)0
			},
			CameraShakeBp = cameraShakeBp
		}));
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void LevelFlowPlayLevelSequence(string path, string mark)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected Obj, but got Unknown
		LevelFlowModel.Instance.PushDynamicAction(new LevelFlowPlayLevelSequence().Init(new PlayLevelSequence
		{
			LevelSequencePath = path,
			Mark = mark,
			IsEnableCenterOffset = true,
			PlayMode = (TPlayMode)0,
			KeepUI = true
		}));
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static bool BeginCodeAbility(int entityId, string abilityName, FKuroCodeFunctionPayload payload, int sourceSkillId = -1)
	{
		CharacterSpecialSkillComponent component = EntitySystem.Instance.GetComponent<CharacterSpecialSkillComponent>(entityId);
		if (component == null || !((EntityComponent)component).Valid)
		{
			Log.Instance.Warn((ELogModule)35, (ELogAuthor)18, "[CodeAbility]实体不存在CharacterSpecialSkillComponent", new ReadOnlySpan<(string, object)>(("entityId", (object)entityId)));
			return false;
		}
		return component.BeginCodeAbility(abilityName, payload, sourceSkillId);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void EndCodeAbility(int entityId, string abilityName)
	{
		CharacterSpecialSkillComponent component = EntitySystem.Instance.GetComponent<CharacterSpecialSkillComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			component.EndCodeAbility(abilityName, "BlueprintEndCodeAbility");
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static FKuroCodeFunctionResult CallSpecialSkillCodeFunction(int entityId, string functionName, FKuroCodeFunctionPayload payload)
	{
		CharacterSpecialSkillComponent component = EntitySystem.Instance.GetComponent<CharacterSpecialSkillComponent>(entityId);
		if (component == null || !((EntityComponent)component).Valid)
		{
			return CodeFunctionBase.CreateCodeFunctionFailureResult("实体不存在CharacterSpecialSkillComponent");
		}
		return component.ExecuteCodeFunction(functionName, payload);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static int XigelikaAddBean(int entityId, string bean)
	{
		CharacterSpecialSkillComponent component = EntitySystem.Instance.GetComponent<CharacterSpecialSkillComponent>(entityId);
		if (component == null || !((EntityComponent)component).Valid || component.SpecialSkill == null)
		{
			return 0;
		}
		if (component.SpecialSkill is SpecialSkillXigelika specialSkillXigelika)
		{
			return specialSkillXigelika.AddBean(bean);
		}
		return 0;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static int XigelikaGetBeanResultant(int entityId)
	{
		CharacterSpecialSkillComponent component = EntitySystem.Instance.GetComponent<CharacterSpecialSkillComponent>(entityId);
		if (component == null || !((EntityComponent)component).Valid || component.SpecialSkill == null)
		{
			return 0;
		}
		if (!(component.SpecialSkill is SpecialSkillXigelika specialSkillXigelika))
		{
			return 0;
		}
		return specialSkillXigelika.GetBeanResultant();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void XigelikaConsumeBean(int entityId)
	{
		CharacterSpecialSkillComponent component = EntitySystem.Instance.GetComponent<CharacterSpecialSkillComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid && component.SpecialSkill != null && component.SpecialSkill is SpecialSkillXigelika specialSkillXigelika)
		{
			specialSkillXigelika.ConsumeBean();
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void XigelikaResetBean(int entityId)
	{
		CharacterSpecialSkillComponent component = EntitySystem.Instance.GetComponent<CharacterSpecialSkillComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid && component.SpecialSkill != null && component.SpecialSkill is SpecialSkillXigelika specialSkillXigelika)
		{
			specialSkillXigelika.ResetBean();
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void OpenQuickHack(int deviceId, int ownerEntityId, bool closeWhenInteractFinish, FGameplayTag interactFinishGameplayEventTag)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		QuickHackController.Instance.OpenQuickHack(deviceId, ownerEntityId, closeWhenInteractFinish, interactFinishGameplayEventTag);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void CloseQuickHack()
	{
		QuickHackController.Instance.CloseQuickHack();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static bool FunctionOpen(int functionType)
	{
		return FunctionModel.Instance.IsOpen(functionType);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static bool CreateTempActor(int playerId, TSubclassOf<AActor> actorClass, FTransformDouble transform)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		return TempActorController.Instance?.Create(playerId, actorClass, transform) ?? false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static bool DestroyTempActor(int playerId)
	{
		return TempActorController.Instance?.Destroy(playerId) ?? false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static int RegisterMontageRemoveWaitTask(int entityId, string montagePath)
	{
		return EntityRemoveWaitManager.RegisterTask(entityId, new CharacterMontageRemoveWaitTask(montagePath)) ?? (-1);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static bool UnRegisterMontageRemoveWaitTask(int entityId, int taskToken)
	{
		if (taskToken == -1)
		{
			return false;
		}
		return EntityRemoveWaitManager.UnregisterTask(entityId, taskToken);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static bool ChangeEntityPerformanceState(int entityId, FGameplayTag tag)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		SceneItemStateComponent component = EntitySystem.Instance.GetComponent<SceneItemStateComponent>(entityId);
		if (component == null)
		{
			return false;
		}
		int num = GameplayTagExtensions.TagId(tag);
		if (!component.CheckPerformanceTagAllowUse(num))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("EntityId", entityId);
			buffer[1] = ("TagId", num);
			instance.Error((ELogModule)33, (ELogAuthor)10, "不允许实体切换到该表现状态,没有配置信息", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		component.ChangePerformanceState(num);
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		FlyingFeatherHandle = null;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static bool EnableQuadrupedControl(int entityId, FQuadrupedControlConfig config)
	{
		CharacterInputComponent component = EntitySystem.Instance.GetComponent<CharacterInputComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			return component.EnableQuadrupedControl(config);
		}
		return false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void DisableQuadrupedControl(int entityId)
	{
		EntitySystem.Instance.GetComponent<CharacterInputComponent>(entityId)?.DisableQuadrupedControl();
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/NewWorld/Character/Common/Blueprint/Utils/TsGameplayBlueprintFunctionLibrary.TsGameplayBlueprintFunctionLibrary_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsGameplayBlueprintFunctionLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsGameplayBlueprintFunctionLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsGameplayBlueprintFunctionLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe static void __CPPCALL_ContainsTag_Implementation(__ContainsTag_FunctionParams* __Params)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__Params->__Result = ContainsTag(__Params->entityId, __Params->tag);
	}

	protected unsafe static void __CPPCALL_AddTag_Implementation(__AddTag_FunctionParams* __Params)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		AddTag(__Params->entityId, __Params->tag);
	}

	protected unsafe static void __CPPCALL_AddTagWithDuration_Implementation(__AddTagWithDuration_FunctionParams* __Params)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		AddTagWithDuration(__Params->entityId, __Params->duration, __Params->tag);
	}

	protected unsafe static void __CPPCALL_AddTagByName_Implementation(__AddTagByName_FunctionParams* __Params)
	{
		string tagName = FString.ToString((void*)(&__Params->tagName));
		AddTagByName(__Params->entityId, tagName);
	}

	protected unsafe static void __CPPCALL_RemoveTag_Implementation(__RemoveTag_FunctionParams* __Params)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		RemoveTag(__Params->entityId, __Params->tag);
	}

	protected unsafe static void __CPPCALL_RemoveTagByName_Implementation(__RemoveTagByName_FunctionParams* __Params)
	{
		string tagName = FString.ToString((void*)(&__Params->tagName));
		RemoveTagByName(__Params->entityId, tagName);
	}

	protected unsafe static void __CPPCALL_AddCue_Implementation(__AddCue_FunctionParams* __Params)
	{
		AddCue(__Params->instigatorEntityId, __Params->targetEntityId, __Params->cueId);
	}

	protected unsafe static void __CPPCALL_RemoveCue_Implementation(__RemoveCue_FunctionParams* __Params)
	{
		RemoveCue(__Params->entityId, __Params->cueId);
	}

	protected unsafe static void __CPPCALL_SetGameplayCueEffectForceRecycle_Implementation(__SetGameplayCueEffectForceRecycle_FunctionParams* __Params)
	{
		SetGameplayCueEffectForceRecycle(__Params->entityId, __Params->cueId);
	}

	protected unsafe static void __CPPCALL_IsLogicAutonomousProxy_Implementation(__IsLogicAutonomousProxy_FunctionParams* __Params)
	{
		__Params->__Result = IsLogicAutonomousProxy(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_SetRadiusAndHalfHeight_Implementation(__SetRadiusAndHalfHeight_FunctionParams* __Params)
	{
		__Params->__Result = SetRadiusAndHalfHeight(__Params->entityId, __Params->radius, __Params->halfHeight, __Params->updateOverlaps, __Params->fixLocation);
	}

	protected unsafe static void __CPPCALL_ResetCapsuleRadiusAndHeight_Implementation(__ResetCapsuleRadiusAndHeight_FunctionParams* __Params)
	{
		ResetCapsuleRadiusAndHeight(__Params->entityId, __Params->fixLocationOnSet);
	}

	protected unsafe static void __CPPCALL_RemoveActiveGameplayEffect_Implementation(__RemoveActiveGameplayEffect_FunctionParams* __Params)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected Obj, but got Unknown
		FActiveGameplayEffectHandle handle = new FActiveGameplayEffectHandle((nint)(&__Params->handle), true, true);
		__Params->__Result = RemoveActiveGameplayEffect(__Params->entityId, handle, __Params->stacksToRemove);
	}

	protected unsafe static void __CPPCALL_RemoveBuffByTag_Implementation(__RemoveBuffByTag_FunctionParams* __Params)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		RemoveBuffByTag(__Params->entityId, __Params->tag);
	}

	protected unsafe static void __CPPCALL_AddPassiveSkill_Implementation(__AddPassiveSkill_FunctionParams* __Params)
	{
		AddPassiveSkill(__Params->entityId, __Params->passiveSkillId);
	}

	protected unsafe static void __CPPCALL_RemovePassiveSkill_Implementation(__RemovePassiveSkill_FunctionParams* __Params)
	{
		RemovePassiveSkill(__Params->entityId, __Params->passiveSkillId);
	}

	protected unsafe static void __CPPCALL_SetPassiveGaSkillId_Implementation(__SetPassiveGaSkillId_FunctionParams* __Params)
	{
		UObject orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UObject>(__Params->callObject);
		SetPassiveGaSkillId(__Params->entityId, orCreateUObjectByNativePointer);
	}

	protected unsafe static void __CPPCALL_AddBuffForDebug_Implementation(__AddBuffForDebug_FunctionParams* __Params)
	{
		AddBuffForDebug(__Params->instigatorEntityId, __Params->targetEntityId, __Params->buffId);
	}

	protected unsafe static void __CPPCALL_SendCombatEventForDebug_Implementation(__SendCombatEventForDebug_FunctionParams* __Params)
	{
		string tagName = FString.ToString((void*)(&__Params->tagName));
		SendCombatEventForDebug(__Params->entityId, tagName, __Params->needSave, __Params->isMainState);
	}

	protected unsafe static void __CPPCALL_SendLevelEventForDebug_Implementation(__SendLevelEventForDebug_FunctionParams* __Params)
	{
		string tagName = FString.ToString((void*)(&__Params->tagName));
		SendLevelEventForDebug(__Params->entityId, tagName);
	}

	protected unsafe static void __CPPCALL_AddBuffFromGA_Implementation(__AddBuffFromGA_FunctionParams* __Params)
	{
		TsBaseCharacter orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<TsBaseCharacter>(__Params->target);
		string skillId = FString.ToString((void*)(&__Params->skillId));
		AddBuffFromGA(__Params->entityId, orCreateUObjectByNativePointer, __Params->buffId, skillId, __Params->addCount);
	}

	protected unsafe static void __CPPCALL_RemoveBuffById_Implementation(__RemoveBuffById_FunctionParams* __Params)
	{
		RemoveBuffById(__Params->entityId, __Params->buffId, __Params->stackCount);
	}

	protected unsafe static void __CPPCALL_GetBuffCountById_Implementation(__GetBuffCountById_FunctionParams* __Params)
	{
		__Params->__Result = GetBuffCountById(__Params->entityId, __Params->buffId, __Params->enforceOnGoingCheck);
	}

	protected unsafe static void __CPPCALL_AddGameplayCueLocal_Implementation(__AddGameplayCueLocal_FunctionParams* __Params)
	{
		AddGameplayCueLocal(__Params->entityId, __Params->duration, __Params->cueId);
	}

	protected unsafe static void __CPPCALL_GetGeDebugString_Implementation(__GetGeDebugString_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&__Params->__Result), GetGeDebugString(__Params->entityId));
	}

	protected unsafe static void __CPPCALL_GetTagDebugStrings_Implementation(__GetTagDebugStrings_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&__Params->__Result), GetTagDebugStrings(__Params->entityId));
	}

	protected unsafe static void __CPPCALL_GetBuffDebugStrings_Implementation(__GetBuffDebugStrings_FunctionParams* __Params)
	{
		string buffStr = FString.ToString((void*)(&__Params->buffStr));
		FString.CopyFrom((void*)(&__Params->__Result), GetBuffDebugStrings(__Params->entityId, buffStr));
	}

	protected unsafe static void __CPPCALL_GetShieldDebugString_Implementation(__GetShieldDebugString_FunctionParams* __Params)
	{
		string filterStr = FString.ToString((void*)(&__Params->filterStr));
		FString.CopyFrom((void*)(&__Params->__Result), GetShieldDebugString(__Params->entityId, filterStr));
	}

	protected unsafe static void __CPPCALL_GetPassiveSkillDebugString_Implementation(__GetPassiveSkillDebugString_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&__Params->__Result), GetPassiveSkillDebugString(__Params->entityId));
	}

	protected unsafe static void __CPPCALL_GetShieldValue_Implementation(__GetShieldValue_FunctionParams* __Params)
	{
		__Params->__Result = GetShieldValue(__Params->entityId, __Params->shieldCid);
	}

	protected unsafe static void __CPPCALL_GetAttributeDebugString_Implementation(__GetAttributeDebugString_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&__Params->__Result), GetAttributeDebugString(__Params->entityId));
	}

	protected unsafe static void __CPPCALL_GetAllAttributeDebugStrings_Implementation(__GetAllAttributeDebugStrings_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&__Params->__Result), GetAllAttributeDebugStrings(__Params->entityId));
	}

	protected unsafe static void __CPPCALL_GetServerBuffString_Implementation(__GetServerBuffString_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&__Params->__Result), GetServerBuffString(__Params->entityId));
	}

	protected unsafe static void __CPPCALL_GetServerTagString_Implementation(__GetServerTagString_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&__Params->__Result), GetServerTagString(__Params->entityId));
	}

	protected unsafe static void __CPPCALL_GetServerAttributeString_Implementation(__GetServerAttributeString_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&__Params->__Result), GetServerAttributeString(__Params->entityId));
	}

	protected unsafe static void __CPPCALL_GetServerPartString_Implementation(__GetServerPartString_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&__Params->__Result), GetServerPartString(__Params->entityId));
	}

	protected unsafe static void __CPPCALL_GetServerHateString_Implementation(__GetServerHateString_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&__Params->__Result), GetServerHateString(__Params->entityId));
	}

	protected unsafe static void __CPPCALL_GetServerShieldString_Implementation(__GetServerShieldString_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&__Params->__Result), GetServerShieldString(__Params->entityId));
	}

	protected unsafe static void __CPPCALL_ServerDebugInfoRequest_Implementation(__ServerDebugInfoRequest_FunctionParams* __Params)
	{
		ServerDebugInfoRequest(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_GetServerDebugInfoDirty_Implementation(__GetServerDebugInfoDirty_FunctionParams* __Params)
	{
		__Params->__Result = GetServerDebugInfoDirty(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_SetServerDebugInfoDirty_Implementation(__SetServerDebugInfoDirty_FunctionParams* __Params)
	{
		SetServerDebugInfoDirty(__Params->entityId, __Params->val);
	}

	protected unsafe static void __CPPCALL_DebugResetBaseVal_Implementation(__DebugResetBaseVal_FunctionParams* __Params)
	{
		DebugResetBaseVal(__Params->entityId, __Params->id, __Params->val);
	}

	protected unsafe static void __CPPCALL_DebugResetFormationValue_Implementation(__DebugResetFormationValue_FunctionParams* __Params)
	{
		DebugResetFormationValue(__Params->id, __Params->val);
	}

	protected unsafe static void __CPPCALL_Record_Implementation(__Record_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&__Params->__Result), Record(__Params->entityId, __Params->record));
	}

	protected unsafe static void __CPPCALL_RefreshEntityListView_Implementation(__RefreshEntityListView_FunctionParams* __Params)
	{
		RefreshEntityListView(BuiltinUtils.GetOrCreateUObjectByNativePointer<UListView>(__Params->listView));
	}

	protected unsafe static void __CPPCALL_RefreshEntityComboBox_Implementation(__RefreshEntityComboBox_FunctionParams* __Params)
	{
		RefreshEntityComboBox(BuiltinUtils.GetOrCreateUObjectByNativePointer<UComboBoxString>(__Params->comboBox));
	}

	protected unsafe static void __CPPCALL_SetEntityComboBox_Implementation(__SetEntityComboBox_FunctionParams* __Params)
	{
		SetEntityComboBox(BuiltinUtils.GetOrCreateUObjectByNativePointer<UComboBoxString>(__Params->comboBox), __Params->entityId);
	}

	protected unsafe static void __CPPCALL_SetDebugEntityId_Implementation(__SetDebugEntityId_FunctionParams* __Params)
	{
		string channel = FString.ToString((void*)(&__Params->channel));
		SetDebugEntityId(__Params->entityId, channel);
	}

	protected unsafe static void __CPPCALL_GetDebugEntityId_Implementation(__GetDebugEntityId_FunctionParams* __Params)
	{
		string channel = FString.ToString((void*)(&__Params->channel));
		__Params->__Result = GetDebugEntityId(channel);
	}

	protected unsafe static void __CPPCALL_IsDebugEntityIdPinned_Implementation(__IsDebugEntityIdPinned_FunctionParams* __Params)
	{
		string channel = FString.ToString((void*)(&__Params->channel));
		__Params->__Result = IsDebugEntityIdPinned(channel);
	}

	protected unsafe static void __CPPCALL_RefreshBuffListView_Implementation(__RefreshBuffListView_FunctionParams* __Params)
	{
		UListView orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UListView>(__Params->listView);
		string filterStr = FString.ToString((void*)(&__Params->filterStr));
		RefreshBuffListView(__Params->entityId, orCreateUObjectByNativePointer, filterStr);
	}

	protected unsafe static void __CPPCALL_GetBuffIdByHandle_Implementation(__GetBuffIdByHandle_FunctionParams* __Params)
	{
		__Params->__Result = GetBuffIdByHandle(__Params->entityId, __Params->handle);
	}

	protected unsafe static void __CPPCALL_GetBuffServerIdByHandle_Implementation(__GetBuffServerIdByHandle_FunctionParams* __Params)
	{
		__Params->__Result = GetBuffServerIdByHandle(__Params->entityId, __Params->handle);
	}

	protected unsafe static void __CPPCALL_GetBuffDescByHandle_Implementation(__GetBuffDescByHandle_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&__Params->__Result), GetBuffDescByHandle(__Params->entityId, __Params->handle));
	}

	protected unsafe static void __CPPCALL_GetBuffActivateByHandle_Implementation(__GetBuffActivateByHandle_FunctionParams* __Params)
	{
		__Params->__Result = GetBuffActivateByHandle(__Params->entityId, __Params->handle);
	}

	protected unsafe static void __CPPCALL_GetBuffInstigatorStringByHandle_Implementation(__GetBuffInstigatorStringByHandle_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&__Params->__Result), GetBuffInstigatorStringByHandle(__Params->entityId, __Params->handle));
	}

	protected unsafe static void __CPPCALL_GetBuffPeriodStringByHandle_Implementation(__GetBuffPeriodStringByHandle_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&__Params->__Result), GetBuffPeriodStringByHandle(__Params->entityId, __Params->handle));
	}

	protected unsafe static void __CPPCALL_GetBuffDurationStringByHandle_Implementation(__GetBuffDurationStringByHandle_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&__Params->__Result), GetBuffDurationStringByHandle(__Params->entityId, __Params->handle));
	}

	protected unsafe static void __CPPCALL_GetBuffDurationProgress_Implementation(__GetBuffDurationProgress_FunctionParams* __Params)
	{
		__Params->__Result = GetBuffDurationProgress(__Params->entityId, __Params->handle);
	}

	protected unsafe static void __CPPCALL_GetBuffLivingStatusStringByHandle_Implementation(__GetBuffLivingStatusStringByHandle_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&__Params->__Result), GetBuffLivingStatusStringByHandle(__Params->entityId, __Params->handle));
	}

	protected unsafe static void __CPPCALL_GetBuffLevelStringByHandle_Implementation(__GetBuffLevelStringByHandle_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&__Params->__Result), GetBuffLevelStringByHandle(__Params->entityId, __Params->handle));
	}

	protected unsafe static void __CPPCALL_GetBuffStackStringByHandle_Implementation(__GetBuffStackStringByHandle_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&__Params->__Result), GetBuffStackStringByHandle(__Params->entityId, __Params->handle));
	}

	protected unsafe static void __CPPCALL_GetBuffDebugStringByHandle_Implementation(__GetBuffDebugStringByHandle_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&__Params->__Result), GetBuffDebugStringByHandle(__Params->entityId, __Params->handle));
	}

	protected unsafe static void __CPPCALL_SetDistance_Implementation(__SetDistance_FunctionParams* __Params)
	{
		SetDistance(__Params->entityId, __Params->max);
	}

	protected unsafe static void __CPPCALL_GetAllMovementHistory_Implementation(__GetAllMovementHistory_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&__Params->__Result), GetAllMovementHistory(__Params->entityId));
	}

	protected unsafe static void __CPPCALL_ResetBaseValueLocal_Implementation(__ResetBaseValueLocal_FunctionParams* __Params)
	{
		ResetBaseValueLocal(__Params->entityId, __Params->id, __Params->val);
	}

	protected unsafe static void __CPPCALL_GetAttributeCurrentValue_Implementation(__GetAttributeCurrentValue_FunctionParams* __Params)
	{
		__Params->__Result = GetAttributeCurrentValue(__Params->entityId, __Params->attributeId);
	}

	protected unsafe static void __CPPCALL_GetAttributeBaseValue_Implementation(__GetAttributeBaseValue_FunctionParams* __Params)
	{
		__Params->__Result = GetAttributeBaseValue(__Params->entityId, __Params->attributeId);
	}

	protected unsafe static void __CPPCALL_SetRageModeId_Implementation(__SetRageModeId_FunctionParams* __Params)
	{
		SetRageModeId(__Params->entityId, __Params->id);
	}

	protected unsafe static void __CPPCALL_SetHardnessModeId_Implementation(__SetHardnessModeId_FunctionParams* __Params)
	{
		SetHardnessModeId(__Params->entityId, __Params->id);
	}

	protected unsafe static void __CPPCALL_OnHit_Implementation(__OnHit_FunctionParams* __Params)
	{
		SHitInformation hitData = new SHitInformation((nint)(&__Params->hitData), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		OnHit(__Params->entityId, hitData);
	}

	protected unsafe static void __CPPCALL_SetBeHitIgnoreRotate_Implementation(__SetBeHitIgnoreRotate_FunctionParams* __Params)
	{
		SetBeHitIgnoreRotate(__Params->entityId, __Params->ignoreRotate);
	}

	protected unsafe static void __CPPCALL_CheckHasPart_Implementation(__CheckHasPart_FunctionParams* __Params)
	{
		__Params->__Result = CheckHasPart(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_GetPartRemainedLife_Implementation(__GetPartRemainedLife_FunctionParams* __Params)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__Params->__Result = GetPartRemainedLife(__Params->entityId, __Params->tag);
	}

	protected unsafe static void __CPPCALL_ResetPartLife_Implementation(__ResetPartLife_FunctionParams* __Params)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		ResetPartLife(__Params->entityId, __Params->tag);
	}

	protected unsafe static void __CPPCALL_ActiveStiff_Implementation(__ActiveStiff_FunctionParams* __Params)
	{
		ActiveStiff(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_DeActiveStiff_Implementation(__DeActiveStiff_FunctionParams* __Params)
	{
		DeActiveStiff(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_GetAcceptedNewBeHitAndReset_Implementation(__GetAcceptedNewBeHitAndReset_FunctionParams* __Params)
	{
		__Params->__Result = GetAcceptedNewBeHitAndReset(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_GetEnterFkAndReset_Implementation(__GetEnterFkAndReset_FunctionParams* __Params)
	{
		__Params->__Result = GetEnterFkAndReset(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_IsStiff_Implementation(__IsStiff_FunctionParams* __Params)
	{
		__Params->__Result = IsStiff(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_GetRageModeId_Implementation(__GetRageModeId_FunctionParams* __Params)
	{
		__Params->__Result = GetRageModeId(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_GetHardnessModeId_Implementation(__GetHardnessModeId_FunctionParams* __Params)
	{
		__Params->__Result = GetHardnessModeId(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_GetBeHitBone_Implementation(__GetBeHitBone_FunctionParams* __Params)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Unsafe.Write(&__Params->__Result, GetBeHitBone(__Params->entityId));
	}

	protected unsafe static void __CPPCALL_GetToughDecreaseValue_Implementation(__GetToughDecreaseValue_FunctionParams* __Params)
	{
		__Params->__Result = GetToughDecreaseValue(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_GetCounterAttackInfoInternal_Implementation(__GetCounterAttackInfoInternal_FunctionParams* __Params)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		UScriptStructStackOnlyPtr val = SCounterAttack.StaticStruct();
		byte* num = &__Params->__Result;
		SCounterAttack? counterAttackInfoInternal = GetCounterAttackInfoInternal(__Params->entityId);
		UnrealReflectionUtils.CopyNativeStruct(val, (nint)num, (counterAttackInfoInternal != null) ? ((UnrealObject)counterAttackInfoInternal).NativePtr : 0, 1, false);
	}

	protected unsafe static void __CPPCALL_GetVisionCounterAttackInfoInternal_Implementation(__GetVisionCounterAttackInfoInternal_FunctionParams* __Params)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		UScriptStructStackOnlyPtr val = SVisionCounterAttack.StaticStruct();
		byte* num = &__Params->__Result;
		SVisionCounterAttack? visionCounterAttackInfoInternal = GetVisionCounterAttackInfoInternal(__Params->entityId);
		UnrealReflectionUtils.CopyNativeStruct(val, (nint)num, (visionCounterAttackInfoInternal != null) ? ((UnrealObject)visionCounterAttackInfoInternal).NativePtr : 0, 1, false);
	}

	protected unsafe static void __CPPCALL_GetBeHitTime_Implementation(__GetBeHitTime_FunctionParams* __Params)
	{
		__Params->__Result = GetBeHitTime(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_GetBeHitAnim_Implementation(__GetBeHitAnim_FunctionParams* __Params)
	{
		__Params->__Result = (byte)GetBeHitAnim(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_GetEnterFk_Implementation(__GetEnterFk_FunctionParams* __Params)
	{
		__Params->__Result = GetEnterFk(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_GetBeHitDirect_Implementation(__GetBeHitDirect_FunctionParams* __Params)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Unsafe.Write(&__Params->__Result, GetBeHitDirect(__Params->entityId));
	}

	protected unsafe static void __CPPCALL_GetBeHitLocation_Implementation(__GetBeHitLocation_FunctionParams* __Params)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Unsafe.Write(&__Params->__Result, GetBeHitLocation(__Params->entityId));
	}

	protected unsafe static void __CPPCALL_AddCheckBuffList_Implementation(__AddCheckBuffList_FunctionParams* __Params)
	{
		AddCheckBuffList(__Params->entityId, __Params->addValue);
	}

	protected unsafe static void __CPPCALL_ClearCheckBuffList_Implementation(__ClearCheckBuffList_FunctionParams* __Params)
	{
		ClearCheckBuffList(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_CounterAttackEnd_Implementation(__CounterAttackEnd_FunctionParams* __Params)
	{
		CounterAttackEnd(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_VisionCounterAttackEnd_Implementation(__VisionCounterAttackEnd_FunctionParams* __Params)
	{
		VisionCounterAttackEnd(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_SetCounterAttackEndTime_Implementation(__SetCounterAttackEndTime_FunctionParams* __Params)
	{
		SetCounterAttackEndTime(__Params->entityId, __Params->baseTime);
	}

	protected unsafe static void __CPPCALL_IsTriggerCounterAttack_Implementation(__IsTriggerCounterAttack_FunctionParams* __Params)
	{
		__Params->__Result = IsTriggerCounterAttack(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_ResetTarget_Implementation(__ResetTarget_FunctionParams* __Params)
	{
		ResetTarget(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_SetShowTarget_Implementation(__SetShowTarget_FunctionParams* __Params)
	{
		AActor orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__Params->actor);
		SetShowTarget(__Params->entityId, orCreateUObjectByNativePointer);
	}

	protected unsafe static void __CPPCALL_ExitLockDirection_Implementation(__ExitLockDirection_FunctionParams* __Params)
	{
		ExitLockDirection(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_EnterLockDirection_Implementation(__EnterLockDirection_FunctionParams* __Params)
	{
		EnterLockDirection(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_GetCurrentTarget_Implementation(__GetCurrentTarget_FunctionParams* __Params)
	{
		nint* num = &__Params->__Result;
		TsBaseCharacter? currentTarget = GetCurrentTarget(__Params->entityId);
		*num = ((currentTarget != null) ? ((UnrealObject)currentTarget).NativePtr : 0);
	}

	protected unsafe static void __CPPCALL_SetLockOnDebugLine_Implementation(__SetLockOnDebugLine_FunctionParams* __Params)
	{
		SetLockOnDebugLine(__Params->entityId, __Params->isShow);
	}

	protected unsafe static void __CPPCALL_ManipulateValid_Implementation(__ManipulateValid_FunctionParams* __Params)
	{
		__Params->__Result = ManipulateValid(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_ManipulateGetDrawTarget_Implementation(__ManipulateGetDrawTarget_FunctionParams* __Params)
	{
		nint* num = &__Params->__Result;
		AActor? val = ManipulateGetDrawTarget(__Params->entityId);
		*num = ((val != null) ? ((UnrealObject)val).NativePtr : 0);
	}

	protected unsafe static void __CPPCALL_ManipulateGetCastTarget_Implementation(__ManipulateGetCastTarget_FunctionParams* __Params)
	{
		nint* num = &__Params->__Result;
		AActor? val = ManipulateGetCastTarget(__Params->entityId);
		*num = ((val != null) ? ((UnrealObject)val).NativePtr : 0);
	}

	protected unsafe static void __CPPCALL_ManipulateGetDrawTargetChantTime_Implementation(__ManipulateGetDrawTargetChantTime_FunctionParams* __Params)
	{
		__Params->__Result = ManipulateGetDrawTargetChantTime(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_ManipulateChant_Implementation(__ManipulateChant_FunctionParams* __Params)
	{
		UKuroBooleanEventBinder orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UKuroBooleanEventBinder>(__Params->eventBinder);
		__Params->__Result = ManipulateChant(__Params->entityId, orCreateUObjectByNativePointer);
	}

	protected unsafe static void __CPPCALL_ManipulateDraw_Implementation(__ManipulateDraw_FunctionParams* __Params)
	{
		__Params->__Result = ManipulateDraw(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_ManipulateCast_Implementation(__ManipulateCast_FunctionParams* __Params)
	{
		__Params->__Result = ManipulateCast(__Params->entityId, __Params->direction);
	}

	protected unsafe static void __CPPCALL_ManipulateReset_Implementation(__ManipulateReset_FunctionParams* __Params)
	{
		ManipulateReset(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_ManipulateChangeToProjectileState_Implementation(__ManipulateChangeToProjectileState_FunctionParams* __Params)
	{
		__Params->__Result = ManipulateChangeToProjectileState(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_ManipulateChangeToNormalState_Implementation(__ManipulateChangeToNormalState_FunctionParams* __Params)
	{
		__Params->__Result = ManipulateChangeToNormalState(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_GetHoldingActor_Implementation(__GetHoldingActor_FunctionParams* __Params)
	{
		nint* num = &__Params->__Result;
		AActor? holdingActor = GetHoldingActor(__Params->entityId);
		*num = ((holdingActor != null) ? ((UnrealObject)holdingActor).NativePtr : 0);
	}

	protected unsafe static void __CPPCALL_HasHoldingActor_Implementation(__HasHoldingActor_FunctionParams* __Params)
	{
		__Params->__Result = HasHoldingActor(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_SetDebugDraw_Implementation(__SetDebugDraw_FunctionParams* __Params)
	{
		SetDebugDraw(__Params->entityId, __Params->isActive);
	}

	protected unsafe static void __CPPCALL_ExtraAction_Implementation(__ExtraAction_FunctionParams* __Params)
	{
		ExtraAction(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_SetQtePosition_Implementation(__SetQtePosition_FunctionParams* __Params)
	{
		SetQtePosition(__Params->entityId, __Params->rotate, __Params->length, __Params->height, __Params->referenceTarget, __Params->adjustWithMonster, __Params->addHeight, __Params->qteType);
	}

	protected unsafe static void __CPPCALL_GetGoBattleActor_Implementation(__GetGoBattleActor_FunctionParams* __Params)
	{
		nint* num = &__Params->__Result;
		TsBaseCharacter? goBattleActor = GetGoBattleActor(__Params->entityId);
		*num = ((goBattleActor != null) ? ((UnrealObject)goBattleActor).NativePtr : 0);
	}

	protected unsafe static void __CPPCALL_GetDtSkillInfo_Implementation(__GetDtSkillInfo_FunctionParams* __Params)
	{
		nint* num = &__Params->__Result;
		UDataTable? dtSkillInfo = GetDtSkillInfo(__Params->entityId);
		*num = ((dtSkillInfo != null) ? ((UnrealObject)dtSkillInfo).NativePtr : 0);
	}

	protected unsafe static void __CPPCALL_GetDtSkillInfoMapForDebug_Implementation(__GetDtSkillInfoMapForDebug_FunctionParams* __Params)
	{
		TMap<ECharacterLoadType, UDataTable>? dtSkillInfoMapForDebug = GetDtSkillInfoMapForDebug(__Params->entityId);
		if (dtSkillInfoMapForDebug != null)
		{
			((UnrealProxyObject)dtSkillInfoMapForDebug).CopyTo((nint)(&__Params->__Result));
		}
	}

	protected unsafe static void __CPPCALL_GetLastActivateSkillTime_Implementation(__GetLastActivateSkillTime_FunctionParams* __Params)
	{
		__Params->__Result = GetLastActivateSkillTime(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_SetLastActivateSkillTime_Implementation(__SetLastActivateSkillTime_FunctionParams* __Params)
	{
		SetLastActivateSkillTime(__Params->entityId, __Params->time);
	}

	protected unsafe static void __CPPCALL_GetSkillElevationAngle_Implementation(__GetSkillElevationAngle_FunctionParams* __Params)
	{
		__Params->__Result = GetSkillElevationAngle(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_SetSkillElevationAngle_Implementation(__SetSkillElevationAngle_FunctionParams* __Params)
	{
		SetSkillElevationAngle(__Params->entityId, __Params->angle);
	}

	protected unsafe static void __CPPCALL_CurrentSkillId_Implementation(__CurrentSkillId_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&__Params->__Result), CurrentSkillId(__Params->entityId));
	}

	protected unsafe static void __CPPCALL_CurrentPriority_Implementation(__CurrentPriority_FunctionParams* __Params)
	{
		__Params->__Result = CurrentPriority(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_SetCurrentPriority_Implementation(__SetCurrentPriority_FunctionParams* __Params)
	{
		SetCurrentPriority(__Params->entityId, __Params->priority);
	}

	protected unsafe static void __CPPCALL_HasAbility_Implementation(__HasAbility_FunctionParams* __Params)
	{
		string skillId = FString.ToString((void*)(&__Params->skillId));
		__Params->__Result = HasAbility(__Params->entityId, skillId);
	}

	protected unsafe static void __CPPCALL_GetSkillInfo_Implementation(__GetSkillInfo_FunctionParams* __Params)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		string skillId = FString.ToString((void*)(&__Params->skillId));
		UScriptStructStackOnlyPtr val = SSkillInfo.StaticStruct();
		byte* num = &__Params->__Result;
		SSkillInfo? skillInfo = GetSkillInfo(__Params->entityId, skillId);
		UnrealReflectionUtils.CopyNativeStruct(val, (nint)num, (skillInfo != null) ? ((UnrealObject)skillInfo).NativePtr : 0, 1, false);
	}

	protected unsafe static void __CPPCALL_SetSkillPriority_Implementation(__SetSkillPriority_FunctionParams* __Params)
	{
		string skillId = FString.ToString((void*)(&__Params->skillId));
		SetSkillPriority(__Params->entityId, skillId, __Params->priority);
	}

	protected unsafe static void __CPPCALL_EndSkill_Implementation(__EndSkill_FunctionParams* __Params)
	{
		string skillId = FString.ToString((void*)(&__Params->skillId));
		EndSkill(__Params->entityId, skillId, __Params->isSyn, __Params->isNotEnd);
	}

	protected unsafe static void __CPPCALL_BeginSkill_Implementation(__BeginSkill_FunctionParams* __Params)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		AActor orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__Params->target);
		__Params->__Result = BeginSkill(__Params->entityId, __Params->skillId, __Params->isSyn, orCreateUObjectByNativePointer, __Params->socketName);
	}

	protected unsafe static void __CPPCALL_BeginSkillAsync_Implementation(__BeginSkillAsync_FunctionParams* __Params)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		AActor orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__Params->target);
		UKuroBooleanEventBinder orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UKuroBooleanEventBinder>(__Params->eventBinder);
		BeginSkillAsync(__Params->entityId, __Params->skillId, orCreateUObjectByNativePointer, __Params->socketName, orCreateUObjectByNativePointer2);
	}

	protected unsafe static void __CPPCALL_SkillBehaviorBegin_Implementation(__SkillBehaviorBegin_FunctionParams* __Params)
	{
		GA_Base_C orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<GA_Base_C>(__Params->ga);
		SSkillBehaviorAction action = new SSkillBehaviorAction((nint)(&__Params->action), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		SkillBehaviorBegin(__Params->entityId, orCreateUObjectByNativePointer, action);
	}

	protected unsafe static void __CPPCALL_GetLocationByAction_Implementation(__GetLocationByAction_FunctionParams* __Params)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		GA_Base_C orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<GA_Base_C>(__Params->ga);
		SSkillBehaviorAction action = new SSkillBehaviorAction((nint)(&__Params->action), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		Unsafe.Write(&__Params->__Result, GetLocationByAction(__Params->entityId, orCreateUObjectByNativePointer, action));
	}

	protected unsafe static void __CPPCALL_GetRotationByAction_Implementation(__GetRotationByAction_FunctionParams* __Params)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		GA_Base_C orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<GA_Base_C>(__Params->ga);
		SSkillBehaviorAction action = new SSkillBehaviorAction((nint)(&__Params->action), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		Unsafe.Write(&__Params->__Result, GetRotationByAction(__Params->entityId, orCreateUObjectByNativePointer, action));
	}

	protected unsafe static void __CPPCALL_SkillBehaviorSatisfy_Implementation(__SkillBehaviorSatisfy_FunctionParams* __Params)
	{
		GA_Base_C orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<GA_Base_C>(__Params->ga);
		SSkillBehaviorCondition condition = new SSkillBehaviorCondition((nint)(&__Params->condition), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		__Params->__Result = SkillBehaviorSatisfy(__Params->entityId, orCreateUObjectByNativePointer, condition);
	}

	protected unsafe static void __CPPCALL_GetSkillTarget_Implementation(__GetSkillTarget_FunctionParams* __Params)
	{
		nint* num = &__Params->__Result;
		AActor? skillTarget = GetSkillTarget(__Params->entityId);
		*num = ((skillTarget != null) ? ((UnrealObject)skillTarget).NativePtr : 0);
	}

	protected unsafe static void __CPPCALL_SetSkillTarget_Implementation(__SetSkillTarget_FunctionParams* __Params)
	{
		AActor orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__Params->target);
		SetSkillTarget(__Params->entityId, orCreateUObjectByNativePointer);
	}

	protected unsafe static void __CPPCALL_LockOnTargetAndSetShow_Implementation(__LockOnTargetAndSetShow_FunctionParams* __Params)
	{
		SSkillTarget config = new SSkillTarget((nint)(&__Params->config), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		LockOnTargetAndSetShow(__Params->entityId, config);
	}

	protected unsafe static void __CPPCALL_IsHasInputDir_Implementation(__IsHasInputDir_FunctionParams* __Params)
	{
		__Params->__Result = IsHasInputDir(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_GetSkillIdWithGroupId_Implementation(__GetSkillIdWithGroupId_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&__Params->__Result), GetSkillIdWithGroupId(__Params->entityId, __Params->groupId));
	}

	protected unsafe static void __CPPCALL_GetSkillAcceptInput_Implementation(__GetSkillAcceptInput_FunctionParams* __Params)
	{
		__Params->__Result = GetSkillAcceptInput(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_SetSkillAcceptInput_Implementation(__SetSkillAcceptInput_FunctionParams* __Params)
	{
		SetSkillAcceptInput(__Params->entityId, __Params->skillAcceptInput);
	}

	protected unsafe static void __CPPCALL_SetCommonSkillCanBeInterrupt_Implementation(__SetCommonSkillCanBeInterrupt_FunctionParams* __Params)
	{
		SetCommonSkillCanBeInterrupt(__Params->entityId, __Params->canBeInterrupt);
	}

	protected unsafe static void __CPPCALL_GetCommonSkillCanBeInterrupt_Implementation(__GetCommonSkillCanBeInterrupt_FunctionParams* __Params)
	{
		__Params->__Result = GetCommonSkillCanBeInterrupt(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_OnActivateAbility_Implementation(__OnActivateAbility_FunctionParams* __Params)
	{
		UGameplayAbility orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UGameplayAbility>(__Params->ga);
		__Params->__Result = OnActivateAbility(__Params->entityId, orCreateUObjectByNativePointer, __Params->isCommitSuccess);
	}

	protected unsafe static void __CPPCALL_OnEndAbility_Implementation(__OnEndAbility_FunctionParams* __Params)
	{
		UGameplayAbility orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UGameplayAbility>(__Params->ga);
		OnEndAbility(__Params->entityId, orCreateUObjectByNativePointer, __Params->wasCancelled);
	}

	protected unsafe static void __CPPCALL_GetPriority_Implementation(__GetPriority_FunctionParams* __Params)
	{
		string skillId = FString.ToString((void*)(&__Params->skillId));
		__Params->__Result = GetPriority(__Params->entityId, skillId);
	}

	protected unsafe static void __CPPCALL_GetActivePriority_Implementation(__GetActivePriority_FunctionParams* __Params)
	{
		string skillId = FString.ToString((void*)(&__Params->skillId));
		__Params->__Result = GetActivePriority(__Params->entityId, skillId);
	}

	protected unsafe static void __CPPCALL_GetSkillMontageInstance_Implementation(__GetSkillMontageInstance_FunctionParams* __Params)
	{
		string skillId = FString.ToString((void*)(&__Params->skillId));
		nint* num = &__Params->__Result;
		UAnimMontage? skillMontageInstance = GetSkillMontageInstance(__Params->entityId, skillId, __Params->index);
		*num = ((skillMontageInstance != null) ? ((UnrealObject)skillMontageInstance).NativePtr : 0);
	}

	protected unsafe static void __CPPCALL_GetSkillNeedPlayMontageIndex_Implementation(__GetSkillNeedPlayMontageIndex_FunctionParams* __Params)
	{
		string skillId = FString.ToString((void*)(&__Params->skillId));
		__Params->__Result = GetSkillNeedPlayMontageIndex(__Params->entityId, skillId);
	}

	protected unsafe static void __CPPCALL_CreateSpecifiedTagPlayMontageAndWaitAbilityTask_Implementation(__CreateSpecifiedTagPlayMontageAndWaitAbilityTask_FunctionParams* __Params)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		CreateSpecifiedTagPlayMontageAndWaitAbilityTask(BuiltinUtils.GetOrCreateUObjectByNativePointer<GA_Base_C>(__Params->gameplayAbility), __Params->checkHit, __Params->skeletalMeshComponentTag, __Params->montageIndex, __Params->startSection, __Params->startTimeSeconds, __Params->needTick, __Params->animRootMotionTranslationScale);
	}

	protected unsafe static void __CPPCALL_SetSkillRotateLocation_Implementation(__SetSkillRotateLocation_FunctionParams* __Params)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		SetSkillRotateLocation(__Params->entityId, __Params->location);
	}

	protected unsafe static void __CPPCALL_SetSkillRotateDirect_Implementation(__SetSkillRotateDirect_FunctionParams* __Params)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		SetSkillRotateDirect(__Params->entityId, __Params->direct);
	}

	protected unsafe static void __CPPCALL_CallAnimBreakPoint_Implementation(__CallAnimBreakPoint_FunctionParams* __Params)
	{
		CallAnimBreakPoint(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_RollingGround_Implementation(__RollingGround_FunctionParams* __Params)
	{
		RollingGround(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_ActivateAbilityVision_Implementation(__ActivateAbilityVision_FunctionParams* __Params)
	{
		EVisionType visionType = (EVisionType)__Params->visionType;
		__Params->__Result = ActivateAbilityVision(__Params->entityId, visionType);
	}

	protected unsafe static void __CPPCALL_EndAbilityVision_Implementation(__EndAbilityVision_FunctionParams* __Params)
	{
		EVisionType visionType = (EVisionType)__Params->visionType;
		__Params->__Result = EndAbilityVision(__Params->entityId, visionType);
	}

	protected unsafe static void __CPPCALL_ActivateAbilityVisionPlayAudio_Implementation(__ActivateAbilityVisionPlayAudio_FunctionParams* __Params)
	{
		EVisionType visionType = (EVisionType)__Params->visionType;
		ActivateAbilityVisionPlayAudio(__Params->entityId, visionType);
	}

	protected unsafe static void __CPPCALL_GetVisionIdList_Implementation(__GetVisionIdList_FunctionParams* __Params)
	{
		TArray<int> visionIdList = GetVisionIdList(__Params->entityId);
		if (visionIdList != null)
		{
			((UnrealProxyObject)visionIdList).CopyTo((nint)(&__Params->__Result));
		}
	}

	protected unsafe static void __CPPCALL_ExitMultiSkillStateOfMorphVision_Implementation(__ExitMultiSkillStateOfMorphVision_FunctionParams* __Params)
	{
		ExitMultiSkillStateOfMorphVision(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_SetKeepMultiSkillState_Implementation(__SetKeepMultiSkillState_FunctionParams* __Params)
	{
		SetKeepMultiSkillState(__Params->entityId, __Params->keepOnMorphEnd, __Params->keepOnGoDown);
	}

	protected unsafe static void __CPPCALL_SetEnableAttackInputActionOfMorphVision_Implementation(__SetEnableAttackInputActionOfMorphVision_FunctionParams* __Params)
	{
		SetEnableAttackInputActionOfMorphVision(__Params->entityId, __Params->bEnable);
	}

	protected unsafe static void __CPPCALL_GetVisionLevelList_Implementation(__GetVisionLevelList_FunctionParams* __Params)
	{
		TArray<int> visionLevelList = GetVisionLevelList(__Params->entityId);
		if (visionLevelList != null)
		{
			((UnrealProxyObject)visionLevelList).CopyTo((nint)(&__Params->__Result));
		}
	}

	protected unsafe static void __CPPCALL_GetVisionSkillId_Implementation(__GetVisionSkillId_FunctionParams* __Params)
	{
		__Params->__Result = GetVisionSkillId(__Params->entityId, __Params->visionId, __Params->level);
	}

	protected unsafe static void __CPPCALL_InterruptSkill_Implementation(__InterruptSkill_FunctionParams* __Params)
	{
		string skillId = FString.ToString((void*)(&__Params->skillId));
		InterruptSkill(__Params->entityId, skillId, __Params->isSyn);
	}

	protected unsafe static void __CPPCALL_DeleteSkills_Implementation(__DeleteSkills_FunctionParams* __Params)
	{
		DeleteSkills(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_GetCurrentMontageCorrespondingSkillId_Implementation(__GetCurrentMontageCorrespondingSkillId_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&__Params->__Result), GetCurrentMontageCorrespondingSkillId(__Params->entityId));
	}

	protected unsafe static void __CPPCALL_SetSocketName_Implementation(__SetSocketName_FunctionParams* __Params)
	{
		string socketName = FString.ToString((void*)(&__Params->socketName));
		SetSocketName(__Params->entityId, socketName);
	}

	protected unsafe static void __CPPCALL_GetSocketName_Implementation(__GetSocketName_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&__Params->__Result), GetSocketName(__Params->entityId));
	}

	protected unsafe static void __CPPCALL_GetPointTransform_Implementation(__GetPointTransform_FunctionParams* __Params)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		string boneName = FString.ToString((void*)(&__Params->boneName));
		Unsafe.Write(&__Params->__Result, GetPointTransform(__Params->entityId, boneName));
	}

	protected unsafe static void __CPPCALL_PlaySkillMontage2Server_Implementation(__PlaySkillMontage2Server_FunctionParams* __Params)
	{
		string skillId = FString.ToString((void*)(&__Params->skillId));
		string startSection = FString.ToString((void*)(&__Params->startSection));
		PlaySkillMontage2Server(__Params->entityId, skillId, __Params->montageIndex, __Params->rate, startSection, __Params->startTimeSeconds);
	}

	protected unsafe static void __CPPCALL_EndSkillMontage_Implementation(__EndSkillMontage_FunctionParams* __Params)
	{
		string skillId = FString.ToString((void*)(&__Params->skillId));
		EndSkillMontage(__Params->entityId, skillId, __Params->montageIndex);
	}

	protected unsafe static void __CPPCALL_BeginAddMoveByInputDirect_Implementation(__BeginAddMoveByInputDirect_FunctionParams* __Params)
	{
		BeginAddMoveByInputDirect(__Params->entityId, __Params->maxSpeed, __Params->accelerationTime, __Params->decelerationTime, __Params->delayTime);
	}

	protected unsafe static void __CPPCALL_BeginAbsoluteTimeStop_Implementation(__BeginAbsoluteTimeStop_FunctionParams* __Params)
	{
		BeginAbsoluteTimeStop(__Params->entityId, __Params->duration, __Params->stopMove);
	}

	protected unsafe static void __CPPCALL_EndAbsoluteTimeStop_Implementation(__EndAbsoluteTimeStop_FunctionParams* __Params)
	{
		EndAbsoluteTimeStop(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_BeginTimeStopRequest_Implementation(__BeginTimeStopRequest_FunctionParams* __Params)
	{
		BeginTimeStopRequest(__Params->entityId, __Params->duration);
	}

	protected unsafe static void __CPPCALL_EndTimeStopRequest_Implementation(__EndTimeStopRequest_FunctionParams* __Params)
	{
		EndTimeStopRequest(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_EndAddMoveByInputDirect_Implementation(__EndAddMoveByInputDirect_FunctionParams* __Params)
	{
		EndAddMoveByInputDirect(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_CanActivateFixHook_Implementation(__CanActivateFixHook_FunctionParams* __Params)
	{
		__Params->__Result = CanActivateFixHook(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_FixHookTargetLocation_Implementation(__FixHookTargetLocation_FunctionParams* __Params)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Unsafe.Write(&__Params->__Result, FixHookTargetLocation(__Params->entityId));
	}

	protected unsafe static void __CPPCALL_FixHookTargetPathways_Implementation(__FixHookTargetPathways_FunctionParams* __Params)
	{
		TArray<FVectorDouble>? val = FixHookTargetPathways(__Params->entityId);
		if (val != null)
		{
			((UnrealProxyObject)val).CopyTo((nint)(&__Params->__Result));
		}
	}

	protected unsafe static void __CPPCALL_FixHookTargetEnterPortalCapture_Implementation(__FixHookTargetEnterPortalCapture_FunctionParams* __Params)
	{
		nint* num = &__Params->__Result;
		AActor? val = FixHookTargetEnterPortalCapture(__Params->entityId);
		*num = ((val != null) ? ((UnrealObject)val).NativePtr : 0);
	}

	protected unsafe static void __CPPCALL_FixHookTargetActor_Implementation(__FixHookTargetActor_FunctionParams* __Params)
	{
		nint* num = &__Params->__Result;
		AActor? val = FixHookTargetActor(__Params->entityId);
		*num = ((val != null) ? ((UnrealObject)val).NativePtr : 0);
	}

	protected unsafe static void __CPPCALL_FixHookTargetIsSuiGuangType_Implementation(__FixHookTargetIsSuiGuangType_FunctionParams* __Params)
	{
		__Params->__Result = FixHookTargetIsSuiGuangType(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_GetHookTargetType_Implementation(__GetHookTargetType_FunctionParams* __Params)
	{
		__Params->__Result = (byte)GetHookTargetType(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_FixHookTargetForward_Implementation(__FixHookTargetForward_FunctionParams* __Params)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Unsafe.Write(&__Params->__Result, FixHookTargetForward(__Params->entityId));
	}

	protected unsafe static void __CPPCALL_NextFixHookTargetLocation_Implementation(__NextFixHookTargetLocation_FunctionParams* __Params)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Unsafe.Write(&__Params->__Result, NextFixHookTargetLocation(__Params->entityId));
	}

	protected unsafe static void __CPPCALL_FixHookTargetInheritSpeed_Implementation(__FixHookTargetInheritSpeed_FunctionParams* __Params)
	{
		__Params->__Result = FixHookTargetInheritSpeed(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_FixHookTargetIsClimb_Implementation(__FixHookTargetIsClimb_FunctionParams* __Params)
	{
		__Params->__Result = FixHookTargetIsClimb(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_SetIsHookEndByInterrupt_Implementation(__SetIsHookEndByInterrupt_FunctionParams* __Params)
	{
		SetIsHookEndByInterrupt(__Params->entityId, __Params->isInterrupt);
	}

	protected unsafe static void __CPPCALL_FixHookIsSummitPoint_Implementation(__FixHookIsSummitPoint_FunctionParams* __Params)
	{
		__Params->__Result = FixHookIsSummitPoint(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_FixHookIsNormalPoint_Implementation(__FixHookIsNormalPoint_FunctionParams* __Params)
	{
		__Params->__Result = FixHookIsNormalPoint(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_GetHookOverrideSpeed_Implementation(__GetHookOverrideSpeed_FunctionParams* __Params)
	{
		__Params->__Result = GetHookOverrideSpeed(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_FixHookIsGravityPoint_Implementation(__FixHookIsGravityPoint_FunctionParams* __Params)
	{
		__Params->__Result = FixHookIsGravityPoint(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_KiteHookSupportSwitchMidway_Implementation(__KiteHookSupportSwitchMidway_FunctionParams* __Params)
	{
		__Params->__Result = KiteHookSupportSwitchMidway(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_FixHookTargetEntityId_Implementation(__FixHookTargetEntityId_FunctionParams* __Params)
	{
		__Params->__Result = FixHookTargetEntityId(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_SlashHookPointHasLookAtConfig_Implementation(__SlashHookPointHasLookAtConfig_FunctionParams* __Params)
	{
		__Params->__Result = SlashHookPointHasLookAtConfig(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_SlashHookPointCharacterLookAtPoint_Implementation(__SlashHookPointCharacterLookAtPoint_FunctionParams* __Params)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Unsafe.Write(&__Params->__Result, SlashHookPointCharacterLookAtPoint(__Params->entityId));
	}

	protected unsafe static void __CPPCALL_SlashHookPointIsTakeOverCamera_Implementation(__SlashHookPointIsTakeOverCamera_FunctionParams* __Params)
	{
		__Params->__Result = SlashHookPointIsTakeOverCamera(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_SlashHookPointSafePointLoc_Implementation(__SlashHookPointSafePointLoc_FunctionParams* __Params)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Unsafe.Write(&__Params->__Result, SlashHookPointSafePointLoc(__Params->entityId));
	}

	protected unsafe static void __CPPCALL_SlashHookPointSafePointRot_Implementation(__SlashHookPointSafePointRot_FunctionParams* __Params)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Unsafe.Write(&__Params->__Result, SlashHookPointSafePointRot(__Params->entityId));
	}

	protected unsafe static void __CPPCALL_StartChargeSlash_Implementation(__StartChargeSlash_FunctionParams* __Params)
	{
		StartChargeSlash(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_StopChargeSlash_Implementation(__StopChargeSlash_FunctionParams* __Params)
	{
		StopChargeSlash(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_IsSlashGameplayIsSuccess_Implementation(__IsSlashGameplayIsSuccess_FunctionParams* __Params)
	{
		__Params->__Result = IsSlashGameplayIsSuccess();
	}

	protected unsafe static void __CPPCALL_GetGravityHookLockInfo_Implementation(__GetGravityHookLockInfo_FunctionParams* __Params)
	{
		Unsafe.Write(&__Params->__Result, GetGravityHookLockInfo(__Params->entityId));
	}

	protected unsafe static void __CPPCALL_ChangeGravityByHook_Implementation(__ChangeGravityByHook_FunctionParams* __Params)
	{
		ChangeGravityByHook(__Params->entityId, __Params->angleRangeMin, __Params->angleRangeMax, __Params->smoothSecondMin, __Params->smoothSecondMax, __Params->isLerpCamera);
	}

	protected unsafe static void __CPPCALL_SetIgnoreSocketName_Implementation(__SetIgnoreSocketName_FunctionParams* __Params)
	{
		string socketName = FString.ToString((void*)(&__Params->socketName));
		SetIgnoreSocketName(__Params->entityId, socketName);
	}

	protected unsafe static void __CPPCALL_DeleteIgnoreSocketName_Implementation(__DeleteIgnoreSocketName_FunctionParams* __Params)
	{
		string socketName = FString.ToString((void*)(&__Params->socketName));
		DeleteIgnoreSocketName(__Params->entityId, socketName);
	}

	protected unsafe static void __CPPCALL_GetToTargetSocketDistance_Implementation(__GetToTargetSocketDistance_FunctionParams* __Params)
	{
		__Params->__Result = GetToTargetSocketDistance(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_SetPredictProjectileInfo_Implementation(__SetPredictProjectileInfo_FunctionParams* __Params)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		TArray<FVector> outPathPosition = new TArray<FVector>((nint)(&__Params->outPathPosition), true, true);
		FHitResult outHit = new FHitResult((nint)(&__Params->outHit), true, true);
		SetPredictProjectileInfo(__Params->entityId, __Params->returnValue, ref outPathPosition, __Params->outLastTraceDestination, outHit);
		if (outPathPosition != null)
		{
			((UnrealProxyObject)outPathPosition).CopyTo((nint)(&__Params->outPathPosition));
		}
	}

	protected unsafe static void __CPPCALL_SetVisible_Implementation(__SetVisible_FunctionParams* __Params)
	{
		SetVisible(__Params->entityId, __Params->isShow);
	}

	protected unsafe static void __CPPCALL_GetCharUnifiedMoveState_Implementation(__GetCharUnifiedMoveState_FunctionParams* __Params)
	{
		__Params->__Result = (byte)GetCharUnifiedMoveState(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_GetCharUnifiedPositionState_Implementation(__GetCharUnifiedPositionState_FunctionParams* __Params)
	{
		__Params->__Result = (byte)GetCharUnifiedPositionState(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_ExitHitState_Implementation(__ExitHitState_FunctionParams* __Params)
	{
		ExitHitState(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_SetDirectionState_Implementation(__SetDirectionState_FunctionParams* __Params)
	{
		ECharViewDirectionState newViewState = (ECharViewDirectionState)__Params->newViewState;
		SetDirectionState(__Params->entityId, newViewState);
	}

	protected unsafe static void __CPPCALL_GetDirectionState_Implementation(__GetDirectionState_FunctionParams* __Params)
	{
		__Params->__Result = (byte)GetDirectionState(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_GetIsInGame_Implementation(__GetIsInGame_FunctionParams* __Params)
	{
		__Params->__Result = GetIsInGame(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_SprintPress_Implementation(__SprintPress_FunctionParams* __Params)
	{
		SprintPress(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_SprintRelease_Implementation(__SprintRelease_FunctionParams* __Params)
	{
		SprintRelease(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_StandPress_Implementation(__StandPress_FunctionParams* __Params)
	{
		StandPress(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_SwingPress_Implementation(__SwingPress_FunctionParams* __Params)
	{
		SwingPress(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_SwingRelease_Implementation(__SwingRelease_FunctionParams* __Params)
	{
		SwingRelease(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_CustomSetWalkOrRun_Implementation(__CustomSetWalkOrRun_FunctionParams* __Params)
	{
		CustomSetWalkOrRun(__Params->entityId, __Params->isWalk);
	}

	protected unsafe static void __CPPCALL_EnterAimStatus_Implementation(__EnterAimStatus_FunctionParams* __Params)
	{
		EAimViewState aimViewState = (EAimViewState)__Params->aimViewState;
		EnterAimStatus(__Params->entityId, aimViewState);
	}

	protected unsafe static void __CPPCALL_ExitAimStatus_Implementation(__ExitAimStatus_FunctionParams* __Params)
	{
		ExitAimStatus(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_EnableEntity_Implementation(__EnableEntity_FunctionParams* __Params)
	{
		EnableEntity(__Params->entityId, __Params->isEnable);
	}

	protected unsafe static void __CPPCALL_UpdateAnimInfoHit_Implementation(__UpdateAnimInfoHit_FunctionParams* __Params)
	{
		BP_ABPLogicParams_C orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<BP_ABPLogicParams_C>(__Params->animLogicParams);
		UpdateAnimInfoHit(__Params->entityId, orCreateUObjectByNativePointer);
	}

	protected unsafe static void __CPPCALL_UpdateAnimInfoFk_Implementation(__UpdateAnimInfoFk_FunctionParams* __Params)
	{
		BP_ABPLogicParams_C orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<BP_ABPLogicParams_C>(__Params->animLogicParams);
		UpdateAnimInfoFk(__Params->entityId, orCreateUObjectByNativePointer);
	}

	protected unsafe static void __CPPCALL_UpdateAnimInfoUnifiedState_Implementation(__UpdateAnimInfoUnifiedState_FunctionParams* __Params)
	{
		BP_ABPLogicParams_C orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<BP_ABPLogicParams_C>(__Params->animLogicParams);
		UpdateAnimInfoUnifiedState(__Params->entityId, orCreateUObjectByNativePointer);
	}

	protected unsafe static void __CPPCALL_UpdateAnimInfoUnifiedStateRoleNpc_Implementation(__UpdateAnimInfoUnifiedStateRoleNpc_FunctionParams* __Params)
	{
		BP_ABPLogicParams_C orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<BP_ABPLogicParams_C>(__Params->animLogicParams);
		UpdateAnimInfoUnifiedStateRoleNpc(__Params->entityId, orCreateUObjectByNativePointer);
	}

	protected unsafe static void __CPPCALL_GetIsCharRotateWithCameraWhenManipulate_Implementation(__GetIsCharRotateWithCameraWhenManipulate_FunctionParams* __Params)
	{
		__Params->__Result = GetIsCharRotateWithCameraWhenManipulate(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_GetIsUseCatapultUpAnim_Implementation(__GetIsUseCatapultUpAnim_FunctionParams* __Params)
	{
		__Params->__Result = GetIsUseCatapultUpAnim(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_GetNextMultiSkillId_Implementation(__GetNextMultiSkillId_FunctionParams* __Params)
	{
		__Params->__Result = GetNextMultiSkillId(__Params->entityId, __Params->skillId);
	}

	protected unsafe static void __CPPCALL_GetNextMultiSkillIdNew_Implementation(__GetNextMultiSkillIdNew_FunctionParams* __Params)
	{
		__Params->__Result = GetNextMultiSkillIdNew(__Params->entityId, __Params->skillId);
	}

	protected unsafe static void __CPPCALL_GetManipulateInteractTargetCanInteract_Implementation(__GetManipulateInteractTargetCanInteract_FunctionParams* __Params)
	{
		__Params->__Result = GetManipulateInteractTargetCanInteract(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_GetHookInteractTargetCanInteract_Implementation(__GetHookInteractTargetCanInteract_FunctionParams* __Params)
	{
		__Params->__Result = GetHookInteractTargetCanInteract(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_GetHookInteractTargetIsIgnorePlayerCollision_Implementation(__GetHookInteractTargetIsIgnorePlayerCollision_FunctionParams* __Params)
	{
		__Params->__Result = GetHookInteractTargetIsIgnorePlayerCollision(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_StartManipulateInteract_Implementation(__StartManipulateInteract_FunctionParams* __Params)
	{
		__Params->__Result = StartManipulateInteract(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_EndManipulateInteract_Implementation(__EndManipulateInteract_FunctionParams* __Params)
	{
		EndManipulateInteract(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_StartStatueInteract_Implementation(__StartStatueInteract_FunctionParams* __Params)
	{
		__Params->__Result = StartStatueInteract(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_EndStatueInteract_Implementation(__EndStatueInteract_FunctionParams* __Params)
	{
		EndStatueInteract(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_StartCustomInteract_Implementation(__StartCustomInteract_FunctionParams* __Params)
	{
		__Params->__Result = StartCustomInteract(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_EndCustomInteract_Implementation(__EndCustomInteract_FunctionParams* __Params)
	{
		EndCustomInteract(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_TriggerMonsterSummonInteract_Implementation(__TriggerMonsterSummonInteract_FunctionParams* __Params)
	{
		TriggerMonsterSummonInteract(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_QuantumDiffusionInteract_Implementation(__QuantumDiffusionInteract_FunctionParams* __Params)
	{
		QuantumDiffusionInteract(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_GetShootSwordManipulateInteractActors_Implementation(__GetShootSwordManipulateInteractActors_FunctionParams* __Params)
	{
		TArray<AActor> shootSwordManipulateInteractActors = GetShootSwordManipulateInteractActors(__Params->entityId);
		if (shootSwordManipulateInteractActors != null)
		{
			((UnrealProxyObject)shootSwordManipulateInteractActors).CopyTo((nint)(&__Params->__Result));
		}
	}

	protected unsafe static void __CPPCALL_GetManipulateInteractLocation_Implementation(__GetManipulateInteractLocation_FunctionParams* __Params)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Unsafe.Write(&__Params->__Result, GetManipulateInteractLocation(__Params->entityId));
	}

	protected unsafe static void __CPPCALL_EnvironmentInfoDetect_Implementation(__EnvironmentInfoDetect_FunctionParams* __Params)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		EnvironmentInfoDetect(__Params->entityId, __Params->location);
	}

	protected unsafe static void __CPPCALL_LockOnSpecifyTarget_Implementation(__LockOnSpecifyTarget_FunctionParams* __Params)
	{
		LockOnSpecifyTarget(__Params->entityId, __Params->targetEntityId);
	}

	protected unsafe static void __CPPCALL_IsSkillInCd_Implementation(__IsSkillInCd_FunctionParams* __Params)
	{
		__Params->__Result = IsSkillInCd(__Params->entityId, __Params->skillId);
	}

	protected unsafe static void __CPPCALL_SendHookSkillUseLogData_Implementation(__SendHookSkillUseLogData_FunctionParams* __Params)
	{
		SendHookSkillUseLogData(__Params->entityId, __Params->hasTarget);
	}

	protected unsafe static void __CPPCALL_SendManipulateSkillUseLogData_Implementation(__SendManipulateSkillUseLogData_FunctionParams* __Params)
	{
		SendManipulateSkillUseLogData(__Params->entityId, __Params->hasTarget);
	}

	protected unsafe static void __CPPCALL_SendScanSkillUseLogData_Implementation(__SendScanSkillUseLogData_FunctionParams* __Params)
	{
		SendScanSkillUseLogData(__Params->entityId, __Params->hasTarget);
	}

	protected unsafe static void __CPPCALL_DynamicAttachEntityToActor_Implementation(__DynamicAttachEntityToActor_FunctionParams* __Params)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		DynamicAttachEntityToActor(__Params->entityId, __Params->targetEntityId, __Params->socketName);
	}

	protected unsafe static void __CPPCALL_SetEntityEnable_Implementation(__SetEntityEnable_FunctionParams* __Params)
	{
		UObject orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UObject>(__Params->callObject);
		string reason = FString.ToString((void*)(&__Params->reason));
		SetEntityEnable(__Params->entityId, __Params->enable, orCreateUObjectByNativePointer, reason);
	}

	protected unsafe static void __CPPCALL_SetActorVisible_Implementation(__SetActorVisible_FunctionParams* __Params)
	{
		string reason = FString.ToString((void*)(&__Params->reason));
		SetActorVisible(__Params->entityId, __Params->visible, __Params->collision, __Params->movable, reason, __Params->sync);
	}

	protected unsafe static void __CPPCALL_SetSkillTargetDirection_Implementation(__SetSkillTargetDirection_FunctionParams* __Params)
	{
		ESkillTargetDirection direction = (ESkillTargetDirection)__Params->direction;
		SetSkillTargetDirection(__Params->entityId, direction);
	}

	protected unsafe static void __CPPCALL_ChangeAiControllerDebugDraw_Implementation(__ChangeAiControllerDebugDraw_FunctionParams* __Params)
	{
		ChangeAiControllerDebugDraw(__Params->entityId, __Params->debug);
	}

	protected unsafe static void __CPPCALL_GetBeHitAnimType_Implementation(__GetBeHitAnimType_FunctionParams* __Params)
	{
		__Params->__Result = (byte)GetBeHitAnimType(__Params->typeId);
	}

	protected unsafe static void __CPPCALL_StartInhalation_Implementation(__StartInhalation_FunctionParams* __Params)
	{
		TArray<FGameplayTag> tag = new TArray<FGameplayTag>((nint)(&__Params->tag), true, true);
		StartInhalation(__Params->entityId, __Params->strength, __Params->distance, __Params->isPowerfulMode, __Params->checkAngle, ref tag);
		if (tag != null)
		{
			((UnrealProxyObject)tag).CopyTo((nint)(&__Params->tag));
		}
	}

	protected unsafe static void __CPPCALL_StopInhalation_Implementation(__StopInhalation_FunctionParams* __Params)
	{
		StopInhalation(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_TryGetDebugMovementComp_Implementation(__TryGetDebugMovementComp_FunctionParams* __Params)
	{
		string pbDataId = FString.ToString((void*)(&__Params->pbDataId));
		nint* num = &__Params->__Result;
		UKuroDebugMovementComponent? val = TryGetDebugMovementComp(pbDataId);
		*num = ((val != null) ? ((UnrealObject)val).NativePtr : 0);
	}

	protected unsafe static void __CPPCALL_TryPlayLinkAnim_Implementation(__TryPlayLinkAnim_FunctionParams* __Params)
	{
		TryPlayLinkAnim();
	}

	protected unsafe static void __CPPCALL_TraceGround_Implementation(__TraceGround_FunctionParams* __Params)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Unsafe.Write(&__Params->__Result, TraceGround(__Params->entityId, __Params->start, __Params->end, __Params->draw));
	}

	protected unsafe static void __CPPCALL_ChangePhantomTeam_Implementation(__ChangePhantomTeam_FunctionParams* __Params)
	{
		TArray<FGameplayTag> skillTriggerTags = new TArray<FGameplayTag>((nint)(&__Params->skillTriggerTags), true, true);
		ChangePhantomTeam(__Params->phantomFormationId, ref skillTriggerTags);
		if (skillTriggerTags != null)
		{
			((UnrealProxyObject)skillTriggerTags).CopyTo((nint)(&__Params->skillTriggerTags));
		}
	}

	protected unsafe static void __CPPCALL_RevertPhantomTeam_Implementation(__RevertPhantomTeam_FunctionParams* __Params)
	{
		RevertPhantomTeam();
	}

	protected unsafe static void __CPPCALL_GetFormationAttribute_Implementation(__GetFormationAttribute_FunctionParams* __Params)
	{
		__Params->__Result = GetFormationAttribute(__Params->type);
	}

	protected unsafe static void __CPPCALL_GetEntityDeltaMillisecond_Implementation(__GetEntityDeltaMillisecond_FunctionParams* __Params)
	{
		__Params->__Result = GetEntityDeltaMillisecond(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_SyncTwoEntityLocationAndRotation_Implementation(__SyncTwoEntityLocationAndRotation_FunctionParams* __Params)
	{
		SyncTwoEntityLocationAndRotation(__Params->fromEntityId, __Params->toEntityId);
	}

	protected unsafe static void __CPPCALL_GetFishingBoat_Implementation(__GetFishingBoat_FunctionParams* __Params)
	{
		nint* num = &__Params->__Result;
		AActor? fishingBoat = GetFishingBoat();
		*num = ((fishingBoat != null) ? ((UnrealObject)fishingBoat).NativePtr : 0);
	}

	protected unsafe static void __CPPCALL_FishingBoatSprint_Implementation(__FishingBoatSprint_FunctionParams* __Params)
	{
		FishingBoatSprint(__Params->entityId, __Params->maxSpeedRatio, __Params->exceedLimitDuration, __Params->duration);
	}

	protected unsafe static void __CPPCALL_FishingBoatSkill_Implementation(__FishingBoatSkill_FunctionParams* __Params)
	{
		FishingBoatSkill((EFishingSkillType)__Params->type);
	}

	protected unsafe static void __CPPCALL_GetCharacterMorphType_Implementation(__GetCharacterMorphType_FunctionParams* __Params)
	{
		__Params->__Result = (byte)GetCharacterMorphType(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_SetCharacterMorphType_Implementation(__SetCharacterMorphType_FunctionParams* __Params)
	{
		EMorphType morphType = (EMorphType)__Params->morphType;
		SetCharacterMorphType(__Params->entityId, morphType);
	}

	protected unsafe static void __CPPCALL_SetSpecialEnergyAttrValue_Implementation(__SetSpecialEnergyAttrValue_FunctionParams* __Params)
	{
		SetSpecialEnergyAttrValue(__Params->entityId, __Params->attrId, __Params->value);
	}

	protected unsafe static void __CPPCALL_GetFuLuoLuoSpecialEnergyType_Implementation(__GetFuLuoLuoSpecialEnergyType_FunctionParams* __Params)
	{
		__Params->__Result = GetFuLuoLuoSpecialEnergyType(__Params->entityId, __Params->index);
	}

	protected unsafe static void __CPPCALL_StartBattleQte_Implementation(__StartBattleQte_FunctionParams* __Params)
	{
		StartBattleQte(__Params->entityId, __Params->skillId, __Params->battleQteId);
	}

	protected unsafe static void __CPPCALL_StopGroup1Skill_Implementation(__StopGroup1Skill_FunctionParams* __Params)
	{
		string reason = FString.ToString((void*)(&__Params->reason));
		StopGroup1Skill(__Params->entityId, reason);
	}

	protected unsafe static void __CPPCALL_GetCharactersLocationNearBy_Implementation(__GetCharactersLocationNearBy_FunctionParams* __Params)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		UScriptStructStackOnlyPtr val = SCharacterLocationsAndRadius.StaticStruct();
		byte* num = &__Params->__Result;
		SCharacterLocationsAndRadius charactersLocationNearBy = GetCharactersLocationNearBy(__Params->center, __Params->distance, __Params->maxCount);
		UnrealReflectionUtils.CopyNativeStruct(val, (nint)num, (charactersLocationNearBy != null) ? ((UnrealObject)charactersLocationNearBy).NativePtr : 0, 1, false);
	}

	protected unsafe static void __CPPCALL_GetCurrentPlayer_Implementation(__GetCurrentPlayer_FunctionParams* __Params)
	{
		nint* num = &__Params->__Result;
		TsBaseCharacter currentPlayer = GetCurrentPlayer();
		*num = ((currentPlayer != null) ? ((UnrealObject)currentPlayer).NativePtr : 0);
	}

	protected unsafe static void __CPPCALL_IsEnemy_Implementation(__IsEnemy_FunctionParams* __Params)
	{
		TsBaseCharacter orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<TsBaseCharacter>(__Params->owner);
		TsBaseCharacter orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<TsBaseCharacter>(__Params->other);
		__Params->__Result = IsEnemy(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}

	protected unsafe static void __CPPCALL_SetWalkOffLedge_Implementation(__SetWalkOffLedge_FunctionParams* __Params)
	{
		SetWalkOffLedge(__Params->entityId, __Params->walkOff);
	}

	protected unsafe static void __CPPCALL_SetPerchWalkOffLedgeRecord_Implementation(__SetPerchWalkOffLedgeRecord_FunctionParams* __Params)
	{
		SetPerchWalkOffLedgeRecord(__Params->entityId, __Params->walkOff);
	}

	protected unsafe static void __CPPCALL_StartFlyingFeather_Implementation(__StartFlyingFeather_FunctionParams* __Params)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		StartFlyingFeather(BuiltinUtils.GetOrCreateUObjectByNativePointer<TsBaseCharacter>(__Params->owner), config: BuiltinUtils.GetOrCreateUObjectByNativePointer<BP_FlyingFeatherConfig_C>(__Params->config), initLocation: __Params->initLocation);
	}

	protected unsafe static void __CPPCALL_GetFlyingFeatherTargetId_Implementation(__GetFlyingFeatherTargetId_FunctionParams* __Params)
	{
		TsBaseCharacter orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<TsBaseCharacter>(__Params->owner);
		FString.CopyFrom((void*)(&__Params->__Result), GetFlyingFeatherTargetId(orCreateUObjectByNativePointer));
	}

	protected unsafe static void __CPPCALL_AddFlyingFeatherTargetTag_Implementation(__AddFlyingFeatherTargetTag_FunctionParams* __Params)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		string entityId = FString.ToString((void*)(&__Params->entityId));
		nint* num = &__Params->__Result;
		AActor? val = AddFlyingFeatherTargetTag(__Params->tag, entityId);
		*num = ((val != null) ? ((UnrealObject)val).NativePtr : 0);
	}

	protected unsafe static void __CPPCALL_UpdateFlyingFeather_Implementation(__UpdateFlyingFeather_FunctionParams* __Params)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		TsBaseCharacter orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<TsBaseCharacter>(__Params->owner);
		string target = FString.ToString((void*)(&__Params->target));
		Unsafe.Write(&__Params->__Result, UpdateFlyingFeather(orCreateUObjectByNativePointer, target));
	}

	protected unsafe static void __CPPCALL_EmitGlobalClientEvent_Implementation(__EmitGlobalClientEvent_FunctionParams* __Params)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		EmitGlobalClientEvent(__Params->eventNameTag);
	}

	protected unsafe static void __CPPCALL_GetDriverEntityId_Implementation(__GetDriverEntityId_FunctionParams* __Params)
	{
		__Params->__Result = GetDriverEntityId(__Params->vehicleEntityId);
	}

	protected unsafe static void __CPPCALL_StartCableWayMove_Implementation(__StartCableWayMove_FunctionParams* __Params)
	{
		UKuroBooleanEventBinder orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UKuroBooleanEventBinder>(__Params->eventBinder);
		StartCableWayMove(__Params->id, orCreateUObjectByNativePointer);
	}

	protected unsafe static void __CPPCALL_StopCableWayMove_Implementation(__StopCableWayMove_FunctionParams* __Params)
	{
		StopCableWayMove(__Params->id);
	}

	protected unsafe static void __CPPCALL_GetBuffInstigatorId_Implementation(__GetBuffInstigatorId_FunctionParams* __Params)
	{
		__Params->__Result = GetBuffInstigatorId(__Params->entityId, __Params->buffId, __Params->getInstigatorSummoner);
	}

	protected unsafe static void __CPPCALL_SetSubMeshOrder_Implementation(__SetSubMeshOrder_FunctionParams* __Params)
	{
		string meshName = FString.ToString((void*)(&__Params->meshName));
		PD_CharacterControllerData_C orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<PD_CharacterControllerData_C>(__Params->charControllerData);
		TSoftObjectPtr<UEffectModelBase> effectDataAssetRef = new TSoftObjectPtr<UEffectModelBase>((nint)(&__Params->effectDataAssetRef), true, true);
		SetSubMeshOrder(__Params->entityId, meshName, __Params->visible, orCreateUObjectByNativePointer, effectDataAssetRef, __Params->delayTime);
	}

	protected unsafe static void __CPPCALL_GetPilotThrowSpeed_Implementation(__GetPilotThrowSpeed_FunctionParams* __Params)
	{
		__Params->__Result = GetPilotThrowSpeed();
	}

	protected unsafe static void __CPPCALL_GetPilotThrowDirection_Implementation(__GetPilotThrowDirection_FunctionParams* __Params)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		Unsafe.Write(&__Params->__Result, GetPilotThrowDirection());
	}

	protected unsafe static void __CPPCALL_GetPilotThrowGravity_Implementation(__GetPilotThrowGravity_FunctionParams* __Params)
	{
		__Params->__Result = GetPilotThrowGravity();
	}

	protected unsafe static void __CPPCALL_GetPilotThrowNeedMotorRide_Implementation(__GetPilotThrowNeedMotorRide_FunctionParams* __Params)
	{
		__Params->__Result = GetPilotThrowNeedMotorRide();
	}

	protected unsafe static void __CPPCALL_GetPilotThrowIsDisableInterrupt_Implementation(__GetPilotThrowIsDisableInterrupt_FunctionParams* __Params)
	{
		__Params->__Result = GetPilotThrowIsDisableInterrupt();
	}

	protected unsafe static void __CPPCALL_OpenPilotThrowGameplayCamera_Implementation(__OpenPilotThrowGameplayCamera_FunctionParams* __Params)
	{
		OpenPilotThrowGameplayCamera(__Params->targetEntityId);
	}

	protected unsafe static void __CPPCALL_GetCurrentTargetPilotSkeletalMeshComponent_Implementation(__GetCurrentTargetPilotSkeletalMeshComponent_FunctionParams* __Params)
	{
		nint* num = &__Params->__Result;
		USkeletalMeshComponent? currentTargetPilotSkeletalMeshComponent = GetCurrentTargetPilotSkeletalMeshComponent(__Params->entityId);
		*num = ((currentTargetPilotSkeletalMeshComponent != null) ? ((UnrealObject)currentTargetPilotSkeletalMeshComponent).NativePtr : 0);
	}

	protected unsafe static void __CPPCALL_GetPilotCurrentInRangePoint_Implementation(__GetPilotCurrentInRangePoint_FunctionParams* __Params)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		Unsafe.Write(&__Params->__Result, GetPilotCurrentInRangePoint());
	}

	protected unsafe static void __CPPCALL_GetVehicleCatapultUnitRisingTime_Implementation(__GetVehicleCatapultUnitRisingTime_FunctionParams* __Params)
	{
		__Params->__Result = GetVehicleCatapultUnitRisingTime(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_GuessJokerNpcTurnToIdlePerform_Implementation(__GuessJokerNpcTurnToIdlePerform_FunctionParams* __Params)
	{
		GuessJokerNpcTurnToIdlePerform();
	}

	protected unsafe static void __CPPCALL_LevelFlowDeadlySkeletonMeshCastToCharacter_Implementation(__LevelFlowDeadlySkeletonMeshCastToCharacter_FunctionParams* __Params)
	{
		LevelFlowDeadlySkeletonMeshCastToCharacter();
	}

	protected unsafe static void __CPPCALL_LevelFlowAddBuff_Implementation(__LevelFlowAddBuff_FunctionParams* __Params)
	{
		LevelFlowAddBuff(__Params->entityId, __Params->buffId);
	}

	protected unsafe static void __CPPCALL_LevelFlowRemoveBuff_Implementation(__LevelFlowRemoveBuff_FunctionParams* __Params)
	{
		LevelFlowRemoveBuff(__Params->entityId, __Params->buffId);
	}

	protected unsafe static void __CPPCALL_LevelFlowCameraShake_Implementation(__LevelFlowCameraShake_FunctionParams* __Params)
	{
		LevelFlowCameraShake(FString.ToString((void*)(&__Params->cameraShakeBp)));
	}

	protected unsafe static void __CPPCALL_LevelFlowPlayLevelSequence_Implementation(__LevelFlowPlayLevelSequence_FunctionParams* __Params)
	{
		string path = FString.ToString((void*)(&__Params->path));
		string mark = FString.ToString((void*)(&__Params->mark));
		LevelFlowPlayLevelSequence(path, mark);
	}

	protected unsafe static void __CPPCALL_BeginCodeAbility_Implementation(__BeginCodeAbility_FunctionParams* __Params)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected Obj, but got Unknown
		string abilityName = FString.ToString((void*)(&__Params->abilityName));
		FKuroCodeFunctionPayload payload = new FKuroCodeFunctionPayload((nint)(&__Params->payload), true, true);
		__Params->__Result = BeginCodeAbility(__Params->entityId, abilityName, payload, __Params->sourceSkillId);
	}

	protected unsafe static void __CPPCALL_EndCodeAbility_Implementation(__EndCodeAbility_FunctionParams* __Params)
	{
		string abilityName = FString.ToString((void*)(&__Params->abilityName));
		EndCodeAbility(__Params->entityId, abilityName);
	}

	protected unsafe static void __CPPCALL_CallSpecialSkillCodeFunction_Implementation(__CallSpecialSkillCodeFunction_FunctionParams* __Params)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected Obj, but got Unknown
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		string functionName = FString.ToString((void*)(&__Params->functionName));
		FKuroCodeFunctionPayload payload = new FKuroCodeFunctionPayload((nint)(&__Params->payload), true, true);
		UScriptStructStackOnlyPtr val = FKuroCodeFunctionResult.StaticStruct();
		byte* num = &__Params->__Result;
		FKuroCodeFunctionResult val2 = CallSpecialSkillCodeFunction(__Params->entityId, functionName, payload);
		UnrealReflectionUtils.CopyNativeStruct(val, (nint)num, (val2 != null) ? ((UnrealObject)val2).NativePtr : 0, 1, false);
	}

	protected unsafe static void __CPPCALL_XigelikaAddBean_Implementation(__XigelikaAddBean_FunctionParams* __Params)
	{
		string bean = FString.ToString((void*)(&__Params->bean));
		__Params->__Result = XigelikaAddBean(__Params->entityId, bean);
	}

	protected unsafe static void __CPPCALL_XigelikaGetBeanResultant_Implementation(__XigelikaGetBeanResultant_FunctionParams* __Params)
	{
		__Params->__Result = XigelikaGetBeanResultant(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_XigelikaConsumeBean_Implementation(__XigelikaConsumeBean_FunctionParams* __Params)
	{
		XigelikaConsumeBean(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_XigelikaResetBean_Implementation(__XigelikaResetBean_FunctionParams* __Params)
	{
		XigelikaResetBean(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_OpenQuickHack_Implementation(__OpenQuickHack_FunctionParams* __Params)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		OpenQuickHack(__Params->deviceId, __Params->ownerEntityId, __Params->closeWhenInteractFinish, __Params->interactFinishGameplayEventTag);
	}

	protected unsafe static void __CPPCALL_CloseQuickHack_Implementation(__CloseQuickHack_FunctionParams* __Params)
	{
		CloseQuickHack();
	}

	protected unsafe static void __CPPCALL_FunctionOpen_Implementation(__FunctionOpen_FunctionParams* __Params)
	{
		__Params->__Result = FunctionOpen(__Params->functionType);
	}

	protected unsafe static void __CPPCALL_CreateTempActor_Implementation(__CreateTempActor_FunctionParams* __Params)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		__Params->__Result = CreateTempActor(__Params->playerId, __Params->actorClass, __Params->transform);
	}

	protected unsafe static void __CPPCALL_DestroyTempActor_Implementation(__DestroyTempActor_FunctionParams* __Params)
	{
		__Params->__Result = DestroyTempActor(__Params->playerId);
	}

	protected unsafe static void __CPPCALL_RegisterMontageRemoveWaitTask_Implementation(__RegisterMontageRemoveWaitTask_FunctionParams* __Params)
	{
		string montagePath = FString.ToString((void*)(&__Params->montagePath));
		__Params->__Result = RegisterMontageRemoveWaitTask(__Params->entityId, montagePath);
	}

	protected unsafe static void __CPPCALL_UnRegisterMontageRemoveWaitTask_Implementation(__UnRegisterMontageRemoveWaitTask_FunctionParams* __Params)
	{
		__Params->__Result = UnRegisterMontageRemoveWaitTask(__Params->entityId, __Params->taskToken);
	}

	protected unsafe static void __CPPCALL_ChangeEntityPerformanceState_Implementation(__ChangeEntityPerformanceState_FunctionParams* __Params)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__Params->__Result = ChangeEntityPerformanceState(__Params->entityId, __Params->tag);
	}

	protected unsafe static void __CPPCALL_EnableQuadrupedControl_Implementation(__EnableQuadrupedControl_FunctionParams* __Params)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected Obj, but got Unknown
		FQuadrupedControlConfig config = new FQuadrupedControlConfig((nint)(&__Params->config), true, true);
		__Params->__Result = EnableQuadrupedControl(__Params->entityId, config);
	}

	protected unsafe static void __CPPCALL_DisableQuadrupedControl_Implementation(__DisableQuadrupedControl_FunctionParams* __Params)
	{
		DisableQuadrupedControl(__Params->entityId);
	}
}
