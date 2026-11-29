using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.Input.Blueprints;
using AkiClient.Game.Aki.Character.Input.Enum;
using AkiClient.Game.Aki.Character.Input.Structures;
using AkiClient.Game.Aki.Core.Fight;
using CSharpScript.Game.Input;
using UnrealEngine;

public class ExtraInputLayer : InputLayer
{
	[StaticVariableRuleIgnore]
	private static readonly Stat HandlePressStat = Stat.Create("ExtraInputLayer.HandlePress", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat HandleReleaseStat = Stat.Create("ExtraInputLayer.HandleRelease", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat OverrideQueryStat = Stat.Create("ExtraInputLayer.OverrideQueryStat", "", "");

	private BP_InputBase_C? BpInputComp;

	private BP_InputBase_C? DefaultBpInputComp;

	private bool IsUsingDefaultBpInput = true;

	private Dictionary<EInputFuncType, Dictionary<EInputState, Dictionary<CSharpScript.Game.Input.EInputAction, bool>>>? HasOverrideCache;

	private int LoadHandle = -1;

	private bool LoadFinished;

	public static string? GetBpInputClassPath(EntityHandle entityHandle)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		RolePreloadComponent component = ((Entity)entityHandle.Entity).GetComponent<RolePreloadComponent>();
		IReadOnlyList<ECharacterLoadType> readOnlyList = component?.GetCharacterLoadTypeList();
		TMap<TEnumAsByte<ECharacterLoadType>, FSoftClassPath> val = component?.GetFightInfo()?.BpInputMap;
		if (readOnlyList != null && val != null)
		{
			FSoftClassPath val2 = default;
			foreach (ECharacterLoadType item in readOnlyList)
			{
				if (val.TryGetValue(TEnumAsByte<ECharacterLoadType>.op_Implicit(item), ref val2))
				{
					string text = ((object)((FSoftObjectPath)val2).AssetPathName/*cast due to constrained. prefix*/).ToString();
					if (!string.IsNullOrEmpty(text) && text != "None")
					{
						return text;
					}
				}
			}
		}
		return null;
	}

	public void Init(EntityHandle entityHandle, string? classPath)
	{
		WorldEntity entity = entityHandle.Entity;
		LoadFinished = false;
		LoadHandle = -1;
		if (string.IsNullOrEmpty(classPath))
		{
			return;
		}
		CharacterActorComponent component = ((Entity)entity).GetComponent<CharacterActorComponent>();
		TsBaseCharacter role = component.Actor;
		LoadHandle = ResourceSystem.Instance.LoadAsync<UClass>(classPath, (Action<UClass, string>)((UClass? inputComponentClass, string _) =>
		{
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			LoadFinished = true;
			TsBaseCharacter tsBaseCharacter = role;
			if (tsBaseCharacter == null || !((UnrealObject)tsBaseCharacter).IsValid())
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("EntityId", ((ObjectBase)entity).Id);
				buffer[1] = ("classPath", classPath);
				instance.Info((ELogModule)31, (ELogAuthor)68, "[ExtraInputLayer]BpInput异步加载完成时Actor已失效, 丢弃本次挂载", (ReadOnlySpan<(string, object)>)buffer);
			}
			else
			{
				DefaultBpInputComp = ((AActor)role).AddComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(inputComponentClass), false, ref MathUtils.Instance.DefaultTransform, false, default(FName)) as BP_InputBase_C;
				if (DefaultBpInputComp != null)
				{
					DefaultBpInputComp.OwnerActor = (ABaseCharacter?)(object)role;
					((UActorComponent)DefaultBpInputComp).SetActive(false, false);
					if (IsUsingDefaultBpInput)
					{
						SetCurrentBpInputComp(DefaultBpInputComp);
					}
				}
			}
		}), 100, "js_undefined");
	}

	public override void Clear()
	{
		if (!LoadFinished && LoadHandle != -1)
		{
			ResourceSystem.Instance.CancelAsyncLoad(LoadHandle);
		}
		LoadHandle = -1;
		BP_InputBase_C? bpInputComp = BpInputComp;
		if (bpInputComp != null)
		{
			((UActorComponent)bpInputComp).SetActive(false, false);
		}
		BP_InputBase_C? defaultBpInputComp = DefaultBpInputComp;
		if (defaultBpInputComp != null && ((UnrealObject)defaultBpInputComp).IsValid())
		{
			AActor owner = ((UActorComponent)DefaultBpInputComp).GetOwner();
			if (owner != null)
			{
				owner.K2_DestroyComponent((UActorComponent)(object)DefaultBpInputComp);
			}
		}
		DefaultBpInputComp = null;
		BpInputComp = null;
		IsUsingDefaultBpInput = true;
		HasOverrideCache?.Clear();
	}

	public override EInputLayer GetLayerType()
	{
		return EInputLayer.Extra;
	}

	public override SInputCommand? HandlePress(CSharpScript.Game.Input.EInputAction action, float time)
	{
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		if (BpInputComp == null)
		{
			return null;
		}
		SInputCommand sInputCommand = null;
		switch (action)
		{
		case 1:
			sInputCommand = BpInputComp.跳跃按下(time);
			break;
		case 2:
			sInputCommand = BpInputComp.攀爬按下(time);
			break;
		case 3:
			sInputCommand = BpInputComp.走跑切换按下(time);
			break;
		case 4:
			sInputCommand = BpInputComp.攻击按下(time);
			break;
		case 5:
			sInputCommand = BpInputComp.闪避按下(time);
			break;
		case 6:
			sInputCommand = BpInputComp.技能1按下(time);
			break;
		case 7:
			sInputCommand = BpInputComp.幻象1按下(time);
			break;
		case 8:
			sInputCommand = BpInputComp.大招按下(time);
			break;
		case 9:
			sInputCommand = BpInputComp.幻象2按下(time);
			break;
		case 10:
			sInputCommand = BpInputComp.切换角色1按下(time);
			break;
		case 11:
			sInputCommand = BpInputComp.切换角色2按下(time);
			break;
		case 12:
			sInputCommand = BpInputComp.切换角色3按下(time);
			break;
		case 14:
			sInputCommand = BpInputComp.瞄准按下(time);
			break;
		case 15:
			sInputCommand = BpInputComp.通用交互按下(time);
			break;
		}
		if (((UnrealScriptStructProxy)(object)sInputCommand == (UnrealScriptStructProxy)null || sInputCommand.CommandType == TEnumAsByte<ECommandType>.op_Implicit(ECommandType.None)) && IsBpInputCompSwallowCommand(action, EInputState.Press, EInputFuncType.HandleAction))
		{
			return InputLayer.GetSwallowCommand();
		}
		return sInputCommand;
	}

	public override SInputCommand? HandleRelease(CSharpScript.Game.Input.EInputAction action, float time)
	{
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		if (BpInputComp == null)
		{
			return null;
		}
		SInputCommand sInputCommand = null;
		switch (action)
		{
		case 1:
			sInputCommand = BpInputComp.跳跃抬起(time);
			break;
		case 2:
			sInputCommand = BpInputComp.攀爬抬起(time);
			break;
		case 3:
			sInputCommand = BpInputComp.走跑切换抬起(time);
			break;
		case 4:
			sInputCommand = BpInputComp.攻击抬起(time);
			break;
		case 5:
			sInputCommand = BpInputComp.闪避抬起(time);
			break;
		case 6:
			sInputCommand = BpInputComp.技能1抬起(time);
			break;
		case 7:
			sInputCommand = BpInputComp.幻象1抬起(time);
			break;
		case 8:
			sInputCommand = BpInputComp.大招抬起(time);
			break;
		case 9:
			sInputCommand = BpInputComp.幻象2抬起(time);
			break;
		case 10:
			sInputCommand = BpInputComp.切换角色1抬起(time);
			break;
		case 11:
			sInputCommand = BpInputComp.切换角色2抬起(time);
			break;
		case 12:
			sInputCommand = BpInputComp.切换角色3抬起(time);
			break;
		case 14:
			sInputCommand = BpInputComp.瞄准抬起(time);
			break;
		}
		if (((UnrealScriptStructProxy)(object)sInputCommand == (UnrealScriptStructProxy)null || sInputCommand.CommandType == TEnumAsByte<ECommandType>.op_Implicit(ECommandType.None)) && IsBpInputCompSwallowCommand(action, EInputState.Release, EInputFuncType.HandleAction))
		{
			return InputLayer.GetSwallowCommand();
		}
		return sInputCommand;
	}

	public override SInputCommand? HandleHold(CSharpScript.Game.Input.EInputAction action, float time)
	{
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		if (BpInputComp == null)
		{
			return null;
		}
		SInputCommand sInputCommand = null;
		switch (action)
		{
		case 1:
			sInputCommand = BpInputComp.跳跃长按(time);
			break;
		case 2:
			sInputCommand = BpInputComp.攀爬长按(time);
			break;
		case 3:
			sInputCommand = BpInputComp.走跑切换长按(time);
			break;
		case 4:
			sInputCommand = BpInputComp.攻击长按(time);
			break;
		case 5:
			sInputCommand = BpInputComp.闪避长按(time);
			break;
		case 6:
			sInputCommand = BpInputComp.技能1长按(time);
			break;
		case 7:
			sInputCommand = BpInputComp.幻象1长按(time);
			break;
		case 8:
			sInputCommand = BpInputComp.大招长按(time);
			break;
		case 9:
			sInputCommand = BpInputComp.幻象2长按(time);
			break;
		case 10:
			sInputCommand = BpInputComp.切换角色1长按(time);
			break;
		case 11:
			sInputCommand = BpInputComp.切换角色2长按(time);
			break;
		case 12:
			sInputCommand = BpInputComp.切换角色3长按(time);
			break;
		case 13:
			sInputCommand = BpInputComp.锁定目标长按(time);
			break;
		case 14:
			sInputCommand = BpInputComp.瞄准长按(time);
			break;
		}
		if (((UnrealScriptStructProxy)(object)sInputCommand == (UnrealScriptStructProxy)null || sInputCommand.CommandType == TEnumAsByte<ECommandType>.op_Implicit(ECommandType.None)) && IsBpInputCompSwallowCommand(action, EInputState.Hold, EInputFuncType.HandleAction))
		{
			return InputLayer.GetSwallowCommand();
		}
		return sInputCommand;
	}

	public override bool DispatchPressEvent(CSharpScript.Game.Input.EInputAction action, float time)
	{
		if (BpInputComp == null)
		{
			return false;
		}
		if (!IsBpInputCompSwallowCommand(action, EInputState.Press, EInputFuncType.DispatchEvent))
		{
			return false;
		}
		switch (action)
		{
		case 1:
			BpInputComp.跳跃按下事件(time);
			break;
		case 2:
			BpInputComp.攀爬按下事件(time);
			break;
		case 3:
			BpInputComp.走跑切换按下事件(time);
			break;
		case 4:
			BpInputComp.攻击按下事件(time);
			break;
		case 5:
			BpInputComp.闪避按下事件(time);
			break;
		case 6:
			BpInputComp.技能1按下事件(time);
			break;
		case 7:
			BpInputComp.幻象1按下事件(time);
			break;
		case 8:
			BpInputComp.大招按下事件(time);
			break;
		case 9:
			BpInputComp.幻象2按下事件(time);
			break;
		case 10:
			BpInputComp.切换角色1按下事件(time);
			break;
		case 11:
			BpInputComp.切换角色2按下事件(time);
			break;
		case 12:
			BpInputComp.切换角色3按下事件(time);
			break;
		case 13:
			BpInputComp.锁定目标按下事件(time);
			break;
		case 14:
			BpInputComp.瞄准按下事件(time);
			break;
		}
		return true;
	}

	public override bool DispatchReleaseEvent(CSharpScript.Game.Input.EInputAction action, float time)
	{
		if (BpInputComp == null)
		{
			return false;
		}
		if (!IsBpInputCompSwallowCommand(action, EInputState.Release, EInputFuncType.DispatchEvent))
		{
			return false;
		}
		switch (action)
		{
		case 1:
			BpInputComp.跳跃抬起事件(time);
			break;
		case 2:
			BpInputComp.攀爬抬起事件(time);
			break;
		case 3:
			BpInputComp.走跑切换抬起事件(time);
			break;
		case 4:
			BpInputComp.攻击抬起事件(time);
			break;
		case 5:
			BpInputComp.闪避抬起事件(time);
			break;
		case 6:
			BpInputComp.技能1抬起事件(time);
			break;
		case 7:
			BpInputComp.幻象1抬起事件(time);
			break;
		case 8:
			BpInputComp.大招抬起事件(time);
			break;
		case 9:
			BpInputComp.幻象2抬起事件(time);
			break;
		case 10:
			BpInputComp.切换角色1抬起事件(time);
			break;
		case 11:
			BpInputComp.切换角色2抬起事件(time);
			break;
		case 12:
			BpInputComp.切换角色3抬起事件(time);
			break;
		case 13:
			BpInputComp.锁定目标抬起事件(time);
			break;
		case 14:
			BpInputComp.瞄准抬起事件(time);
			break;
		}
		return true;
	}

	public void SetBpInputComp(BP_InputBase_C? bpInputComp)
	{
		IsUsingDefaultBpInput = false;
		SetCurrentBpInputComp(bpInputComp);
	}

	public void ResetBpInputComp()
	{
		IsUsingDefaultBpInput = true;
		SetCurrentBpInputComp(DefaultBpInputComp);
	}

	private void SetCurrentBpInputComp(BP_InputBase_C? bpInputComp)
	{
		if (BpInputComp == bpInputComp)
		{
			BP_InputBase_C? bpInputComp2 = BpInputComp;
			if (bpInputComp2 != null)
			{
				((UActorComponent)bpInputComp2).SetActive(true, false);
			}
			return;
		}
		BP_InputBase_C? bpInputComp3 = BpInputComp;
		if (bpInputComp3 != null)
		{
			((UActorComponent)bpInputComp3).SetActive(false, false);
		}
		BpInputComp = bpInputComp;
		BP_InputBase_C? bpInputComp4 = BpInputComp;
		if (bpInputComp4 != null)
		{
			((UActorComponent)bpInputComp4).SetActive(true, false);
		}
		HasOverrideCache?.Clear();
	}

	public override BP_InputBase_C? GetBpInputComp()
	{
		return BpInputComp;
	}

	public EInputCompSwallowMode GetBpInputCompSwallowMode()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		if (BpInputComp == null)
		{
			return EInputCompSwallowMode.None;
		}
		return TEnumAsByte<EInputCompSwallowMode>.op_Implicit(BpInputComp.输入蓝图覆盖模式);
	}

	public bool IsBpInputCompSwallowCommand(CSharpScript.Game.Input.EInputAction action, EInputState state, EInputFuncType funcType)
	{
		EInputCompSwallowMode bpInputCompSwallowMode = GetBpInputCompSwallowMode();
		if (bpInputCompSwallowMode == EInputCompSwallowMode.Override || funcType == EInputFuncType.DispatchEvent)
		{
			return IsSwallowByOverride(action, state, funcType);
		}
		if (bpInputCompSwallowMode == EInputCompSwallowMode.All)
		{
			return true;
		}
		return false;
	}

	private bool IsSwallowByOverride(CSharpScript.Game.Input.EInputAction action, EInputState state, EInputFuncType funcType)
	{
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		if (BpInputComp == null)
		{
			return false;
		}
		if (HasOverrideCache == null)
		{
			HasOverrideCache = new Dictionary<EInputFuncType, Dictionary<EInputState, Dictionary<CSharpScript.Game.Input.EInputAction, bool>>>();
		}
		if (!HasOverrideCache.TryGetValue(funcType, out Dictionary<EInputState, Dictionary<CSharpScript.Game.Input.EInputAction, bool>> value))
		{
			value = new Dictionary<EInputState, Dictionary<CSharpScript.Game.Input.EInputAction, bool>>();
			HasOverrideCache[funcType] = value;
		}
		bool value3;
		if (!value.TryGetValue(state, out var value2))
		{
			value2 = (value[state] = new Dictionary<CSharpScript.Game.Input.EInputAction, bool>());
		}
		else if (value2.TryGetValue(action, out value3))
		{
			return value3;
		}
		string value4 = null;
		switch (funcType)
		{
		case EInputFuncType.HandleAction:
			switch (state)
			{
			case EInputState.Press:
				InputDefine.InputPressFunctionNames.TryGetValue(action, out value4);
				break;
			case EInputState.Release:
				InputDefine.InputReleaseFunctionNames.TryGetValue(action, out value4);
				break;
			case EInputState.Hold:
				InputDefine.InputHoldFunctionNames.TryGetValue(action, out value4);
				break;
			}
			break;
		case EInputFuncType.DispatchEvent:
			switch (state)
			{
			case EInputState.Press:
				InputDefine.InputPressEventFunctionNames.TryGetValue(action, out value4);
				break;
			case EInputState.Release:
				InputDefine.InputReleaseEventFunctionNames.TryGetValue(action, out value4);
				break;
			}
			break;
		}
		if (string.IsNullOrEmpty(value4))
		{
			value2[action] = false;
			return false;
		}
		return value2[action] = UKuroStaticLibrary.HasBlueprintOverrideFunction(((UnrealUObject)BpInputComp).GetClass(), value4);
	}
}
