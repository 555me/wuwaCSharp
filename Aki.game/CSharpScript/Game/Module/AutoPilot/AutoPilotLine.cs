using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.View.BaseMap;
using CSharpScript.Game.Module.Transport;
using CSharpScript.Game.Module.WorldMap;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.AutoPilot;

public class AutoPilotLine
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCheckAutoPilotLineAsync_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AutoPilotLine _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			AutoPilotLine autoPilotLine = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = autoPilotLine.InitComponentAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCheckAutoPilotLineAsync_003Ed__21>(ref val2, ref this);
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
				AutoPilotLineComponent autoPilotLineComponent = autoPilotLine.AutoPilotLineComponent;
				if (autoPilotLineComponent != null && !autoPilotLineComponent.WaitToDestroy && !autoPilotLineComponent.IsDestroyOrDestroying)
				{
					autoPilotLine.SetComponentWidthAndHeight();
					autoPilotLine.RefreshFindPathLine();
					autoPilotLine.RefreshCirclePathHighLightLine();
					autoPilotLine.RefreshDebugLine();
				}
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitComponentAsync_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AutoPilotLine _003C_003E4__this;

		private UniTaskCompletionSource _003CcomponentPromise_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Expected Obj, but got Unknown
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			AutoPilotLine autoPilotLine = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0088;
				}
				if (num == 1)
				{
					goto IL_00f3;
				}
				UUIItem parentItem = default;
				if (autoPilotLine.AutoPilotLineComponent == null)
				{
					autoPilotLine.AutoPilotLineComponent = new AutoPilotLineComponent();
					parentItem = (autoPilotLine.Map.IsT1 ? autoPilotLine.Map.AsT1.GetRootItem() : autoPilotLine.Map.AsT2.GetRootItem());
					_003CcomponentPromise_003E5__2 = new UniTaskCompletionSource();
					autoPilotLine.ComponentPromise = _003CcomponentPromise_003E5__2;
					goto IL_00f3;
				}
				UniTask val2;
				if (autoPilotLine.ComponentPromise != null)
				{
					val2 = autoPilotLine.ComponentPromise.Task;
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitComponentAsync_003Ed__19>(ref val, ref this);
						return;
					}
					goto IL_0088;
				}
				goto end_IL_000e;
				IL_0088:
				val.GetResult();
				goto end_IL_000e;
				IL_00f3:
				try
				{
					if (num != 1)
					{
						val2 = autoPilotLine.AutoPilotLineComponent.CreateThenShowByResourceIdAsync(AutoPilotDefine.EAutoPilotResourceId.AutoPilotLineComp.ToEnumString(), parentItem);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitComponentAsync_003Ed__19>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					val.GetResult();
					_003CcomponentPromise_003E5__2.TrySetResult();
				}
				catch (Exception ex)
				{
					_003CcomponentPromise_003E5__2.TrySetException(ex);
					throw;
				}
				AutoPilotLineComponent autoPilotLineComponent = autoPilotLine.AutoPilotLineComponent;
				if (autoPilotLineComponent != null && !autoPilotLineComponent.WaitToDestroy && !autoPilotLineComponent.IsDestroyOrDestroying)
				{
					int hierarchyIndex = (autoPilotLine.Map.IsT1 ? autoPilotLine.Map.AsT1.MarkContainer : autoPilotLine.Map.AsT2.MarkContainer()).GetHierarchyIndex();
					autoPilotLine.AutoPilotLineComponent.GetRootItem().SetHierarchyIndex(hierarchyIndex);
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CcomponentPromise_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CcomponentPromise_003E5__2 = null;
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

	private AutoPilotLineComponent? AutoPilotLineComponent;

	private UniTaskCompletionSource? ComponentPromise;

	private readonly Vector2D TmpVector2D = Vector2D.Create();

	private readonly Vector2D StartPoint2D = Vector2D.Create();

	private readonly Vector2D PlayerPoint2D = Vector2D.Create();

	private readonly Vector2D TargetPoint2D = Vector2D.Create();

	private readonly Vector2D EndPoint2D = Vector2D.Create();

	private readonly Rotator PlayerToStartLineRotator = Rotator.Create();

	private readonly Rotator EndToTargetLineRotator = Rotator.Create();

	private readonly Rotator PlayerToTargetLineRotator = Rotator.Create();

	private double ScaleDivideOne = 1.0;

	private readonly Vector Scale3D = Vector.Create();

	private readonly Stat StatsObject0 = Stat.Create("DrawFindPathHighLightLine", "", "");

	public OneOf<BaseMap, MiniMap> Map
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public AutoPilotLine(OneOf<BaseMap, MiniMap> map)
	{
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		Map = map;
		EventSystem.Instance.Add(EEventName.OnUpdateAutoPilotLine, (Action)OnUpdateAutoPilotLine);
	}

	private void SetComponentWidthAndHeight()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		Vector2D val = ((!Map.IsT1) ? Map.AsT2.MapTileMgr?.TotalTileSize : Map.AsT1.MapTileMgr?.TotalTileSize);
		if (val == null)
		{
			return;
		}
		AutoPilotLineComponent? autoPilotLineComponent = AutoPilotLineComponent;
		if (autoPilotLineComponent != null)
		{
			UUIItem? rootItem = autoPilotLineComponent.GetRootItem();
			if (rootItem != null)
			{
				rootItem.SetWidth((float)val.X);
			}
		}
		AutoPilotLineComponent? autoPilotLineComponent2 = AutoPilotLineComponent;
		if (autoPilotLineComponent2 != null)
		{
			UUIItem? rootItem2 = autoPilotLineComponent2.GetRootItem();
			if (rootItem2 != null)
			{
				rootItem2.SetHeight((float)val.Y);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CInitComponentAsync_003Ed__19))]
	private UniTask InitComponentAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitComponentAsync_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitComponentAsync_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void CheckAutoPilotLineInfo()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(CheckAutoPilotLineAsync());
	}

	[AsyncStateMachine(typeof(_003CCheckAutoPilotLineAsync_003Ed__21))]
	private UniTask CheckAutoPilotLineAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCheckAutoPilotLineAsync_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCheckAutoPilotLineAsync_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetUiActive(bool active)
	{
		AutoPilotLineComponent?.SetUiActive(active);
	}

	public void Destroy()
	{
		if (AutoPilotLineComponent != null)
		{
			AutoPilotLineComponent.SkipDestroyActor = false;
			AutoPilotLineComponent.Destroy();
			AutoPilotLineComponent = null;
		}
		EventSystem.Instance.Remove(EEventName.OnUpdateAutoPilotLine, (Action)OnUpdateAutoPilotLine);
	}

	private void OnUpdateAutoPilotLine()
	{
		CheckAutoPilotLineInfo();
	}

	public void RefreshFindPathLine()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		AutoPilotFindPathResult findPathResult = AutoPilotModel.Instance.GetFindPathResult();
		int num = (Map.IsT1 ? Map.AsT1.MapId : Map.AsT2.MapId);
		if (findPathResult == null || (findPathResult.MapId != num && findPathResult.MapId != 105))
		{
			AutoPilotLineComponent? autoPilotLineComponent = AutoPilotLineComponent;
			if (autoPilotLineComponent != null)
			{
				UUIItem? findPathRoot = autoPilotLineComponent.FindPathRoot;
				if (findPathRoot != null)
				{
					findPathRoot.SetUIActive(false);
				}
			}
			return;
		}
		AutoPilotLineComponent? autoPilotLineComponent2 = AutoPilotLineComponent;
		if (autoPilotLineComponent2 != null)
		{
			UUIItem? findPathRoot2 = autoPilotLineComponent2.FindPathRoot;
			if (findPathRoot2 != null)
			{
				findPathRoot2.SetUIActive(true);
			}
		}
		SetScale();
		DrawStartPoint(findPathResult);
		DrawEndPoint(findPathResult);
		DrawPlayerToStartLine(findPathResult);
		DrawEndToTargetLine(findPathResult);
		DrawPlayerToTargetLine(findPathResult);
		DrawFindPathHighLightLine(findPathResult);
	}

	private void DrawStartPoint(AutoPilotFindPathResult result)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		float mapScale = WorldMapModel.Instance.MapScale;
		float mapScaleMin = WorldMapModel.Instance.MapScaleMin;
		EMapType eMapType = (Map.IsT1 ? Map.AsT1.MapType : Map.AsT2.MapType);
		bool flag = mapScale <= mapScaleMin && eMapType == EMapType.WorldMap;
		if (!result.GetIsShowStartPoint() | flag)
		{
			AutoPilotLineComponent? autoPilotLineComponent = AutoPilotLineComponent;
			if (autoPilotLineComponent != null)
			{
				UUIItem? startPoint = autoPilotLineComponent.StartPoint;
				if (startPoint != null)
				{
					startPoint.SetUIActive(false);
				}
			}
			return;
		}
		AutoPilotLineComponent? autoPilotLineComponent2 = AutoPilotLineComponent;
		if (autoPilotLineComponent2 != null)
		{
			UUIItem? startPoint2 = autoPilotLineComponent2.StartPoint;
			if (startPoint2 != null)
			{
				startPoint2.SetUIActive(true);
			}
		}
		TmpVector2D.Set(result.StartPoint.X, result.StartPoint.Y);
		MapUtil.WorldPosition2UiPosition2D(TmpVector2D, StartPoint2D);
		AutoPilotLineComponent? autoPilotLineComponent3 = AutoPilotLineComponent;
		if (autoPilotLineComponent3 != null)
		{
			UUIItem? startPoint3 = autoPilotLineComponent3.StartPoint;
			if (startPoint3 != null)
			{
				startPoint3.SetAnchorOffset(StartPoint2D.ToUeVector2D(false));
			}
		}
		AutoPilotLineComponent? autoPilotLineComponent4 = AutoPilotLineComponent;
		if (autoPilotLineComponent4 != null)
		{
			UUIItem? startPoint4 = autoPilotLineComponent4.StartPoint;
			if (startPoint4 != null)
			{
				startPoint4.SetUIItemScale(Scale3D.ToUeVectorOld());
			}
		}
	}

	private void DrawEndPoint(AutoPilotFindPathResult result)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		float mapScale = WorldMapModel.Instance.MapScale;
		float mapScaleMin = WorldMapModel.Instance.MapScaleMin;
		EMapType eMapType = (Map.IsT1 ? Map.AsT1.MapType : Map.AsT2.MapType);
		bool flag = mapScale <= mapScaleMin && eMapType == EMapType.WorldMap;
		if (!result.GetIsShowEndPoint() | flag)
		{
			AutoPilotLineComponent? autoPilotLineComponent = AutoPilotLineComponent;
			if (autoPilotLineComponent != null)
			{
				UUIItem? endPoint = autoPilotLineComponent.EndPoint;
				if (endPoint != null)
				{
					endPoint.SetUIActive(false);
				}
			}
			return;
		}
		AutoPilotLineComponent? autoPilotLineComponent2 = AutoPilotLineComponent;
		if (autoPilotLineComponent2 != null)
		{
			UUIItem? endPoint2 = autoPilotLineComponent2.EndPoint;
			if (endPoint2 != null)
			{
				endPoint2.SetUIActive(true);
			}
		}
		TmpVector2D.Set(result.EndPoint.X, result.EndPoint.Y);
		MapUtil.WorldPosition2UiPosition2D(TmpVector2D, EndPoint2D);
		AutoPilotLineComponent? autoPilotLineComponent3 = AutoPilotLineComponent;
		if (autoPilotLineComponent3 != null)
		{
			UUIItem? endPoint3 = autoPilotLineComponent3.EndPoint;
			if (endPoint3 != null)
			{
				endPoint3.SetAnchorOffset(EndPoint2D.ToUeVector2D(false));
			}
		}
		AutoPilotLineComponent? autoPilotLineComponent4 = AutoPilotLineComponent;
		if (autoPilotLineComponent4 != null)
		{
			UUIItem? endPoint4 = autoPilotLineComponent4.EndPoint;
			if (endPoint4 != null)
			{
				endPoint4.SetUIItemScale(Scale3D.ToUeVectorOld());
			}
		}
	}

	private void DrawPlayerToStartLine(AutoPilotFindPathResult result)
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		if (!result.GetIsShowPlayerToStartLine())
		{
			AutoPilotLineComponent? autoPilotLineComponent = AutoPilotLineComponent;
			if (autoPilotLineComponent != null)
			{
				UUIItem? playerToStartLine = autoPilotLineComponent.PlayerToStartLine;
				if (playerToStartLine != null)
				{
					playerToStartLine.SetUIActive(false);
				}
			}
			return;
		}
		AutoPilotLineComponent? autoPilotLineComponent2 = AutoPilotLineComponent;
		if (autoPilotLineComponent2 != null)
		{
			UUIItem? playerToStartLine2 = autoPilotLineComponent2.PlayerToStartLine;
			if (playerToStartLine2 != null)
			{
				playerToStartLine2.SetUIActive(true);
			}
		}
		TmpVector2D.Set(result.PlayerPoint.X, result.PlayerPoint.Y);
		MapUtil.WorldPosition2UiPosition2D(TmpVector2D, PlayerPoint2D);
		AutoPilotLineComponent? autoPilotLineComponent3 = AutoPilotLineComponent;
		if (autoPilotLineComponent3 != null)
		{
			UUIItem? playerToStartLine3 = autoPilotLineComponent3.PlayerToStartLine;
			if (playerToStartLine3 != null)
			{
				playerToStartLine3.SetAnchorOffset(PlayerPoint2D.ToUeVector2D(false));
			}
		}
		TmpVector2D.Set(result.StartPoint.X, result.StartPoint.Y);
		MapUtil.WorldPosition2UiPosition2D(TmpVector2D, StartPoint2D);
		double num = Vector2D.Distance(PlayerPoint2D, StartPoint2D);
		num *= ScaleDivideOne;
		AutoPilotLineComponent? autoPilotLineComponent4 = AutoPilotLineComponent;
		if (autoPilotLineComponent4 != null)
		{
			UUIItem? playerToStartLine4 = autoPilotLineComponent4.PlayerToStartLine;
			if (playerToStartLine4 != null)
			{
				playerToStartLine4.SetHeight((float)num);
			}
		}
		AutoPilotLineComponent? autoPilotLineComponent5 = AutoPilotLineComponent;
		if (autoPilotLineComponent5 != null)
		{
			UUIItem? playerToStartLine5 = autoPilotLineComponent5.PlayerToStartLine;
			if (playerToStartLine5 != null)
			{
				playerToStartLine5.SetUIItemScale(Scale3D.ToUeVectorOld());
			}
		}
		PlayerToStartLineRotator.Yaw = (float)(Math.Atan2(StartPoint2D.Y - PlayerPoint2D.Y, StartPoint2D.X - PlayerPoint2D.X) * 57.295780181884766 - 90.0);
		AutoPilotLineComponent? autoPilotLineComponent6 = AutoPilotLineComponent;
		if (autoPilotLineComponent6 != null)
		{
			UUIItem? playerToStartLine6 = autoPilotLineComponent6.PlayerToStartLine;
			if (playerToStartLine6 != null)
			{
				FRotator val = PlayerToStartLineRotator.ToUeRotator();
				playerToStartLine6.SetUIRelativeRotation(ref val);
			}
		}
	}

	private void DrawEndToTargetLine(AutoPilotFindPathResult result)
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		if (!result.GetIsShowEndToTargetLine())
		{
			AutoPilotLineComponent? autoPilotLineComponent = AutoPilotLineComponent;
			if (autoPilotLineComponent != null)
			{
				UUIItem? endToTargetLine = autoPilotLineComponent.EndToTargetLine;
				if (endToTargetLine != null)
				{
					endToTargetLine.SetUIActive(false);
				}
			}
			return;
		}
		AutoPilotLineComponent? autoPilotLineComponent2 = AutoPilotLineComponent;
		if (autoPilotLineComponent2 != null)
		{
			UUIItem? endToTargetLine2 = autoPilotLineComponent2.EndToTargetLine;
			if (endToTargetLine2 != null)
			{
				endToTargetLine2.SetUIActive(true);
			}
		}
		TmpVector2D.Set(result.EndPoint.X, result.EndPoint.Y);
		MapUtil.WorldPosition2UiPosition2D(TmpVector2D, EndPoint2D);
		AutoPilotLineComponent? autoPilotLineComponent3 = AutoPilotLineComponent;
		if (autoPilotLineComponent3 != null)
		{
			UUIItem? endToTargetLine3 = autoPilotLineComponent3.EndToTargetLine;
			if (endToTargetLine3 != null)
			{
				endToTargetLine3.SetAnchorOffset(EndPoint2D.ToUeVector2D(false));
			}
		}
		TmpVector2D.Set(result.TargetPoint.X, result.TargetPoint.Y);
		MapUtil.WorldPosition2UiPosition2D(TmpVector2D, TargetPoint2D);
		double num = Vector2D.Distance(EndPoint2D, TargetPoint2D);
		num *= ScaleDivideOne;
		AutoPilotLineComponent? autoPilotLineComponent4 = AutoPilotLineComponent;
		if (autoPilotLineComponent4 != null)
		{
			UUIItem? endToTargetLine4 = autoPilotLineComponent4.EndToTargetLine;
			if (endToTargetLine4 != null)
			{
				endToTargetLine4.SetHeight((float)num);
			}
		}
		AutoPilotLineComponent? autoPilotLineComponent5 = AutoPilotLineComponent;
		if (autoPilotLineComponent5 != null)
		{
			UUIItem? endToTargetLine5 = autoPilotLineComponent5.EndToTargetLine;
			if (endToTargetLine5 != null)
			{
				endToTargetLine5.SetUIItemScale(Scale3D.ToUeVectorOld());
			}
		}
		EndToTargetLineRotator.Yaw = (float)(Math.Atan2(TargetPoint2D.Y - EndPoint2D.Y, TargetPoint2D.X - EndPoint2D.X) * 57.295780181884766 - 90.0);
		AutoPilotLineComponent? autoPilotLineComponent6 = AutoPilotLineComponent;
		if (autoPilotLineComponent6 != null)
		{
			UUIItem? endToTargetLine6 = autoPilotLineComponent6.EndToTargetLine;
			if (endToTargetLine6 != null)
			{
				FRotator val = EndToTargetLineRotator.ToUeRotator();
				endToTargetLine6.SetUIRelativeRotation(ref val);
			}
		}
	}

	private void DrawPlayerToTargetLine(AutoPilotFindPathResult result)
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		if (!result.GetIsShowPlayerToTargetLine())
		{
			AutoPilotLineComponent? autoPilotLineComponent = AutoPilotLineComponent;
			if (autoPilotLineComponent != null)
			{
				UUIItem? playerToTargetLine = autoPilotLineComponent.PlayerToTargetLine;
				if (playerToTargetLine != null)
				{
					playerToTargetLine.SetUIActive(false);
				}
			}
			return;
		}
		AutoPilotLineComponent? autoPilotLineComponent2 = AutoPilotLineComponent;
		if (autoPilotLineComponent2 != null)
		{
			UUIItem? playerToTargetLine2 = autoPilotLineComponent2.PlayerToTargetLine;
			if (playerToTargetLine2 != null)
			{
				playerToTargetLine2.SetUIActive(true);
			}
		}
		TmpVector2D.Set(result.PlayerPoint.X, result.PlayerPoint.Y);
		MapUtil.WorldPosition2UiPosition2D(TmpVector2D, PlayerPoint2D);
		AutoPilotLineComponent? autoPilotLineComponent3 = AutoPilotLineComponent;
		if (autoPilotLineComponent3 != null)
		{
			UUIItem? playerToTargetLine3 = autoPilotLineComponent3.PlayerToTargetLine;
			if (playerToTargetLine3 != null)
			{
				playerToTargetLine3.SetAnchorOffset(PlayerPoint2D.ToUeVector2D(false));
			}
		}
		TmpVector2D.Set(result.TargetPoint.X, result.TargetPoint.Y);
		MapUtil.WorldPosition2UiPosition2D(TmpVector2D, TargetPoint2D);
		double num = Vector2D.Distance(PlayerPoint2D, TargetPoint2D);
		num *= ScaleDivideOne;
		AutoPilotLineComponent? autoPilotLineComponent4 = AutoPilotLineComponent;
		if (autoPilotLineComponent4 != null)
		{
			UUIItem? playerToTargetLine4 = autoPilotLineComponent4.PlayerToTargetLine;
			if (playerToTargetLine4 != null)
			{
				playerToTargetLine4.SetHeight((float)num);
			}
		}
		AutoPilotLineComponent? autoPilotLineComponent5 = AutoPilotLineComponent;
		if (autoPilotLineComponent5 != null)
		{
			UUIItem? playerToTargetLine5 = autoPilotLineComponent5.PlayerToTargetLine;
			if (playerToTargetLine5 != null)
			{
				playerToTargetLine5.SetUIItemScale(Scale3D.ToUeVectorOld());
			}
		}
		PlayerToTargetLineRotator.Yaw = (float)(Math.Atan2(TargetPoint2D.Y - PlayerPoint2D.Y, TargetPoint2D.X - PlayerPoint2D.X) * 57.295780181884766 - 90.0);
		AutoPilotLineComponent? autoPilotLineComponent6 = AutoPilotLineComponent;
		if (autoPilotLineComponent6 != null)
		{
			UUIItem? playerToTargetLine6 = autoPilotLineComponent6.PlayerToTargetLine;
			if (playerToTargetLine6 != null)
			{
				FRotator val = PlayerToTargetLineRotator.ToUeRotator();
				playerToTargetLine6.SetUIRelativeRotation(ref val);
			}
		}
	}

	private void DrawFindPathHighLightLine(AutoPilotFindPathResult result)
	{
		if (!result.GetIsShowHighLightLine())
		{
			AutoPilotLineComponent? autoPilotLineComponent = AutoPilotLineComponent;
			if (autoPilotLineComponent != null)
			{
				UUI2DLineRaw? findPathHighLightLine = autoPilotLineComponent.FindPathHighLightLine;
				if (findPathHighLightLine != null)
				{
					((UUIItem)findPathHighLightLine).SetUIActive(false);
				}
			}
			return;
		}
		AutoPilotLineComponent? autoPilotLineComponent2 = AutoPilotLineComponent;
		if (autoPilotLineComponent2 != null)
		{
			UUI2DLineRaw? findPathHighLightLine2 = autoPilotLineComponent2.FindPathHighLightLine;
			if (findPathHighLightLine2 != null)
			{
				((UUIItem)findPathHighLightLine2).SetUIActive(true);
			}
		}
		AutoPilotLineComponent? autoPilotLineComponent3 = AutoPilotLineComponent;
		if (autoPilotLineComponent3 != null)
		{
			UUI2DLineRaw? findPathHighLightLine3 = autoPilotLineComponent3.FindPathHighLightLine;
			if (findPathHighLightLine3 != null)
			{
				findPathHighLightLine3.SetPoints(ref result.SplinePoints, false);
			}
		}
	}

	public void SetScale()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		bool flag = (Map.IsT1 ? Map.AsT1.MapType : Map.AsT2.MapType) == EMapType.MiniMap;
		float num = (flag ? 1f : WorldMapModel.Instance.MapScale);
		double num2;
		if (flag)
		{
			UUIItem? obj = (Map.IsT2 ? Map.AsT2.GetRootItem() : null);
			num2 = ((obj != null) ? ((USceneComponent)obj).RelativeScale3D.X : 1f);
		}
		else
		{
			num2 = 1.0;
		}
		ScaleDivideOne = (double)num * num2;
		double num3 = 1.0 / ScaleDivideOne;
		Scale3D.Set(num3, num3, num3);
	}

	private void RefreshCirclePathHighLightLine()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		AutoPilotCirclePathResult circlePathResult = AutoPilotModel.Instance.GetCirclePathResult();
		int num = (Map.IsT1 ? Map.AsT1.MapId : Map.AsT2.MapId);
		if (circlePathResult == null || (circlePathResult.MapId != num && circlePathResult.MapId != 105))
		{
			AutoPilotLineComponent? autoPilotLineComponent = AutoPilotLineComponent;
			if (autoPilotLineComponent != null)
			{
				UUIItem? circlePathRoot = autoPilotLineComponent.CirclePathRoot;
				if (circlePathRoot != null)
				{
					circlePathRoot.SetUIActive(false);
				}
			}
			AutoPilotLineComponent?.ResetCircleId();
			return;
		}
		AutoPilotLineComponent? autoPilotLineComponent2 = AutoPilotLineComponent;
		if (autoPilotLineComponent2 != null)
		{
			UUIItem? circlePathRoot2 = autoPilotLineComponent2.CirclePathRoot;
			if (circlePathRoot2 != null)
			{
				circlePathRoot2.SetUIActive(true);
			}
		}
		DrawCirclePathHighLightLine(circlePathResult);
		DrawPathToCircleHighLightLine(circlePathResult);
	}

	private void DrawCirclePathHighLightLine(AutoPilotCirclePathResult result)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		AutoPilotLineComponent? autoPilotLineComponent = AutoPilotLineComponent;
		if (autoPilotLineComponent != null)
		{
			UniTaskExtensions.Forget(autoPilotLineComponent.LoadCirclePathHighLightLine(result.CircleId));
		}
	}

	private void DrawPathToCircleHighLightLine(AutoPilotCirclePathResult result)
	{
		if (result.GetIsInCircle())
		{
			AutoPilotLineComponent? autoPilotLineComponent = AutoPilotLineComponent;
			if (autoPilotLineComponent != null)
			{
				UUI2DLineRaw? pathToCircleHighLightLine = autoPilotLineComponent.PathToCircleHighLightLine;
				if (pathToCircleHighLightLine != null)
				{
					((UUIItem)pathToCircleHighLightLine).SetUIActive(false);
				}
			}
			return;
		}
		AutoPilotLineComponent? autoPilotLineComponent2 = AutoPilotLineComponent;
		if (autoPilotLineComponent2 != null)
		{
			UUI2DLineRaw? pathToCircleHighLightLine2 = autoPilotLineComponent2.PathToCircleHighLightLine;
			if (pathToCircleHighLightLine2 != null)
			{
				((UUIItem)pathToCircleHighLightLine2).SetUIActive(true);
			}
		}
		AutoPilotLineComponent? autoPilotLineComponent3 = AutoPilotLineComponent;
		if (autoPilotLineComponent3 != null)
		{
			UUI2DLineRaw? pathToCircleHighLightLine3 = autoPilotLineComponent3.PathToCircleHighLightLine;
			if (pathToCircleHighLightLine3 != null)
			{
				pathToCircleHighLightLine3.SetPoints(ref result.PathToCircleSplinePoints, false);
			}
		}
	}

	public void OnMiniMapTick()
	{
		AutoPilotModel instance = AutoPilotModel.Instance;
		if (instance.GetFindPathResult() != null || instance.GetCirclePathResult() != null)
		{
			CheckAutoPilotLineInfo();
		}
	}

	public void DrawDebugLine(int[] roadWayIds)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		AutoPilotLineComponent?.RecycleDebugLine();
		foreach (int num in roadWayIds)
		{
			UKuroRoadway roadWay = TransportNetworkController.Instance.GetTransportSystem().GetRoadWay(num);
			if (roadWay != null && roadWay.RoadSpline != null)
			{
				TArray<FVector2D> val = new TArray<FVector2D>();
				AutoPilotUtil.GenerateSingleSplinePoints(roadWay.RoadSpline, val);
				AutoPilotLineComponent? autoPilotLineComponent = AutoPilotLineComponent;
				if (autoPilotLineComponent != null)
				{
					UniTaskExtensions.Forget(autoPilotLineComponent.CreateDebugRoadLine(val));
				}
			}
		}
	}

	public void DebugDrawCircle(int[] roadWayIds)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		List<UKuroRoadway> list = new List<UKuroRoadway>();
		foreach (int num in roadWayIds)
		{
			UKuroRoadway roadWay = TransportNetworkController.Instance.GetTransportSystem().GetRoadWay(num);
			if (roadWay != null && roadWay.RoadSpline != null)
			{
				list.Add(roadWay);
			}
		}
		TArray<FVector2D> val = new TArray<FVector2D>();
		AutoPilotUtil.GenerateAllSplinePoints(list.ToArray(), val);
		AutoPilotLineComponent? autoPilotLineComponent = AutoPilotLineComponent;
		if (autoPilotLineComponent != null)
		{
			UniTaskExtensions.Forget(autoPilotLineComponent.CreateDebugRoadLine(val));
		}
	}

	private void RefreshDebugLine()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		if ((Map.IsT1 ? Map.AsT1.MapType : Map.AsT2.MapType) != EMapType.WorldMap)
		{
			return;
		}
		if (AutoPilotModel.Instance.DebugCircleId != 0)
		{
			Nullable config = ConfigAutoPilotCirclesById.GetConfig(AutoPilotModel.Instance.DebugCircleId, true);
			object obj;
			if (!config.HasValue)
			{
				obj = null;
			}
			else
			{
				AutoPilotCircles valueOrDefault = config.GetValueOrDefault();
				obj = valueOrDefault.GetWaySplinesArray();
			}
			int[] array = (int[])obj;
			if (array != null && array.Length != 0)
			{
				DebugDrawCircle(array);
				AutoPilotModel.Instance.DebugCircleId = 0;
			}
		}
		else
		{
			List<int> debugRoadWayIds = AutoPilotModel.Instance.DebugRoadWayIds;
			if (debugRoadWayIds.Count != 0)
			{
				DrawDebugLine(debugRoadWayIds.ToArray());
				AutoPilotModel.Instance.DebugRoadWayIds.Clear();
			}
		}
	}
}
