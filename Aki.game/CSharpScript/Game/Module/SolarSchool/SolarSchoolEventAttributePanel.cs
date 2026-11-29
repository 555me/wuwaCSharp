using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolEventAttributePanel : UiPanelBase
{
	private class EComponents
	{
		public const int PnlAttrComplete = 0;

		public const int TxtRatioName = 1;

		public const int TxtRatio = 2;

		public const int TexEventAttrRadar = 3;

		public const int AttrItem01 = 4;

		public const int AttrItem02 = 5;

		public const int AttrItem03 = 6;

		public const int AttrItem04 = 7;

		public const int AttrItem05 = 8;

		public const int PanelPoint = 9;

		public const int ItemPointGoing = 10;

		public const int ItemPointSuccess = 11;

		public const int ItemPointFail = 12;

		public const int PnlResult = 13;

		public const int PnlMyAttr = 14;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolEventAttributePanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolEventAttributePanel solarSchoolEventAttributePanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					int[] attrItemComponents = solarSchoolEventAttributePanel.AttrItemComponents;
					foreach (int name in attrItemComponents)
					{
						SolarSchoolEventAttributeItem solarSchoolEventAttributeItem = new SolarSchoolEventAttributeItem();
						solarSchoolEventAttributePanel.AttrItems.Add(solarSchoolEventAttributeItem);
						list.Add(solarSchoolEventAttributeItem.CreateThenShowByActorAsync(((UActorComponent)solarSchoolEventAttributePanel.GetItem(name)).GetOwner()));
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__16>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private const string EventCheckSuccessOverlapColorKey = "EventCheckSuccessOverlapColor";

	private const string EventCheckFailOverlapColorKey = "EventCheckFailOverlapColor";

	private const float ResultColorLerpDurationMs = 100f;

	private readonly FName EnableAOnlyParameterName = new FName("EnableAOnly");

	private readonly FName EnableBOnlyParameterName = new FName("EnableBOnly");

	private readonly FName EnableOverlapParameterName = new FName("EnableOverlap");

	private readonly int[] AttrItemComponents;

	private readonly List<SolarSchoolEventAttributeItem> AttrItems = new List<SolarSchoolEventAttributeItem>();

	private TimerHandle? ResultColorLerpTimer;

	private float ResultColorLerpElapsedTime;

	private float EnableAOnlyTarget;

	private float EnableBOnlyTarget;

	private float EnableOverlapTarget;

	public SolarSchoolEventAttributePanel()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		AttrItemComponents = new int[5] { 4, 5, 6, 7, 8 };
	}

	protected override void OnRegisterComponent()
	{
		int num = 15;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__16))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		InitAttr();
		ResetResultColorTransition();
	}

	protected override void OnBeforeDestroy()
	{
		ClearResultColorLerpTimer();
	}

	private void InitAttr()
	{
		for (int i = 0; i < SolarSchoolDefine.AttrsShowList.Length; i++)
		{
			ESolarSchoolSecondAttr attrId = SolarSchoolDefine.AttrsShowList[i];
			AttrItems[i].RefreshAttr(attrId);
		}
	}

	public void SetPlayerAttr(float[] radii)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		UUITexture texture = GetTexture(3);
		if (radii.Length == SolarSchoolDefine.AttrsShowList.Length)
		{
			if (texture != null)
			{
				((UUIBatchGeometryRenderable)texture).SetCustomMaterialScalarParameter(new FName("RatioA0"), radii[0]);
			}
			if (texture != null)
			{
				((UUIBatchGeometryRenderable)texture).SetCustomMaterialScalarParameter(new FName("RatioA1"), radii[1]);
			}
			if (texture != null)
			{
				((UUIBatchGeometryRenderable)texture).SetCustomMaterialScalarParameter(new FName("RatioA2"), radii[2]);
			}
			if (texture != null)
			{
				((UUIBatchGeometryRenderable)texture).SetCustomMaterialScalarParameter(new FName("RatioA3"), radii[3]);
			}
			if (texture != null)
			{
				((UUIBatchGeometryRenderable)texture).SetCustomMaterialScalarParameter(new FName("RatioA4"), radii[4]);
			}
		}
	}

	public void SetEventAttr(float[] radii)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		UUITexture texture = GetTexture(3);
		if (radii.Length == SolarSchoolDefine.AttrsShowList.Length)
		{
			if (texture != null)
			{
				((UUIBatchGeometryRenderable)texture).SetCustomMaterialScalarParameter(new FName("RatioB0"), radii[0]);
			}
			if (texture != null)
			{
				((UUIBatchGeometryRenderable)texture).SetCustomMaterialScalarParameter(new FName("RatioB1"), radii[1]);
			}
			if (texture != null)
			{
				((UUIBatchGeometryRenderable)texture).SetCustomMaterialScalarParameter(new FName("RatioB2"), radii[2]);
			}
			if (texture != null)
			{
				((UUIBatchGeometryRenderable)texture).SetCustomMaterialScalarParameter(new FName("RatioB3"), radii[3]);
			}
			if (texture != null)
			{
				((UUIBatchGeometryRenderable)texture).SetCustomMaterialScalarParameter(new FName("RatioB4"), radii[4]);
			}
		}
	}

	public void SetSuccess()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		UUITexture? texture = GetTexture(3);
		if (texture != null)
		{
			((UUIBatchGeometryRenderable)texture).SetCustomMaterialVectorParameter(new FName("ColorOverlap"), GetOverlapColor("EventCheckSuccessOverlapColor"));
		}
		StartResultColorTransition(0f, 0f, 1f);
		SetPanelPointVisible(visible: true, ESolarSchoolEventCheckPointState.Success);
	}

	public void SetFail()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		UUITexture? texture = GetTexture(3);
		if (texture != null)
		{
			((UUIBatchGeometryRenderable)texture).SetCustomMaterialVectorParameter(new FName("ColorOverlap"), GetOverlapColor("EventCheckFailOverlapColor"));
		}
		StartResultColorTransition(0f, 1f, 1f);
		SetPanelPointVisible(visible: true, ESolarSchoolEventCheckPointState.Fail);
	}

	public void ResetResultColorTransition()
	{
		ClearResultColorLerpTimer();
		SetResultColorBlend(0f);
	}

	private void StartResultColorTransition(float enableAOnlyTarget, float enableBOnlyTarget, float enableOverlapTarget)
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected Obj, but got Unknown
		ClearResultColorLerpTimer();
		ResultColorLerpElapsedTime = 0f;
		EnableAOnlyTarget = Math.Clamp(enableAOnlyTarget, 0f, 1f);
		EnableBOnlyTarget = Math.Clamp(enableBOnlyTarget, 0f, 1f);
		EnableOverlapTarget = Math.Clamp(enableOverlapTarget, 0f, 1f);
		SetResultColorBlend(0f);
		ResultColorLerpTimer = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)UpdateResultColorTransition, 20f, 1f, (Stat)null, (string)null, true);
	}

	private void UpdateResultColorTransition(float deltaTime)
	{
		ResultColorLerpElapsedTime = Math.Min(ResultColorLerpElapsedTime + deltaTime, 100f);
		float num = ResultColorLerpElapsedTime / 100f;
		SetResultColorBlend(num);
		if (num >= 1f)
		{
			ClearResultColorLerpTimer();
		}
	}

	private void SetResultColorBlend(float progress)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		UUITexture? texture = GetTexture(3);
		float num = Math.Clamp(progress, 0f, 1f);
		if (texture != null)
		{
			((UUIBatchGeometryRenderable)texture).SetCustomMaterialScalarParameter(EnableAOnlyParameterName, EnableAOnlyTarget * num);
		}
		if (texture != null)
		{
			((UUIBatchGeometryRenderable)texture).SetCustomMaterialScalarParameter(EnableBOnlyParameterName, EnableBOnlyTarget * num);
		}
		if (texture != null)
		{
			((UUIBatchGeometryRenderable)texture).SetCustomMaterialScalarParameter(EnableOverlapParameterName, EnableOverlapTarget * num);
		}
	}

	private void ClearResultColorLerpTimer()
	{
		if (ResultColorLerpTimer != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(ResultColorLerpTimer);
			ResultColorLerpTimer = null;
		}
	}

	private static FLinearColor GetOverlapColor(string key)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		int activityId = SolarSchoolGamePlayModel.Instance.ActivityId;
		FColor val = FColor.FromHex(SolarSchoolConfig.Instance.TryGetParamString(activityId, key));
		return FLinearColor.FromSRGBColor(ref val);
	}

	public void SetRatio(double ratePercent, bool useChangeColor = false)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		double value = ratePercent / 100.0;
		UUIText text = GetText(2);
		UUIText text2 = GetText(1);
		if (text != null)
		{
			text.SetText($"{value:0.##}%", true);
		}
		if (text2 != null)
		{
			bool flag = useChangeColor;
			Nullable val = ((text2 != null) ? new Nullable(((UUIItem)text2).changeColor) : ((Nullable)null));
			((UUIItem)text2).SetChangeColor(flag, ref val);
		}
		if (text != null)
		{
			bool flag2 = useChangeColor;
			Nullable val = ((text != null) ? new Nullable(((UUIItem)text).changeColor) : ((Nullable)null));
			((UUIItem)text).SetChangeColor(flag2, ref val);
		}
	}

	public void SetPanelRatioVisible(bool visible)
	{
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(visible);
		}
		UUIItem? item2 = GetItem(14);
		if (item2 != null)
		{
			item2.SetUIActive(!visible);
		}
	}

	public void SetPointPosition(float normX, float normY)
	{
		UUITexture texture = GetTexture(3);
		UUIItem item = GetItem(9);
		if (texture != null && item != null)
		{
			item.SetAnchorOffsetX(normX * ((UUIItem)texture).GetWidth() * 0.5f);
			item.SetAnchorOffsetY(normY * ((UUIItem)texture).GetHeight() * 0.5f);
		}
	}

	public void SetPanelPointVisible(bool visible, ESolarSchoolEventCheckPointState? state = null)
	{
		if (state.HasValue)
		{
			bool flag = state == ESolarSchoolEventCheckPointState.Going;
			bool uIActive = state == ESolarSchoolEventCheckPointState.Success;
			bool uIActive2 = state == ESolarSchoolEventCheckPointState.Fail;
			UUIItem? item = GetItem(10);
			if (item != null)
			{
				item.SetUIActive(flag);
			}
			UUIItem? item2 = GetItem(11);
			if (item2 != null)
			{
				item2.SetUIActive(uIActive);
			}
			UUIItem? item3 = GetItem(12);
			if (item3 != null)
			{
				item3.SetUIActive(uIActive2);
			}
			UUIItem? item4 = GetItem(13);
			if (item4 != null)
			{
				item4.SetUIActive(!flag);
			}
		}
		UUIItem? item5 = GetItem(9);
		if (item5 != null)
		{
			item5.SetUIActive(visible);
		}
	}
}
