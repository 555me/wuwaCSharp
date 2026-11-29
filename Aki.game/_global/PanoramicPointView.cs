using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Core.Common;
using CSharpScript.Game;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class PanoramicPointView : UiPanelBase
{
	private class EPanoramicViewDefine
	{
		public const int PanelOffset = 0;

		public const int SprArrow = 1;

		public const int KeyPanel = 2;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PanoramicPointView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PanoramicPointView panoramicPointView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a1;
				}
				if (!Info.Instance.IsInTouch())
				{
					panoramicPointView.KeyItem = new InputMultiKeyItem();
					UUIItem item = panoramicPointView.GetItem(2);
					if (item != null)
					{
						UniTask val2 = panoramicPointView.KeyItem.CreateByActorAsync(((UActorComponent)item).GetOwner());
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__19>(ref val, ref this);
							return;
						}
						goto IL_00a1;
					}
					goto IL_00a8;
				}
				goto end_IL_000e;
				IL_00a8:
				string text = "锁定目标";
				if (text != null)
				{
					InputActionOrAxisKeyItem actionOrAxisKeyItem = new InputActionOrAxisKeyItem
					{
						ActionOrAxisName = text
					};
					panoramicPointView.KeyItem?.RefreshByActionOrAxis(actionOrAxisKeyItem);
					panoramicPointView.KeyItem?.Show();
				}
				goto end_IL_000e;
				IL_00a1:
				val.GetResult();
				goto IL_00a8;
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

	private const float CENTER_Y = 62.5f;

	private Vector2D center = Vector2D.Create(0.0, 62.5);

	private UUIItem? SprArrow;

	private InputMultiKeyItem? KeyItem;

	protected readonly FVector2D ScreenPositionRef = new FVector2D();

	private LevelSequencePlayer? SeqPlayer;

	private readonly Vector TargetPos = Vector.Create();

	protected readonly Vector2D ScreenPosition = Vector2D.Create();

	private readonly Vector2D LastScreenPosition = Vector2D.Create();

	private readonly Rotator TempRotator = Rotator.Create();

	private float LimitA;

	private float LimitB;

	private bool InRange;

	private readonly Vector2D PointTransport = Vector2D.Create(1.0, -1.0);

	private EPanoramicType ViewType;

	public int Id = -1;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
		if (!Info.Instance.IsInTouch())
		{
			ComponentRegisterInfos.Add((2, typeof(UUIItem)));
		}
	}

	protected override void OnStart()
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		UUIItem uiRootItem = UiLayer.Instance.UiRootItem;
		LimitA = Math.Min(1176f, (((uiRootItem != null) ? uiRootItem.GetWidth() : 0f) - 1008f) / 2f);
		LimitB = Math.Min(712.5f, (((uiRootItem != null) ? uiRootItem.GetHeight() : 0f) - 495f) / 2f);
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetUIActive(true);
		}
		SprArrow = GetItem(1);
		UUIItem? sprArrow = SprArrow;
		if (sprArrow != null)
		{
			sprArrow.SetUIActive(false);
		}
		KeyItem?.SetUiActive(visibility: false);
		SeqPlayer = new LevelSequencePlayer(RootItem);
		LastScreenPosition.Reset();
		ScreenPosition.Reset();
		UUIItem? rootItem2 = RootItem;
		if (rootItem2 != null)
		{
			((USceneComponent)rootItem2).ResetRelativeTransform();
		}
		UUIItem? rootItem3 = RootItem;
		if (rootItem3 != null)
		{
			rootItem3.SetAnchorOffset(new FVector2D(0f, 0f));
		}
		if (!Info.Instance.IsInTouch())
		{
			UUIItem? rootItem4 = RootItem;
			if (rootItem4 != null)
			{
				UUIItem parentAsUIItem = rootItem4.GetParentAsUIItem();
				if (parentAsUIItem != null)
				{
					FRotator val = new FRotator(0f, 0f, 0f);
					parentAsUIItem.SetUIRelativeRotation(ref val);
				}
			}
		}
		ViewType = EPanoramicType.Default;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__19))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAfterShow()
	{
	}

	public void DestroySelf(Action? callback)
	{
		SeqPlayer?.StopCurrentSequence();
		callback?.Invoke();
	}

	public void Update()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		TsCharacterController characterController = Global.CharacterController;
		FVectorDouble val = TargetPos.ToUeVector(false);
		FVector2D screenPositionRef = ScreenPositionRef;
		bool flag = UGameplayStatics.D_ProjectWorldToScreen((APlayerController)(object)characterController, ref val, ref screenPositionRef, false);
		if (!flag)
		{
			Nullable cameraTransform = CameraModel.Instance.MainModel.CameraTransform;
			if (cameraTransform.HasValue)
			{
				FTransformDouble value = cameraTransform.Value;
				FVectorDouble val2 = value.InverseTransformPositionNoScale(ref val);
				val2.X = 0.0 - val2.X;
				value = cameraTransform.Value;
				FVectorDouble val3 = value.TransformPositionNoScale(ref val2);
				UGameplayStatics.D_ProjectWorldToScreen((APlayerController)(object)characterController, ref val3, ref screenPositionRef, false);
			}
		}
		FVector2D val4 = screenPositionRef;
		ScreenPosition.Set((double)val4.X, (double)val4.Y);
		if (LastScreenPosition.Equals(ScreenPosition, 1.0))
		{
			return;
		}
		LastScreenPosition.DeepCopy(ScreenPosition);
		BattleUiModel instance = BattleUiModel.Instance;
		ScreenPosition.MultiplyEqual((double)(instance?.ScreenPositionScale ?? 0f)).AdditionEqual(instance?.ScreenPositionOffset ?? null).MultiplyEqual(PointTransport);
		InRange = ClampToEllipse(ScreenPosition, flag);
		Vector2D val5 = ScreenPosition.AdditionEqual(center);
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetAnchorOffset(val5.ToUeVector2D(false));
		}
		if (!InRange)
		{
			if (PanoramicController.Instance.CheckDisablePanoramic())
			{
				if (RootItem.bIsUIActive)
				{
					RootItem.SetUIActive(false);
				}
			}
			else if (!RootItem.bIsUIActive)
			{
				RootItem.SetUIActive(true);
			}
			TempRotator.Reset();
			TempRotator.Yaw = (float)Math.Atan2(ScreenPosition.Y, ScreenPosition.X) * (180f / (float)Math.PI);
			if (SprArrow != null)
			{
				UUIItem? sprArrow = SprArrow;
				FRotator val6 = TempRotator.ToUeRotator();
				sprArrow.SetUIRelativeRotation(ref val6);
				SprArrow.SetUIActive(true);
			}
		}
		else
		{
			if (!RootItem.bIsUIActive)
			{
				RootItem.SetUIActive(true);
			}
			UUIItem? sprArrow2 = SprArrow;
			if (sprArrow2 != null)
			{
				sprArrow2.SetUIActive(false);
			}
		}
	}

	public void SetTargetPos(Vector? offset)
	{
		TargetPos.X = offset?.X ?? 0.0;
		TargetPos.Y = offset?.Y ?? 0.0;
		TargetPos.Z = offset?.Z ?? 0.0;
	}

	protected bool ClampToEllipse(Vector2D vector, bool inFront)
	{
		double x = vector.X;
		double y = vector.Y;
		float limitA = LimitA;
		float limitB = LimitB;
		if (inFront && x * x / (double)(limitA * limitA) + y * y / (double)(limitB * limitB) <= 1.0)
		{
			return true;
		}
		double num = (double)(limitA * limitB) / Math.Sqrt((double)(limitB * limitB) * x * x + (double)(limitA * limitA) * y * y);
		vector.MultiplyEqual(num);
		return false;
	}

	public void ChangePointType(EPanoramicType type)
	{
		if (ViewType == type)
		{
			if (Info.Instance.IsInTouch())
			{
				return;
			}
			if (ViewType == EPanoramicType.Active)
			{
				InputMultiKeyItem? keyItem = KeyItem;
				if (keyItem == null || !keyItem.GetActive())
				{
					KeyItem?.SetUiActive(visibility: true);
				}
			}
			else
			{
				InputMultiKeyItem? keyItem2 = KeyItem;
				if (keyItem2 != null && keyItem2.GetActive())
				{
					KeyItem?.SetUiActive(visibility: false);
				}
			}
			return;
		}
		switch (type)
		{
		case EPanoramicType.Default:
			switch (ViewType)
			{
			case EPanoramicType.Active:
				SeqPlayer?.StopCurrentSequence();
				SeqPlayer?.PlayLevelSequenceByName("AtoB");
				break;
			case EPanoramicType.Ban:
				SeqPlayer?.StopCurrentSequence();
				SeqPlayer?.PlayLevelSequenceByName("DtoB");
				break;
			}
			break;
		case EPanoramicType.Active:
			switch (ViewType)
			{
			case EPanoramicType.Default:
				SeqPlayer?.StopCurrentSequence();
				SeqPlayer?.PlayLevelSequenceByName("BtoA");
				break;
			case EPanoramicType.Ban:
				SeqPlayer?.StopCurrentSequence();
				SeqPlayer?.PlayLevelSequenceByName("DtoA");
				break;
			}
			break;
		case EPanoramicType.Ban:
			switch (ViewType)
			{
			case EPanoramicType.Default:
				SeqPlayer?.StopCurrentSequence();
				SeqPlayer?.PlayLevelSequenceByName("BtoD");
				break;
			case EPanoramicType.Active:
				SeqPlayer?.StopCurrentSequence();
				SeqPlayer?.PlayLevelSequenceByName("AtoD");
				break;
			}
			break;
		}
		ViewType = type;
		if (!Info.Instance.IsInTouch())
		{
			if (ViewType == EPanoramicType.Active)
			{
				KeyItem?.SetUiActive(visibility: true);
			}
			else
			{
				KeyItem?.SetUiActive(visibility: false);
			}
		}
	}

	public PanoramicPointView()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
	}
}
