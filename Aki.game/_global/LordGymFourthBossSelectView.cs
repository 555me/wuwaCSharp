using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class LordGymFourthBossSelectView : UiViewBase
{
	private class EComponent
	{
		public const int CaptionItem = 0;

		public const int LordEntranceScrollView = 1;

		public const int LordEntranceLoopItem = 2;

		public const int ConfirmButton = 3;

		public const int Content = 4;

		public const int ArtTextBossNum = 5;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitSelectAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LordGymFourthBossSelectView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LordGymFourthBossSelectView lordGymFourthBossSelectView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					int num2 = 0;
					int num3 = 0;
					if (LordGymModel.Instance.EntranceEntityId > 0 && UiSceneManager.Instance.HasLordSkeletalHandle())
					{
						num3 = LordGymModel.Instance.EntranceEntityId;
						num2 = lordGymFourthBossSelectView.LordEntranceList.IndexOf(num3);
					}
					else
					{
						num3 = LordGymModel.Instance.LastChallengeLordEntranceId;
						if (num3 > 0)
						{
							num2 = lordGymFourthBossSelectView.LordEntranceList.IndexOf(num3);
						}
					}
					num2 = ((num2 >= 0) ? num2 : 0);
					UniTask val = lordGymFourthBossSelectView.SelectLordEntranceByIndexAsync(num2);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitSelectAsync_003Ed__14>(ref val2, ref this);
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
				LordGymModel instance = LordGymModel.Instance;
				List<int>.Enumerator enumerator = lordGymFourthBossSelectView.LordEntranceList.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						int current = enumerator.Current;
						instance.RecordNewLordGymEntrance(current);
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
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
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LordGymFourthBossSelectView _003C_003E4__this;

		private Nullable _003Cconfig_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02da: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0254: Unknown result type (might be due to invalid IL or missing references)
			//IL_0259: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_029a: Unknown result type (might be due to invalid IL or missing references)
			//IL_029f: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			//IL_019a: Unknown result type (might be due to invalid IL or missing references)
			//IL_019f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LordGymFourthBossSelectView lordGymFourthBossSelectView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val2;
				Awaiter val;
				PopupCaptionItem? captionItem;
				LordGymEntranceSet value;
				UniTask val3;
				switch (num)
				{
				default:
					val2 = LordGymController.Instance.LordGymInfoRequest().GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnBeforeStartAsync_003Ed__11>(ref val2, ref this);
						return;
					}
					goto IL_007d;
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_007d;
				case 1:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01fe;
				case 2:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_01fe:
					val.GetResult();
					lordGymFourthBossSelectView.ConfirmButtonItem.SetFunction(lordGymFourthBossSelectView.OnConfirmButtonClick);
					lordGymFourthBossSelectView.ConfirmButtonItem.SetLocalTextNew("BossChanllengeStart");
					lordGymFourthBossSelectView.CaptionItem.SetCloseCallBack(lordGymFourthBossSelectView.OnClickClose);
					captionItem = lordGymFourthBossSelectView.CaptionItem;
					value = _003Cconfig_003E5__2.Value;
					captionItem.SetTitleByTextIdAndArgNew(value.Title);
					lordGymFourthBossSelectView.CaptionItem.SetHelpCallBack(lordGymFourthBossSelectView.OnHelpBtnClick);
					if (!UiSceneManager.Instance.HasLordSkeletalHandle())
					{
						UiSceneManager.Instance.InitLordSkeletalHandle();
					}
					val3 = lordGymFourthBossSelectView.InitSelectAsync();
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
						return;
					}
					break;
					IL_007d:
					val2.GetResult();
					if (lordGymFourthBossSelectView.OpenParam is LordGymLordEntranceSelectViewParam lordGymLordEntranceSelectViewParam)
					{
						lordGymFourthBossSelectView.EntranceSetId = lordGymLordEntranceSelectViewParam.EntranceSetId;
						_003Cconfig_003E5__2 = ConfigLordGymEntranceSetById.GetConfig(lordGymFourthBossSelectView.EntranceSetId, true);
						if (_003Cconfig_003E5__2.HasValue)
						{
							value = _003Cconfig_003E5__2.Value;
							lordGymFourthBossSelectView.LordEntranceList = new List<int>(value.GetLordEntranceListArray());
							lordGymFourthBossSelectView.ReBuildLordEntranceList();
							UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = lordGymFourthBossSelectView.GetScrollViewWithScrollbar(1);
							Func<LordGymLordEntranceItem> gridProxyCreateFunction = lordGymFourthBossSelectView.CreateLordEntranceLoopItem;
							AActor owner = ((UActorComponent)lordGymFourthBossSelectView.GetItem(2)).GetOwner();
							lordGymFourthBossSelectView.LordEntranceScrollView = new GenericScrollViewNew<LordGymLordEntranceItem, int>(scrollViewWithScrollbar, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
							lordGymFourthBossSelectView.CaptionItem = new PopupCaptionItem();
							lordGymFourthBossSelectView.ConfirmButtonItem = new ButtonItem();
							val3 = UniTask.WhenAll(new UniTask[3]
							{
								lordGymFourthBossSelectView.LordEntranceScrollView.RefreshByDataAsync(lordGymFourthBossSelectView.LordEntranceList),
								lordGymFourthBossSelectView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)lordGymFourthBossSelectView.GetItem(0)).GetOwner()),
								lordGymFourthBossSelectView.ConfirmButtonItem.CreateThenShowByActorAsync(((UActorComponent)((ULGUIBehaviour)lordGymFourthBossSelectView.GetButton(3)).RootUIComp.Get()).GetOwner())
							});
							val = val3.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__2 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
								return;
							}
							goto IL_01fe;
						}
					}
					goto end_IL_000e;
				}
				val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cconfig_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cconfig_003E5__2 = null;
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
	private struct _003COnHandlePostLoadSceneAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LordGymFourthBossSelectView _003C_003E4__this;

		public bool isSceneLoad;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LordGymFourthBossSelectView lordGymFourthBossSelectView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009e;
				}
				LordGymLordEntranceSelectViewParam obj = lordGymFourthBossSelectView.OpenParam as LordGymLordEntranceSelectViewParam;
				if (obj == null || obj.IsPlaySpecialSequence != true || isSceneLoad)
				{
					if (isSceneLoad)
					{
						LordGymModel.Instance.EnterLordGymFourthBossScene();
					}
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnHandlePostLoadSceneAsync_003Ed__17>(ref val, ref this);
						return;
					}
					goto IL_009e;
				}
				goto end_IL_000e;
				IL_009e:
				val.GetResult();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnHandlePreReleaseSceneAsync_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public bool isSceneRelease;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					if (isSceneRelease)
					{
						LordGymModel.Instance.ExitLordGymFourthBossScene();
					}
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnHandlePreReleaseSceneAsync_003Ed__18>(ref val, ref this);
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
	private struct _003CSelectLordEntranceByIndexAsync_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LordGymFourthBossSelectView _003C_003E4__this;

		public int index;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LordGymFourthBossSelectView lordGymFourthBossSelectView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c6;
				}
				if (lordGymFourthBossSelectView.LordEntranceList[index] != 0)
				{
					lordGymFourthBossSelectView.LordEntranceScrollView?.GetGenericLayout()?.SelectGridProxy(index);
					lordGymFourthBossSelectView.SelectedEntranceId = lordGymFourthBossSelectView.LordEntranceList[index];
					UniTask val2 = LordGymController.Instance.LoadLordModelByEntranceIdFourth(lordGymFourthBossSelectView.SelectedEntranceId, autoPlayMaterialAnimation: false);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSelectLordEntranceByIndexAsync_003Ed__24>(ref val, ref this);
						return;
					}
					goto IL_00c6;
				}
				goto end_IL_000e;
				IL_00c6:
				val.GetResult();
				lordGymFourthBossSelectView.PlaySequence("Switch");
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

	private GenericScrollViewNew<LordGymLordEntranceItem, int>? LordEntranceScrollView;

	private int EntranceSetId;

	private int SelectedEntranceId;

	private List<int>? LordEntranceList;

	private ButtonItem? ConfirmButtonItem;

	private bool HasPlayEffect;

	private const string ConfirmTextId = "BossChanllengeStart";

	public LordGymFourthBossSelectView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIScrollViewWithScrollbarComponent)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIButtonComponent)),
			(4, typeof(UUIVerticalLayout)),
			(5, typeof(UUIArtText))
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

	protected override void OnStart()
	{
		if (LordEntranceList != null && LordEntranceList.Count > 7)
		{
			GetVerticalLayout(4).SetAlign((ELGUILayoutAlignmentType)0);
			GetVerticalLayout(4).SetHeightFitToChildren(true);
		}
		CaptionItem?.SetHomeBtnShowState(state: true);
		CaptionItem?.SetCloseCallBack(OnClickClose);
		AddHomeBtnExitDungeonCallback();
		LordGymLordEntranceSelectViewParam obj = OpenParam as LordGymLordEntranceSelectViewParam;
		if (obj != null && obj.IsPlaySpecialSequence == true)
		{
			UiViewSequence.StartSequenceName = "StartZ";
		}
		else
		{
			UiViewSequence.StartSequenceName = "Start01";
		}
	}

	public override string GetBlackScreenTypeOnOpenViewLoadScene()
	{
		LordGymLordEntranceSelectViewParam obj = OpenParam as LordGymLordEntranceSelectViewParam;
		if (obj != null && obj.NeedBlackScreenAnim)
		{
			return "Start";
		}
		return "None";
	}

	[AsyncStateMachine(typeof(_003CInitSelectAsync_003Ed__14))]
	private UniTask InitSelectAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitSelectAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitSelectAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ReBuildLordEntranceList()
	{
		if (LordEntranceList != null && LordEntranceList.Count < 2)
		{
			LordEntranceList.Add(0);
		}
	}

	protected override void OnHandleLoadScene()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		if (!UiSceneManager.Instance.HasLordSkeletalHandle())
		{
			UiSceneManager.Instance.InitLordSkeletalHandle();
			LordGymController.Instance.CreateLordModelByEntranceId();
			LordGymController.Instance.LoadLordModelByEntranceIdFourth(SelectedEntranceId, autoPlayMaterialAnimation: true, playBossAudio: true);
		}
		else
		{
			LordGymController.Instance.CreateLordModelByEntranceId();
		}
		LordGymController.Instance.PlayLordModelMaterialAnimationByEntranceIdFourth(SelectedEntranceId, null, null, HasPlayEffect, !HasPlayEffect);
		HasPlayEffect = true;
	}

	[AsyncStateMachine(typeof(_003COnHandlePostLoadSceneAsync_003Ed__17))]
	protected override UniTask OnHandlePostLoadSceneAsync(bool isSceneLoad)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COnHandlePostLoadSceneAsync_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.isSceneLoad = isSceneLoad;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnHandlePostLoadSceneAsync_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnHandlePreReleaseSceneAsync_003Ed__18))]
	protected override UniTask OnHandlePreReleaseSceneAsync(bool isSceneRelease)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnHandlePreReleaseSceneAsync_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.isSceneRelease = isSceneRelease;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnHandlePreReleaseSceneAsync_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnHandleReleaseScene()
	{
		UiSceneManager.Instance.DestroyLordSkeletalHandle();
	}

	private LordGymLordEntranceItem CreateLordEntranceLoopItem()
	{
		return CreateItem();
	}

	private LordGymLordEntranceItem CreateItem()
	{
		return new LordGymThirdBossItem
		{
			OnToggleClick = OnLordEntranceToggleClick,
			CanExecuteChangeCallBack = CanLordEntranceToggleChange
		};
	}

	private void OnLordEntranceToggleClick(int index)
	{
		if (CanLordEntranceToggleChange(index))
		{
			SelectLordEntranceByIndex(index);
		}
	}

	public void SelectLordEntranceByIndex(int index)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		int num = LordEntranceList[index];
		if (num != 0)
		{
			LordEntranceScrollView?.GetGenericLayout()?.SelectGridProxy(index);
			SelectedEntranceId = num;
			UUIArtText? artText = GetArtText(5);
			if (artText != null)
			{
				artText.SetText((index + 1).ToString());
			}
			LordGymController.Instance.LoadLordModelByEntranceIdFourth(SelectedEntranceId, autoPlayMaterialAnimation: true, playBossAudio: true);
			PlaySequence("Switch");
		}
	}

	[AsyncStateMachine(typeof(_003CSelectLordEntranceByIndexAsync_003Ed__24))]
	private UniTask SelectLordEntranceByIndexAsync(int index)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CSelectLordEntranceByIndexAsync_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.index = index;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSelectLordEntranceByIndexAsync_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private bool CanLordEntranceToggleChange(int index)
	{
		return index != LordEntranceScrollView.GetGenericLayout().GetSelectedGridIndex();
	}

	private void OnHelpBtnClick()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		LordGymEntranceSet value = ConfigLordGymEntranceSetById.GetConfig(EntranceSetId, true).Value;
		int helpId = value.HelpId;
		HelpController.Instance.OpenHelpById(helpId);
	}

	private void OnConfirmButtonClick(int _)
	{
		OpenSelectView();
	}

	private void OpenSelectView()
	{
		LordGymModel.Instance.EntranceEntityId = SelectedEntranceId;
		LordGymDifficultySelectViewParam param = new LordGymDifficultySelectViewParam
		{
			LordEntranceSetId = EntranceSetId,
			LordEntranceId = SelectedEntranceId,
			IsPlaySpecialSequence = false
		};
		UiManager.Instance.OpenView(EUiViewName.LordGymFourthDifficultySelectView, param, (bool _, int _) =>
		{
			UiManager.Instance.CloseView(EUiViewName.LordGymFourthBossSelectView);
		});
	}

	private void AddHomeBtnExitDungeonCallback()
	{
		UiBehaviourHomeBtn?.AddExtraAsyncCallback([AsyncStateMachine(typeof(_003C_003Ec._003C_003CAddHomeBtnExitDungeonCallback_003Eb__29_0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec._003C_003CAddHomeBtnExitDungeonCallback_003Eb__29_0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec._003C_003CAddHomeBtnExitDungeonCallback_003Eb__29_0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
	}

	private void OnClickClose()
	{
		if (LordGymController.Instance.IsInLordGymDungeon())
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.LordGymFourthBossSelectExitConfirm);
			confirmBoxDataNew.FunctionMap[2] = () =>
			{
				//IL_0005: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Unknown result type (might be due to invalid IL or missing references)
				UniTaskExtensions.ContinueWith<bool>(InstanceDungeonEntranceController.Instance.LeaveInstanceDungeon(), (Action<bool>)((bool _) =>
				{
					if (UiManager.Instance.IsViewShow(ViewInfo.Name))
					{
						CloseMe();
					}
				}));
			};
			confirmBoxDataNew.IsEscViewTriggerCallBack = false;
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		else
		{
			CloseMe();
		}
	}

	protected override void OnBeforeDestroy()
	{
		InstanceDungeonEntranceController.Instance.RestoreDungeonEntranceEntity();
	}
}
