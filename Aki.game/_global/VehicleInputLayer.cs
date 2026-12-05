using System;
using AkiClient.Game.Aki.Character.Input.Blueprints;
using AkiClient.Game.Aki.Character.Input.Structures;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Input;
using UnrealEngine;

public class VehicleInputLayer : InputLayer
{
	private const string NPC_VEHICLE_INPUT_CLASS_PATH = "/Game/Aki/Character/NPC/BP_InputComponent_NpcVehicle.BP_InputComponent_NpcVehicle_C";

	private BP_InputBase_C? BpInputComp;

	private BP_InputBase_C? BpInputCompOrigin;

	private IVehicleInputInfo? ResolveInputInfo(Entity entity)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		VehicleActorComponent component = entity.GetComponent<VehicleActorComponent>();
		if ((UnrealScriptStructProxy)(object)component?.VehicleOwner?.InputComponentClass != (UnrealScriptStructProxy)null)
		{
			return new VehicleInputInfo
			{
				InputClassPath = ((object)((FSoftObjectPath)component.VehicleOwner.InputComponentClass).AssetPathName/*cast due to constrained. prefix*/).ToString(),
				Owner = (ABaseCharacter)(object)component.VehicleOwner
			};
		}
		CharacterActorComponent component2 = entity.GetComponent<CharacterActorComponent>();
		if (component2?.Actor != null)
		{
			return new VehicleInputInfo
			{
				InputClassPath = "/Game/Aki/Character/NPC/BP_InputComponent_NpcVehicle.BP_InputComponent_NpcVehicle_C",
				Owner = (ABaseCharacter)(object)component2.Actor
			};
		}
		Log.Instance.Error((ELogModule)31, (ELogAuthor)73, "[VehicleInputLayer] 实体没有可用类型的ActorComponent", new ReadOnlySpan<(string, object)>(("EntityId", (object)((ObjectBase)entity).Id)));
		return null;
	}

	public void Init(EntityHandle entityHandle)
	{
		WorldEntity entity = entityHandle.Entity;
		IVehicleInputInfo inputInfo = ResolveInputInfo((Entity)(object)entity);
		if (inputInfo != null)
		{
			ResetBpInputComp();
			if (BpInputComp == null && ResourceSystem.Instance.LoadAsync<UClass>(inputInfo.InputClassPath, (Action<UClass, string>)((UClass? inputComponentClass, string _) =>
			{
				//IL_0065: Unknown result type (might be due to invalid IL or missing references)
				//IL_0078: Unknown result type (might be due to invalid IL or missing references)
				//IL_007e: Unknown result type (might be due to invalid IL or missing references)
				ABaseCharacter owner = inputInfo.Owner;
				if (owner == null || !((UnrealObject)owner).IsValid())
				{
					Log.Instance.Error((ELogModule)31, (ELogAuthor)73, "[VehicleInputLayer] 异步加载完资源后Owner无效", new ReadOnlySpan<(string, object)>(("EntityId", (object)((ObjectBase)entity).Id)));
				}
				else
				{
					BpInputComp = ((AActor)inputInfo.Owner).AddComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(inputComponentClass), false, ref MathUtils.Instance.DefaultTransform, false, default(FName)) as BP_InputBase_C;
					BP_InputBase_C? bpInputComp = BpInputComp;
					if (bpInputComp == null || !((UnrealObject)bpInputComp).IsValid())
					{
						Log instance2 = Log.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
						buffer2[0] = ("EntityId", ((ObjectBase)entity).Id);
						buffer2[1] = ("InputClassPath", inputInfo.InputClassPath);
						instance2.Error((ELogModule)31, (ELogAuthor)73, "[VehicleInputLayer] 添加InputComponent失败", (ReadOnlySpan<(string, object)>)buffer2);
						BpInputComp = null;
					}
					else
					{
						BpInputComp.OwnerActor = inputInfo.Owner;
						BpInputCompOrigin = BpInputComp;
					}
				}
			}), 100, "js_undefined") == -1)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("EntityId", ((ObjectBase)entity).Id);
				buffer[1] = ("InputClassPath", inputInfo.InputClassPath);
				instance.Error((ELogModule)31, (ELogAuthor)73, "[VehicleInputLayer] 异步加载资源失败", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
	}

	public override void Clear()
	{
		BpInputComp = null;
		BpInputCompOrigin = null;
	}

	public override EInputLayer GetLayerType()
	{
		return EInputLayer.Vehicle;
	}

	public override SInputCommand? HandlePress(EInputAction action, float time)
	{
		if (BpInputComp == null)
		{
			return null;
		}
		return (byte)action switch
		{
			1 => BpInputComp.跳跃按下(time), 
			2 => BpInputComp.攀爬按下(time), 
			3 => BpInputComp.走跑切换按下(time), 
			4 => BpInputComp.攻击按下(time), 
			5 => BpInputComp.闪避按下(time), 
			6 => BpInputComp.技能1按下(time), 
			7 => BpInputComp.幻象1按下(time), 
			8 => BpInputComp.大招按下(time), 
			9 => BpInputComp.幻象2按下(time), 
			10 => BpInputComp.切换角色1按下(time), 
			11 => BpInputComp.切换角色2按下(time), 
			12 => BpInputComp.切换角色3按下(time), 
			14 => BpInputComp.瞄准按下(time), 
			15 => BpInputComp.通用交互按下(time), 
			_ => null, 
		};
	}

	public override SInputCommand? HandleRelease(EInputAction action, float time)
	{
		if (BpInputComp == null)
		{
			return null;
		}
		return (byte)action switch
		{
			1 => BpInputComp.跳跃抬起(time), 
			2 => BpInputComp.攀爬抬起(time), 
			3 => BpInputComp.走跑切换抬起(time), 
			4 => BpInputComp.攻击抬起(time), 
			5 => BpInputComp.闪避抬起(time), 
			6 => BpInputComp.技能1抬起(time), 
			7 => BpInputComp.幻象1抬起(time), 
			8 => BpInputComp.大招抬起(time), 
			9 => BpInputComp.幻象2抬起(time), 
			10 => BpInputComp.切换角色1抬起(time), 
			11 => BpInputComp.切换角色2抬起(time), 
			12 => BpInputComp.切换角色3抬起(time), 
			14 => BpInputComp.瞄准抬起(time), 
			_ => null, 
		};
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
			EventSystem.Instance.EmitWithTarget(this, EEventName.VehicleInputLayerPress, action);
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
			EventSystem.Instance.EmitWithTarget(this, EEventName.VehicleInputLayerRelease, action);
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
}
