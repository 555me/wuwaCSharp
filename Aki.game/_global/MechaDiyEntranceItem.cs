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

public class MechaDiyEntranceItem : UiPanelBase
{
	private enum EComponent
	{
		RootItem,
		ContainerPnl,
		PartItem,
		Line,
		DotPnl,
		CornerLine
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaDiyEntranceItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaDiyEntranceItem mechaDiyEntranceItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					mechaDiyEntranceItem.PartItem = new MechaDiyPartItem();
					UniTask val = mechaDiyEntranceItem.PartItem.CreateThenShowByActorAsync(((UActorComponent)mechaDiyEntranceItem.GetItem(2)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__27>(ref val2, ref this);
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

	private EMechaPartType PartType = EMechaPartType.Head;

	private SkeletalObserverHandle? ModelHandle;

	private int SlotIndex;

	private bool SlotUsed;

	private UUIItem? PositionItem;

	private MechaDiyPartItem? PartItem;

	private UUI2DLineRaw? LineRaw;

	private UUI2DLineRaw? CornerLineRaw;

	private UUIItem? DotItem;

	private Nullable LineStartPoint;

	private float LineDirection = 1f;

	private float LineLength;

	private float LineBendOffset = 50f;

	private float CornerCardLength = 10f;

	private float CornerSocketLength = 10f;

	private float DefaultContainerHeight;

	private Nullable BasePartPos;

	private FVector2D FollowDelta;

	private bool IsFollowing;

	private Nullable AppliedDotWorldPos;

	private Nullable AppliedTurnPoint;

	private Nullable AppliedEndPoint;

	private Nullable AppliedCornerStartPoint;

	private Nullable AppliedCornerTurnPoint;

	private Nullable AppliedCornerEndPoint;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUI2DLineRaw)),
			(4, typeof(UUIItem)),
			(5, typeof(UUI2DLineRaw))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__27))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__27>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		if (OpenParam is int slotIndex)
		{
			SlotIndex = slotIndex;
		}
		PositionItem = GetItem(0);
		LineRaw = GetUiLineRaw(3);
		CornerLineRaw = GetUiLineRaw(5);
		DotItem = GetItem(4);
		UUIItem? item = GetItem(1);
		DefaultContainerHeight = ((item != null) ? item.GetHeight() : 0f);
		UUI2DLineRaw? cornerLineRaw = CornerLineRaw;
		if (cornerLineRaw != null)
		{
			((UUIItem)cornerLineRaw).SetUIActive(true);
		}
		CacheLineShape();
	}

	protected override void OnBeforeDestroy()
	{
		PositionItem = null;
		ModelHandle = null;
		PartItem = null;
		LineRaw = null;
		CornerLineRaw = null;
		DotItem = null;
		LineStartPoint = null;
		BasePartPos = null;
		IsFollowing = false;
		AppliedDotWorldPos = null;
		AppliedTurnPoint = null;
		AppliedEndPoint = null;
		AppliedCornerStartPoint = null;
		AppliedCornerTurnPoint = null;
		AppliedCornerEndPoint = null;
	}

	private void CacheLineShape()
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		UUI2DLineRaw? lineRaw = LineRaw;
		TArray<FVector2D> val = ((lineRaw != null) ? lineRaw.PointArray : null);
		if (val == null || val.Num() < 2)
		{
			Log.Instance.Error((ELogModule)357, (ELogAuthor)98, "机甲Diy部件入口折线点数不足", new ReadOnlySpan<(string, object)>(("部位", (object)PartType)));
			return;
		}
		LineStartPoint = val.Get(0);
		LineDirection = ((val.Get(1).X >= val.Get(0).X) ? 1 : (-1));
	}

	public void SetPartClickCallback(Action<EMechaPartType> callback)
	{
		PartItem?.SetClickCallback(callback);
	}

	public int GetSlotIndex()
	{
		return SlotIndex;
	}

	public bool IsSlotUsed()
	{
		return SlotUsed;
	}

	public EMechaPartType? GetPartType()
	{
		if (!SlotUsed)
		{
			return null;
		}
		return PartType;
	}

	public void SetPartType(EMechaPartType? partType)
	{
		SlotUsed = partType.HasValue;
		if (partType.HasValue)
		{
			PartType = partType.Value;
		}
		BasePartPos = null;
		StopFollow();
	}

	public void RefreshByData(MechaBaseData mechaData, SkeletalObserverHandle? modelHandle)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		ModelHandle = modelHandle;
		if (SlotUsed)
		{
			int partId = mechaData.GetSuitData().GetPartId((int)PartType);
			Nullable partConfig = MechaSystemConfig.Instance.GetPartConfig(partId);
			float num;
			MechaPart valueOrDefault;
			if (!partConfig.HasValue)
			{
				num = 0f;
			}
			else
			{
				valueOrDefault = partConfig.GetValueOrDefault();
				num = valueOrDefault.EntranceLineLength;
			}
			float num2 = num;
			float num3;
			if (!partConfig.HasValue)
			{
				num3 = 0f;
			}
			else
			{
				valueOrDefault = partConfig.GetValueOrDefault();
				num3 = valueOrDefault.EntranceLineHeight;
			}
			float num4 = num3;
			float num5;
			if (!partConfig.HasValue)
			{
				num5 = 0f;
			}
			else
			{
				valueOrDefault = partConfig.GetValueOrDefault();
				num5 = valueOrDefault.EntranceLineBendOffset;
			}
			float num6 = num5;
			float num7;
			if (!partConfig.HasValue)
			{
				num7 = 0f;
			}
			else
			{
				valueOrDefault = partConfig.GetValueOrDefault();
				num7 = valueOrDefault.EntranceCornerLineCardLine;
			}
			float num8 = num7;
			float num9;
			if (!partConfig.HasValue)
			{
				num9 = 0f;
			}
			else
			{
				valueOrDefault = partConfig.GetValueOrDefault();
				num9 = valueOrDefault.EntranceCornerLineSocketLine;
			}
			float num10 = num9;
			LineLength = num2;
			LineBendOffset = ((num6 > 0f) ? num6 : 50f);
			CornerCardLength = ((num8 > 0f) ? num8 : 10f);
			CornerSocketLength = ((num10 > 0f) ? num10 : 10f);
			UUIItem? item = GetItem(1);
			if (item != null)
			{
				item.SetWidth(num2);
			}
			if (item != null)
			{
				item.SetHeight((num4 > 0f) ? num4 : DefaultContainerHeight);
			}
			bool hasRedDot = MechaSystemModel.Instance.HasPartTypeRedDot(mechaData.GetModelId(), (int)PartType);
			PartItem?.RefreshByData(PartType, partId, hasRedDot);
		}
	}

	public void SetClickable(bool clickable)
	{
		PartItem?.SetClickable(clickable);
	}

	public void RefreshPos()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		IsFollowing = false;
		FollowDelta = new FVector2D(0f, 0f);
		BasePartPos = (SlotUsed ? MechaSystemUtil.GetPartLguiPos(ModelHandle, (int)PartType) : ((Nullable)null));
		if (BasePartPos.HasValue)
		{
			UUIItem? positionItem = PositionItem;
			if (positionItem != null)
			{
				positionItem.SetAnchorOffset(BasePartPos.Value);
			}
			UpdateLine();
		}
	}

	public void StartFollow()
	{
		IsFollowing = BasePartPos.HasValue;
	}

	public void StopFollow()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		IsFollowing = false;
		FollowDelta = new FVector2D(0f, 0f);
	}

	public void UpdateLine()
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		if (!BasePartPos.HasValue || PositionItem == null)
		{
			return;
		}
		if (IsFollowing)
		{
			Nullable partLguiPos = MechaSystemUtil.GetPartLguiPos(ModelHandle, (int)PartType);
			if (partLguiPos.HasValue)
			{
				FVector2D valueOrDefault = partLguiPos.GetValueOrDefault();
				FollowDelta = new FVector2D(0f, valueOrDefault.Y - BasePartPos.Value.Y);
			}
			else
			{
				IsFollowing = false;
			}
		}
		FVector targetWorldPos = GetTargetWorldPos(PositionItem);
		Nullable appliedDotWorldPos = AppliedDotWorldPos;
		FVector val = targetWorldPos;
		if (!appliedDotWorldPos.HasValue || appliedDotWorldPos.GetValueOrDefault() != val)
		{
			AppliedDotWorldPos = targetWorldPos;
			UUIItem? dotItem = DotItem;
			if (dotItem != null)
			{
				dotItem.SetUIWorldLocation(ref targetWorldPos);
			}
		}
		RefreshLinePoints(targetWorldPos);
	}

	private FVector GetTargetWorldPos(UUIItem positionItem)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		FVector uIWorldPosition = positionItem.GetUIWorldPosition();
		FVector val = new FVector(FollowDelta.X, FollowDelta.Y, 0f);
		UUIItem parentAsUIItem = positionItem.GetParentAsUIItem();
		FVector val3;
		if (parentAsUIItem != null)
		{
			FTransform val2 = ((USceneComponent)parentAsUIItem).K2_GetComponentToWorld();
			val3 = val2.TransformVector(ref val);
		}
		else
		{
			val3 = val;
		}
		FVector val4 = val3;
		return new FVector(uIWorldPosition.X + val4.X, uIWorldPosition.Y + val4.Y, uIWorldPosition.Z + val4.Z);
	}

	private void RefreshLinePoints(FVector targetWorldPos)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		if (LineRaw == null || !LineStartPoint.HasValue)
		{
			return;
		}
		FVector2D value = LineStartPoint.Value;
		float num = Math.Max(LineLength - LineBendOffset, 0f);
		FVector2D val = new FVector2D(value.X + LineDirection * num, value.Y);
		FTransform val2 = ((USceneComponent)LineRaw).K2_GetComponentToWorld();
		FVector val3 = val2.InverseTransformPosition(ref targetWorldPos);
		FVector2D pivot = ((UUIItem)LineRaw).GetPivot();
		FVector2D val4 = new FVector2D(val3.X - ((UUIItem)LineRaw).GetWidth() * (0.5f - pivot.X), val3.Y - ((UUIItem)LineRaw).GetHeight() * (0.5f - pivot.Y));
		RefreshCornerLine(value, val, val4);
		Nullable appliedTurnPoint = AppliedTurnPoint;
		FVector2D val5 = val;
		if (appliedTurnPoint.HasValue && appliedTurnPoint.GetValueOrDefault() == val5)
		{
			appliedTurnPoint = AppliedEndPoint;
			val5 = val4;
			if (appliedTurnPoint.HasValue && appliedTurnPoint.GetValueOrDefault() == val5)
			{
				return;
			}
		}
		AppliedTurnPoint = val;
		AppliedEndPoint = val4;
		TArray<FVector2D> val6 = new TArray<FVector2D>();
		val6.Add(value);
		val6.Add(val);
		val6.Add(val4);
		LineRaw.SetPoints(ref val6, false);
	}

	private void RefreshCornerLine(FVector2D startPoint, FVector2D turnPoint, FVector2D endPoint)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		if (LineRaw == null || CornerLineRaw == null)
		{
			return;
		}
		FTransform fromTransform = ((USceneComponent)LineRaw).K2_GetComponentToWorld();
		FTransform toTransform = ((USceneComponent)CornerLineRaw).K2_GetComponentToWorld();
		FVector2D linePivotOffset = GetLinePivotOffset(LineRaw);
		FVector2D linePivotOffset2 = GetLinePivotOffset(CornerLineRaw);
		FVector2D val = ConvertLinePoint(ExtendLinePoint(turnPoint, startPoint, CornerCardLength), fromTransform, linePivotOffset, toTransform, linePivotOffset2);
		FVector2D val2 = ConvertLinePoint(turnPoint, fromTransform, linePivotOffset, toTransform, linePivotOffset2);
		FVector2D val3 = ConvertLinePoint(ExtendLinePoint(turnPoint, endPoint, CornerSocketLength), fromTransform, linePivotOffset, toTransform, linePivotOffset2);
		Nullable appliedCornerStartPoint = AppliedCornerStartPoint;
		FVector2D val4 = val;
		if (appliedCornerStartPoint.HasValue && appliedCornerStartPoint.GetValueOrDefault() == val4)
		{
			appliedCornerStartPoint = AppliedCornerTurnPoint;
			val4 = val2;
			if (appliedCornerStartPoint.HasValue && appliedCornerStartPoint.GetValueOrDefault() == val4)
			{
				appliedCornerStartPoint = AppliedCornerEndPoint;
				val4 = val3;
				if (appliedCornerStartPoint.HasValue && appliedCornerStartPoint.GetValueOrDefault() == val4)
				{
					return;
				}
			}
		}
		AppliedCornerStartPoint = val;
		AppliedCornerTurnPoint = val2;
		AppliedCornerEndPoint = val3;
		TArray<FVector2D> val5 = new TArray<FVector2D>();
		val5.Add(val);
		val5.Add(val2);
		val5.Add(val3);
		CornerLineRaw.SetPoints(ref val5, false);
	}

	private static FVector2D ExtendLinePoint(FVector2D fromPoint, FVector2D toPoint, float length)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		float num = toPoint.X - fromPoint.X;
		float num2 = toPoint.Y - fromPoint.Y;
		float num3 = (float)Math.Sqrt(num * num + num2 * num2);
		if (num3 <= 0f)
		{
			return fromPoint;
		}
		float num4 = Math.Min(length, num3) / num3;
		return new FVector2D(fromPoint.X + num * num4, fromPoint.Y + num2 * num4);
	}

	private static FVector2D GetLinePivotOffset(UUI2DLineRaw line)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		FVector2D pivot = ((UUIItem)line).GetPivot();
		return new FVector2D(((UUIItem)line).GetWidth() * (0.5f - pivot.X), ((UUIItem)line).GetHeight() * (0.5f - pivot.Y));
	}

	private static FVector2D ConvertLinePoint(FVector2D point, FTransform fromTransform, FVector2D fromOffset, FTransform toTransform, FVector2D toOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		FVector val = new FVector(point.X + fromOffset.X, point.Y + fromOffset.Y, 0f);
		FVector val2 = fromTransform.TransformPosition(ref val);
		FVector val3 = toTransform.InverseTransformPosition(ref val2);
		return new FVector2D(val3.X - toOffset.X, val3.Y - toOffset.Y);
	}
}
