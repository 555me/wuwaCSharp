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

public class LordChallengeResultView : UiViewBase
{
	private class EComponents
	{
		public const int TxtTitle = 1;

		public const int TexIcon = 2;

		public const int ButtonHorizontalItem = 4;

		public const int ButtonItem = 5;

		public const int ScoreText = 8;

		public const int NewRecordItem = 9;

		public const int PassTimeText = 10;

		public const int PassTimeDescText = 11;

		public const int PnlRecord = 12;

		public const int PnlPassTime = 13;

		public const int TxtFailTip = 14;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateButton_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LordChallengeResultView _003C_003E4__this;

		public int buttonIndex;

		public Action clickFunction;

		public string title;

		private LordChallengeResultButton _003Cbutton_003E5__2;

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
			LordChallengeResultView lordChallengeResultView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIItem item = lordChallengeResultView.GetItem(5);
					UUIItem item2 = lordChallengeResultView.GetItem(4);
					AActor rootActor = LguiUtil.Instance.DuplicateActor(((UActorComponent)item).GetOwner(), (USceneComponent?)(object)item2);
					_003Cbutton_003E5__2 = new LordChallengeResultButton();
					lordChallengeResultView.ButtonMap[buttonIndex] = _003Cbutton_003E5__2;
					UniTask val = _003Cbutton_003E5__2.InitializeAsync(rootActor, clickFunction);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateButton_003Ed__13>(ref val2, ref this);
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
				_003Cbutton_003E5__2.SetBtnText(title);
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
	private struct _003CInitButtonAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LordChallengeResultView _003C_003E4__this;

		private IResultData _003Cdata_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LordChallengeResultView lordChallengeResultView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIItem? item = lordChallengeResultView.GetItem(5);
					if (item != null)
					{
						item.SetUIActive(false);
					}
					List<UniTask> list = new List<UniTask>();
					string localTextNew = ConfigMultiTextLang.GetLocalTextNew("ConfirmBox_41_ButtonText_0", (string)null);
					UniTask item2 = lordChallengeResultView.CreateButton(lordChallengeResultView.GetItem(5), -1, localTextNew ?? "", lordChallengeResultView.OnClickBtnLeave);
					list.Add(item2);
					_003Cdata_003E5__2 = lordChallengeResultView.CurrentShowData;
					for (int i = 0; i < _003Cdata_003E5__2.ButtonList.Count; i++)
					{
						IButtonPreset buttonPreset = _003Cdata_003E5__2.ButtonList[i];
						UniTask item3 = lordChallengeResultView.CreateButton(lordChallengeResultView.GetItem(5), i, buttonPreset.Title, buttonPreset.ClickFunc);
						list.Add(item3);
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitButtonAsync_003Ed__12>(ref val2, ref this);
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
				lordChallengeResultView.ButtonMap.GetValueOrDefault(-1).SetFloatText("Text_InstanceDungeonLeftTimeToAutoLeave_Text", _003Cdata_003E5__2.AutoCloseTime.ToString());
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cdata_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cdata_003E5__2 = null;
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
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LordChallengeResultView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LordChallengeResultView lordChallengeResultView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					lordChallengeResultView.CurrentShowData = lordChallengeResultView.OpenParam as IResultData;
					lordChallengeResultView.ButtonMap = new Dictionary<int, LordChallengeResultButton>();
					UniTask val = lordChallengeResultView.InitButtonAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val2, ref this);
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

	private const string SUCCESS_OUTLINE_COLOR = "C48B29FF";

	private const string SUCCESS_TEX = "/Game/Aki/UI/UIResources/Common/Image/IconForceLogo/T_Logo_10_UI.T_Logo_10_UI";

	private const string FAIL_OUTLINE_COLOR = "B33100FF";

	private const string FAIL_TEX = "/Game/Aki/UI/UIResources/Common/Image/IconForceLogo/T_Logo_10_UI.T_Logo_10_UI";

	private const int CLOSE_BUTTON_KEY = -1;

	private TimerHandle? AutoLeaveTimerId;

	private IResultData? CurrentShowData;

