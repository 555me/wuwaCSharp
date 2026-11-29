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

public class DangoBrawlRoleView : UiViewBase
{
	private enum EComponent
	{
		CaptionItem,
		TexLevelTitleIcon,
		TxtLevelType,
		TxtLevelName,
		BtnLevelDetail,
		RoleLayout,
		RoleLayoutItem,
		TxtRoleName,
		TxtOccupationType,
		TexOccupation,
		TexBagIcon,
		TxtDesc,
		TxtBagWeight,
		BackpackPanelItem,
		BtnEnter,
		TxtRoleNameExtra,
		BtnMask,
		ItemTips,
		SprOccupationTypeBg
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateItemTips_003Ed__37 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlRoleView _003C_003E4__this;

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
			DangoBrawlRoleView dangoBrawlRoleView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					DangoBrawlItemTipsBase dangoBrawlItemTipsBase = (dangoBrawlRoleView.ItemTips = new DangoBrawlItemTipsBase());
					dangoBrawlRoleView.ItemTips.SetMaskAttach(dangoBrawlRoleView.GetButton(16));
					dangoBrawlRoleView.ItemTips.OnCombineInfoClick = dangoBrawlRoleView.OnItemTipsCombineInfoClick;
					UniTask val = dangoBrawlItemTipsBase.CreateThenShowByActorAsync(((UActorComponent)dangoBrawlRoleView.GetItem(17)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateItemTips_003Ed__37>(ref val2, ref this);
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
				dangoBrawlRoleView.ItemTips.SetTipsVisible(isVisible: false);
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
	private struct _003CInitRoleDangoActor_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlRoleView _003C_003E4__this;

		public DangoBrawlRole roleConfig;

		private int _003Cserial_003E5__2;

		private TsUiSceneDangoActor _003CdangoActor_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0180: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Expected Obj, but got Unknown
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlRoleView dangoBrawlRoleView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0197;
				}
				_003Cserial_003E5__2 = ++dangoBrawlRoleView.RoleModelLoadSerial;
				dangoBrawlRoleView.DestroyRoleDangoActor();
				dangoBrawlRoleView.DestroyLoadingDangoActor();
				_003CdangoActor_003E5__3 = UiSceneManager.Instance.InitDangoActor(EUiModelUseWay.BrawlDango);
				dangoBrawlRoleView.LoadingDangoActor = _003CdangoActor_003E5__3;
				UiModelActorComponent uiModelActorComponent = _003CdangoActor_003E5__3.Model.CheckGetComponent<UiModelActorComponent>();
				UiModelLoadComponent uiModelLoadComponent = _003CdangoActor_003E5__3.Model.CheckGetComponent<UiModelLoadComponent>();
				UiDangoDataComponent uiDangoDataComponent = _003CdangoActor_003E5__3.Model.CheckGetComponent<UiDangoDataComponent>();
				if (uiModelLoadComponent != null && uiDangoDataComponent != null)
				{
					uiDangoDataComponent.DangoId = roleConfig.Id;
					uiModelActorComponent?.SetTransformByTag("Born_Character");
					_003CdangoActor_003E5__3.Model.CheckGetComponent<UiModelDataComponent>()?.SetLoadingIconFollowState(state: true);
					_003CdangoActor_003E5__3.Model.CheckGetComponent<UiModelLoadingIconComponent>()?.SetLoadingOpen(isOpen: true);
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
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitRoleDangoActor_003Ed__30>(ref val, ref this);
						return;
					}
					goto IL_0197;
				}
				if (dangoBrawlRoleView.LoadingDangoActor == _003CdangoActor_003E5__3)
				{
					dangoBrawlRoleView.DestroyLoadingDangoActor();
				}
				goto end_IL_000e;
				IL_0197:
				val.GetResult();
				if (_003Cserial_003E5__2 != dangoBrawlRoleView.RoleModelLoadSerial)
				{
					if (dangoBrawlRoleView.LoadingDangoActor == _003CdangoActor_003E5__3)
					{
						UiSceneManager.Instance.DestroyDangoActor(_003CdangoActor_003E5__3);
						dangoBrawlRoleView.LoadingDangoActor = null;
					}
				}
				else
				{
					dangoBrawlRoleView.LoadingDangoActor = null;
					dangoBrawlRoleView.RoleDangoActor = _003CdangoActor_003E5__3;
					dangoBrawlRoleView.PlayRoleDangoIdle(roleConfig);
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
	private struct _003COnBeforeStartAsync_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlRoleView _003C_003E4__this;

		private List<DangoBrawlRoleData> _003CroleDataList_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01af: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_017f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0194: Unknown result type (might be due to invalid IL or missing references)
			//IL_0196: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlRoleView CS_0024_003C_003E8__locals30 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (CS_0024_003C_003E8__locals30.OpenParam is DangoBrawlRoleViewOpenData dangoBrawlRoleViewOpenData)
					{
						CS_0024_003C_003E8__locals30.SelectLevelId = dangoBrawlRoleViewOpenData.LevelId.GetValueOrDefault();
						CS_0024_003C_003E8__locals30.SelectRoleId = dangoBrawlRoleViewOpenData.RoleId.GetValueOrDefault();
						CS_0024_003C_003E8__locals30.IfReturnToLevelView = dangoBrawlRoleViewOpenData.IfReturnToLevelView;
					}
					((ULGUIBehaviour)CS_0024_003C_003E8__locals30.GetButton(14)).RootUIComp.Get().SetUIActive(true);
					CS_0024_003C_003E8__locals30.CaptionItem = new PopupCaptionItem(CS_0024_003C_003E8__locals30.GetItem(0));
					CS_0024_003C_003E8__locals30.CaptionItem.SetCloseCallBack(CS_0024_003C_003E8__locals30.OnCloseBtnClick);
					CS_0024_003C_003E8__locals30.RoleLayout = new GenericLayout<DangoBrawlRoleItem, DangoBrawlRoleData>((UUILayoutBase)(object)CS_0024_003C_003E8__locals30.GetHorizontalLayout(5), CS_0024_003C_003E8__locals30.CreateRoleItem);
					CS_0024_003C_003E8__locals30.BackpackPanel = new DangoBrawlOutBackpackPanel();
					CS_0024_003C_003E8__locals30.BackpackPanel.OnItemClick = CS_0024_003C_003E8__locals30.OnBackpackItemClick;
					CS_0024_003C_003E8__locals30.BackpackPanel.OnItemDeselect = CS_0024_003C_003E8__locals30.OnBackpackItemDeselect;
					_003CroleDataList_003E5__2 = CS_0024_003C_003E8__locals30.GetRoleDataList();
					UniTask val = UniTask.WhenAll(new UniTask[4]
					{
						CS_0024_003C_003E8__locals30.CaptionItem.CreateCaptionStateItem(CS_0024_003C_003E8__locals30.OnArchiveBtnClick),
						CS_0024_003C_003E8__locals30.BackpackPanel.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals30.GetItem(13)).GetOwner()),
						CS_0024_003C_003E8__locals30.RoleLayout.RefreshByDataAsync(_003CroleDataList_003E5__2),
						CS_0024_003C_003E8__locals30.CreateItemTips()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__20>(ref val2, ref this);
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
				CS_0024_003C_003E8__locals30.CaptionItem.SetHelpCallBack(CS_0024_003C_003E8__locals30.OnHelpBtnClick);
				int num2 = 0;
				if (CS_0024_003C_003E8__locals30.SelectRoleId > 0)
				{
					num2 = _003CroleDataList_003E5__2.FindIndex((DangoBrawlRoleData data) => data.RoleId == CS_0024_003C_003E8__locals30.SelectRoleId);
				}
				else
				{
					CS_0024_003C_003E8__locals30.SelectRoleId = _003CroleDataList_003E5__2[0].RoleId;
				}
				CS_0024_003C_003E8__locals30.SelectRoleIndex = ((num2 != -1) ? num2 : 0);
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
	private struct _003CRefreshBackpackPanelAsync_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlRoleView _003C_003E4__this;

		public int wobblePlateId;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlRoleView dangoBrawlRoleView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009d;
				}
				if (dangoBrawlRoleView.BackpackPanel != null)
				{
					dangoBrawlRoleView.BackpackPanel.SetGridSize(136f);
					dangoBrawlRoleView.BackpackPanel.SetIconScale(EDangoBrawlOutIconScale.Role);
					UniTask val2 = dangoBrawlRoleView.BackpackPanel.RefreshByWobblePlateId(wobblePlateId);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshBackpackPanelAsync_003Ed__36>(ref val, ref this);
						return;
					}
					goto IL_009d;
				}
				goto end_IL_000e;
				IL_009d:
				val.GetResult();
				int totalCost = dangoBrawlRoleView.BackpackPanel.GetTotalCost();
				LguiUtil.Instance.SetLocalTextNew(dangoBrawlRoleView.GetText(12), "DangoBrawlGeneral_CharCost", new _003C_003Ez__ReadOnlySingleElementList<object>(totalCost.ToString()));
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

