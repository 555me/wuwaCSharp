using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class RoleReplaceView(UiViewInfo info) : RogueSelectBaseView(info)
{
	private static class ERoleReplaceViewCom
	{
		public const int TopPanelItem = 0;

		public const int ItemListLayout = 1;

		public const int ConfirmBtn = 2;

		public const int ElementPanelItem = 3;

		public const int OldText = 4;

		public const int NewText = 5;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleReplaceView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleReplaceView roleReplaceView = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0112;
					}
					roleReplaceView.ElementPanel = new ElementPanel();
					val2 = roleReplaceView.ElementPanel.CreateThenShowByActorAsync(((UActorComponent)roleReplaceView.GetItem(3)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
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
				roleReplaceView.TopPanel = new TopPanel();
				roleReplaceView.AddChild(roleReplaceView.TopPanel);
				val2 = roleReplaceView.TopPanel.CreateThenShowByActorAsync(((UActorComponent)roleReplaceView.GetItem(0)).GetOwner());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
					return;
				}
				goto IL_0112;
				IL_0112:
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
	private struct _003COnCreateAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleReplaceView _003C_003E4__this;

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
			RoleReplaceView roleReplaceView = _003C_003E4__this;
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
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UiPoolActor>, _003COnCreateAsync_003Ed__9>(ref val, ref this);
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
				roleReplaceView.UiPoolActorPrivate = result;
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

	protected RoguelikeChooseData? RoguelikeChooseData;

	protected TopPanel? TopPanel;

	protected ElementPanel? ElementPanel;

	protected ButtonItem? ButtonItem;

	protected GenericLayout<RoleSelectItem, RogueGainEntry>? RoleSelectItemLayout;

	protected readonly Func<RoleSelectItem> CreateRoleSelectItem = () => new RoleSelectItem();

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	private void ConfirmBtn(int _)
	{
		if (RoguelikeChooseData.RogueGainEntryList.Count <= 0)
		{
			Log.Instance.Error((ELogModule)220, (ELogAuthor)8, "当前可选角色为0", default(ReadOnlySpan<(string, object)>));
			return;
		}
		RoguelikeModel.Instance.CurrentRogueGainEntry = RoguelikeChooseData.RogueGainEntryList[0];
		RoguelikeController.Instance.RogueChooseDataResultRequest(EPerkType.Role);
	}

	[AsyncStateMachine(typeof(_003COnCreateAsync_003Ed__9))]
	protected override UniTask OnCreateAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnCreateAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnCreateAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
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

	protected override void OnStart()
	{
		UiPoolActorPrivate.UiItem.SetUIParent(((ULGUIBehaviour)GetHorizontalLayout(1)).GetRootComponent(), false);
		RoguelikeModel.Instance.CurrentRogueGainEntry = null;
		RoguelikeChooseData = OpenParam as RoguelikeChooseData;
		TopPanel.CloseCallback = CloseMySelf;
		ElementPanel.SetActive(visibility: false);
		ButtonItem = new ButtonItem(((ULGUIBehaviour)GetButton(2)).GetRootComponent());
		ButtonItem.SetFunction(ConfirmBtn);
		RoleSelectItemLayout = new GenericLayout<RoleSelectItem, RogueGainEntry>((UUILayoutBase)(object)GetHorizontalLayout(1), CreateRoleSelectItem);
	}

	protected override void OnBeforeDestroy()
	{
		TopPanel.Destroy();
		ElementPanel.Destroy();
		RecycleUiPoolActor();
	}

	protected override void OnDescModelChange()
	{
		Refresh();
	}

	protected override void OnBeforeShow()
	{
		Refresh();
	}

	protected override void RoguelikeChooseDataResult(RogueGainEntry newRogueGainEntry, RogueGainEntry oldRogueGainEntry, bool isSuccess, int bindId, RoguelikeChooseDataResultResponse response)
	{
		if (isSuccess && bindId == RoguelikeChooseData?.Index)
		{
			UiManager.Instance.CloseAndOpenView(ViewInfo.Name, EUiViewName.RogueRoleSelectResultView, new RogueSelectResult(newRogueGainEntry, oldRogueGainEntry, null));
		}
	}

	private void Refresh()
	{
		RefreshPhantomSelectItemList();
		RefreshTopPanel();
		RefreshElementPanel();
		RefreshBtnText();
		RefreshOldNewText();
	}

	protected void RefreshTopPanel()
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		TopPanel.RefreshTitle("RoguelikeView_3_Text");
		List<RogueGainEntry> rogueGainEntryList = GetRogueGainEntryList();
		Nullable rogueCharacterConfig = RoguelikeConfig.Instance.GetRogueCharacterConfig(rogueGainEntryList[0].ConfigId);
		Nullable rogueCharacterConfig2 = RoguelikeConfig.Instance.GetRogueCharacterConfig(rogueGainEntryList[1].ConfigId);
		TopPanel? topPanel = TopPanel;
		object[] array = new object[2];
		object textKey;
		RogueCharacter valueOrDefault;
		if (!rogueCharacterConfig.HasValue)
		{
			textKey = null;
		}
		else
		{
			valueOrDefault = rogueCharacterConfig.GetValueOrDefault();
			textKey = valueOrDefault.RoleName;
		}
		array[0] = new TableTextArgNew((string?)textKey);
		object textKey2;
		if (!rogueCharacterConfig2.HasValue)
		{
			textKey2 = null;
		}
		else
		{
			valueOrDefault = rogueCharacterConfig2.GetValueOrDefault();
			textKey2 = valueOrDefault.RoleName;
		}
		array[1] = new TableTextArgNew((string?)textKey2);
		topPanel.RefreshSelectTipsText("RoguelikeView_4_Text", isUseTypeB: false, array);
	}

	protected void RefreshElementPanel()
	{
		ElementPanel.Refresh();
	}

	protected void RefreshPhantomSelectItemList()
	{
		List<RogueGainEntry> rogueGainEntryList = GetRogueGainEntryList();
		RoleSelectItemLayout.RefreshByData(rogueGainEntryList);
	}

	protected void RefreshBtnText()
	{
		ButtonItem.SetShowText("RoguelikeView_14_Text");
	}

	private List<RogueGainEntry> GetRogueGainEntryList()
	{
		List<RogueGainEntry> list = new List<RogueGainEntry>();
		RogueGainEntry roleEntry = RoguelikeModel.Instance.RogueInfo.RoleEntry;
		if (roleEntry != null)
		{
			list.Add(roleEntry);
		}
		if (RoguelikeChooseData.RogueGainEntryList.Count > 0)
		{
			list.Add(RoguelikeChooseData.RogueGainEntryList[0]);
		}
		return list;
	}

	private void RefreshOldNewText()
	{
		GetText(4).ShowTextNew("RoguelikeView_23_Text");
		GetText(5).ShowTextNew("RoguelikeView_24_Text");
	}
}
