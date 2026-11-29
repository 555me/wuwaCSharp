using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.PlotView;

public class PlotAspectTransformView : UiPanelBase
{
	private static class EChildItem
	{
		public const int Texture1 = 0;

		public const int Texture2 = 1;
	}

	private bool StartBySizeChanged;

	private UUITexture? Texture1;

	private UUITexture? Texture2;

	private float BeforeRatio;

	private float AfterRatio;

	private float BlendTime;

	private float Duration;

	private float Speed;

	private float CurrentValue;

	private bool IsWidthBlend;

	private int TickHandle = -1;

	private bool AutoClose;

	private Action? Callback;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		Texture1 = GetTexture(0);
		UUITexture? texture = Texture1;
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(false);
		}
		UUITexture? texture2 = Texture1;
		if (texture2 != null)
		{
			((UUIItem)texture2).SetAlpha(1f);
		}
		Texture2 = GetTexture(1);
		UUITexture? texture3 = Texture2;
		if (texture3 != null)
		{
			((UUIItem)texture3).SetUIActive(false);
		}
		UUITexture? texture4 = Texture2;
		if (texture4 != null)
		{
			((UUIItem)texture4).SetAlpha(1f);
		}
		GetRootItem().GetRenderCanvas().bPostTickUpdate = true;
		GetRootItem().SetRaycastTarget(false);
		EventSystem.Instance.Add(EEventName.UIViewPortSizeChanged, (Action)OnSizeChanged);
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.UIViewPortSizeChanged, (Action)OnSizeChanged);
	}

	protected override void OnBeforeShow()
	{
	}

	protected override void OnAfterShow()
	{
	}

	protected override void OnBeforeHide()
	{
		if (TickHandle != -1)
		{
			TickSystem.Instance.Remove(TickHandle);
			TickHandle = -1;
		}
	}

	public void EnableAutoBlendOut(float blendTime)
	{
		BlendTime = blendTime;
		BeforeRatio = RootItem.GetWidth() / RootItem.GetHeight();
		StartBySizeChanged = true;
	}

	public void ManualBlendOut(float blendTime, float startRatio, Action? callback = null, bool autoClose = true)
	{
		BlendTime = blendTime;
		Callback = callback;
		AutoClose = autoClose;
		BeforeRatio = startRatio;
		AfterRatio = RootItem.GetWidth() / RootItem.GetHeight();
		StartTransform();
	}

	public void SetAspectRatio(float ratio)
	{
		UUITexture? texture = Texture1;
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(true);
		}
		UUITexture? texture2 = Texture2;
		if (texture2 != null)
		{
			((UUIItem)texture2).SetUIActive(true);
		}
		UUITexture? texture3 = Texture1;
		if (texture3 != null)
		{
			((UUIItem)texture3).SetStretchRight(0f);
		}
		UUITexture? texture4 = Texture2;
		if (texture4 != null)
		{
			((UUIItem)texture4).SetStretchRight(0f);
		}
		UUITexture? texture5 = Texture1;
		if (texture5 != null)
		{
			((UUIItem)texture5).SetStretchLeft(0f);
		}
		UUITexture? texture6 = Texture2;
		if (texture6 != null)
		{
			((UUIItem)texture6).SetStretchLeft(0f);
		}
		UUITexture? texture7 = Texture1;
		if (texture7 != null)
		{
			((UUIItem)texture7).SetStretchTop(0f);
		}
		UUITexture? texture8 = Texture2;
		if (texture8 != null)
		{
			((UUIItem)texture8).SetStretchTop(0f);
		}
		UUITexture? texture9 = Texture1;
		if (texture9 != null)
		{
			((UUIItem)texture9).SetStretchBottom(0f);
		}
		UUITexture? texture10 = Texture2;
		if (texture10 != null)
		{
			((UUIItem)texture10).SetStretchBottom(0f);
		}
		float width = RootItem.GetWidth();
		float height = RootItem.GetHeight();
		float num = width / height;
		if (ratio < num)
		{
			float num2 = height * ratio;
			float num3 = width / 2f + num2 / 2f;
			UUITexture? texture11 = Texture1;
			if (texture11 != null)
			{
				((UUIItem)texture11).SetStretchRight(num3);
			}
			UUITexture? texture12 = Texture2;
			if (texture12 != null)
			{
				((UUIItem)texture12).SetStretchLeft(num3);
			}
		}
		else
		{
			float num4 = width / ratio;
			float num5 = height / 2f + num4 / 2f;
			UUITexture? texture13 = Texture1;
			if (texture13 != null)
			{
				((UUIItem)texture13).SetStretchTop(num5);
			}
			UUITexture? texture14 = Texture2;
			if (texture14 != null)
			{
				((UUIItem)texture14).SetStretchBottom(num5);
			}
		}
	}

	private void OnTick(float delta)
	{
		if (Duration > BlendTime)
		{
			if (AutoClose)
			{
				PlotController.Instance.RemoveAspectTransformView();
			}
			else
			{
				Hide();
			}
			Callback?.Invoke();
			return;
		}
		Duration += delta;
		CurrentValue += delta * Speed;
		if (IsWidthBlend)
		{
			UUITexture? texture = Texture1;
			if (texture != null)
			{
				((UUIItem)texture).SetStretchRight(CurrentValue);
			}
			UUITexture? texture2 = Texture2;
			if (texture2 != null)
			{
				((UUIItem)texture2).SetStretchLeft(CurrentValue);
			}
		}
		else
		{
			UUITexture? texture3 = Texture1;
			if (texture3 != null)
			{
				((UUIItem)texture3).SetStretchTop(CurrentValue);
			}
			UUITexture? texture4 = Texture2;
			if (texture4 != null)
			{
				((UUIItem)texture4).SetStretchBottom(CurrentValue);
			}
		}
	}

	private void OnSizeChanged()
	{
		if (StartBySizeChanged)
		{
			float width = RootItem.GetWidth();
			float height = RootItem.GetHeight();
			AfterRatio = width / height;
			StartBySizeChanged = false;
			StartTransform();
		}
	}

	private void StartTransform()
	{
		UUITexture? texture = Texture1;
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(true);
		}
		UUITexture? texture2 = Texture2;
		if (texture2 != null)
		{
			((UUIItem)texture2).SetUIActive(true);
		}
		UUITexture? texture3 = Texture1;
		if (texture3 != null)
		{
			((UUIItem)texture3).SetStretchRight(0f);
		}
		UUITexture? texture4 = Texture2;
		if (texture4 != null)
		{
			((UUIItem)texture4).SetStretchRight(0f);
		}
		UUITexture? texture5 = Texture1;
		if (texture5 != null)
		{
			((UUIItem)texture5).SetStretchLeft(0f);
		}
		UUITexture? texture6 = Texture2;
		if (texture6 != null)
		{
			((UUIItem)texture6).SetStretchLeft(0f);
		}
		UUITexture? texture7 = Texture1;
		if (texture7 != null)
		{
			((UUIItem)texture7).SetStretchTop(0f);
		}
		UUITexture? texture8 = Texture2;
		if (texture8 != null)
		{
			((UUIItem)texture8).SetStretchTop(0f);
		}
		UUITexture? texture9 = Texture1;
		if (texture9 != null)
		{
			((UUIItem)texture9).SetStretchBottom(0f);
		}
		UUITexture? texture10 = Texture2;
		if (texture10 != null)
		{
			((UUIItem)texture10).SetStretchBottom(0f);
		}
		float width = RootItem.GetWidth();
		float height = RootItem.GetHeight();
		if (BeforeRatio < AfterRatio)
		{
			IsWidthBlend = true;
			float num = height * BeforeRatio;
			float num2 = width / 2f + num / 2f;
			UUITexture? texture11 = Texture1;
			if (texture11 != null)
			{
				((UUIItem)texture11).SetStretchRight(num2);
			}
			UUITexture? texture12 = Texture2;
			if (texture12 != null)
			{
				((UUIItem)texture12).SetStretchLeft(num2);
			}
			Speed = (width - num) / 2f / BlendTime;
			CurrentValue = num2;
		}
		else
		{
			IsWidthBlend = false;
			float num3 = width / BeforeRatio;
			float num4 = height / 2f + num3 / 2f;
			UUITexture? texture13 = Texture1;
			if (texture13 != null)
			{
				((UUIItem)texture13).SetStretchTop(num4);
			}
			UUITexture? texture14 = Texture2;
			if (texture14 != null)
			{
				((UUIItem)texture14).SetStretchBottom(num4);
			}
			Speed = (height - num3) / 2f / BlendTime;
			CurrentValue = num4;
		}
		TickHandle = TickSystem.Instance.Add((Action<float>)OnTick, "PlotAspectTransformView", (ETickingGroup)0, false, 0, false).Id;
	}
}
