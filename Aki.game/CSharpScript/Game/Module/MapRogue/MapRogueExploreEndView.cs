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

namespace CSharpScript.Game.Module.MapRogue;

public class MapRogueExploreEndView : UiViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MapRogueExploreEndView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MapRogueExploreEndView mapRogueExploreEndView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					mapRogueExploreEndView.CaptionItem = new PopupCaptionItem();
					list.Add(mapRogueExploreEndView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)mapRogueExploreEndView.GetItem(0)).GetOwner()));
					mapRogueExploreEndView.CaptionItem.SetCloseCallBack(mapRogueExploreEndView.OnBackBtnClick);
					mapRogueExploreEndView.ListLayout = new GenericScrollViewNew<RogueExploreListItem, IExploreData>(mapRogueExploreEndView.GetScrollViewWithScrollbar(1), mapRogueExploreEndView.CreateItem);
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__4>(ref val2, ref this);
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

	private GenericScrollViewNew<RogueExploreListItem, IExploreData>? ListLayout;

	private PopupCaptionItem? CaptionItem;

	public MapRogueExploreEndView(UiViewInfo viewInfo)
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
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(3, new Action(OnBtnResultClick)),
			(4, new Action(OnBtnSaveFileClick))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__4))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		MapRogueGameInfo gameInfo = MapRogueModel.Instance.GameInfo;
		if (gameInfo != null)
		{
			Nullable val = MapRogueConfig.Instance?.GetInsGridConfigByInstId(gameInfo.InstanceId);
			if (val.HasValue)
			{
				UUIText text = GetText(5);
				LguiUtil instance = LguiUtil.Instance;
				RogueResInstGrid value = val.Value;
				instance.SetLocalTextNew(text, value.Title);
				ListLayout?.RefreshByData(gameInfo.GetAllExplorationData(), null, playGridAnim: true);
			}
		}
	}

	private RogueExploreListItem CreateItem()
	{
		return new RogueExploreListItem();
	}

	private void OnBackBtnClick()
	{
		CloseMe();
	}

	private void OnBtnResultClick()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(MapRogueController.Instance.RequestInstResultEnd());
	}

	private void OnBtnSaveFileClick()
	{
		if ((OpenParam as ExploreEndViewData).ExitToMap)
		{
			MapRogueController.Instance.RequestBackToMap((bool success) =>
			{
				if (success)
				{
					CloseMe();
				}
			});
		}
		else
		{
			MapRogueController.Instance.RequestInstLeave();
		}
	}
}
