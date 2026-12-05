using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class RoleSelectResultView(UiViewInfo info) : RogueSelectResultBaseView(info)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnCreateAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleSelectResultView _003C_003E4__this;

		private Awaiter<UiPoolActor?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleSelectResultView roleSelectResultView = _003C_003E4__this;
			try
			{
				Awaiter<UiPoolActor> val;
				if (num != 0)
				{
					string resourcePath = UiResourceConfig.Instance.GetResourcePath("UiItem_RoleSelectItem_Prefab");
					val = UiActorPool.Instance.GetAsync(resourcePath).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UiPoolActor>, _003COnCreateAsync_003Ed__4>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				UiPoolActor result = val.GetResult();
				roleSelectResultView.UiPoolActorPrivate = result;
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

	private RogueSelectResult? RogueSelectResult;

	private GenericLayout<RoleSelectItem, RogueGainEntry>? RoleSelectItemLayout;

	protected UiPoolActor? UiPoolActorPrivate;

	private readonly Func<RoleSelectItem> CreateRoleSelectItem = () => new RoleSelectItem();

	[AsyncStateMachine(typeof(_003COnCreateAsync_003Ed__4))]
	protected override UniTask OnCreateAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnCreateAsync_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnCreateAsync_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		base.OnStart();
		UiPoolActorPrivate.UiItem.SetUIParent(((ULGUIBehaviour)GetHorizontalLayout(3)).GetRootComponent(), false);
		RogueSelectResult = OpenParam as RogueSelectResult;
		RoleSelectItemLayout = new GenericLayout<RoleSelectItem, RogueGainEntry>((UUILayoutBase)(object)GetHorizontalLayout(3), CreateRoleSelectItem);
	}

	protected override void OnBeforeDestroy()
	{
		if (UiPoolActorPrivate != null)
		{
			UiActorPool.Instance.RecycleAsync(UiPoolActorPrivate, "UiItem_RoleSelectItem_Prefab");
		}
	}

	protected override void OnCloseBtnClick()
	{
		CloseMe((bool _) =>
		{
			RogueSelectResult?.CallBack?.Invoke();
		});
	}

	protected override void OnDescModelChange()
	{
		Refresh();
	}

	protected override void OnBeforeShow()
	{
		Refresh();
	}

	protected override void Refresh()
	{
		RefreshPhantomSelectItemList();
		RefreshTitleText();
	}

	private void RefreshPhantomSelectItemList()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.ContinueWith(RoleSelectItemLayout.RefreshByDataAsync(new _003C_003Ez__ReadOnlySingleElementList<RogueGainEntry>(RogueSelectResult.NewRogueGainEntry)), (Action)RefreshNewRoleBuff);
	}

	private void RefreshNewRoleBuff()
	{
		RogueGainEntry newRogueGainEntry = RogueSelectResult.NewRogueGainEntry;
		RogueGainEntry oldRogueGainEntry = RogueSelectResult.OldRogueGainEntry;
		HashSet<long> hashSet = new HashSet<long>();
		if (newRogueGainEntry != null)
		{
			foreach (AffixEntry affixEntry in newRogueGainEntry.AffixEntryList)
			{
				bool flag = false;
				if (oldRogueGainEntry?.AffixEntryList != null)
				{
					foreach (AffixEntry affixEntry2 in oldRogueGainEntry.AffixEntryList)
					{
						if (affixEntry2.Id == affixEntry.Id.Value)
						{
							flag = true;
							break;
						}
					}
				}
				if (!flag && !hashSet.Contains(affixEntry.Id.Value))
				{
					hashSet.Add(affixEntry.Id.Value);
				}
			}
		}
		if (hashSet.Count > 0)
		{
			RoleSelectItemLayout.GetLayoutItemByIndex(0)?.SetSecondColorForAttrItem(hashSet);
		}
	}

	protected void RefreshTitleText()
	{
		GetText(4).ShowTextNew("RoguelikeView_18_Text");
	}
}
