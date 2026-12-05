using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.PermanentRogue;

public class RogueIllustratedView : UiViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RogueIllustratedView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RogueIllustratedView rogueIllustratedView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					rogueIllustratedView.CaptionItem = new PopupCaptionItem(rogueIllustratedView.GetItem(0));
					rogueIllustratedView.CaptionItem.SetCloseCallBack(rogueIllustratedView.OnClickBack);
					rogueIllustratedView.CaptionItem.SetHelpBtnActive(state: false);
					List<UniTask> list = new List<UniTask>();
					rogueIllustratedView.BtnToken = new RogueButtonItemCollection();
					rogueIllustratedView.BtnToken.SetOnClickCall(rogueIllustratedView.OnClickToken);
					list.Add(rogueIllustratedView.BtnToken.CreateThenShowByActorAsync(((UActorComponent)rogueIllustratedView.GetItem(1)).GetOwner()));
					rogueIllustratedView.BtnNormal = new RogueButtonItemCollection();
					rogueIllustratedView.BtnNormal.SetOnClickCall(rogueIllustratedView.OnClickNormal);
					list.Add(rogueIllustratedView.BtnNormal.CreateThenShowByActorAsync(((UActorComponent)rogueIllustratedView.GetItem(2)).GetOwner()));
					rogueIllustratedView.BtnMap = new RogueButtonItemCollection();
					rogueIllustratedView.BtnMap.SetOnClickCall(rogueIllustratedView.OnClickMap);
					list.Add(rogueIllustratedView.BtnMap.CreateThenShowByActorAsync(((UActorComponent)rogueIllustratedView.GetItem(3)).GetOwner()));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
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

	private PopupCaptionItem? CaptionItem;

	private RogueButtonItemCollection? BtnToken;

	private RogueButtonItemCollection? BtnNormal;

	private RogueButtonItemCollection? BtnMap;

	public RogueIllustratedView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(4, new Action(OnClickPrev)),
			(5, new Action(OnClickNext))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__6))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetButton(4)).RootUIComp.Get().SetUIActive(false);
		((ULGUIBehaviour)GetButton(5)).RootUIComp.Get().SetUIActive(false);
	}

	protected override void OnBeforeShow()
	{
		RefreshBtn();
		BindRedDot();
	}

	protected override void OnBeforeHide()
	{
		UnbindRedDot();
	}

	protected override void OnBeforeDestroy()
	{
		CaptionItem = null;
		BtnToken = null;
		BtnNormal = null;
		BtnMap = null;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.PermanentRogueRewardUpdate, (Action)OnRefreshAward);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.PermanentRogueRewardUpdate, (Action)OnRefreshAward);
	}

	private void OnClickBack()
	{
		CloseMe();
	}

	private void OnClickToken()
	{
		UiManager.Instance.OpenView(EUiViewName.RogueTokenIllustratedView);
	}

	private void OnClickNormal()
	{
		UiManager.Instance.OpenView(EUiViewName.RogueEventIllustratedView, true);
	}

	private void OnClickMap()
	{
		UiManager.Instance.OpenView(EUiViewName.RogueEventIllustratedView, false);
	}

	private void OnClickPrev()
	{
	}

	private void OnClickNext()
	{
	}

	private void OnRefreshAward()
	{
		UnbindRedDot();
		BindRedDot();
		RefreshBtn();
	}

	public void RefreshBtn()
	{
		Dictionary<int, int[]> typeIllustratedCountInfo = ActivityPermanentRogueModel.Instance.GetTypeIllustratedCountInfo();
		string multiTextByKey = TextConfig.Instance.GetMultiTextByKey("Rogue_Collection_Progress", "Rogue_Collection_Progress");
		typeIllustratedCountInfo.TryGetValue(0, out var value);
		string num = StringUtils.Format(multiTextByKey ?? "", new string[2]
		{
			(value != null) ? value[0].ToString() : "0",
			(value != null) ? value[1].ToString() : "0"
		});
		BtnToken?.SetNum(num);
		BtnToken?.SetButtonDone(value == null || value[0] == value[1]);
		typeIllustratedCountInfo.TryGetValue(1, out var value2);
		string num2 = StringUtils.Format(multiTextByKey ?? "", new string[2]
		{
			(value2 != null) ? value2[0].ToString() : "0",
			(value2 != null) ? value2[1].ToString() : "0"
		});
		BtnNormal?.SetNum(num2);
		BtnNormal?.SetButtonDone(value2 == null || value2[0] == value2[1]);
		typeIllustratedCountInfo.TryGetValue(2, out var value3);
		string num3 = StringUtils.Format(multiTextByKey ?? "", new string[2]
		{
			(value3 != null) ? value3[0].ToString() : "0",
			(value3 != null) ? value3[1].ToString() : "0"
		});
		BtnMap?.SetNum(num3);
		BtnMap?.SetButtonDone(value3 == null || value3[0] == value3[1]);
	}

	public void BindRedDot()
	{
		BtnToken?.BindRedDot(ERedDotName.RogueResIllustratedTokenTab, 0);
		BtnNormal?.BindRedDot(ERedDotName.RogueResIllustratedNormalTab, 0);
		BtnMap?.BindRedDot(ERedDotName.RogueResIllustratedMapTab, 0);
	}

	public void UnbindRedDot()
	{
		BtnToken.UnBindRedDot();
		BtnNormal.UnBindRedDot();
		BtnMap.UnBindRedDot();
	}
}
