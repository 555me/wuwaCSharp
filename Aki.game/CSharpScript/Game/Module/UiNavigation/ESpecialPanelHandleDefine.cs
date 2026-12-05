using System;

namespace CSharpScript.Game.Module.UiNavigation;

public readonly struct ESpecialPanelHandleDefine : IEquatable<ESpecialPanelHandleDefine>
{
	private readonly string _value;

	public static readonly ESpecialPanelHandleDefine Default = new ESpecialPanelHandleDefine("Default");

	public static readonly ESpecialPanelHandleDefine VisionChooseMain = new ESpecialPanelHandleDefine("VisionChooseMain");

	public static readonly ESpecialPanelHandleDefine FunctionView = new ESpecialPanelHandleDefine("MainMenu");

	public static readonly ESpecialPanelHandleDefine RoleSkill = new ESpecialPanelHandleDefine("RoleSkill");

	public static readonly ESpecialPanelHandleDefine RoleResonance = new ESpecialPanelHandleDefine("RoleResonance");

	public static readonly ESpecialPanelHandleDefine Inventory = new ESpecialPanelHandleDefine("Inventory");

	public static readonly ESpecialPanelHandleDefine Roulette = new ESpecialPanelHandleDefine("Roulette");

	public static readonly ESpecialPanelHandleDefine ExploreReward = new ESpecialPanelHandleDefine("ExploreReward");

	public static readonly ESpecialPanelHandleDefine VisionAssemble = new ESpecialPanelHandleDefine("VisionAssemble");

	public static readonly ESpecialPanelHandleDefine PhantomArenaBattle = new ESpecialPanelHandleDefine("PhantomArenaBattle");

	public static readonly ESpecialPanelHandleDefine PhantomManageConfig = new ESpecialPanelHandleDefine("PhantomManageConfig");

	public static readonly ESpecialPanelHandleDefine HonamiStoryBackpack = new ESpecialPanelHandleDefine("HonamiStoryBackpack");

	private ESpecialPanelHandleDefine(string value)
	{
		_value = value;
	}

	public static ESpecialPanelHandleDefine FromString(string value)
	{
		return new ESpecialPanelHandleDefine(value);
	}

	public override string ToString()
	{
		return _value;
	}

	public bool Equals(ESpecialPanelHandleDefine other)
	{
		return _value == other._value;
	}

	public override bool Equals(object? obj)
	{
		if (obj is ESpecialPanelHandleDefine other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return _value?.GetHashCode() ?? 0;
	}

	public static bool operator ==(ESpecialPanelHandleDefine left, ESpecialPanelHandleDefine right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(ESpecialPanelHandleDefine left, ESpecialPanelHandleDefine right)
	{
		return !left.Equals(right);
	}
}
