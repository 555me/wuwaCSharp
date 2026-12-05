using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.AutoPilot;

public class AutoPilotLineComponent : UiPanelBase
{
	private enum EComponents
	{
		PlayerToStartLine,
		EndToTargetLine,
		PlayerToTargetLine,
		FindPathHighLightLine,
		StartPoint,
		EndPoint,
		FindPathRoot,
		CirclePathRoot,
		PathToCircleHighLightLine,
		DebugPathRoot
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateDebugRoadLine_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AutoPilotLineComponent _003C_003E4__this;

		public TArray<FVector2D> points;

		private Awaiter<AActor?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			AutoPilotLineComponent autoPilotLineComponent = _003C_003E4__this;
			try
			{
				UUI2DLineRaw val;
				Awaiter<AActor> val2;
				if (num != 0)
				{
					val = null;
					if (autoPilotLineComponent.DebugLinesPool.Count > 0)
					{
						val = autoPilotLineComponent.DebugLinesPool[0];
						autoPilotLineComponent.DebugLinesPool.RemoveAt(0);
					}
					if (val != null)
					{
						goto IL_00d5;
					}
					val2 = LguiUtil.Instance.LoadPrefabByAsync("/Game/Aki/UI/UIResources/UiWorldMap/Prefabs/UiItem_DebugHighLightLine.UiItem_DebugHighLightLine", autoPilotLineComponent.DebugPathRoot, null, (EResourceLoadPriority)100).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<AActor>, _003CCreateDebugRoadLine_003Ed__19>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				AActor result = val2.GetResult();
				UActorComponent obj = ((result != null) ? result.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUI2DLineRaw.StaticClass())) : null);
				val = (UUI2DLineRaw)(object)((obj is UUI2DLineRaw) ? obj : null);
				goto IL_00d5;
				IL_00d5:
				((UUIItem)val).SetUIActive(true);
				val.SetPoints(ref points, false);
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
	private struct _003CLoadCirclePathHighLightLine_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AutoPilotLineComponent _003C_003E4__this;

		public int circleId;

