using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ActivityCorniceMeetingSettleView : UiViewBase
{
	private class EComponents
	{
		public const int TxtTitle = 1;

		public const int TextureIcon = 2;

		public const int ButtonHorizontalItem = 4;

		public const int ButtonItem = 5;

		public const int Content = 20;
	}

	private class EButtons
	{
		public const int LeftButton = 0;

		public const int RightButton = 1;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateButton_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityCorniceMeetingSettleView _003C_003E4__this;

		public int buttonIndex;

		public Action clickFunction;

		private ActivityCorniceMeetingButton _003Cbutton_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityCorniceMeetingSettleView activityCorniceMeetingSettleView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIItem item = activityCorniceMeetingSettleView.GetItem(5);
					UUIItem item2 = activityCorniceMeetingSettleView.GetItem(4);
					AActor rootActor = LguiUtil.Instance.DuplicateActor(((UActorComponent)item).GetOwner(), (USceneComponent?)(object)item2);
					_003Cbutton_003E5__2 = new ActivityCorniceMeetingButton();
					activityCorniceMeetingSettleView.ButtonMap[buttonIndex] = _003Cbutton_003E5__2;
					UniTask val = _003Cbutton_003E5__2.InitializeAsync(rootActor, clickFunction);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateButton_003Ed__24>(ref val2, ref this);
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
				_003Cbutton_003E5__2.SetActive(visibility: true);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cbutton_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cbutton_003E5__2 = null;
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
	private struct _003CInitButtonAsync_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityCorniceMeetingSettleView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityCorniceMeetingSettleView activityCorniceMeetingSettleView = _003C_003E4__this;
			try
			{
				Awaiter val4;
				if (num != 0)
				{
					UUIItem? item = activityCorniceMeetingSettleView.GetItem(5);
					if (item != null)
					{
						item.SetUIActive(false);
					}
					UniTask val = activityCorniceMeetingSettleView.CreateButton(activityCorniceMeetingSettleView.GetItem(5), 0, activityCorniceMeetingSettleView.OnClickBtnLeave);
					UniTask val2 = activityCorniceMeetingSettleView.CreateButton(activityCorniceMeetingSettleView.GetItem(5), 1, activityCorniceMeetingSettleView.OnClickContinueButton);
					UniTask val3 = UniTask.WhenAll(new UniTask[2] { val, val2 });
					val4 = val3.GetAwaiter();
					if (!val4.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val4;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitButtonAsync_003Ed__23>(ref val4, ref this);
						return;
					}
				}
				else
				{
					val4 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val4.GetResult();
				ActivityCorniceMeetingButton activityCorniceMeetingButton = activityCorniceMeetingSettleView.ButtonMap[0];
				ActivityCorniceMeetingButton activityCorniceMeetingButton2 = activityCorniceMeetingSettleView.ButtonMap[1];
				activityCorniceMeetingButton.SetBtnText("Leave");
				activityCorniceMeetingButton.SetFloatText("InstanceDungeonLeftTimeToAutoLeave", 30.ToString());
				activityCorniceMeetingButton2.SetBtnText("ChallengeAgain");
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
	private struct _003COnBeforeStartAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityCorniceMeetingSettleView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_018f: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_016d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityCorniceMeetingSettleView activityCorniceMeetingSettleView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				UUIItem item;
				switch (num)
				{
				default:
				{
					object? openParam = activityCorniceMeetingSettleView.OpenParam;
					activityCorniceMeetingSettleView.Data = (CorniceChallengeEndNotify)((openParam is CorniceChallengeEndNotify) ? openParam : null);
					activityCorniceMeetingSettleView.ButtonMap = new Dictionary<int, ActivityCorniceMeetingButton>();
					val2 = activityCorniceMeetingSettleView.InitButtonAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val, ref this);
						return;
					}
					goto IL_0094;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0094;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0122;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0122:
					val.GetResult();
					item = activityCorniceMeetingSettleView.GetItem(20);
					activityCorniceMeetingSettleView.RewardExploreDescription = new RewardExploreDescription();
					val2 = activityCorniceMeetingSettleView.RewardExploreDescription.CreateThenShowByResourceIdAsync("Uiitem_ResultDesc", item);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val, ref this);
						return;
					}
					break;
					IL_0094:
					val.GetResult();
					activityCorniceMeetingSettleView.DetailPanel = new ActivityCorniceMeetingSettleDetailPanel();
					activityCorniceMeetingSettleView.DetailPanel.Data = activityCorniceMeetingSettleView.Data;
					val2 = activityCorniceMeetingSettleView.DetailPanel.CreateThenShowByResourceIdAsync("UiItem_ResultRecordAbnormalData", activityCorniceMeetingSettleView.GetItem(20));
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val, ref this);
						return;
					}
					goto IL_0122;
				}
				val.GetResult();
				activityCorniceMeetingSettleView.RewardExploreDescription.Refresh("PrefabTextItem_3633647470_Text");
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

	private const int LEAVETIME = 30;

	private const string ICON_PATH = "/Game/Aki/UI/UIResources/Common/Image/IconForceLogo/T_Logo_12_UI.T_Logo_12_UI";

	private const string SUCCESS_OUTLINE_COLOR = "C48B29FF";

	private const string FAIL_OUTLINE_COLOR = "B33100FF";

	private const string FAIL_TEXT_COLOR = "F08086FF";

	private const string SUCCESS_TEXT_COLOR = "f2efd5";

	protected Dictionary<int, ActivityCorniceMeetingButton> ButtonMap;

	private TimerHandle? AutoLeaveTimerId;

	protected CorniceChallengeEndNotify Data;

	protected ActivityCorniceMeetingSettleDetailPanel DetailPanel;

	protected RewardExploreDescription RewardExploreDescription;

	public ActivityCorniceMeetingSettleView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (20, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__15))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		InitAutoLeaveTimer();
		RefreshTitle();
	}

	protected override void OnBeforeDestroy()
	{
		ClearAutoLeaveTimer();
	}

	protected void RefreshTitle()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		if (Data != null)
		{
			UUIText text = GetText(1);
			UUITexture texture = GetTexture(2);
			UActorComponent componentByClass = ((UActorComponent)text).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIEffectOutline.StaticClass()));
			UUIEffectOutline val = (UUIEffectOutline)(object)((componentByClass is UUIEffectOutline) ? componentByClass : null);
			SetTextureByPath("/Game/Aki/UI/UIResources/Common/Image/IconForceLogo/T_Logo_12_UI.T_Logo_12_UI", texture);
			if (Data.Score > 0)
			{
				LguiUtil.Instance.SetLocalTextNew(text, "CorniceMeetingSettleSuccess");
				text.outlineColor = FColor.FromHex("C48B29FF");
				((UUIItem)texture).SetColor(FColor.FromHex("8C754D7F"));
				val.SetOutlineColor(FColor.FromHex("C48B29FF"));
				((UUIItem)text).SetColor(FColor.FromHex("f2efd5"));
				RewardExploreDescription?.SetUiActive(visibility: false);
				PlaySequence("Success");
			}
			else
			{
				LguiUtil.Instance.SetLocalTextNew(text, "GenericPromptTypes_4_GeneralText");
				((UUIItem)texture).SetColor(FColor.FromHex("6e363f"));
				((UUIItem)text).SetColor(FColor.FromHex("F08086FF"));
				text.outlineColor = FColor.FromHex("B33100FF");
				val.SetOutlineColor(FColor.FromHex("B33100FF"));
				RewardExploreDescription?.SetUiActive(visibility: true);
				PlaySequence("Fail");
			}
		}
	}

	private void ClearAutoLeaveTimer()
	{
		if (TimerSystem.GameplayTimeInstance.Has(AutoLeaveTimerId))
		{
			TimerSystem.GameplayTimeInstance.Remove(AutoLeaveTimerId);
		}
		AutoLeaveTimerId = null;
	}

	private void OnClickContinueButton()
	{
		CloseMe((bool success) =>
		{
			if (success)
			{
				ActivityCorniceMeetingController.Instance.CorniceMeetingChallengeTransRequest(Data.LevelPlayId);
			}
		});
	}

	private void OnClickBtnLeave()
	{
		CloseMe();
	}

	private void InitAutoLeaveTimer()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected Obj, but got Unknown
		int leftSecondToAutoLeave = 31;
		AutoLeaveTimerId = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)((float _) =>
		{
			if (leftSecondToAutoLeave <= 0)
			{
				TimerSystem.GameplayTimeInstance.Remove(AutoLeaveTimerId);
				OnClickBtnLeave();
			}
			else
			{
				ButtonMap[0].SetFloatText("InstanceDungeonLeftTimeToAutoLeave", leftSecondToAutoLeave--.ToString());
			}
		}), 1000f, 1f, (Stat)null, (string)null, true);
	}

	[AsyncStateMachine(typeof(_003CInitButtonAsync_003Ed__23))]
	private UniTask InitButtonAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitButtonAsync_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitButtonAsync_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateButton_003Ed__24))]
	private UniTask CreateButton(UUIItem uiItem, int buttonIndex, Action clickFunction)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateButton_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.buttonIndex = buttonIndex;
		obj.clickFunction = clickFunction;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateButton_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
