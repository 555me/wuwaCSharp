using System;
using AkiClient.Game.Aki.Character.Input.Blueprints;
using AkiClient.Game.Aki.Character.Input.Structures;
using CSharpScript.Game.Input;
using UnrealEngine;

public class CharacterInputLayer : InputLayer
{
	[StaticVariableRuleIgnore]
	private static readonly Stat HandlePressStat = Stat.Create("CharacterInputLayer.HandlePress", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat HandleReleaseStat = Stat.Create("CharacterInputLayer.HandleRelease", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat HandlePressExStat = Stat.Create("CharacterInputLayer.HandlePressEx", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat HandleReleaseExStat = Stat.Create("CharacterInputLayer.HandleReleaseEx", "", "");

	private BP_InputBase_C? BpInputComp;

	private BP_InputBase_C? BpInputCompOrigin;

	public void Init(EntityHandle entityHandle)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		CharacterActorComponent component = ((Entity)entityHandle.Entity).GetComponent<CharacterActorComponent>();
		TsBaseCharacter role = component.Actor;
		ResetBpInputComp();
		if (BpInputComp != null)
		{
			return;
		}
		FSoftClassPath inputComponentClass = role.InputComponentClass;
		string text = ((inputComponentClass != null) ? ((object)((FSoftObjectPath)inputComponentClass).AssetPathName/*cast due to constrained. prefix*/).ToString() : null) ?? "";
		if (text != "")
		{
			ResourceSystem.Instance.LoadAsync<UBlueprintGeneratedClass>(text, (Action<UBlueprintGeneratedClass, string>)((UBlueprintGeneratedClass? val, string _) =>
			{
				//IL_000d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0020: Unknown result type (might be due to invalid IL or missing references)
				//IL_0026: Unknown result type (might be due to invalid IL or missing references)
				BpInputComp = ((AActor)role).AddComponentByClass(TSubclassOf<UActorComponent>.op_Implicit((UClass)(object)val), false, ref MathUtils.Instance.DefaultTransform, false, default(FName)) as BP_InputBase_C;
				BpInputComp.OwnerActor = (ABaseCharacter?)(object)role;
				BpInputCompOrigin = BpInputComp;
			}), 100, "js_undefined");
		}
		else
		{
			Log.Instance.Error((ELogModule)31, (ELogAuthor)68, "[CharacterInputLayer]加载BpInput失败", new ReadOnlySpan<(string, object)>(("Role", (object)role)));
		}
	}

	public override void Clear()
	{
		BpInputComp = null;
		BpInputCompOrigin = null;
	}

	public override EInputLayer GetLayerType()
	{
		return EInputLayer.Character;
	}

	public override SInputCommand? HandlePress(EInputAction action, float time)
	{
		if (BpInputComp == null)
		{
			return null;
		}
		SInputCommand result = null;
		switch (action)
		{
		case 1:
			result = BpInputComp.跳跃按下(time);
			break;
		case 2:
			result = BpInputComp.攀爬按下(time);
			break;
		case 3:
			result = BpInputComp.走跑切换按下(time);
			break;
		case 4:
			result = BpInputComp.攻击按下(time);
			break;
		case 5:
			result = BpInputComp.闪避按下(time);
			break;
		case 6:
			result = BpInputComp.技能1按下(time);
			break;
		case 7:
			result = BpInputComp.幻象1按下(time);
			break;
		case 8:
			result = BpInputComp.大招按下(time);
			break;
		case 9:
			result = BpInputComp.幻象2按下(time);
			break;
		case 10:
			result = BpInputComp.切换角色1按下(time);
			break;
		case 11:
			result = BpInputComp.切换角色2按下(time);
			break;
		case 12:
			result = BpInputComp.切换角色3按下(time);
			break;
		case 14:
			result = BpInputComp.瞄准按下(time);
			break;
		case 15:
			result = BpInputComp.通用交互按下(time);
			break;
		case 16:
			result = BpInputComp.下降按下(time);
			break;
		}
		return result;
	}

	public override SInputCommand? HandleRelease(EInputAction action, float time)
	{
		if (BpInputComp == null)
		{
			return null;
		}
		SInputCommand result = null;
		switch (action)
		{
		case 1:
			result = BpInputComp.跳跃抬起(time);
			break;
		case 2:
			result = BpInputComp.攀爬抬起(time);
			break;
		case 3:
			result = BpInputComp.走跑切换抬起(time);
			break;
		case 4:
			result = BpInputComp.攻击抬起(time);
			break;
		case 5:
			result = BpInputComp.闪避抬起(time);
			break;
		case 6:
			result = BpInputComp.技能1抬起(time);
			break;
		case 7:
			result = BpInputComp.幻象1抬起(time);
			break;
		case 8:
			result = BpInputComp.大招抬起(time);
			break;
		case 9:
			result = BpInputComp.幻象2抬起(time);
			break;
		case 10:
			result = BpInputComp.切换角色1抬起(time);
			break;
		case 11:
			result = BpInputComp.切换角色2抬起(time);
			break;
		case 12:
			result = BpInputComp.切换角色3抬起(time);
			break;
		case 14:
			result = BpInputComp.瞄准抬起(time);
			break;
		case 16:
			result = BpInputComp.下降抬起(time);
			break;
		}
		return result;
	}

	public override SInputCommand? HandleHold(EInputAction action, float time)
	{
		if (BpInputComp == null)
		{
			return null;
		}
		return (byte)action switch
		{
			1 => BpInputComp.跳跃长按(time), 
			2 => BpInputComp.攀爬长按(time), 
			3 => BpInputComp.走跑切换长按(time), 
			4 => BpInputComp.攻击长按(time), 
			5 => BpInputComp.闪避长按(time), 
			6 => BpInputComp.技能1长按(time), 
			7 => BpInputComp.幻象1长按(time), 
			8 => BpInputComp.大招长按(time), 
			9 => BpInputComp.幻象2长按(time), 
			10 => BpInputComp.切换角色1长按(time), 
			11 => BpInputComp.切换角色2长按(time), 
			12 => BpInputComp.切换角色3长按(time), 
			13 => BpInputComp.锁定目标长按(time), 
			14 => BpInputComp.瞄准长按(time), 
			16 => BpInputComp.下降长按(time), 
			_ => null, 
		};
	}

	public override bool DispatchPressEvent(EInputAction action, float time)
	{
		if (BpInputComp == null)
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
		case 16:
			BpInputComp.下降按下事件(time);
			break;
		}
		return true;
	}

	public override bool DispatchReleaseEvent(EInputAction action, float time)
	{
		if (BpInputComp == null)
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
		case 16:
			BpInputComp.下降抬起事件(time);
			break;
		}
		return true;
	}