		private Awaiter<AActor?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			AutoPilotLineComponent autoPilotLineComponent = _003C_003E4__this;
			try
			{
				Awaiter<AActor> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_012a;
				}
				if (autoPilotLineComponent.CurrentCircleId != circleId)
				{
					autoPilotLineComponent.CurrentCircleId = circleId;
					Dictionary<int, UUIItem>.ValueCollection.Enumerator enumerator = autoPilotLineComponent.CirclePathHighLightLine.Values.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							enumerator.Current.SetUIActive(false);
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					if (autoPilotLineComponent.CirclePathHighLightLine.TryGetValue(circleId, out UUIItem value))
					{
						value.SetUIActive(true);
					}
					else
					{
						Nullable config = ConfigInfrAutoPilotCircleByAutoPilotCirclePathId.GetConfig(circleId, true);
						if (config.HasValue)
						{
							LguiUtil instance = LguiUtil.Instance;
							InfrAutoPilotCircle value2 = config.Value;
							val = instance.LoadPrefabByAsync(value2.PrefabPath, autoPilotLineComponent.CirclePathRoot, null, (EResourceLoadPriority)100).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<AActor>, _003CLoadCirclePathHighLightLine_003Ed__21>(ref val, ref this);
								return;
							}
							goto IL_012a;
						}
					}
				}
				goto end_IL_000e;
				IL_012a:
				AActor result = val.GetResult();
				if (autoPilotLineComponent.IsDestroy)
				{
					if (result != null)
					{
						result.K2_DestroyActor();
					}
				}
				else
				{
					UActorComponent obj = ((result != null) ? result.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass())) : null);
					UUIItem val2 = (UUIItem)(object)((obj is UUIItem) ? obj : null);
					if (val2 != null)
					{
						autoPilotLineComponent.CirclePathHighLightLine[circleId] = val2;
						val2.SetUIActive(true);
					}
				}
				end_IL_000e:;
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

	public UUIItem? StartPoint;

	public UUIItem? EndPoint;

	public UUIItem? PlayerToStartLine;

	public UUIItem? EndToTargetLine;

	public UUIItem? PlayerToTargetLine;

	public UUI2DLineRaw? FindPathHighLightLine;

	public UUIItem? FindPathRoot;

	public UUIItem? CirclePathRoot;

	private readonly Dictionary<int, UUIItem> CirclePathHighLightLine = new Dictionary<int, UUIItem>();

	public UUI2DLineRaw? PathToCircleHighLightLine;

	public UUIItem? DebugPathRoot;

	private const string DebugLineResPath = "/Game/Aki/UI/UIResources/UiWorldMap/Prefabs/UiItem_DebugHighLightLine.UiItem_DebugHighLightLine";

	private readonly List<UUI2DLineRaw> DebugLinesPool = new List<UUI2DLineRaw>();

	private readonly List<UUI2DLineRaw> DebugLines = new List<UUI2DLineRaw>();

	private readonly Stat StatsObject0 = Stat.Create("LoadCirclePathHighLightLine", "", "");

	public int CurrentCircleId;

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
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
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		StartPoint = GetItem(4);
		EndPoint = GetItem(5);
		PlayerToStartLine = GetItem(0);
		UUIItem? playerToStartLine = PlayerToStartLine;
		if (playerToStartLine != null)
		{
			playerToStartLine.SetColor(FColor.FromHex("65FFEBFF"));
		}
		EndToTargetLine = GetItem(1);
		PlayerToTargetLine = GetItem(2);
		UUIItem? item = GetItem(3);
		object obj;
		if (item == null)
		{
			obj = null;
		}
		else
		{
			AActor owner = ((UActorComponent)item).GetOwner();
			obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUI2DLineRaw.StaticClass())) : null);
		}
		FindPathHighLightLine = (UUI2DLineRaw?)((obj is UUI2DLineRaw) ? obj : null);
		FindPathRoot = GetItem(6);
		CirclePathRoot = GetItem(7);
		UUIItem? item2 = GetItem(8);
		object obj2;
		if (item2 == null)
		{
			obj2 = null;
		}
		else
		{
			AActor owner2 = ((UActorComponent)item2).GetOwner();
			obj2 = ((owner2 != null) ? owner2.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUI2DLineRaw.StaticClass())) : null);
		}
		PathToCircleHighLightLine = (UUI2DLineRaw?)((obj2 is UUI2DLineRaw) ? obj2 : null);
		DebugPathRoot = GetItem(9);
	}

	[AsyncStateMachine(typeof(_003CCreateDebugRoadLine_003Ed__19))]
	public UniTask CreateDebugRoadLine(TArray<FVector2D> points)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateDebugRoadLine_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.points = points;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateDebugRoadLine_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RecycleDebugLine()
	{
		foreach (UUI2DLineRaw debugLine in DebugLines)
		{
			((UUIItem)debugLine).SetUIActive(false);
			DebugLinesPool.Add(debugLine);
		}
		DebugLines.Clear();
	}

	[AsyncStateMachine(typeof(_003CLoadCirclePathHighLightLine_003Ed__21))]
	public UniTask LoadCirclePathHighLightLine(int circleId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadCirclePathHighLightLine_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.circleId = circleId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadCirclePathHighLightLine_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void ResetCircleId()
	{
		CurrentCircleId = 0;
	}

	protected override void OnBeforeDestroy()
	{
		foreach (UUI2DLineRaw debugLine in DebugLines)
		{
			ULGUIBPLibrary.DestroyActorWithHierarchy(((UActorComponent)debugLine).GetOwner(), true);
		}
		foreach (UUI2DLineRaw item in DebugLinesPool)
		{
			ULGUIBPLibrary.DestroyActorWithHierarchy(((UActorComponent)item).GetOwner(), true);
		}
		foreach (UUIItem value in CirclePathHighLightLine.Values)
		{
			ULGUIBPLibrary.DestroyActorWithHierarchy(((UActorComponent)value).GetOwner(), true);
		}
		DebugLinesPool.Clear();
		DebugLines.Clear();
		CirclePathHighLightLine.Clear();
		ResetCircleId();
	}
}
