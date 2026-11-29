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

public class DangoAbyssRankView : UiViewBase
{
	private class EComponent
	{
		public const int SingleRankTabToggle = 0;

		public const int OnlineRankTabToggle = 1;

		public const int LevelText = 2;

		public const int RankScroller = 3;

		public const int RankScrollerItem = 4;

		public const int ButtonLeft = 5;

		public const int ButtonRight = 6;

		public const int CloseBtn = 7;

		public const int SelfRankItem = 8;

		public const int AnonymousToggle = 9;

		public const int TurnAnimationItem = 10;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CChangeToggleByRequest_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoAbyssRankView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoAbyssRankView dangoAbyssRankView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					AbyssInst value = dangoAbyssRankView.OpenData.DangoAbyssData[dangoAbyssRankView.CurrentPage].GetConfig().Value;
					int id = value.Id;
					bool challengeAnonymousNameState = DangoAbyssModel.Instance.GetChallengeAnonymousNameState(id);
					val = DangoAbyssController.Instance.RequestSetAbyssShowName(id, !challengeAnonymousNameState).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CChangeToggleByRequest_003Ed__17>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				if (val.GetResult())
				{
					dangoAbyssRankView.RefreshAnonymousToggle();
					dangoAbyssRankView.RefreshRankLayout(dangoAbyssRankView.CurrentMode == ERankMode.Online);
				}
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
	private struct _003CInitOwnRankItem_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoAbyssRankView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoAbyssRankView dangoAbyssRankView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					dangoAbyssRankView.OwnRankItem = new DangoAbyssRankItem(isShowInBottom: true);
					UniTask val = dangoAbyssRankView.OwnRankItem.CreateThenShowByActorAsync(((UActorComponent)dangoAbyssRankView.GetItem(8)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitOwnRankItem_003Ed__19>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoAbyssRankView _003C_003E4__this;

		private int _003CactivityId_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_01be: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoAbyssRankView dangoAbyssRankView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					_003CactivityId_003E5__2 = DangoAbyssModel.Instance.GetCurrentOpenAbyssActivityData()?.Id ?? 0;
					if (_003CactivityId_003E5__2 > 0)
					{
						val2 = DangoAbyssController.Instance.RequestAbyssRankList(_003CactivityId_003E5__2);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val, ref this);
							return;
						}
						goto IL_00aa;
					}
					goto IL_011a;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00aa;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0113;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0113:
					val.GetResult();
					goto IL_011a;
					IL_00aa:
					val.GetResult();
					val2 = DangoAbyssController.Instance.RequestAbyssSelfRank(_003CactivityId_003E5__2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val, ref this);
						return;
					}
					goto IL_0113;
					IL_011a:
					val2 = dangoAbyssRankView.InitOwnRankItem();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val, ref this);
						return;
					}
					break;
				}
				val.GetResult();
				dangoAbyssRankView.InitRankScroll();
				UUIExtendToggle? extendToggle = dangoAbyssRankView.GetExtendToggle(9);
				if (extendToggle != null)
				{
					extendToggle.CanExecuteChange.Bind((Func<bool>)dangoAbyssRankView.CanToggleExecuteChange);
				}
				UUIItem? item = dangoAbyssRankView.GetItem(10);
				object obj;
				if (item == null)
				{
					obj = null;
				}
				else
				{
					AActor owner = ((UActorComponent)item).GetOwner();
					obj = ((owner != null) ? owner.K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInturnAnimController.StaticClass())) : null);
				}
				TArray<UActorComponent> val3 = (TArray<UActorComponent>)obj;
				if (val3 != null)
				{
					for (int i = 0; i < val3.Num(); i++)
					{
						UActorComponent val4 = val3.Get(i);
						UUIInturnAnimController val5 = (UUIInturnAnimController)(object)((val4 is UUIInturnAnimController) ? val4 : null);
						if (val5.AnimName == "PreRight")
						{
							dangoAbyssRankView.AttributeTurnAniComponentR = val5;
							dangoAbyssRankView.AttributeTurnAniComponentR.PlayFromIndex = 1;
						}
						if (val5.AnimName == "PreLeft")
						{
							dangoAbyssRankView.AttributeTurnAniComponentL = val5;
							dangoAbyssRankView.AttributeTurnAniComponentL.PlayFromIndex = 1;
						}
					}
				}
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
	private struct _003CRefreshRankLayout_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoAbyssRankView _003C_003E4__this;

		public bool onlineState;

		public Action finishCall;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoAbyssRankView dangoAbyssRankView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					AbyssInst value = dangoAbyssRankView.OpenData.DangoAbyssData[dangoAbyssRankView.CurrentPage].GetConfig().Value;
					int id = value.Id;
					dangoAbyssRankView.ChallengeRankData?.RefreshAllPassDataRank(id);
					AbyssChallengeInfo[] rankDataListByOnlineType = dangoAbyssRankView.ChallengeRankData.GetRankDataListByOnlineType(onlineState);
					bool targetRootComponentActive = rankDataListByOnlineType.Length != 0;
					dangoAbyssRankView.RankScroll.SetTargetRootComponentActive(targetRootComponentActive);
					if (rankDataListByOnlineType.Length == 0)
					{
						goto IL_0136;
					}
					List<DangoRankItemData> list = new List<DangoRankItemData>();
					AbyssChallengeInfo[] array = rankDataListByOnlineType;
					foreach (AbyssChallengeInfo abyssChallengeInfo in array)
					{
						list.Add(new DangoRankItemData
						{
							AbyssChallengeInfo = abyssChallengeInfo
						});
					}
					UniTask val = dangoAbyssRankView.RankScroll.RefreshByDataAsync(list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshRankLayout_003Ed__32>(ref val2, ref this);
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
				finishCall?.Invoke();
				goto IL_0136;
				IL_0136:
				AbyssChallengeInfo selfRankDataByTabType = dangoAbyssRankView.ChallengeRankData.GetSelfRankDataByTabType(onlineState);
				DangoRankItemData data = new DangoRankItemData
				{
					AbyssChallengeInfo = selfRankDataByTabType
				};
				dangoAbyssRankView.OwnRankItem.Refresh(data, isSelected: false, 0, ifRankData: false);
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

	private const int CD = 1000;

	private DangoAbyssRankData OpenData;

	private AbyssRankChallengeInfo? ChallengeRankData;

	private ERankMode CurrentMode;

	private int CurrentPage;

	private int MaxPage;

	private LoopScrollView<DangoAbyssRankItem, DangoRankItemData> RankScroll;

	private DangoAbyssRankItem OwnRankItem;

	private long LastChangeToggleTime;

	private UUIInturnAnimController? AttributeTurnAniComponentR;

	private UUIInturnAnimController? AttributeTurnAniComponentL;

	public DangoAbyssRankView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 11;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 5;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnSingleRankTabToggleClick));
		num++;
		span2[num] = (1, new Action<EToggleState>(OnOnlineRankTabToggleClick));
		num++;
		span2[num] = (5, new Action(OnButtonLeftClick));
		num++;
		span2[num] = (6, new Action(OnButtonRightClick));
		num++;
		span2[num] = (7, new Action(OnCloseBtnClick));
		BtnBindInfo = list2;
	}

	public override bool GetBgmSwitch()
	{
		return !DangoAbyssModel.Instance.CheckIfInSmallWorldInstance();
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

	private bool CanToggleExecuteChange()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		if (DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() - LastChangeToggleTime < 1000)
		{
			return false;
		}
		LastChangeToggleTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
		ChangeToggleByRequest();
		return false;
	}

	[AsyncStateMachine(typeof(_003CChangeToggleByRequest_003Ed__17))]
	private UniTask ChangeToggleByRequest()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CChangeToggleByRequest_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CChangeToggleByRequest_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnCloseBtnClick()
	{
		CloseMe();
	}

	[AsyncStateMachine(typeof(_003CInitOwnRankItem_003Ed__19))]
	private UniTask InitOwnRankItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitOwnRankItem_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitOwnRankItem_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitRankScroll()
	{
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(3);
		AActor owner = ((UActorComponent)GetItem(4)).GetOwner();
		RankScroll = new LoopScrollView<DangoAbyssRankItem, DangoRankItemData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), InitRankItem);
	}

	private DangoAbyssRankItem InitRankItem()
	{
		return new DangoAbyssRankItem(isShowInBottom: false);
	}

	private void OnSingleRankTabToggleClick(EToggleState toggleState)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		CurrentMode = ERankMode.Single;
		RefreshToggleByCurrentMode();
		RefreshRankLayout(onlineState: false);
	}

	private void OnOnlineRankTabToggleClick(EToggleState toggleState)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		CurrentMode = ERankMode.Online;
		RefreshToggleByCurrentMode();
		RefreshRankLayout(CurrentMode == ERankMode.Online);
	}

	private void RefreshToggleByCurrentMode()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(CurrentMode == ERankMode.Single);
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState(val, false, false, false);
		}
		EToggleState val2 = (EToggleState)(CurrentMode == ERankMode.Online);
		UUIExtendToggle? extendToggle2 = GetExtendToggle(1);
		if (extendToggle2 != null)
		{
			extendToggle2.SetToggleState(val2, false, false, false);
		}
	}

	private void OnButtonLeftClick()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		CurrentPage = Math.Max(CurrentPage - 1, 0);
		RefreshButtonState();
		RefreshLevelText();
		RefreshRankLayout(CurrentMode == ERankMode.Online, () =>
		{
			UUIInturnAnimController? attributeTurnAniComponentL = AttributeTurnAniComponentL;
			if (attributeTurnAniComponentL != null)
			{
				attributeTurnAniComponentL.Play("", -1, false);
			}
		});
		RefreshAnonymousToggle();
	}

	private void OnButtonRightClick()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		CurrentPage = Math.Min(CurrentPage + 1, MaxPage);
		RefreshButtonState();
		RefreshLevelText();
		RefreshRankLayout(CurrentMode == ERankMode.Online, () =>
		{
			UUIInturnAnimController? attributeTurnAniComponentR = AttributeTurnAniComponentR;
			if (attributeTurnAniComponentR != null)
			{
				attributeTurnAniComponentR.Play("", -1, false);
			}
		});
		RefreshAnonymousToggle();
	}

	private void RefreshButtonState()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		bool uIActive = CurrentPage > 0;
		UUIButtonComponent? button = GetButton(5);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(uIActive);
		}
		bool uIActive2 = CurrentPage < MaxPage;
		UUIButtonComponent? button2 = GetButton(6);
		if (button2 != null)
		{
			((ULGUIBehaviour)button2).RootUIComp.Get().SetUIActive(uIActive2);
		}
	}

	protected override void OnBeforeShow()
	{
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		OpenData = OpenParam as DangoAbyssRankData;
		ChallengeRankData = DangoAbyssModel.Instance.GetChallengeRankInfo();
		MaxPage = OpenData.DangoAbyssData.Length - 1;
		int num = OpenData.DangoAbyssData.Length;
		for (int i = 0; i < num; i++)
		{
			Nullable config = OpenData.DangoAbyssData[i].GetConfig();
			int? num2;
			if (!config.HasValue)
			{
				num2 = null;
			}
			else
			{
				AbyssInst valueOrDefault = config.GetValueOrDefault();
				num2 = valueOrDefault.Id;
			}
			if (num2 == OpenData.OpenChallengeId)
			{
				CurrentPage = i;
				break;
			}
		}
		InitMode();
		RefreshRankLayout(CurrentMode == ERankMode.Online);
		RefreshLevelText();
		RefreshButtonState();
		RefreshAnonymousToggle();
	}

	private void RefreshAnonymousToggle()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(9);
		AbyssInst value = OpenData.DangoAbyssData[CurrentPage].GetConfig().Value;
		int id = value.Id;
		extendToggle.SetToggleStateForce((EToggleState)(!DangoAbyssModel.Instance.GetChallengeAnonymousNameState(id)), false, false, false);
	}

	private void InitMode()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		AbyssInst value = OpenData.DangoAbyssData[CurrentPage].GetConfig().Value;
		int id = value.Id;
		ChallengeRankData?.RefreshAllPassDataRank(id);
		bool flag = ChallengeRankData.IsOwnSingleBestScore(id);
		CurrentMode = ((!flag) ? ERankMode.Online : ERankMode.Single);
		RefreshToggleByCurrentMode();
	}

	private void RefreshLevelText()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		AbyssInst value = OpenData.DangoAbyssData[CurrentPage].GetConfig().Value;
		string title = value.Title;
		LguiUtil.Instance.SetLocalTextNew(GetText(2), title);
	}

	[AsyncStateMachine(typeof(_003CRefreshRankLayout_003Ed__32))]
	private UniTask RefreshRankLayout(bool onlineState, Action? finishCall = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshRankLayout_003Ed__32 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.onlineState = onlineState;
		obj.finishCall = finishCall;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshRankLayout_003Ed__32>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
