using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlRoleHandBookView : UiViewBase
{
	private enum EComponent
	{
		CaptionItem,
		RoleLayout,
		RoleLayoutItem,
		TxtRoleName,
		TxtOccupationType,
		TexOccupation,
		TexBagIcon,
		TxtDesc,
		TxtBagWeight,
		BackpackPanelItem,
		LockTipsItem,
		TxtRoleNameExtra,
		BtnMask,
		ItemTips,
		SprOccupationTypeBg,
		TexDecorate
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateItemTips_003Ed__42 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlRoleHandBookView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlRoleHandBookView dangoBrawlRoleHandBookView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					DangoBrawlItemTipsBase dangoBrawlItemTipsBase = (dangoBrawlRoleHandBookView.ItemTips = new DangoBrawlItemTipsBase());
					dangoBrawlRoleHandBookView.ItemTips.SetMaskAttach(dangoBrawlRoleHandBookView.GetButton(12));
					dangoBrawlRoleHandBookView.ItemTips.OnCombineInfoClick = dangoBrawlRoleHandBookView.OnItemTipsCombineInfoClick;
					UniTask val = dangoBrawlItemTipsBase.CreateThenShowByActorAsync(((UActorComponent)dangoBrawlRoleHandBookView.GetItem(13)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateItemTips_003Ed__42>(ref val2, ref this);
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
				dangoBrawlRoleHandBookView.ItemTips.SetTipsVisible(isVisible: false);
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
	private struct _003CInitRoleDangoActor_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlRoleHandBookView _003C_003E4__this;

		public DangoBrawlRole roleConfig;

		private int _003Cserial_003E5__2;

		private TsUiSceneDangoActor _003CdangoActor_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_019e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_020b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Expected Obj, but got Unknown
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlRoleHandBookView dangoBrawlRoleHandBookView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01ba;
				}
				_003Cserial_003E5__2 = ++dangoBrawlRoleHandBookView.RoleModelLoadSerial;
				dangoBrawlRoleHandBookView.DestroyRoleDangoActor();
				dangoBrawlRoleHandBookView.DestroyLoadingDangoActor();
				_003CdangoActor_003E5__3 = UiSceneManager.Instance.InitDangoActor(EUiModelUseWay.BrawlDango);
				dangoBrawlRoleHandBookView.LoadingDangoActor = _003CdangoActor_003E5__3;
				UiModelActorComponent uiModelActorComponent = _003CdangoActor_003E5__3.Model?.CheckGetComponent<UiModelActorComponent>();
				UiModelLoadComponent uiModelLoadComponent = _003CdangoActor_003E5__3.Model?.CheckGetComponent<UiModelLoadComponent>();
				UiDangoDataComponent uiDangoDataComponent = _003CdangoActor_003E5__3.Model?.CheckGetComponent<UiDangoDataComponent>();
				if (uiModelLoadComponent != null && uiDangoDataComponent != null)
				{
					uiDangoDataComponent.DangoId = roleConfig.Id;
					uiModelActorComponent?.SetTransformByTag("Born_Character");
					(_003CdangoActor_003E5__3.Model?.CheckGetComponent<UiModelDataComponent>())?.SetLoadingIconFollowState(state: true);
					(_003CdangoActor_003E5__3.Model?.CheckGetComponent<UiModelLoadingIconComponent>())?.SetLoadingOpen(isOpen: true);
					CustomPromise loadingPromise = new CustomPromise();
					uiModelLoadComponent.LoadModelByModelId(roleConfig.ModelId, waitMeshStreaming: true, () =>
					{
						loadingPromise.SetResult();
					});
					UniTask promise = loadingPromise.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitRoleDangoActor_003Ed__29>(ref val, ref this);
						return;
					}
					goto IL_01ba;
				}
				if (dangoBrawlRoleHandBookView.LoadingDangoActor == _003CdangoActor_003E5__3)
				{
					dangoBrawlRoleHandBookView.DestroyLoadingDangoActor();
				}
				goto end_IL_000e;
				IL_01ba:
				val.GetResult();
				if (_003Cserial_003E5__2 != dangoBrawlRoleHandBookView.RoleModelLoadSerial)
				{
					if (dangoBrawlRoleHandBookView.LoadingDangoActor == _003CdangoActor_003E5__3)
					{
						UiSceneManager.Instance.DestroyDangoActor(_003CdangoActor_003E5__3);
						dangoBrawlRoleHandBookView.LoadingDangoActor = null;
					}
				}
				else
				{
					dangoBrawlRoleHandBookView.LoadingDangoActor = null;
					dangoBrawlRoleHandBookView.RoleDangoActor = _003CdangoActor_003E5__3;
					dangoBrawlRoleHandBookView.PlayRoleDangoIdle(roleConfig);
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CdangoActor_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CdangoActor_003E5__3 = null;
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
	private struct _003COnBeforeStartAsync_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlRoleHandBookView _003C_003E4__this;

		private List<DangoBrawlRoleData> _003CroleDataList_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_016d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlRoleHandBookView CS_0024_003C_003E8__locals29 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (CS_0024_003C_003E8__locals29.OpenParam is DangoBrawlRoleViewOpenData dangoBrawlRoleViewOpenData)
					{
						CS_0024_003C_003E8__locals29.SelectRoleId = dangoBrawlRoleViewOpenData.RoleId.GetValueOrDefault();
					}
					CS_0024_003C_003E8__locals29.CaptionItem = new PopupCaptionItem(CS_0024_003C_003E8__locals29.GetItem(0));
					CS_0024_003C_003E8__locals29.CaptionItem.SetCloseCallBack(CS_0024_003C_003E8__locals29.OnCloseBtnClick);
					CS_0024_003C_003E8__locals29.RoleLayout = new GenericLayout<DangoBrawlRoleItem, DangoBrawlRoleData>((UUILayoutBase)(object)CS_0024_003C_003E8__locals29.GetHorizontalLayout(1), CS_0024_003C_003E8__locals29.CreateRoleItem);
					CS_0024_003C_003E8__locals29.BackpackPanel = new DangoBrawlOutBackpackPanel();
					CS_0024_003C_003E8__locals29.BackpackPanel.OnItemClick = CS_0024_003C_003E8__locals29.OnBackpackItemClick;
					CS_0024_003C_003E8__locals29.BackpackPanel.OnItemDeselect = CS_0024_003C_003E8__locals29.OnBackpackItemDeselect;
					CS_0024_003C_003E8__locals29.LockTipsItem = new FunctionalPanelConditionLock();
					_003CroleDataList_003E5__2 = CS_0024_003C_003E8__locals29.GetRoleDataList();
					UniTask val = UniTask.WhenAll(new UniTask[5]
					{
						CS_0024_003C_003E8__locals29.CaptionItem.CreateCaptionStateItem(CS_0024_003C_003E8__locals29.OnArchiveBtnClick),
						CS_0024_003C_003E8__locals29.RoleLayout.RefreshByDataAsync(_003CroleDataList_003E5__2),
						CS_0024_003C_003E8__locals29.BackpackPanel.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals29.GetItem(9)).GetOwner()),
						CS_0024_003C_003E8__locals29.LockTipsItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals29.GetItem(10)).GetOwner()),
						CS_0024_003C_003E8__locals29.CreateItemTips()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__19>(ref val2, ref this);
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
				CS_0024_003C_003E8__locals29.CaptionItem.SetHelpCallBack(CS_0024_003C_003E8__locals29.OnHelpBtnClick);
				int num2 = 0;
				if (CS_0024_003C_003E8__locals29.SelectRoleId > 0)
				{
					num2 = _003CroleDataList_003E5__2.FindIndex((DangoBrawlRoleData data) => data.RoleId == CS_0024_003C_003E8__locals29.SelectRoleId);
				}
				CS_0024_003C_003E8__locals29.SelectRoleIndex = ((num2 != -1) ? num2 : 0);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CroleDataList_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CroleDataList_003E5__2 = null;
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
	private struct _003CRefreshBackpackPanelAsync_003Ed__35 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlRoleHandBookView _003C_003E4__this;

		public int wobblePlateId;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlRoleHandBookView dangoBrawlRoleHandBookView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009a;
				}
				if (dangoBrawlRoleHandBookView.BackpackPanel != null)
				{
					dangoBrawlRoleHandBookView.BackpackPanel.SetGridSize(136f);
					dangoBrawlRoleHandBookView.BackpackPanel.SetIconScale(EDangoBrawlOutIconScale.Role);
					UniTask val2 = dangoBrawlRoleHandBookView.BackpackPanel.RefreshByWobblePlateId(wobblePlateId);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshBackpackPanelAsync_003Ed__35>(ref val, ref this);
						return;
					}
					goto IL_009a;
				}
				goto end_IL_000e;
				IL_009a:
				val.GetResult();
				int totalCost = dangoBrawlRoleHandBookView.BackpackPanel.GetTotalCost();
				LguiUtil.Instance.SetLocalTextNew(dangoBrawlRoleHandBookView.GetText(8), "DangoBrawlGeneral_CharCost", new _003C_003Ez__ReadOnlySingleElementList<object>(totalCost.ToString()));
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

	private const string DANGO_BRAWL_ROLE_SPAWN_POINT_CASE = "Born_Character";

	private const string DANGO_BRAWL_ROLE_LIGHT_CASE = "Born_CharacterLight";

	private PopupCaptionItem? CaptionItem;

	private GenericLayout<DangoBrawlRoleItem, DangoBrawlRoleData>? RoleLayout;

	private DangoBrawlOutBackpackPanel? BackpackPanel;

	private DangoBrawlItemTipsBase? ItemTips;

	private TsUiSceneDangoActor? RoleDangoActor;

	private TsUiSceneDangoActor? LoadingDangoActor;

	private int RoleModelLoadSerial;

	private FunctionalPanelConditionLock? LockTipsItem;

	private int SelectRoleId;

	private int SelectRoleIndex = -1;

	private ActivityDangoBrawlData ActivityData => ActivityDangoBrawlController.Instance.MyActivityData;

	private DangoBrawlOutGameData OutGameData => ActivityData.GetOutGameData();

	public DangoBrawlRoleHandBookView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 16;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		num2++;
		span[num2] = (6, typeof(UUITexture));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIText));
		num2++;
		span[num2] = (12, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUISprite));
		num2++;
		span[num2] = (15, typeof(UUITexture));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (12, new Action(OnClickMask));
		BtnBindInfo = list2;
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

	protected override void OnStart()
	{
		ActivityDangoBrawlController.Instance.RegisterTermHyperlink(GetText(7));
		UiViewSequence?.AddSequenceStartEvent("Start", OnViewStartSequence);
	}

	protected override void OnBeforeShow()
	{
		RoleLayout?.SelectGridProxy(SelectRoleIndex);
		List<DangoBrawlRoleData> roleDataList = GetRoleDataList();
		if (SelectRoleIndex >= 0 && SelectRoleIndex < roleDataList.Count)
		{
			RefreshAllInfo(roleDataList[SelectRoleIndex]);
		}
		DangoBrawlRoleItem dangoBrawlRoleItem = RoleLayout?.GetLayoutItemByIndex(SelectRoleIndex);
		if (dangoBrawlRoleItem != null)
		{
			MarkRoleItemRead(dangoBrawlRoleItem);
		}
		ActivityDangoBrawlController.Instance.TryPlayRoleUnlockQueue();
		SetRoleLightVisible(visible: true);
	}

	protected override void OnBeforeDestroy()
	{
		ActivityDangoBrawlController.Instance.UnRegisterTermHyperlink(GetText(7));
		RoleModelLoadSerial++;
		DestroyLoadingDangoActor();
		DestroyRoleDangoActor();
		SetRoleLightVisible(visible: false);
	}

	private void OnViewStartSequence(string _)
	{
		GenericLayout<DangoBrawlRoleItem, DangoBrawlRoleData>? roleLayout = RoleLayout;
		if (roleLayout != null)
		{
			UUIInturnAnimController? uiAnimController = roleLayout.GetUiAnimController();
			if (uiAnimController != null)
			{
				uiAnimController.Play("", -1, false);
			}
		}
	}

	private List<DangoBrawlRoleData> GetRoleDataList()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<DangoBrawlRole> roleConfigList = DangoBrawlConfig.Instance.GetRoleConfigList(ActivityData.Id);
		List<DangoBrawlRoleData> list = new List<DangoBrawlRoleData>();
		EPlayerGender playerGender = PlayerInfoModel.Instance.GetPlayerGender();
		foreach (DangoBrawlRole item in roleConfigList)
		{
			DangoBrawlRole current = item;
			EPlayerGender gender = (EPlayerGender)current.Gender;
			if (gender == playerGender || gender == EPlayerGender.None)
			{
				bool flag = OutGameData.IsRoleUnlocked(current.Id);
				list.Add(new DangoBrawlRoleData
				{
					RoleId = current.Id,
					SortIndex = current.SortIndex,
					IsUnlocked = flag,
					IsShowShadow = false,
					IsNew = (flag && ActivityData.HasNewRoleRedDot(current.Id))
				});
			}
		}
		list.Sort((DangoBrawlRoleData a, DangoBrawlRoleData b) => a.SortIndex.CompareTo(b.SortIndex));
		return list;
	}

	private DangoBrawlRoleItem CreateRoleItem()
	{
		return new DangoBrawlRoleItem
		{
			OnClickRole = OnClickRole
		};
	}

	private void MarkRoleItemRead(DangoBrawlRoleItem item)
	{
		DangoBrawlRoleData roleData = item.RoleData;
		if (roleData != null && (roleData.IsNew ?? false))
		{
			ActivityData.MarkNewRoleRead(roleData.RoleId);
			roleData.IsNew = false;
			item.SetNewVisible(visible: false);
		}
	}

	private void OnClickRole(DangoBrawlRoleItem item)
	{
		DangoBrawlRoleData roleData = item.RoleData;
		if (roleData != null)
		{
			UiViewSequence?.PlaySequence("Switch_L");
			SelectRoleIndex = item.GridIndex;
			SelectRoleId = roleData.RoleId;
			RoleLayout?.SelectGridProxy(item.GridIndex);
			RefreshAllInfo(roleData);
			MarkRoleItemRead(item);
		}
	}

	private void RefreshAllInfo(DangoBrawlRoleData roleData)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		ItemTips?.SetTipsVisible(isVisible: false);
		BackpackPanel?.ClearSelection();
		Nullable roleConfigById = DangoBrawlConfig.Instance.GetRoleConfigById(roleData.RoleId);
		if (!roleConfigById.HasValue)
		{
			return;
		}
		DangoBrawlConfig instance = DangoBrawlConfig.Instance;
		DangoBrawlRole value = roleConfigById.Value;
		Nullable occupationConfigById = instance.GetOccupationConfigById(value.OccupationId);
		if (occupationConfigById.HasValue)
		{
			DangoBrawlOccupation value2 = occupationConfigById.Value;
			SetTextureByPath(value2.Icon, GetTexture(5));
			value2 = occupationConfigById.Value;
			FColor color = FColor.FromHex(value2.Color);
			UUISprite? sprite = GetSprite(14);
			if (sprite != null)
			{
				((UUIItem)sprite).SetColor(color);
			}
			LguiUtil instance2 = LguiUtil.Instance;
			UUIText? text = GetText(4);
			value2 = occupationConfigById.Value;
			instance2.SetLocalTextNew(text, value2.Name);
		}
		LockTipsItem?.SetUiActive(!roleData.IsUnlocked);
		((UUIItem)GetTexture(15)).SetUIActive(roleData.IsUnlocked);
		FunctionalPanelConditionLock? lockTipsItem = LockTipsItem;
		if (lockTipsItem != null)
		{
			value = roleConfigById.Value;
			lockTipsItem.SetTextByTextId(value.UnlockCondDesc);
		}
		LguiUtil instance3 = LguiUtil.Instance;
		UUIText? text2 = GetText(3);
		value = roleConfigById.Value;
		instance3.SetLocalTextNew(text2, value.Name);
		LguiUtil instance4 = LguiUtil.Instance;
		UUIText? text3 = GetText(11);
		value = roleConfigById.Value;
		instance4.SetLocalTextNew(text3, value.Name);
		LguiUtil instance5 = LguiUtil.Instance;
		UUIText? text4 = GetText(7);
		value = roleConfigById.Value;
		instance5.SetLocalTextNew(text4, value.Desc);
		UniTaskExtensions.Forget(InitRoleDangoActor(roleConfigById.Value));
		value = roleConfigById.Value;
		RefreshBackpackPanel(value.WobblePlateId);
	}

	[AsyncStateMachine(typeof(_003CInitRoleDangoActor_003Ed__29))]
	private UniTask InitRoleDangoActor(DangoBrawlRole roleConfig)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitRoleDangoActor_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.roleConfig = roleConfig;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitRoleDangoActor_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void PlayRoleDangoIdle(DangoBrawlRole roleConfig)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		TsUiSceneDangoActor actor = RoleDangoActor;
		if (actor == null || string.IsNullOrEmpty(roleConfig.MontageIdle))
		{
			return;
		}
		UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith<UAnimMontage>(new LoadAsyncPromise<UAnimMontage>(roleConfig.MontageIdle, (EResourceLoadPriority)100).Promise, (Action<UAnimMontage>)((UAnimMontage montage) =>
		{
			if (montage != null && RoleDangoActor == actor)
			{
				actor.Model?.CheckGetComponent<UiModelAnimationComponent>()?.PlayMontage(montage);
			}
		})));
	}

	private void DestroyRoleDangoActor()
	{
		if (RoleDangoActor != null)
		{
			UiSceneManager.Instance.DestroyDangoActor(RoleDangoActor);
			RoleDangoActor = null;
		}
	}

	private void DestroyLoadingDangoActor()
	{
		if (LoadingDangoActor != null)
		{
			UiSceneManager.Instance.DestroyDangoActor(LoadingDangoActor);
			LoadingDangoActor = null;
		}
	}

	private void SetRoleLightVisible(bool visible)
	{
		AActor? actorByTag = UiSceneManager.Instance.GetActorByTag("Born_CharacterLight");
		if (actorByTag != null)
		{
			actorByTag.SetActorHiddenInGame(!visible);
		}
	}

	private void RefreshBackpackPanel(int wobblePlateId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(RefreshBackpackPanelAsync(wobblePlateId));
	}

	[AsyncStateMachine(typeof(_003CRefreshBackpackPanelAsync_003Ed__35))]
	private UniTask RefreshBackpackPanelAsync(int wobblePlateId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshBackpackPanelAsync_003Ed__35 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.wobblePlateId = wobblePlateId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshBackpackPanelAsync_003Ed__35>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnBackpackItemClick(DangoBrawlOutBackpackItemBase item)
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		UiViewSequence?.PlaySequence("Switch_R");
		if (ItemTips != null && item.MyItemData != null)
		{
			UniTaskExtensions.Forget(ItemTips.RefreshAndShow(new DangoBrawlItemTipsData
			{
				ItemId = item.MyItemData.MyConfigId,
				From = EDangoBrawlItemTipsFrom.Fixed,
				ShowCombine = true,
				ShowSell = false,
				OperationMode = EDangoBrawlTipsOperationMode.Selected
			}));
		}
	}

	private void OnItemTipsCombineInfoClick(DangoBrawlItemTipsData data)
	{
		UiManager.Instance.OpenView(EUiViewName.DangoBrawlCombineView, new DangoBrawlCombineViewOpenData
		{
			FocusConfigId = data.ItemId,
			AllowCombine = false,
			UseActData = false,
			ShowIntoSelf = true,
			ShowSelfIntoOther = true
		});
	}

	private void OnBackpackItemDeselect()
	{
		ItemTips?.SetTipsVisible(isVisible: false);
	}

	private void OnHelpBtnClick()
	{
		HelpController.Instance.OpenHelpById(652);
	}

	private void OnArchiveBtnClick()
	{
		HelpController.Instance.OpenHelpById(678);
	}

	private void OnCloseBtnClick()
	{
		CloseMe();
	}

	[AsyncStateMachine(typeof(_003CCreateItemTips_003Ed__42))]
	private UniTask CreateItemTips()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateItemTips_003Ed__42 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateItemTips_003Ed__42>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickMask()
	{
		ItemTips?.SetTipsVisible(isVisible: false);
		BackpackPanel?.ClearSelection();
	}
}
