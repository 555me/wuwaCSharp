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

public class HandBookEntranceView : UiViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<EHandBookTabType> typeList = new List<EHandBookTabType>
					{
						EHandBookTabType.Monster,
						EHandBookTabType.Phantom,
						EHandBookTabType.Geography,
						EHandBookTabType.Weapon,
						EHandBookTabType.Animal,
						EHandBookTabType.Item,
						EHandBookTabType.Chip,
						EHandBookTabType.Quest,
						EHandBookTabType.Noun
					};
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)new List<UniTask>
					{
						HandBookController.Instance.SendIllustratedInfoRequest(typeList),
						HandBookController.Instance.SendIllustratedRedDotRequest(),
						HandBookController.Instance.RoleIllustratedInfoRequest()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val2, ref this);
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

	private List<HandBookEntrance> HandBookEntranceList;

	private GenericScrollViewNew<HandBookEntranceItem, HandBookEntrance>? ScrollView;

	private List<HandBookEntranceItem> HandBookEntranceItemList;

	private PopupCaptionItem? CaptionItem;

	public HandBookEntranceView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
		HandBookEntranceList = new List<HandBookEntrance>();
		HandBookEntranceItemList = new List<HandBookEntranceItem>();
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIText)),
			(2, typeof(UUIScrollViewWithScrollbarComponent)),
			(3, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__6))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		InitCommonTabTitle();
		OnHandBookRedDotUpdate();
		OnHandBookDataInit();
	}

	protected override void OnBeforeShow()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(HandBookController.Instance.SendIllustratedRedDotRequest(), (Action)OnHandBookRedDotUpdate));
	}

	protected void OnHandBookDataInit()
	{
		InitVerticalLayout();
		UUIText? text = GetText(1);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
	}

	protected void OnHandBookRedDotUpdate()
	{
		int count = HandBookEntranceItemList.Count;
		for (int i = 0; i < count; i++)
		{
			HandBookEntranceItemList[i].RefreshRedDot();
		}
	}

	protected void InitCommonTabTitle()
	{
		string resourcePath = UiResourceConfig.Instance.GetResourcePath("HandBookEntrance");
		string textContentIdById = TextConfig.Instance.GetTextContentIdById("HandBookEntrance");
		CaptionItem = new PopupCaptionItem(GetItem(0));
		CaptionItem.SetCloseCallBack(OnClickCloseButton);
		CaptionItem.SetTitleLocalText(textContentIdById);
		CaptionItem.SetTitleIcon(resourcePath);
	}

	protected void InitVerticalLayout()
	{
		List<HandBookEntrance> list = ConfigCommon.ToList<HandBookEntrance>(HandBookConfig.Instance.GetHandBookEntranceConfigList());
		list.Sort(SortIndex);
		HandBookEntranceList = list;
		if (ScrollView == null)
		{
			ScrollView = new GenericScrollViewNew<HandBookEntranceItem, HandBookEntrance>(GetScrollViewWithScrollbar(2), InitItem);
		}
		ScrollView.RefreshByData(HandBookEntranceList);
		IHandBookEntranceViewParam param = OpenParam as IHandBookEntranceViewParam;
		if (param != null)
		{
			int index = HandBookEntranceList.FindIndex((HandBookEntrance entrance) => entrance.Id == (int)param.SelectedTabType);
			UUIItem itemByIndex = ScrollView.GetItemByIndex(index);
			if (itemByIndex != null)
			{
				ScrollView?.LateScrollTo(itemByIndex);
			}
		}
	}

	private HandBookEntranceItem InitItem()
	{
		HandBookEntranceItem handBookEntranceItem = new HandBookEntranceItem();
		HandBookEntranceItemList.Add(handBookEntranceItem);
		return handBookEntranceItem;
	}

	private int SortIndex(HandBookEntrance a, HandBookEntrance b)
	{
		return a.SortId - b.SortId;
	}

	private void OnClickCloseButton()
	{
		UiManager.Instance.CloseView(EUiViewName.HandBookEntranceView);
	}

	protected override void OnBeforeDestroy()
	{
		HandBookEntranceList = new List<HandBookEntrance>();
		HandBookEntranceItemList = new List<HandBookEntranceItem>();
	}
}