	public override SInputCommand? HandlePressEx(EInputAction action, float time, float moveInputYaw = 0f)
	{
		if (BpInputComp == null)
		{
			return null;
		}
		if (action == EInputAction.移动输入按键事件)
		{
			return BpInputComp.移动输入按下(time, moveInputYaw);
		}
		return HandlePress(action, time);
	}

	public override SInputCommand? HandleReleaseEx(EInputAction action, float time, float moveInputYaw = 0f)
	{
		if (BpInputComp == null)
		{
			return null;
		}
		if (action == EInputAction.移动输入按键事件)
		{
			return BpInputComp.移动输入抬起(time, moveInputYaw);
		}
		return HandleRelease(action, time);
	}

	public override SInputCommand? HandleHoldEx(EInputAction action, float time, float moveInputYaw = 0f)
	{
		if (BpInputComp == null)
		{
			return null;
		}
		if (action == EInputAction.移动输入按键事件)
		{
			return BpInputComp.移动输入长按(time, moveInputYaw);
		}
		return HandleHold(action, time);
	}

	public override bool DispatchPressEventEx(EInputAction action, float time, float moveInputYaw = 0f)
	{
		if (BpInputComp == null)
		{
			return false;
		}
		if (action == EInputAction.移动输入按键事件)
		{
			BpInputComp.移动输入按下事件(time, moveInputYaw);
			return true;
		}
		return DispatchPressEvent(action, time);
	}

	public override bool DispatchReleaseEventEx(EInputAction action, float time, float moveInputYaw = 0f)
	{
		if (BpInputComp == null)
		{
			return false;
		}
		if (action == EInputAction.移动输入按键事件)
		{
			BpInputComp.移动输入抬起事件(time, moveInputYaw);
			return true;
		}
		return DispatchReleaseEvent(action, time);
	}

	public override BP_InputBase_C? GetBpInputComp()
	{
		return BpInputComp;
	}

	public void SetBpInputComp(BP_InputBase_C? bpInputComp)
	{
		BpInputComp = bpInputComp;
	}

	public void ResetBpInputComp()
	{
		BpInputComp = BpInputCompOrigin;
	}

	public override bool IsCheckHoldConfigTime(EInputAction action)
	{
		return false;
	}
}
