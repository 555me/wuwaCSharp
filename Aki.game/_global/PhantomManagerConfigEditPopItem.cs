using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Core.Extension;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.ServerStorage;
using CSharpScript.Game.ServerStorage.Container;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class PhantomManagerConfigEditPopItem(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EDefine
	{
		ToggleItem,
		BtnBack,
		ItemEchoSetPlan,
		TexTitleBg,
		PanelActivation,
		TexEchoIcon,
		TxtPlanName,
		ScrollSetting,
		ItemInfo,
		BtnReset,
		BtnRecommend,
		BtnSave
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomManagerConfigEditPopItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01db: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_019b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_01be: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomManagerConfigEditPopItem phantomManagerConfigEditPopItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01f2;
					}
					phantomManagerConfigEditPopItem.ConfigData = PhantomBattleModel.Instance.GetPhantomConfigData();
					if (phantomManagerConfigEditPopItem.OpenParam is IPhantomManagerEditPopInfo phantomManagerEditPopInfo)
					{
						List<IPhantomManagerConfigNewSettingInfo>.Enumerator enumerator = phantomManagerEditPopInfo.DataList.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								IPhantomManagerConfigNewSettingInfo current = enumerator.Current;
								phantomManagerConfigEditPopItem.CurData.Add(new PhantomManagerConfigNewSettingInfo
								{
									FetterId = current.FetterId,
									Cost = current.Cost,
									Count = current.Count,
									ItemId = current.ItemId,
									IsEdit = true
								});
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							}
						}
						phantomManagerConfigEditPopItem.CurrentFetterId = phantomManagerEditPopInfo.FetterId;
						phantomManagerConfigEditPopItem.FetterCount = phantomManagerEditPopInfo.Count;
					}
					phantomManagerConfigEditPopItem.PhantomConfigEditToggle = new PhantomConfigEditToggle();
					val2 = phantomManagerConfigEditPopItem.PhantomConfigEditToggle.CreateThenShowByActorAsync(((UActorComponent)phantomManagerConfigEditPopItem.GetItem(0)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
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
				phantomManagerConfigEditPopItem.LeftInfoItem = new PhantomManagerConfigNewFetterItem();
				phantomManagerConfigEditPopItem.LeftInfoItem.IsSelectOnCb = (int _) => true;
				val2 = phantomManagerConfigEditPopItem.LeftInfoItem.CreateThenShowByActorAsync(((UActorComponent)phantomManagerConfigEditPopItem.GetItem(2)).GetOwner());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
					return;
				}
				goto IL_01f2;
				IL_01f2:
				val.GetResult();
				phantomManagerConfigEditPopItem.ScrollSetting = new GenericScrollViewNew<PhantomManagerConfigNewSettingItem, IPhantomManagerConfigNewSettingInfo>(phantomManagerConfigEditPopItem.GetScrollViewWithScrollbar(7), phantomManagerConfigEditPopItem.CreateSettingTitleItem);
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

	private readonly Dictionary<EConfirmBoxConfigId, bool> ConfirmBoxLoginTmpMap = new Dictionary<EConfirmBoxConfigId, bool>();

	private PhantomManagerConfigData ConfigData = new PhantomManagerConfigData();

	private readonly List<IPhantomManagerConfigNewSettingInfo> CurData = new List<IPhantomManagerConfigNewSettingInfo>();

	private int CurrentFetterId;

	private int FetterCount;

	private PhantomConfigEditToggle? PhantomConfigEditToggle;

	private GenericScrollViewNew<PhantomManagerConfigNewSettingItem, IPhantomManagerConfigNewSettingInfo>? ScrollSetting;

	private PhantomManagerConfigNewFetterItem? LeftInfoItem;

	protected override void OnRegisterComponent()
	{
		int num = 12;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (10, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (11, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 4;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(OnClickedEditClose));
		num++;
		span2[num] = (11, new Action(OnClickedSave));
		num++;
		span2[num] = (9, new Action(OnClickedReset));
		num++;
		span2[num] = (10, new Action(OnClickedRecommend));
		BtnBindInfo = list2;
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

	protected override void OnStart()
	{
		LeftInfoItem.Refresh(new PhantomManagerFetterInfo
		{
			FetterId = CurrentFetterId,
			Count = FetterCount
		}, isSelected: false, 0);
		ScrollSetting.RefreshByData(CurData, null, playGridAnim: true);
		RefreshState();
	}

	protected void RefreshState()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		PhantomFetterGroup fetterGroupById = PhantomBattleConfig.Instance.GetFetterGroupById(CurrentFetterId);
		SetTextureByPath(fetterGroupById.FetterElementPath, GetTexture(5));
		string configTextByKey = PublicUtil.Instance.GetConfigTextByKey(fetterGroupById.FetterGroupName);
		LguiUtil.Instance.SetLocalTextNew(GetText(6), "PhantomProject_PlanName", new _003C_003Ez__ReadOnlySingleElementList<object>(configTextByKey));
		bool fetterConfigIsOpen = ConfigData.GetFetterConfigIsOpen(CurrentFetterId);
		UUITexture? texture = GetTexture(3);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(!fetterConfigIsOpen);
		}
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(fetterConfigIsOpen);
		}
	}

	private void OnCloseMask(bool needApply)
	{
		ConfigData.DoCacheDataUpdate(needApply);
		(OpenParam as IPhantomManagerEditPopInfo)?.CloseCb?.Invoke();
		CloseMe();
	}

	private void ResetSinglePlan()
	{
		ConfigData.ResetFetterConfig(CurrentFetterId);
		foreach (PhantomManagerConfigNewSettingItem scrollItem in ScrollSetting.GetScrollItemList())
		{
			scrollItem.RefreshState(isEdit: true, needAnim: true);
		}
		ScrollingTipsController.Instance.ShowTipsByTextId("PhantomProject_OnePlanClean_Des_2");
	}

	private void OnClickedEditClose()
	{
		if (!ConfigData.CheckDirty())
		{
			OnCloseMask(needApply: false);
			return;
		}
		if (ConfigData.ConfigViewEditCloseSelect == EPhantomManagerEditCloseState.Left)
		{
			OnCloseMask(needApply: false);
			return;
		}
		if (ConfigData.ConfigViewEditCloseSelect == EPhantomManagerEditCloseState.Right)
		{
			OnClickedSave();
			return;
		}
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.PhantomConfigSaveCloseEditConfirm);
		confirmBoxDataNew.HasToggle = true;
		confirmBoxDataNew.ToggleText = PublicUtil.Instance.GetConfigTextByKey("PhantomProject_CommonText");
		confirmBoxDataNew.IsEscViewTriggerCallBack = false;
		confirmBoxDataNew.SetToggleFunction((bool value) =>
		{
			ConfirmBoxLoginTmpMap[EConfirmBoxConfigId.PhantomConfigSaveCloseEditConfirm] = value;
		});
		confirmBoxDataNew.FunctionMap[1] = () =>
		{
			OnCloseMask(needApply: false);
			bool? valueOrNull = DictionaryExtension.GetValueOrNull<EConfirmBoxConfigId, bool>((IReadOnlyDictionary<EConfirmBoxConfigId, bool>)ConfirmBoxLoginTmpMap, EConfirmBoxConfigId.PhantomConfigSaveCloseEditConfirm);
			if (valueOrNull.HasValue && valueOrNull.Value)
			{
				ConfigData.ConfirmBoxLoginSet.Add(EConfirmBoxConfigId.PhantomConfigSaveCloseEditConfirm);
				ConfigData.ConfigViewEditCloseSelect = EPhantomManagerEditCloseState.Left;
			}
		};
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			OnClickedSave();
			bool? valueOrNull = DictionaryExtension.GetValueOrNull<EConfirmBoxConfigId, bool>((IReadOnlyDictionary<EConfirmBoxConfigId, bool>)ConfirmBoxLoginTmpMap, EConfirmBoxConfigId.PhantomConfigSaveCloseEditConfirm);
			if (valueOrNull.HasValue && valueOrNull.Value)
			{
				ConfigData.ConfirmBoxLoginSet.Add(EConfirmBoxConfigId.PhantomConfigSaveCloseEditConfirm);
				ConfigData.ConfigViewEditCloseSelect = EPhantomManagerEditCloseState.Right;
			}
		};
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void OnClickedSave()
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		bool needOpen = (ServerStorageModel.Instance.Get((EClientStorageSystemIdType)26) as ServerStorageBoolean)?.Get() == true;
		ConfigData.GetFetterConfigIsOpen(CurrentFetterId);
		UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith<bool>(PhantomBattleController.Instance.RequestPhBaPlanSaveUsePlan(isReset: false, needOpen ? new HashSet<int> { CurrentFetterId } : new HashSet<int>()), (Action<bool>)((bool value) =>
		{
			if (value)
			{
				ConfigData.DoCacheDataUpdate(apply: true);
				ScrollingTipsController.Instance.ShowTipsByTextId(needOpen ? "PhantomProject_OnePlanPreparatory_Des_4" : "PhantomProject_OnePlanPreparatory_Des_3");
				ConfigData.DoLogReport(new List<int> { CurrentFetterId });
				EventSystem.Instance.Emit(EEventName.OnPhantomConfigManagerDataUpdate, p1: false);
			}
			CloseMe();
			(OpenParam as IPhantomManagerEditPopInfo)?.CloseCb?.Invoke();
		})));
	}

	private void OnClickedReset()
	{
		EConfirmBoxConfigId confirmId = EConfirmBoxConfigId.PhantomConfigApplyClearPlanConfirm;
		if (ConfigData.ConfirmBoxLoginSet.Contains(confirmId))
		{
			ResetSinglePlan();
			return;
		}
		ConfirmBoxLoginTmpMap[confirmId] = false;
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(confirmId);
		confirmBoxDataNew.HasToggle = true;
		confirmBoxDataNew.ToggleText = PublicUtil.Instance.GetConfigTextByKey("PhantomProject_CommonText");
		confirmBoxDataNew.SetToggleFunction((bool value) =>
		{
			ConfirmBoxLoginTmpMap[confirmId] = value;
		});
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			ResetSinglePlan();
			if (DictionaryExtension.GetValueOrNull<EConfirmBoxConfigId, bool>((IReadOnlyDictionary<EConfirmBoxConfigId, bool>)ConfirmBoxLoginTmpMap, confirmId).Value)
			{
				ConfigData.ConfirmBoxLoginSet.Add(confirmId);
			}
		};
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void OnClickedRecommend()
	{
		if (!ConfigData.CheckEditFetterConfigRecommendDirty(CurrentFetterId))
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("PhantomProject_UsePreparatoryPlan_Des_1");
			return;
		}
		ConfigData.SetFetterConfigRecommend(CurrentFetterId);
		foreach (PhantomManagerConfigNewSettingItem scrollItem in ScrollSetting.GetScrollItemList())
		{
			scrollItem.RefreshState(isEdit: true, needAnim: true);
		}
		ScrollingTipsController.Instance.ShowTipsByTextId("PhantomProject_OnePlanPreparatory_Des_2");
	}

	private PhantomManagerConfigNewSettingItem CreateSettingTitleItem()
	{
		return new PhantomManagerConfigNewSettingItem();
	}
}
