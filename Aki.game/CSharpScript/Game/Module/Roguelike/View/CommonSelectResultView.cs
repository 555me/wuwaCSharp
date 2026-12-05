using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike.View;

public class CommonSelectResultView : RogueSelectResultBaseView
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CommonSelectResultView _003C_003E4__this;

		private UUIItem _003Cparent_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_0168: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CommonSelectResultView commonSelectResultView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					_003Cparent_003E5__2 = ((ULGUIBehaviour)commonSelectResultView.GetHorizontalLayout(3)).GetRootComponent();
					commonSelectResultView.PhantomSelectItem = new PhantomSelectItem();
					val2 = commonSelectResultView.PhantomSelectItem.CreateThenShowByResourceIdAsync("UiItem_PhantomSelectItem_Prefab", _003Cparent_003E5__2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
						return;
					}
					goto IL_00a7;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a7;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0122;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0122:
					val.GetResult();
					commonSelectResultView.ExtraCommonSelectItem = new CommonSelectItem();
					val2 = commonSelectResultView.ExtraCommonSelectItem.CreateThenShowByResourceIdAsync("UiItem_CommonSelectItem_Prefab", _003Cparent_003E5__2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
						return;
					}
					break;
					IL_00a7:
					val.GetResult();
					commonSelectResultView.CommonSelectItem = new CommonSelectItem();
					val2 = commonSelectResultView.CommonSelectItem.CreateThenShowByResourceIdAsync("UiItem_CommonSelectItem_Prefab", _003Cparent_003E5__2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
						return;
					}
					goto IL_0122;
				}
				val.GetResult();
				commonSelectResultView.RogueSelectResult = commonSelectResultView.OpenParam as RogueSelectResult;
				if (commonSelectResultView.RogueSelectResult.IsShowCommon)
				{
					commonSelectResultView.InitCommonSelectItem();
				}
				bool flag = commonSelectResultView.RogueSelectResult.GetNewUnlockAffixEntry().Count > 0 && !commonSelectResultView.RogueSelectResult.IsShowCommon;
				commonSelectResultView.PhantomSelectItem.SetUnlockAttrSet(commonSelectResultView.RogueSelectResult.GetNewUnlockAffixEntry());
				if (flag)
				{
					commonSelectResultView.InitPhantomSelectItem();
				}
				commonSelectResultView.CommonSelectItem.SetActive(commonSelectResultView.RogueSelectResult.IsShowCommon);
				commonSelectResultView.ExtraCommonSelectItem.SetActive(commonSelectResultView.RogueSelectResult.ExtraRogueGainEntry != null && commonSelectResultView.RogueSelectResult.IsShowCommon);
				commonSelectResultView.PhantomSelectItem.SetActive(flag);
				commonSelectResultView.RefreshTitleText();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cparent_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cparent_003E5__2 = null;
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

	private RogueSelectResult? RogueSelectResult;

	private readonly UiPoolActor? CommonItemActor;

	private CommonSelectItem? CommonSelectItem;

	private readonly UiPoolActor? ExtraCommonItemActor;

	private CommonSelectItem? ExtraCommonSelectItem;

	private readonly UiPoolActor? PhantomItemActor;

	private PhantomSelectItem? PhantomSelectItem;

	public CommonSelectResultView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnCloseBtnClick()
	{
		if (!CommonSelectItem.GetRootItem().IsUIActiveInHierarchy())
		{
			CloseMe((bool _) =>
			{
				RogueSelectResult?.CallBack?.Invoke();
			});
			return;
		}
		CommonSelectItem.GetRootItem().SetUIActive(false);
		ExtraCommonSelectItem.GetRootItem().SetUIActive(false);
		if (RogueSelectResult.GetNewUnlockAffixEntry().Count <= 0)
		{
			CloseMe((bool _) =>
			{
				RogueSelectResult?.CallBack?.Invoke();
			});
		}
		else
		{
			PhantomSelectItem.GetRootItem().SetUIActive(true);
			GetText(4).ShowTextNew("RoguelikeView_21_Text");
			InitPhantomSelectItem();
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__9))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitCommonSelectItem()
	{
		if (RogueSelectResult.SelectRogueGainEntry != null)
		{
			CommonSelectItem.Update(RogueSelectResult.SelectRogueGainEntry);
			CommonSelectItem.SetToggleUnDetermined();
		}
		if (RogueSelectResult.ExtraRogueGainEntry != null)
		{
			ExtraCommonSelectItem.Update(RogueSelectResult.ExtraRogueGainEntry);
			ExtraCommonSelectItem.SetToggleUnDetermined();
		}
	}

	private void InitPhantomSelectItem()
	{
		PhantomSelectItemContextData data = new PhantomSelectItemContextData
		{
			RogueGainEntry = RogueSelectResult.NewRogueGainEntry,
			RoguelikeInfo = RoguelikeModel.Instance.RogueInfo
		};
		PhantomSelectItem.Update(data);
		PhantomSelectItem.SetToggleUnDetermined();
	}

	protected override void OnBeforeDestroy()
	{
		CommonSelectItem?.Destroy();
		if (CommonItemActor != null)
		{
			UiActorPool.Instance.RecycleAsync(CommonItemActor, "UiItem_CommonSelectItem_Prefab");
		}
		ExtraCommonSelectItem?.Destroy();
		if (ExtraCommonItemActor != null)
		{
			UiActorPool.Instance.RecycleAsync(ExtraCommonItemActor, "UiItem_CommonSelectItem_Prefab");
		}
		PhantomSelectItem?.Destroy();
		if (PhantomItemActor != null)
		{
			UiActorPool.Instance.RecycleAsync(PhantomItemActor, "UiItem_PhantomSelectItem_Prefab");
		}
	}

	protected override void OnDescModelChange()
	{
		Refresh();
	}

	protected override void Refresh()
	{
		CommonSelectItem.RefreshPanel();
		ExtraCommonSelectItem.RefreshPanel();
		PhantomSelectItem.RefreshPanel();
		RefreshTitleText();
	}

	protected void RefreshTitleText()
	{
		string text = null;
		if (RogueSelectResult.IsShowCommon)
		{
			text = "RoguelikeView_20_Text";
		}
		else if (RogueSelectResult.GetNewUnlockAffixEntry().Count > 0)
		{
			text = "RoguelikeView_21_Text";
		}
		GetText(4).ShowTextNew(text);
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length != 1)
		{
			Log.Instance.Error((ELogModule)50, (ELogAuthor)54, "聚焦引导extraParam项配置有误", new ReadOnlySpan<(string, object)>(("configParams", (object)configParams)));
			return null;
		}
		if (configParams[0] == "Sub")
		{
			UUIItem val = PhantomSelectItem?.GetSubItem();
			if (val != null)
			{
				return new UUIItem[2] { val, val };
			}
		}
		return null;
	}
}
