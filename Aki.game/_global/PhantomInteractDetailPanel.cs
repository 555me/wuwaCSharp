using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class PhantomInteractDetailPanel : UiPanelBase, IDetailContent
{
	private enum EComponent
	{
		ItemPanelVision,
		TxtTitle,
		ItemPanelContent,
		ItemLink,
		ItemNotActive
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomInteractDetailPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomInteractDetailPanel phantomInteractDetailPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					if (phantomInteractDetailPanel.IsSpecialContent)
					{
						PhantomInteractDetailSpecialContent phantomInteractDetailSpecialContent = new PhantomInteractDetailSpecialContent();
						UniTask item = phantomInteractDetailSpecialContent.CreateByResourceIdAsync("UiItem_VisionEditTipSpecial", phantomInteractDetailPanel.GetItem(2));
						phantomInteractDetailPanel.DetailContent = phantomInteractDetailSpecialContent;
						list.Add(item);
					}
					else
					{
						PhantomInteractDetailNormalContent phantomInteractDetailNormalContent = new PhantomInteractDetailNormalContent();
						UniTask item2 = phantomInteractDetailNormalContent.CreateByResourceIdAsync("UiItem_VisionEditTipNor", phantomInteractDetailPanel.GetItem(2));
						phantomInteractDetailPanel.DetailContent = phantomInteractDetailNormalContent;
						list.Add(item2);
					}
					phantomInteractDetailPanel.PhantomItem = new PhantomInteractListItem();
					UniTask item3 = phantomInteractDetailPanel.PhantomItem.CreateByActorAsync(((UActorComponent)phantomInteractDetailPanel.GetItem(0)).GetOwner());
					list.Add(item3);
					phantomInteractDetailPanel.GetWayPanel = new GetWayPanel();
					UniTask item4 = phantomInteractDetailPanel.GetWayPanel.CreateByActorAsync(((UActorComponent)phantomInteractDetailPanel.GetItem(3)).GetOwner());
					list.Add(item4);
					phantomInteractDetailPanel.SeqPlayer = new LevelSequencePlayer(phantomInteractDetailPanel.GetRootItem());
					phantomInteractDetailPanel.ActivePanel = new ActivePanel();
					UniTask item5 = phantomInteractDetailPanel.ActivePanel.CreateByActorAsync(((UActorComponent)phantomInteractDetailPanel.GetItem(4)).GetOwner());
					list.Add(item5);
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val2, ref this);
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
				phantomInteractDetailPanel.PhantomItem.SetUiActive(visibility: true);
				phantomInteractDetailPanel.PhantomItem.DisableToggle();
				phantomInteractDetailPanel.GetWayPanel?.SetUiActive(visibility: false);
				phantomInteractDetailPanel.DetailContent?.SetUiActive(active: true);
				UUIItem? item6 = phantomInteractDetailPanel.GetItem(4);
				if (item6 != null)
				{
					item6.SetUIActive(false);
				}
				phantomInteractDetailPanel.ActivePanel.SetText("PhantomDisplay_AreaNotSupported");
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
	private struct _003CRefresh_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomInteractDetailViewModel viewModel;

		public PhantomInteractDetailPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomInteractDetailPanel phantomInteractDetailPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					PhantomInteractItemData itemData = new PhantomInteractItemData
					{
						ItemIndex = 0,
						MonsterId = viewModel.MonsterId
					};
					UUIText text = phantomInteractDetailPanel.GetText(1);
					LguiUtil.Instance.SetLocalTextNew(text, viewModel.Name);
					UniTask val = phantomInteractDetailPanel.PhantomItem.Refresh(itemData, showIndex: false, needAnim: false);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefresh_003Ed__11>(ref val2, ref this);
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
				phantomInteractDetailPanel.DetailContent?.Refresh(viewModel);
				UUIItem? item = phantomInteractDetailPanel.GetItem(4);
				if (item != null)
				{
					item.SetUIActive(viewModel.IsSpecial && !viewModel.IsInArea);
				}
				phantomInteractDetailPanel.GetWayPanel?.SetUiActive(viewModel.NeedGetWay);
				if (viewModel.NeedGetWay && phantomInteractDetailPanel.GetWayId != viewModel.GetWayItemData?.Id)
				{
					phantomInteractDetailPanel.GetWayId = viewModel.GetWayItemData?.Id ?? 0;
					IGetWayItemData getWayData = viewModel.GetWayItemData;
					phantomInteractDetailPanel.GetWayPanel?.SetButtonFunction(() =>
					{
						getWayData?.Function?.Invoke();
					});
					phantomInteractDetailPanel.GetWayPanel?.SetText(getWayData?.Text ?? "");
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

	private PhantomInteractListItem? PhantomItem;

	private GetWayPanel? GetWayPanel;

	private int? GetWayId = 0;

	private IDetailContent? DetailContent;

	private ActivePanel? ActivePanel;

	private LevelSequencePlayer? SeqPlayer;

	private readonly bool IsSpecialContent;

	public PhantomInteractDetailPanel(bool isSpecialContent)
	{
		IsSpecialContent = isSpecialContent;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__10))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefresh_003Ed__11))]
	public UniTask Refresh(PhantomInteractDetailViewModel viewModel)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefresh_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.viewModel = viewModel;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefresh_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	void IDetailContent.SetUiActive(bool active)
	{
		SetUiActive(active);
	}

	void IDetailContent.Refresh(PhantomInteractDetailViewModel viewModel)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		Refresh(viewModel);
	}

	public void PlaySwitchAnimation()
	{
		SeqPlayer?.StopCurrentSequence(needEvent: false, toLastFrame: true);
		SeqPlayer?.PlayLevelSequenceByName("Switch");
	}

	public void SetScrollListenerActive(bool active)
	{
		DetailContent?.SetScrollListenerActive(active);
	}
}