	private int SelectLevelId;

	private int SelectRoleId;

	private int SelectRoleIndex = -1;

	private bool IfReturnToLevelView;

	private ActivityDangoBrawlData ActivityData => ActivityDangoBrawlController.Instance.MyActivityData;

	private DangoBrawlOutGameData OutGameData => ActivityData.GetOutGameData();

	public DangoBrawlRoleView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 19;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUITexture));
		num2++;
		span[num2] = (10, typeof(UUITexture));
		num2++;
		span[num2] = (11, typeof(UUIText));
		num2++;
		span[num2] = (12, typeof(UUIText));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (15, typeof(UUIText));
		num2++;
		span[num2] = (16, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		num2++;
		span[num2] = (18, typeof(UUISprite));
		ComponentRegisterInfos = list;
		num2 = 3;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action(OnBtnClickLevelDetail));
		num++;
		span2[num] = (14, new Action(OnBtnClickEnter));
		num++;
		span2[num] = (16, new Action(OnBtnClickMask));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__20))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		ActivityDangoBrawlController.Instance.RegisterTermHyperlink(GetText(11));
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
		if (SelectLevelId > 0 && ActivityData.HasNewLevelRedDot(SelectLevelId))
		{
			ActivityData.MarkNewLevelRead(SelectLevelId);
		}
		ActivityDangoBrawlController.Instance.TryPlayRoleUnlockQueue();
		SetRoleLightVisible(visible: true);
	}

	protected override void OnBeforeDestroy()
	{
		ActivityDangoBrawlController.Instance.UnRegisterTermHyperlink(GetText(11));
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
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		Nullable challengeConfigById = DangoBrawlConfig.Instance.GetChallengeConfigById(SelectLevelId);
		IReadOnlyList<DangoBrawlRole> roleConfigList = DangoBrawlConfig.Instance.GetRoleConfigList(ActivityData.Id);
		List<DangoBrawlRoleData> list = new List<DangoBrawlRoleData>();
		EPlayerGender playerGender = PlayerInfoModel.Instance.GetPlayerGender();
		foreach (DangoBrawlRole item2 in roleConfigList)
		{
			DangoBrawlRole current = item2;
			EPlayerGender gender = (EPlayerGender)current.Gender;
			if ((gender == playerGender || gender == EPlayerGender.None) && OutGameData.IsRoleUnlocked(current.Id))
			{
				DangoBrawlRoleData dangoBrawlRoleData = new DangoBrawlRoleData
				{
					RoleId = current.Id,
					SortIndex = current.SortIndex,
					IsUnlocked = true
				};
				int value2;
				if (challengeConfigById.HasValue)
				{
					DangoBrawlChallenge value = challengeConfigById.Value;
					value2 = (NoLinq.Contains<int>(value.GetRecommendRoleIdBytes(), current.Id) ? 1 : 0);
				}
				else
				{
					value2 = 0;
				}
				dangoBrawlRoleData.IsRecommend = (byte)value2 != 0;
				dangoBrawlRoleData.IsShowShadow = true;
				dangoBrawlRoleData.IsNew = ActivityData.HasNewRoleRedDot(current.Id);
				DangoBrawlRoleData item = dangoBrawlRoleData;
				list.Add(item);
			}
		}
		NoLinq.SortStable<DangoBrawlRoleData>(list, (Comparison<DangoBrawlRoleData>)((DangoBrawlRoleData left, DangoBrawlRoleData right) =>
		{
			int num = (right.IsRecommend == true).CompareTo(left.IsRecommend == true);
			return (num == 0) ? left.SortIndex.CompareTo(right.SortIndex) : num;
		}));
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
		if (roleData != null && roleData.IsUnlocked)
		{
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
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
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
		if (SelectLevelId > 0)
		{
			Nullable challengeConfigById = DangoBrawlConfig.Instance.GetChallengeConfigById(SelectLevelId);
			if (challengeConfigById.HasValue)
			{
				DangoBrawlChallenge value2 = challengeConfigById.Value;
				bool flag = value2.Mode == 1;
				string resourceId = (flag ? "T_DangoBrawlLevelSmallBg_Normal" : "T_DangoBrawlLevelSmallBg_Adventure");
				string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
				string text = (flag ? "6BCFDB" : "f5c7ff");
				string textStringId = (flag ? "DangoBrawlGeneral_1002" : "DangoBrawlGeneral_1003");
				SetTextureByPath(resourcePath, GetTexture(1));
				((UUIItem)GetText(2)).SetColor(FColor.FromHex(text));
				LguiUtil.Instance.SetLocalTextNew(GetText(2), textStringId);
				LguiUtil instance2 = LguiUtil.Instance;
				UUIText? text2 = GetText(3);
				value2 = challengeConfigById.Value;
				instance2.SetLocalTextNew(text2, value2.Name);
			}
		}
		if (occupationConfigById.HasValue)
		{
			DangoBrawlOccupation value3 = occupationConfigById.Value;
			SetTextureByPath(value3.Icon, GetTexture(9));
			value3 = occupationConfigById.Value;
			FColor color = FColor.FromHex(value3.Color);
			UUISprite? sprite = GetSprite(18);
			if (sprite != null)
			{
				((UUIItem)sprite).SetColor(color);
			}
			LguiUtil instance3 = LguiUtil.Instance;
			UUIText? text3 = GetText(8);
			value3 = occupationConfigById.Value;
			instance3.SetLocalTextNew(text3, value3.Name);
		}
		LguiUtil instance4 = LguiUtil.Instance;
		UUIText? text4 = GetText(15);
		value = roleConfigById.Value;
		instance4.SetLocalTextNew(text4, value.Name);
		LguiUtil instance5 = LguiUtil.Instance;
		UUIText? text5 = GetText(7);
		value = roleConfigById.Value;
		instance5.SetLocalTextNew(text5, value.Name);
		LguiUtil instance6 = LguiUtil.Instance;
		UUIText? text6 = GetText(11);
		value = roleConfigById.Value;
		instance6.SetLocalTextNew(text6, value.Desc);
		UniTaskExtensions.Forget(InitRoleDangoActor(roleConfigById.Value));
		value = roleConfigById.Value;
		RefreshBackpackPanel(value.WobblePlateId);
	}

	[AsyncStateMachine(typeof(_003CInitRoleDangoActor_003Ed__30))]
	private UniTask InitRoleDangoActor(DangoBrawlRole roleConfig)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitRoleDangoActor_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.roleConfig = roleConfig;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitRoleDangoActor_003Ed__30>(ref obj);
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
				actor.Model.CheckGetComponent<UiModelAnimationComponent>()?.PlayMontage(montage);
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

	[AsyncStateMachine(typeof(_003CRefreshBackpackPanelAsync_003Ed__36))]
	private UniTask RefreshBackpackPanelAsync(int wobblePlateId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshBackpackPanelAsync_003Ed__36 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.wobblePlateId = wobblePlateId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshBackpackPanelAsync_003Ed__36>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateItemTips_003Ed__37))]
	private UniTask CreateItemTips()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateItemTips_003Ed__37 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateItemTips_003Ed__37>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnBackpackItemClick(DangoBrawlOutBackpackItemBase item)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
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
		if (IfReturnToLevelView)
		{
			DangoBrawlLevelData levelData = OutGameData.GetLevelData(SelectLevelId);
			DangoBrawlLevelViewOpenData param = new DangoBrawlLevelViewOpenData
			{
				LevelId = SelectLevelId,
				IsNormalMode = (levelData?.IsNormalMode ?? true),
				IfReturnToMainView = true
			};
			TOpenViewCallBack finishCallback = (bool _, int _) =>
			{
				CloseMe();
			};
			UiManager.Instance.OpenView(EUiViewName.DangoBrawlLevelView, param, finishCallback);
		}
		else
		{
			CloseMe();
		}
	}

	private void OnBtnClickLevelDetail()
	{
		UiManager.Instance.OpenView(EUiViewName.DangoBrawlLevelDetailView, new DangoBrawlLevelDetailViewOpenData
		{
			LevelId = SelectLevelId,
			RetryCount = 0
		});
	}

	private void OnBtnClickEnter()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		int selectLevelId = SelectLevelId;
		int selectRoleId = SelectRoleId;
		bool isEnterSave = OutGameData.GetIsEnterSave();
		UniTaskExtensions.Forget<bool>(ActivityDangoBrawlController.Instance.RequestEnterInstanceDungeon(selectLevelId, isEnterSave, selectRoleId));
	}

	private void OnBtnClickMask()
	{
		ItemTips?.SetTipsVisible(isVisible: false);
		BackpackPanel?.ClearSelection();
	}
}
