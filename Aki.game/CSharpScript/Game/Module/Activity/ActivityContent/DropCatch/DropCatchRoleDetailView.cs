using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Gameplay.Views;
using CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Item;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch;

public class DropCatchRoleDetailView : UiViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DropCatchRoleDetailView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DropCatchRoleDetailView CS_0024_003C_003E8__locals18 = _003C_003E4__this;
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
						goto IL_0142;
					}
					CS_0024_003C_003E8__locals18.RoleView = new DropCatchGameplayRoleView();
					val2 = CS_0024_003C_003E8__locals18.RoleView.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals18.GetItem(9)).GetOwner());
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
				UActorComponent componentByClass = ((UActorComponent)CS_0024_003C_003E8__locals18.GetGridLayout(1)).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInturnAnimController.StaticClass()));
				CS_0024_003C_003E8__locals18.AnimationController = (UUIInturnAnimController?)(object)((componentByClass is UUIInturnAnimController) ? componentByClass : null);
				CS_0024_003C_003E8__locals18.SequencePlayer = new LevelSequencePlayer(CS_0024_003C_003E8__locals18.RootItem);
				CS_0024_003C_003E8__locals18.CaptionItem = new PopupCaptionItem();
				val2 = CS_0024_003C_003E8__locals18.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals18.GetItem(0)).GetOwner());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
					return;
				}
				goto IL_0142;
				IL_0142:
				val.GetResult();
				CS_0024_003C_003E8__locals18.CaptionItem.SetCloseCallBack(() =>
				{
					CS_0024_003C_003E8__locals18.CloseMe();
				});
				CS_0024_003C_003E8__locals18.RoleLayout = new GenericLayout<DropCatchRoleItem, IDropCatchRoleItemData>((UUILayoutBase)(object)CS_0024_003C_003E8__locals18.GetGridLayout(1), CS_0024_003C_003E8__locals18.InitRoleItem);
				CS_0024_003C_003E8__locals18.RoleInfoLayout = new GenericLayout<DropCatchRoleInfoItem, float>((UUILayoutBase)(object)CS_0024_003C_003E8__locals18.GetVerticalLayout(6), CS_0024_003C_003E8__locals18.InitRoleInfoItem);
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
	private struct _003CUpdateRoleInfo_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DropCatchRoleDetailView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DropCatchRoleDetailView dropCatchRoleDetailView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00bb;
				}
				if (dropCatchRoleDetailView.RoleView != null)
				{
					Nullable curRoleConfig = dropCatchRoleDetailView.GetCurRoleConfig();
					if (curRoleConfig.HasValue)
					{
						IDropCatchGameplayRoleViewParams dropCatchGameplayRoleViewParams = new IDropCatchGameplayRoleViewParams();
						DropCatchRole value = curRoleConfig.Value;
						dropCatchGameplayRoleViewParams.RoleId = value.Id;
						IDropCatchGameplayRoleViewParams openParam = dropCatchGameplayRoleViewParams;
						dropCatchRoleDetailView.RoleView.OpenParam = openParam;
						UniTask val2 = dropCatchRoleDetailView.RoleView.RefreshSpine();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateRoleInfo_003Ed__26>(ref val, ref this);
							return;
						}
						goto IL_00bb;
					}
				}
				goto end_IL_000e;
				IL_00bb:
				val.GetResult();
				dropCatchRoleDetailView.RoleView.PlayAnimation(EDropCatchRoleAnimState.IdleBowlLeft);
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

	private PopupCaptionItem? CaptionItem;

	private GenericLayout<DropCatchRoleItem, IDropCatchRoleItemData>? RoleLayout;

	private GenericLayout<DropCatchRoleInfoItem, float> RoleInfoLayout;

	private TimerHandle? CountdownTimerHandle;

	private UUIInturnAnimController? AnimationController;

	private LevelSequencePlayer? SequencePlayer;

	private int CurBookConfigId;

	private DropCatchGameplayRoleView? RoleView;

	private bool AlreadyPlayedListAnim;

	private const string ROME_ICON_PATH = "/Game/Aki/UI/UIResources/Common/Atlas/Num/Roman/RomanB/SP_RomanA0{0}.SP_RomanA0{1}";

	public DropCatchRoleDetailView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIGridLayout)),
			(2, typeof(UUIExtendToggle)),
			(3, typeof(UUISprite)),
			(4, typeof(UUIText)),
			(5, typeof(UUIText)),
			(6, typeof(UUIVerticalLayout)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem)),
			(11, typeof(UUITexture)),
			(12, typeof(UUIText))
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

	protected override void OnBeforeShow()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		DropCatchRoleDetailViewParams dropCatchRoleDetailViewParams = OpenParam as DropCatchRoleDetailViewParams;
		IReadOnlyList<DropCatchRoleBook> dropCatchRoleBookAll = DropCatchConfig.Instance.GetDropCatchRoleBookAll();
		CurBookConfigId = 0;
		if (dropCatchRoleBookAll != null && dropCatchRoleDetailViewParams != null)
		{
			foreach (DropCatchRoleBook item in dropCatchRoleBookAll)
			{
				DropCatchRoleBook current = item;
				if (current.RoleId == dropCatchRoleDetailViewParams.OpenRoleConfigId)
				{
					CurBookConfigId = current.Id;
					break;
				}
			}
		}
		UpdateRoleLayout();
		SetCurrentSelectedRoleDetail();
	}

	protected override void OnBeforeHide()
	{
		ClearCountdownTimer();
	}

	private Nullable GetCurBookConfig()
	{
		return DropCatchConfig.Instance.GetDropCatchRoleBookById(CurBookConfigId);
	}

	private Nullable GetCurRoleConfig()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		Nullable curBookConfig = GetCurBookConfig();
		if (!curBookConfig.HasValue)
		{
			return null;
		}
		DropCatchConfig instance = DropCatchConfig.Instance;
		int id;
		if (!curBookConfig.HasValue)
		{
			id = 0;
		}
		else
		{
			DropCatchRoleBook valueOrDefault = curBookConfig.GetValueOrDefault();
			id = valueOrDefault.RoleId;
		}
		return instance.GetDropCatchRoleById(id);
	}

	private DropCatchRoleItem InitRoleItem()
	{
		DropCatchRoleItem dropCatchRoleItem = new DropCatchRoleItem();
		dropCatchRoleItem.SetClickCallback(OnRoleItemClick);
		return dropCatchRoleItem;
	}

	private DropCatchRoleInfoItem InitRoleInfoItem()
	{
		return new DropCatchRoleInfoItem();
	}

	private void OnRoleItemClick(int configId, int index)
	{
		CurBookConfigId = configId;
		RoleLayout.SelectGridProxy(index);
		SetCurrentSelectedRoleDetail();
		SequencePlayer.PlayLevelSequenceByName("Switch");
	}

	private void UpdateRoleLayout()
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<DropCatchRoleBook> dropCatchRoleBookAll = DropCatchConfig.Instance.GetDropCatchRoleBookAll();
		List<IDropCatchRoleItemData> list = new List<IDropCatchRoleItemData>();
		int curIndex = 0;
		if (dropCatchRoleBookAll != null)
		{
			DropCatchActivityData dropCatchActivityData = ActivityModel.Instance.GetActivityById(DropCatchActivityController.Instance.ActivityId) as DropCatchActivityData;
			for (int i = 0; i < dropCatchRoleBookAll.Count; i++)
			{
				DropCatchRoleBook val = dropCatchRoleBookAll[i];
				if (CurBookConfigId == 0)
				{
					CurBookConfigId = val.Id;
				}
				if (val.Id == CurBookConfigId)
				{
					curIndex = i;
				}
				bool isUnlock = false;
				Nullable targetRoleLevelInfo = DropCatchConfig.Instance.GetTargetRoleLevelInfo(dropCatchActivityData.Id, val.RoleId);
				DropCatchGameplay value = targetRoleLevelInfo.Value;
				DropCatchLevelData? levelData = dropCatchActivityData.GetLevelData(value.Id);
				if (levelData != null && levelData.IsUnlock)
				{
					if (i > 0)
					{
						value = targetRoleLevelInfo.Value;
						DropCatchLevelData lastLevelData = dropCatchActivityData.GetLastLevelData(value.Id);
						if (lastLevelData != null && lastLevelData.HasAnyStar)
						{
							isUnlock = true;
						}
					}
					else
					{
						isUnlock = true;
					}
				}
				DropCatchRoleItemData item = new DropCatchRoleItemData
				{
					BookCfgId = val.Id,
					RoleCfgId = val.RoleId,
					IsUnlock = isUnlock
				};
				list.Add(item);
			}
		}
		RoleLayout.RefreshByData(list, () =>
		{
			RoleLayout.SelectGridProxy(curIndex);
			if (!AlreadyPlayedListAnim)
			{
				UUIInturnAnimController? animationController = AnimationController;
				if (animationController != null)
				{
					animationController.Play("Start", -1, false);
				}
				AlreadyPlayedListAnim = true;
			}
		});
	}

	private void SetCurrentSelectedRoleDetail()
	{
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		ClearCountdownTimer();
		IReadOnlyList<IDropCatchRoleItemData> datas = RoleLayout.GetDatas();
		IDropCatchRoleItemData dropCatchRoleItemData = null;
		if (datas != null)
		{
			foreach (IDropCatchRoleItemData item3 in datas)
			{
				if (item3.BookCfgId == CurBookConfigId)
				{
					dropCatchRoleItemData = item3;
					break;
				}
			}
		}
		if (dropCatchRoleItemData != null)
		{
			bool isUnlock = dropCatchRoleItemData.IsUnlock;
			if (isUnlock)
			{
				DropCatchActivityController.Instance.SetNewRoleClicked(dropCatchRoleItemData.RoleCfgId);
			}
			UUIItem? item = GetItem(10);
			if (item != null)
			{
				item.SetUIActive(!isUnlock);
			}
			UUIItem? item2 = GetItem(8);
			if (item2 != null)
			{
				item2.SetUIActive(isUnlock);
			}
			UUIItem val = ((ULGUIBehaviour)GetVerticalLayout(6)).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(isUnlock);
			}
			Nullable curBookConfig = GetCurBookConfig();
			if (curBookConfig.HasValue)
			{
				DropCatchRoleBook value = curBookConfig.Value;
				string text = value.Id.ToString();
				SetSpriteByPath(StringUtils.Format("/Game/Aki/UI/UIResources/Common/Atlas/Num/Roman/RomanB/SP_RomanA0{0}.SP_RomanA0{1}", new string[2] { text, text }), GetSprite(3), setSize: false);
			}
			if (isUnlock)
			{
				ShowUnlockDetail();
				return;
			}
			RefreshLockTips();
			ShowLockDetail();
		}
	}

	private void ShowUnlockDetail()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		Nullable curRoleConfig = GetCurRoleConfig();
		if (curRoleConfig.HasValue)
		{
			UUIText? text = GetText(4);
			DropCatchRole value;
			if (text != null)
			{
				value = curRoleConfig.Value;
				text.ShowTextNew(value.Name);
			}
			UniTaskExtensions.Forget(UpdateRoleInfo());
			UUIText? text2 = GetText(5);
			if (text2 != null)
			{
				value = curRoleConfig.Value;
				text2.ShowTextNew(value.Desc);
			}
			List<float> list = new List<float>();
			value = curRoleConfig.Value;
			if (value.GuideMoveSpeed > 0f)
			{
				value = curRoleConfig.Value;
				list.Add(value.GuideMoveSpeed);
			}
			value = curRoleConfig.Value;
			if (value.ReceiveRange != 0f)
			{
				value = curRoleConfig.Value;
				list.Add(value.ReceiveRange);
			}
			value = curRoleConfig.Value;
			if (value.GuideEnergyGetRate != 0f)
			{
				value = curRoleConfig.Value;
				list.Add(value.GuideEnergyGetRate);
			}
			RoleInfoLayout.RefreshByData(list);
		}
	}

	private void ShowLockDetail()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		Nullable curRoleConfig = GetCurRoleConfig();
		if (curRoleConfig.HasValue)
		{
			DropCatchRole value = curRoleConfig.Value;
			SetTextureByPath(value.SilhouettePath, GetTexture(11));
		}
		UUIText? text = GetText(4);
		if (text != null)
		{
			text.ShowTextNew("CoinCatch_Character_UnlockName");
		}
		UUIText? text2 = GetText(5);
		if (text2 != null)
		{
			text2.ShowTextNew("CoinCatch_Character_UnlockInfo");
		}
	}

	private void RefreshLockTips()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Expected Obj, but got Unknown
		if (!(ActivityModel.Instance.GetActivityById(DropCatchActivityController.Instance.ActivityId) is DropCatchActivityData dropCatchActivityData))
		{
			return;
		}
		Nullable curRoleConfig = GetCurRoleConfig();
		if (!curRoleConfig.HasValue)
		{
			return;
		}
		DropCatchConfig instance = DropCatchConfig.Instance;
		int id = dropCatchActivityData.Id;
		DropCatchRole value = curRoleConfig.Value;
		Nullable levelConfig = instance.GetTargetRoleLevelInfo(id, value.Id);
		if (!levelConfig.HasValue)
		{
			return;
		}
		object obj;
		DropCatchGameplay value2;
		if (dropCatchActivityData == null)
		{
			obj = null;
		}
		else
		{
			value2 = levelConfig.Value;
			obj = dropCatchActivityData.GetLevelData(value2.Id);
		}
		DropCatchLevelData dropCatchLevelData = (DropCatchLevelData)obj;
		if (dropCatchLevelData == null)
		{
			return;
		}
		double serverTime = TimeUtil.Instance.GetServerTime();
		double num = dropCatchLevelData.UnlockTime - serverTime;
		value2 = levelConfig.Value;
		UpdateUnlockText(value2.Id);
		if (num > 0.0)
		{
			CountdownTimerHandle = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)((float _) =>
			{
				//IL_000c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0011: Unknown result type (might be due to invalid IL or missing references)
				DropCatchRoleDetailView dropCatchRoleDetailView = this;
				DropCatchGameplay value3 = levelConfig.Value;
				dropCatchRoleDetailView.UpdateUnlockText(value3.Id);
			}), 1000f, 1f, (Stat)null, (string)null, true);
		}
	}

	private void UpdateUnlockText(int configId)
	{
		string levelUnlockHintText = (ActivityModel.Instance.GetActivityById(DropCatchActivityController.Instance.ActivityId) as DropCatchActivityData).GetLevelUnlockHintText(configId);
		if (levelUnlockHintText != null)
		{
			GetText(12).SetText(levelUnlockHintText, true);
		}
	}

	private void ClearCountdownTimer()
	{
		if (TimerSystem.GameplayTimeInstance.Has(CountdownTimerHandle))
		{
			TimerSystem.GameplayTimeInstance.Remove(CountdownTimerHandle);
		}
		CountdownTimerHandle = null;
	}

	[AsyncStateMachine(typeof(_003CUpdateRoleInfo_003Ed__26))]
	private UniTask UpdateRoleInfo()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CUpdateRoleInfo_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUpdateRoleInfo_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
