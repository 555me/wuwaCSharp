using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.Input.Enum;

namespace CSharpScript.Game.Input;

public readonly struct EInputAction : IEquatable<EInputAction>
{
	public readonly string Name;

	public readonly byte Value;

	public const byte NoneValue = 0;

	public static readonly EInputAction None = new EInputAction("None", 0);

	public const byte 跳跃Value = 1;

	public static readonly EInputAction 跳跃 = new EInputAction("跳跃", 1);

	public const byte 攀爬Value = 2;

	public static readonly EInputAction 攀爬 = new EInputAction("攀爬", 2);

	public const byte 走跑切换Value = 3;

	public static readonly EInputAction 走跑切换 = new EInputAction("走跑切换", 3);

	public const byte 攻击Value = 4;

	public static readonly EInputAction 攻击 = new EInputAction("攻击", 4);

	public const byte 闪避Value = 5;

	public static readonly EInputAction 闪避 = new EInputAction("闪避", 5);

	public const byte 技能1Value = 6;

	public static readonly EInputAction 技能1 = new EInputAction("技能1", 6);

	public const byte 幻象1Value = 7;

	public static readonly EInputAction 幻象1 = new EInputAction("幻象1", 7);

	public const byte 大招Value = 8;

	public static readonly EInputAction 大招 = new EInputAction("大招", 8);

	public const byte 幻象2Value = 9;

	public static readonly EInputAction 幻象2 = new EInputAction("幻象2", 9);

	public const byte 切换角色1Value = 10;

	public static readonly EInputAction 切换角色1 = new EInputAction("切换角色1", 10);

	public const byte 切换角色2Value = 11;

	public static readonly EInputAction 切换角色2 = new EInputAction("切换角色2", 11);

	public const byte 切换角色3Value = 12;

	public static readonly EInputAction 切换角色3 = new EInputAction("切换角色3", 12);

	public const byte 锁定目标Value = 13;

	public static readonly EInputAction 锁定目标 = new EInputAction("锁定目标", 13);

	public const byte 瞄准Value = 14;

	public static readonly EInputAction 瞄准 = new EInputAction("瞄准", 14);

	public const byte 通用交互Value = 15;

	public static readonly EInputAction 通用交互 = new EInputAction("通用交互", 15);

	public const byte 下降Value = 16;

	public static readonly EInputAction 下降 = new EInputAction("下降", 16);

	public const byte 移动输入按键事件Value = 17;

	public static readonly EInputAction 移动输入按键事件 = new EInputAction("移动输入按键事件", 17);

	public const byte MaxCountValue = 18;

	public static readonly EInputAction MaxCount = new EInputAction("MaxCount", 18);

	[StaticVariableRuleIgnore]
	public static IReadOnlyList<EInputAction> Defines = new List<EInputAction>
	{
		None, 跳跃, 攀爬, 走跑切换, 攻击, 闪避, 技能1, 幻象1, 大招, 幻象2,
		切换角色1, 切换角色2, 切换角色3, 锁定目标, 瞄准, 通用交互, 下降, 移动输入按键事件, MaxCount
	};

	private EInputAction(string Name, byte Value)
	{
		this.Name = Name;
		this.Value = Value;
	}

	public override string ToString()
	{
		return Name;
	}

	public bool Equals(EInputAction other)
	{
		return Value == other.Value;
	}

	public override bool Equals(object? obj)
	{
		if (obj is EInputAction other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return Name?.GetHashCode() ?? 0;
	}

	public static bool operator ==(EInputAction left, EInputAction right)
	{
		return left.Value == right.Value;
	}

	public static bool operator !=(EInputAction left, EInputAction right)
	{
		return !left.Equals(right);
	}

	public static implicit operator byte(EInputAction action)
	{
		return action.Value;
	}

	public static implicit operator AkiClient.Game.Aki.Character.Input.Enum.EInputAction(EInputAction action)
	{
		return (AkiClient.Game.Aki.Character.Input.Enum.EInputAction)action.Value;
	}

	public static explicit operator EInputAction(byte value)
	{
		return value switch
		{
			0 => None, 
			1 => 跳跃, 
			2 => 攀爬, 
			3 => 走跑切换, 
			4 => 攻击, 
			5 => 闪避, 
			6 => 技能1, 
			7 => 幻象1, 
			8 => 大招, 
			9 => 幻象2, 
			10 => 切换角色1, 
			11 => 切换角色2, 
			12 => 切换角色3, 
			13 => 锁定目标, 
			14 => 瞄准, 
			15 => 通用交互, 
			16 => 下降, 
			17 => 移动输入按键事件, 
			18 => MaxCount, 
			_ => default, 
		};
	}

	public static implicit operator EInputAction(AkiClient.Game.Aki.Character.Input.Enum.EInputAction action)
	{
		return action switch
		{
			AkiClient.Game.Aki.Character.Input.Enum.EInputAction.None => None, 
			AkiClient.Game.Aki.Character.Input.Enum.EInputAction.跳跃 => 跳跃, 
			AkiClient.Game.Aki.Character.Input.Enum.EInputAction.攀爬 => 攀爬, 
			AkiClient.Game.Aki.Character.Input.Enum.EInputAction.走跑切换 => 走跑切换, 
			AkiClient.Game.Aki.Character.Input.Enum.EInputAction.攻击 => 攻击, 
			AkiClient.Game.Aki.Character.Input.Enum.EInputAction.闪避 => 闪避, 
			AkiClient.Game.Aki.Character.Input.Enum.EInputAction.技能1 => 技能1, 
			AkiClient.Game.Aki.Character.Input.Enum.EInputAction.幻象1 => 幻象1, 
			AkiClient.Game.Aki.Character.Input.Enum.EInputAction.大招 => 大招, 
			AkiClient.Game.Aki.Character.Input.Enum.EInputAction.幻象2 => 幻象2, 
			AkiClient.Game.Aki.Character.Input.Enum.EInputAction.切换角色1 => 切换角色1, 
			AkiClient.Game.Aki.Character.Input.Enum.EInputAction.切换角色2 => 切换角色2, 
			AkiClient.Game.Aki.Character.Input.Enum.EInputAction.切换角色3 => 切换角色3, 
			AkiClient.Game.Aki.Character.Input.Enum.EInputAction.锁定目标 => 锁定目标, 
			AkiClient.Game.Aki.Character.Input.Enum.EInputAction.瞄准 => 瞄准, 
			AkiClient.Game.Aki.Character.Input.Enum.EInputAction.通用交互 => 通用交互, 
			AkiClient.Game.Aki.Character.Input.Enum.EInputAction.下降 => 下降, 
			AkiClient.Game.Aki.Character.Input.Enum.EInputAction.移动输入按键事件 => 移动输入按键事件, 
			_ => default, 
		};
	}
}
