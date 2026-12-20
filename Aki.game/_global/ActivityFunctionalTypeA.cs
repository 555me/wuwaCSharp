using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.ResManager;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ActivityFunctionalTypeA : UiPanelBase
{
	private class EComponents
	{
		public const int PanelCondition = 0;

		public const int FunctionButton = 1;

		public const int PanelActivate = 2;

		public const int FunctionRedDot = 3;

		public const int PanelCircle = 4;

		public const int ButtonCircle = 5;

		public const int PanelTip = 6;

		public const int TxtTip = 7;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityFunctionalTypeA _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityFunctionalTypeA activityFunctionalTypeA = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					UUIItem item = activityFunctionalTypeA.GetItem(0);
					activityFunctionalTypeA.PanelLock = new FunctionalPanelConditionLock();
					list.Add(activityFunctionalTypeA.PanelLock.CreateByActorAsync(((UActorComponent)item).GetOwner()));
					UUIItem item2 = activityFunctionalTypeA.GetItem(2);
					activityFunctionalTypeA.PanelActivate = new FunctionalPanelConditionActivate();
					list.Add(activityFunctionalTypeA.PanelActivate.CreateByActorAsync(((UActorComponent)item2).GetOwner()));
					UUIItem item3 = activityFunctionalTypeA.GetItem(1);
					activityFunctionalTypeA.FunctionButton = new ActivityButtonItem();
					list.Add(activityFunctionalTypeA.FunctionButton.CreateThenShowByActorAsync(((UActorComponent)item3).GetOwner()));
					UUIItem item4 = activityFunctionalTypeA.GetItem(5);
					activityFunctionalTypeA.CircleButton = new ButtonSpriteItem();
					list.Add(activityFunctionalTypeA.CircleButton.CreateByActorAsync(((UActorComponent)item4).GetOwner()));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__23>(ref val2, ref this);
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
				activityFunctionalTypeA.SetRewardButtonVisible(bVisible: false);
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

	public ActivityButtonItem? FunctionButton { get; private set; }

	public ButtonSpriteItem? CircleButton { get; private set; }

	public FunctionalPanelConditionLock? PanelLock { get; private set; }

	public FunctionalPanelConditionActivate? PanelActivate { get; private set; }

	protected ActivityBaseData? Data { get; set; }

	public ActivityFunctionalTypeA(ActivityBaseData? data)
	{
		Data = data;
	}

	protected override void OnRegisterComponent()
	{
		int num = 8;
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
		span[num2] = (7, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__23))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetLockTextByTextId(string textId, params string[] args)
	{
		PanelLock.SetTextByTextId(textId, args);
	}

	public void SetLockTextByText(string text)
	{
		PanelLock.SetTextByText(text);
	}

	public void SetLockSpriteVisible(bool bVisible)
	{
		PanelLock.SetSpriteVisible(bVisible);
	}

	public void SetPanelConditionVisible(bool bVisible)
	{
		GetItem(0).SetUIActive(bVisible);
	}

	public void SetLockConditionButtonVisible(bool bVisible)
	{
		PanelLock.SetButtonVisible(bVisible);
	}

	public void SetActivateTextByTextId(string textId, params string[] args)
	{
		PanelActivate.SetTextByTextId(textId, args);
	}

	public void SetActivateTextByText(string text)
	{
		PanelActivate.SetTextByText(text);
	}

	public void SetActivateSpriteVisible(bool bVisible)
	{
		PanelActivate.SetSpriteVisible(bVisible);
	}

	public void SetActivatePanelConditionVisible(bool bVisible)
	{
		GetItem(2).SetUIActive(bVisible);
	}

	public void SetRewardButtonVisible(bool bVisible)
	{
		GetItem(4).SetUIActive(bVisible);
	}

	public void SetRewardButtonFunction(Action buttonFunction)
	{
		CircleButton.SetFunction(buttonFunction);
	}

	public void SetFunctionRedDotVisible(bool bVisible)
	{
		FunctionButton.SetRedDotVisible(bVisible);
	}

	public void SetPanelTipByTextId(string textId, params string[] args)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(7), textId, args);
	}

	public void SetPanelTipByText(string text)
	{
		GetText(7).SetText(text, true);
	}

	public void SetPanelTipVisible(bool bVisible)
	{
		GetItem(6).SetUIActive(bVisible);
	}

	public void RefreshGeneralPerformance(IActivityFunctionAreaParams? parameters = null)
	{
		if (Data == null)
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)38, "未传递活动数据,请传递数据再刷新", default(ReadOnlySpan<(string, object)>));
			return;
		}
		bool flag = Data.IsUnLock();
		bool flag2 = Data.CanPreOpen();
		bool flag3 = Data.HasPreOpenCondition();
		if (flag)
		{
			if (parameters != null)
			{
				SetGeneralUnlockPerformance(parameters);
			}
		}
		else if (!flag3)
		{
			FunctionButton.SetUiActive(visibility: false);
			SetPerformanceConditionLock(Data.ConditionGroupId, Data.Id);
		}
		else if (flag2)
		{
			SetPanelTipByTextId("ActivityPreOpenTip");
			SetPanelTipVisible(bVisible: true);
			FunctionButton.SetLocalTextNew("ActivityPreOpen");
			FunctionButton.SetFunction(() =>
			{
				ActivityController.Instance.JumpAndLog(Data, () =>
				{
					if (parameters?.BeforePreOpenCheck == null || parameters.BeforePreOpenCheck())
					{
						OpenPreOpenRequestConfirmBox();
					}
				});
			});
			FunctionButton.SetUiActive(visibility: true);
			SetPanelConditionVisible(bVisible: false);
		}
		else
		{
			FunctionButton.SetUiActive(visibility: false);
			SetPerformanceConditionLock(Data.PreOpenConditionGroupId, Data.Id);
		}
	}

	public void SetGeneralUnlockPerformance(IActivityFunctionAreaParams parameters)
	{
		SetPanelConditionVisible(bVisible: false);
		SetPanelTipVisible(bVisible: false);
		if (parameters.UnlockBtnTextId != null)
		{
			if (parameters.UnlockBtnTextArgs != null)
			{
				ActivityButtonItem? functionButton = FunctionButton;
				string unlockBtnTextId = parameters.UnlockBtnTextId;
				object[] unlockBtnTextArgs = parameters.UnlockBtnTextArgs;
				functionButton.SetLocalTextNew(unlockBtnTextId, unlockBtnTextArgs);
			}
			else
			{
				FunctionButton.SetLocalTextNew(parameters.UnlockBtnTextId);
			}
		}
		if (parameters.UnlockBtnFunction != null)
		{
			FunctionButton.SetFunction(parameters.UnlockBtnFunction);
		}
		FunctionButton.SetUiActive(visibility: true);
	}

	public void SetPerformanceOpenTimeOver()
	{
		SetPanelConditionVisible(bVisible: true);
		SetLockTextByTextId("Activity_EndDesc01");
		SetActivatePanelConditionVisible(bVisible: false);
		SetLockConditionButtonVisible(bVisible: false);
		SetRewardButtonVisible(bVisible: false);
		FunctionButton.SetUiActive(visibility: false);
	}

	public void SetPerformanceConditionLock(int conditionGroupId, int activityId)
	{
		SetPanelConditionVisible(bVisible: true);
		SetActivatePanelConditionVisible(bVisible: false);
		SetLockConditionButtonVisible(bVisible: true);
		string conditionGroupHintText = LevelGeneralCommons.GetConditionGroupHintText(conditionGroupId);
		if (conditionGroupHintText != null)
		{
			SetLockTextByTextId(conditionGroupHintText);
		}
		PanelLock.ButtonCallBack = () =>
		{
			ActivityController.Instance.OpenActivityConditionView(activityId);
		};
	}

	public void SetPerformanceSubPackageLock(string textId, List<int> subPackageIdList)
	{
		SetPanelConditionVisible(bVisible: true);
		SetActivatePanelConditionVisible(bVisible: false);
		SetLockConditionButtonVisible(bVisible: true);
		PanelLock.ButtonCallBack = () =>
		{
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			foreach (int subPackageId in subPackageIdList)
			{
				Nullable downLoadSubPackageById = SubPackageConfig.Instance.GetDownLoadSubPackageById(subPackageId);
				if (downLoadSubPackageById.HasValue)
				{
					DownLoadSubPackage value = downLoadSubPackageById.Value;
					int[] areaArray = value.GetAreaArray();
					foreach (int blockId in areaArray)
					{
						if (ResourceManagerController.Instance.IsNeedReOpenMap(blockId))
						{
							SubPackageDownLoadModel.Instance.OpenBlockNeedReLoginConfirm();
							return;
						}
					}
				}
			}
			SubPackageDownLoadModel.Instance.OpenSubPackageDownLoadConfirmBySubPackageIds(textId, subPackageIdList);
		};
	}

	public void OpenPreOpenRequestConfirmBox()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		if (Data == null)
		{
			return;
		}
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.ActivityPreOpen);
		Action value = () =>
		{
			Action<bool> callback = (bool success) =>
			{
				if (success)
				{
					EventSystem.Instance.Emit(EEventName.ActivityViewRefreshCurrent, Data.Id);
				}
			};
			ActivityController.Instance.RequestPreOpenActivity(Data, callback);
		};
		confirmBoxDataNew.FunctionMap.Add(2, value);
		Activity value2 = Data.LocalConfig.Value;
		string preOpenText = value2.PreOpenText;
		if (preOpenText != null)
		{
			confirmBoxDataNew.SetTextArgs(ConfigMultiTextLang.GetLocalTextNew(preOpenText, (string)null));
		}
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	public UUIItem? GetFunctionButtonItem()
	{
		return GetItem(1);
	}
}
