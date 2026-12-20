using System;
using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Controller;

public class TsPureAxisHandle
{
	[StaticVariableRuleIgnore]
	private static readonly List<string> OptimizeTickAxisName = new List<string> { "LookUp", "LookUpRate", "MoveForward", "MoveRight", "Turn", "Zoom", "MouseMove", "WheelAxis" };

	private TsBasePlayerController? PlayerController;

	private string? AxisName;

	private Stat? OnInputStat;

	private Action<string, float, bool>? OnInputAxisCallback;

	private FAxisBindingDelegate? OnInputAxisDelegate;

	private FAxisBindingDelegate? OnAlwaysInputAxisDelegate;

	public void Initialize(TsBasePlayerController playerController)
	{
		PlayerController = playerController;
		OnInputStat = Stat.Create("TsPureAxisHandle.OnInputAxis", "", "STATGROUP_KuroBattle");
	}

	public void Reset()
	{
		PlayerController = null;
		AxisName = null;
		OnInputAxisCallback = null;
		if (OnInputAxisDelegate != null)
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<float>(OnInputAxis));
			OnInputAxisDelegate = null;
		}
		if (OnAlwaysInputAxisDelegate != null)
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<float>(OnAlwaysInputAxis));
			OnAlwaysInputAxisDelegate = null;
		}
	}

	public void AddAxisBinding(string axisName, Action<string, float, bool> onInputAxis)
	{
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		if (onInputAxis == null)
		{
			Log.Instance.Error((ELogModule)148, (ELogAuthor)10, "添加Axis输入绑定时，回调不存在", new ReadOnlySpan<(string, object)>(("axisName", (object)axisName)));
			return;
		}
		AxisName = axisName;
		OnInputAxisCallback = onInputAxis;
		if (OptimizeTickAxisName.Contains(axisName))
		{
			if (OnInputAxisDelegate == null)
			{
				OnInputAxisDelegate = DelegateUtils.ToManualReleaseDelegate<FAxisBindingDelegate>((Delegate)new Action<float>(OnInputAxis));
			}
			UKuroInputDelegateLibrary.RegisterAxisBinding(FNameUtil.GetDynamicFName(axisName) ?? FName.NAME_None, (AActor)(object)PlayerController, ref OnInputAxisDelegate);
		}
		else
		{
			if (OnAlwaysInputAxisDelegate == null)
			{
				OnAlwaysInputAxisDelegate = DelegateUtils.ToManualReleaseDelegate<FAxisBindingDelegate>((Delegate)new Action<float>(OnAlwaysInputAxis));
			}
			UKuroInputDelegateLibrary.RegisterAxisBinding(FNameUtil.GetDynamicFName(axisName) ?? FName.NAME_None, (AActor)(object)PlayerController, ref OnAlwaysInputAxisDelegate);
		}
	}

	private void OnInputAxis(float value)
	{
		OnInputAxisCallback(AxisName, value, arg3: false);
	}

	private void OnAlwaysInputAxis(float value)
	{
		OnInputAxisCallback(AxisName, value, arg3: true);
	}
}
