using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using CSharpScript.Launcher.BaseConfig;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class MView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	private enum EComponents
	{
		ItemMask
	}

	private const int CHECK_INTERVAL = 1000;

	private bool MaskReady;

	private string MaskPath = "";

	private int MaskCheckTimeMs;

	private int Index;

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.MReady, (Action)UpdateMask);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.MReady, (Action)UpdateMask);
	}

	protected override void OnStart()
	{
		if (!BaseConfigController.Instance.GetRptIsOpen())
		{
			MaskReady = true;
			return;
		}
		MaskPath = LoginModel.Instance.GetWaterMarkPath();
		InitMask();
	}

	protected override void OnTick(float deltaTime)
	{
		if (!MaskReady)
		{
			if (MaskCheckTimeMs > 1000)
			{
				MaskCheckTimeMs = 0;
				InitMask();
			}
			else
			{
				MaskCheckTimeMs += (int)deltaTime;
			}
		}
	}

	private void UpdateMask()
	{
		InitMask();
	}

	private void InitMask()
	{
		if (!UKuroStaticLibrary.FileExists(MaskPath))
		{
			return;
		}
		MaskReady = true;
		UUITexture texture = GetTexture(0);
		UTexture2D val = ULGUIBPLibrary.CreateTexture2DFromPath(MaskPath, $"Mask{Index}", 0);
		Index++;
		if (val != null)
		{
			if (texture != null)
			{
				((UUITextureBase)texture).SetTexture((UTexture)(object)val);
			}
			if (texture != null)
			{
				((UUIItem)texture).SetUIActive(true);
			}
		}
	}
}
