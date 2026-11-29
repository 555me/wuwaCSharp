using System;

namespace Aki.TDConfigMgr.Action;

public static class EAdjustPlayerCameraExtensions
{
	public static string ToEnumString(this EAdjustPlayerCamera value)
	{
		return value switch
		{
			EAdjustPlayerCamera.Basic => "关卡.Common.镜头调整", 
			EAdjustPlayerCamera.Horizontal => "关卡.Common.镜头.横版镜头", 
			EAdjustPlayerCamera.Dialog => "关卡.Common.镜头.对话镜头", 
			EAdjustPlayerCamera.Fixed => "关卡.Common.镜头.固定镜头", 
			EAdjustPlayerCamera.AxisLock => "关卡.Common.镜头.锁轴镜头", 
			EAdjustPlayerCamera.FirstPerson => "关卡.Common.镜头.第一人称镜头", 
			EAdjustPlayerCamera.FixedLookAt => "关卡.Common.镜头.固定镜头看向目标", 
			EAdjustPlayerCamera.FixedSurveillance => "关卡.Common.镜头.固定位置监控镜头", 
			EAdjustPlayerCamera.ZoneFollow => "关卡.Common.镜头.区域焦点镜头", 
			_ => value.ToString(), 
		};
	}

	public static EAdjustPlayerCamera FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EAdjustPlayerCamera 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EAdjustPlayerCamera value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EAdjustPlayerCamera.Basic;
			return false;
		}
		switch (name)
		{
		case "关卡.Common.镜头调整":
			value = EAdjustPlayerCamera.Basic;
			return true;
		case "关卡.Common.镜头.横版镜头":
			value = EAdjustPlayerCamera.Horizontal;
			return true;
		case "关卡.Common.镜头.对话镜头":
			value = EAdjustPlayerCamera.Dialog;
			return true;
		case "关卡.Common.镜头.固定镜头":
			value = EAdjustPlayerCamera.Fixed;
			return true;
		case "关卡.Common.镜头.锁轴镜头":
			value = EAdjustPlayerCamera.AxisLock;
			return true;
		case "关卡.Common.镜头.第一人称镜头":
			value = EAdjustPlayerCamera.FirstPerson;
			return true;
		case "关卡.Common.镜头.固定镜头看向目标":
			value = EAdjustPlayerCamera.FixedLookAt;
			return true;
		case "关卡.Common.镜头.固定位置监控镜头":
			value = EAdjustPlayerCamera.FixedSurveillance;
			return true;
		case "关卡.Common.镜头.区域焦点镜头":
			value = EAdjustPlayerCamera.ZoneFollow;
			return true;
		default:
			value = EAdjustPlayerCamera.Basic;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[9] { "关卡.Common.镜头调整", "关卡.Common.镜头.横版镜头", "关卡.Common.镜头.对话镜头", "关卡.Common.镜头.固定镜头", "关卡.Common.镜头.锁轴镜头", "关卡.Common.镜头.第一人称镜头", "关卡.Common.镜头.固定镜头看向目标", "关卡.Common.镜头.固定位置监控镜头", "关卡.Common.镜头.区域焦点镜头" };
	}

	public static EAdjustPlayerCamera[] GetValues()
	{
		return new EAdjustPlayerCamera[9]
		{
			EAdjustPlayerCamera.Basic,
			EAdjustPlayerCamera.Horizontal,
			EAdjustPlayerCamera.Dialog,
			EAdjustPlayerCamera.Fixed,
			EAdjustPlayerCamera.AxisLock,
			EAdjustPlayerCamera.FirstPerson,
			EAdjustPlayerCamera.FixedLookAt,
			EAdjustPlayerCamera.FixedSurveillance,
			EAdjustPlayerCamera.ZoneFollow
		};
	}

	public static string[] GetNames()
	{
		return new string[9] { "Basic", "Horizontal", "Dialog", "Fixed", "AxisLock", "FirstPerson", "FixedLookAt", "FixedSurveillance", "ZoneFollow" };
	}
}