	protected Dictionary<int, LordChallengeResultButton>? ButtonMap;

	public LordChallengeResultView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(1, typeof(UUIText)),
			(2, typeof(UUITexture)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(8, typeof(UUIText)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIText)),
			(11, typeof(UUIText)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIItem)),
			(14, typeof(UUIText))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__11))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitButtonAsync_003Ed__12))]
	private UniTask InitButtonAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitButtonAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitButtonAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateButton_003Ed__13))]
	private UniTask CreateButton(UUIItem uiItem, int buttonIndex, string title, Action clickFunction)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateButton_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.buttonIndex = buttonIndex;
		obj.title = title;
		obj.clickFunction = clickFunction;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateButton_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		CurrentShowData = OpenParam as IResultData;
	}

	protected override void OnBeforeShow()
	{
		RefreshHead();
		RefreshScore();
		RefreshTime();
		InitAutoLeaveTimer();
	}

	private void ClearAutoLeaveTimer()
	{
		if (TimerSystem.GameplayTimeInstance.Has(AutoLeaveTimerId))
		{
			TimerSystem.GameplayTimeInstance.Remove(AutoLeaveTimerId);
		}
		AutoLeaveTimerId = null;
	}

	private void InitAutoLeaveTimer()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected Obj, but got Unknown
		int leftSecondToAutoLeave = CurrentShowData.AutoCloseTime + 1;
		AutoLeaveTimerId = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)((float _) =>
		{
			if (leftSecondToAutoLeave <= 0)
			{
				TimerSystem.GameplayTimeInstance.Remove(AutoLeaveTimerId);
				OnClickBtnLeave();
			}
			else
			{
				ButtonMap.GetValueOrDefault(-1).SetFloatText("Text_InstanceDungeonLeftTimeToAutoLeave_Text", leftSecondToAutoLeave--.ToString());
			}
		}), 1000f, 1f, (Stat)null, (string)null, true);
	}

	private void RefreshTime()
	{
		bool hasValue = CurrentShowData.PassTime.HasValue;
		UUIItem? item = GetItem(13);
		if (item != null)
		{
			item.SetUIActive(hasValue);
		}
		if (hasValue)
		{
			string timeString = TimeUtil.Instance.GetTimeString(CurrentShowData.PassTime.Value);
			GetText(10).SetText(timeString, true);
		}
	}

	private void RefreshScore()
	{
		bool flag = CurrentShowData?.Score.HasValue ?? false;
		UUIItem? item = GetItem(12);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		if (flag)
		{
			GetText(8).SetText(CurrentShowData.Score.Value.ToString(), true);
			GetItem(9).SetUIActive(CurrentShowData?.IsNewRecord ?? false);
		}
	}

	protected override void OnBeforeDestroy()
	{
		ClearAutoLeaveTimer();
	}

	private void RefreshHead()
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		IResultData? currentShowData = CurrentShowData;
		bool flag = currentShowData != null && currentShowData.Result == EGamePlayResult.Success;
		GetItem(12).SetUIActive(flag);
		GetItem(13).SetUIActive(flag);
		((UUIItem)GetText(14)).SetUIActive(!flag);
		UUITexture texture = GetTexture(2);
		string path = (flag ? "/Game/Aki/UI/UIResources/Common/Image/IconForceLogo/T_Logo_10_UI.T_Logo_10_UI" : "/Game/Aki/UI/UIResources/Common/Image/IconForceLogo/T_Logo_10_UI.T_Logo_10_UI");
		string text = (flag ? "C48B29FF" : "B33100FF");
		string textStringId = (flag ? "GenericPromptTypes_3_GeneralText" : "GenericPromptTypes_4_GeneralText");
		((UUIItem)texture).SetColor(FColor.FromHex(text));
		SetTextureByPath(path, texture);
		UUIText text2 = GetText(1);
		((UUIItem)text2).SetColor(FColor.FromHex(text));
		LguiUtil.Instance.SetLocalTextNew(text2, textStringId);
	}

	private void OnClickBtnLeave()
	{
		CloseMe();
	}
}
