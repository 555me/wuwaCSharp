using System;
using System.Numerics;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[StructLayout(LayoutKind.Explicit, Pack = 4, Size = 52)]
[UnrealBlittableStruct(UnrealReflectionPropertyTypeCode.UnrealBlittableStruct)]
[UnrealStructLayout(52, 4, UnrealReflectionPropertyTypeCode.UnrealBlittableStruct, PropertiesSize = 52)]
[UnrealObjectPath("/Script/KuroPerformance.KuroPerformanceReport")]
public struct FKuroPerformanceReport(TEnumAsByte<EKuroProcessorLoad> CPULoadStatus, TEnumAsByte<EKuroProcessorLoad> GPULoadStatus, int TargetFPS, int CPUPerfIndex, int CPULoadIndex, int GPUPerfIndex, int GPULoadIndex, int FrameID, float CPUFrameTime, float GPUFrameTime, float CurTemperature, TEnumAsByte<EKuroThermalStatus> ThermalStatus, float ThermalTempBudget, TEnumAsByte<EKuroPerformanceAdvice> PerformanceAdvice) : IEqualityOperators<FKuroPerformanceReport, FKuroPerformanceReport, bool>, IEquatable<FKuroPerformanceReport>, IUnrealScriptStruct
{
	[FieldOffset(0)]
	public readonly TEnumAsByte<EKuroProcessorLoad> CPULoadStatus = CPULoadStatus;

	[FieldOffset(1)]
	public readonly TEnumAsByte<EKuroProcessorLoad> GPULoadStatus = GPULoadStatus;

	[FieldOffset(4)]
	public readonly int TargetFPS = TargetFPS;

	[FieldOffset(8)]
	public readonly int CPUPerfIndex = CPUPerfIndex;

	[FieldOffset(12)]
	public readonly int CPULoadIndex = CPULoadIndex;

	[FieldOffset(16)]
	public readonly int GPUPerfIndex = GPUPerfIndex;

	[FieldOffset(20)]
	public readonly int GPULoadIndex = GPULoadIndex;

	[FieldOffset(24)]
	public readonly int FrameID = FrameID;

	[FieldOffset(28)]
	public readonly float CPUFrameTime = CPUFrameTime;

	[FieldOffset(32)]
	public readonly float GPUFrameTime = GPUFrameTime;

	[FieldOffset(36)]
	public readonly float CurTemperature = CurTemperature;

	[FieldOffset(40)]
	public readonly TEnumAsByte<EKuroThermalStatus> ThermalStatus = ThermalStatus;

	[FieldOffset(44)]
	public readonly float ThermalTempBudget = ThermalTempBudget;

	[FieldOffset(48)]
	public readonly TEnumAsByte<EKuroPerformanceAdvice> PerformanceAdvice = PerformanceAdvice;

	public const string __ObjectPath = "/Script/KuroPerformance.KuroPerformanceReport";

	private static nint _ScriptStructPtr;

	public static bool operator ==(FKuroPerformanceReport left, FKuroPerformanceReport right)
	{
		if (left.CPULoadStatus == right.CPULoadStatus && left.GPULoadStatus == right.GPULoadStatus && left.TargetFPS == right.TargetFPS && left.CPUPerfIndex == right.CPUPerfIndex && left.CPULoadIndex == right.CPULoadIndex && left.GPUPerfIndex == right.GPUPerfIndex && left.GPULoadIndex == right.GPULoadIndex && left.FrameID == right.FrameID && left.CPUFrameTime == right.CPUFrameTime && left.GPUFrameTime == right.GPUFrameTime && left.CurTemperature == right.CurTemperature && left.ThermalStatus == right.ThermalStatus && left.ThermalTempBudget == right.ThermalTempBudget)
		{
			return left.PerformanceAdvice == right.PerformanceAdvice;
		}
		return false;
	}

	public static bool operator !=(FKuroPerformanceReport left, FKuroPerformanceReport right)
	{
		return !(left == right);
	}

	public bool Equals(FKuroPerformanceReport other)
	{
		return this == other;
	}

	public override bool Equals(object? obj)
	{
		if (obj is FKuroPerformanceReport other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		HashCode hashCode = default;
		hashCode.Add(CPULoadStatus);
		hashCode.Add(GPULoadStatus);
		hashCode.Add(TargetFPS);
		hashCode.Add(CPUPerfIndex);
		hashCode.Add(CPULoadIndex);
		hashCode.Add(GPUPerfIndex);
		hashCode.Add(GPULoadIndex);
		hashCode.Add(FrameID);
		hashCode.Add(CPUFrameTime);
		hashCode.Add(GPUFrameTime);
		hashCode.Add(CurTemperature);
		hashCode.Add(ThermalStatus);
		hashCode.Add(ThermalTempBudget);
		hashCode.Add(PerformanceAdvice);
		return hashCode.ToHashCode();
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroPerformance.KuroPerformanceReport", ref _ScriptStructPtr);
	}
}
