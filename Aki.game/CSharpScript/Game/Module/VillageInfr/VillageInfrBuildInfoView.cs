using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.VillageInfr;

public class VillageInfrBuildInfoView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateBuildPanel_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VillageInfrBuildInfoView _003C_003E4__this;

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
			VillageInfrBuildInfoView villageInfrBuildInfoView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = villageInfrBuildInfoView.BuildPanel.CreateThenShowByActorAsync(((UActorComponent)villageInfrBuildInfoView.GetItem(3)).GetOwner(), villageInfrBuildInfoView.OpenParam as IVillageInfrBuildInfoParam);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateBuildPanel_003Ed__14>(ref val2, ref this);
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
	private struct _003CCreateCaption_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VillageInfrBuildInfoView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VillageInfrBuildInfoView CS_0024_003C_003E8__locals5 = _003C_003E4__this;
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
						goto IL_00dd;
					}
					val2 = CS_0024_003C_003E8__locals5.Caption.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals5.GetItem(1)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateCaption_003Ed__12>(ref val, ref this);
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
				val2 = CS_0024_003C_003E8__locals5.RefreshCurrencyList();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateCaption_003Ed__12>(ref val, ref this);
					return;
				}
				goto IL_00dd;
				IL_00dd:
				val.GetResult();
				CS_0024_003C_003E8__locals5.Caption.SetCloseCallBack(() =>
				{
					CS_0024_003C_003E8__locals5.CloseMe();
				});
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
	private struct _003CCreateChatItem_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VillageInfrBuildInfoView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VillageInfrBuildInfoView villageInfrBuildInfoView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = villageInfrBuildInfoView.ChatItem.CreateThenShowByActorAsync(((UActorComponent)villageInfrBuildInfoView.GetItem(5)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateChatItem_003Ed__15>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VillageInfrBuildInfoView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VillageInfrBuildInfoView villageInfrBuildInfoView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					villageInfrBuildInfoView.SetOpenParam();
					UniTask val = UniTask.WhenAll(new UniTask[3]
					{
						villageInfrBuildInfoView.CreateCaption(),
						villageInfrBuildInfoView.CreateBuildPanel(),
						villageInfrBuildInfoView.CreateChatItem()
					});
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
	private struct _003CRefreshCurrencyList_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VillageInfrBuildInfoView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VillageInfrBuildInfoView villageInfrBuildInfoView = _003C_003E4__this;
			try
			{
				Awaiter val4;
				if (num != 0)
				{
					List<int> list = new List<int>();
					if (villageInfrBuildInfoView.SelectType == EVillageInfrSelectType.Tree)
					{
						Nullable infrTreeBuild = VillageInfrConfig.Instance.GetInfrTreeBuild(villageInfrBuildInfoView.SelectId);
						object obj;
						InfrV2TreeBuild val;
						if (!infrTreeBuild.HasValue)
						{
							obj = null;
						}
						else
						{
							val = infrTreeBuild.GetValueOrDefault();
							obj = val.Requirement();
						}
						if (obj != null)
						{
							val = infrTreeBuild.Value;
							Dictionary<int, int>.KeyCollection.Enumerator enumerator = val.Requirement().Keys.GetEnumerator();
							try
							{
								while (enumerator.MoveNext())
								{
									int current = enumerator.Current;
									list.Add(current);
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
					}
					else
					{
						Nullable infrLevel = VillageInfrConfig.Instance.GetInfrLevel(villageInfrBuildInfoView.SelectId);
						object obj2;
						InfrV2Level val2;
						if (!infrLevel.HasValue)
						{
							obj2 = null;
						}
						else
						{
							val2 = infrLevel.GetValueOrDefault();
							obj2 = val2.Requirement();
						}
						if (obj2 != null)
						{
							val2 = infrLevel.Value;
							Dictionary<int, int>.KeyCollection.Enumerator enumerator = val2.Requirement().Keys.GetEnumerator();
							try
							{
								while (enumerator.MoveNext())
								{
									int current2 = enumerator.Current;
									list.Add(current2);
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
					}
					UniTask val3 = villageInfrBuildInfoView.Caption.SetCurrencyItemList(list.ToArray());
					val4 = val3.GetAwaiter();
					if (!val4.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val4;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshCurrencyList_003Ed__13>(ref val4, ref this);
						return;
					}
				}
				else
				{
					val4 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val4.GetResult();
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

	private int SelectId;

	private EVillageInfrSelectType SelectType;

	private readonly PopupCaptionItem Caption = new PopupCaptionItem();

	private readonly VillageInfrBuildPanel BuildPanel = new VillageInfrBuildPanel();

	private readonly ChatItem ChatItem = new ChatItem();

	private Action? CloseCb;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIButtonComponent)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIVerticalLayout)),
			(5, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(0, new Action(OnClickMaskClose)),
			(2, new Action(OnClickBack))
		};
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<IVillageInfrBuildInfoParam>(EEventName.VillageInfrMainViewOnSelect, OnSelect);
		EventSystem.Instance.Add(EEventName.CloseVillageInfrBuildInfoView, (Action)OnClickMaskClose);
		EventSystem.Instance.Add(EEventName.VillageInfrMissionItemClick, (Action)OnClickMaskClose);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.VillageInfrMainViewOnSelect, (Delegate)new Action<IVillageInfrBuildInfoParam>(OnSelect));
		EventSystem.Instance.Remove(EEventName.CloseVillageInfrBuildInfoView, (Action)OnClickMaskClose);
		EventSystem.Instance.Remove(EEventName.VillageInfrMissionItemClick, (Action)OnClickMaskClose);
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

	private void SetOpenParam()
	{
		IVillageInfrBuildInfoParam villageInfrBuildInfoParam = OpenParam as IVillageInfrBuildInfoParam;
		SelectType = villageInfrBuildInfoParam.SelectType;
		SelectId = villageInfrBuildInfoParam.SelectId;
		CloseCb = villageInfrBuildInfoParam.CloseCb;
	}

	[AsyncStateMachine(typeof(_003CCreateCaption_003Ed__12))]
	private UniTask CreateCaption()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateCaption_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateCaption_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshCurrencyList_003Ed__13))]
	private UniTask RefreshCurrencyList()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshCurrencyList_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshCurrencyList_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateBuildPanel_003Ed__14))]
	private UniTask CreateBuildPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateBuildPanel_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateBuildPanel_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateChatItem_003Ed__15))]
	private UniTask CreateChatItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateChatItem_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateChatItem_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetButton(0)).RootUIComp.Get().SetUIActive(false);
		RefreshBuildInfo();
		RefreshChat();
	}

	private void RefreshBuildInfo()
	{
		VillageInfrModel modelData = VillageInfrModel.Instance;
		BuildPanel.SetBottomBtnClickCb(() =>
		{
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			CloseCb?.Invoke();
			CloseMe();
			if (SelectType == EVillageInfrSelectType.Tree)
			{
				Nullable infrTreeBuild = VillageInfrConfig.Instance.GetInfrTreeBuild(SelectId);
				InfrV2TreeBuild value;
				if (!modelData.GetTreeIsUnlock(SelectId))
				{
					value = infrTreeBuild.Value;
					SkipTaskManager.RunByConfigId(value.LockJumpId);
				}
				else if (!modelData.GetCanTreeLevelUp(SelectId) && !modelData.GetTreeIsComplete(SelectId))
				{
					UniTaskExtensions.Forget<bool>(VillageInfrController.Instance.RequestInfrV2ManualSwitchTraceTree(SelectId));
					value = infrTreeBuild.Value;
					SkipTaskManager.RunByConfigId(value.JumpId);
				}
				else
				{
					value = infrTreeBuild.Value;
					SkipTaskManager.RunByConfigId(value.JumpId);
				}
			}
			else
			{
				SkipTaskManager.RunByConfigId(ConfigCommonParamById.GetIntConfig("VillageInfrLevelAccessPath").Value);
			}
		});
	}

	private void RefreshChat(bool isStart = false)
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<InfrV2PopupMsg> popupMsgAll = VillageInfrConfig.Instance.GetPopupMsgAll();
		EVillageInfrPopupMsgType popupMsgType = GetPopupMsgType();
		List<InfrV2PopupMsg> list = new List<InfrV2PopupMsg>();
		if (SelectType == EVillageInfrSelectType.Tree)
		{
			foreach (InfrV2PopupMsg item in popupMsgAll)
			{
				InfrV2PopupMsg current = item;
				if (current.Type == (int)popupMsgType && current.TreeId == SelectId)
				{
					list.Add(current);
				}
			}
		}
		else
		{
			foreach (InfrV2PopupMsg item2 in popupMsgAll)
			{
				InfrV2PopupMsg current2 = item2;
				if (current2.Type == (int)popupMsgType)
				{
					list.Add(current2);
				}
			}
		}
		if (list.Count <= 0)
		{
			ChatItem.SetShow(visible: false);
			return;
		}
		ChatItem.SetShow(visible: true, !isStart);
		InfrV2PopupMsg val = list[(int)Math.Floor(new Random().NextDouble() * (double)list.Count)];
		ChatItem.Refresh(new VillageInfrChat
		{
			HeadTexture = val.HeadTexturePath,
			Chat = val.Text
		});
	}

	private EVillageInfrPopupMsgType GetPopupMsgType()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Invalid comparison between Unknown and I4
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Invalid comparison between Unknown and I4
		VillageInfrModel instance = VillageInfrModel.Instance;
		if (SelectType == EVillageInfrSelectType.Tree)
		{
			IVillageInfrTreeData treeData = instance.GetTreeData(SelectId);
			if (treeData != null && (int)treeData.Status == 0)
			{
				return EVillageInfrPopupMsgType.TreeLock;
			}
			if (treeData != null && (int)treeData.Status == 1)
			{
				if (instance.GetCanTreeLevelUp(SelectId))
				{
					return EVillageInfrPopupMsgType.TreeCanBuild;
				}
				return EVillageInfrPopupMsgType.TreeProgress;
			}
			if (treeData != null && (int)treeData.Status == 2)
			{
				return EVillageInfrPopupMsgType.TreeComplete;
			}
			return EVillageInfrPopupMsgType.TreeLock;
		}
		if (instance.GetVillageLevel() >= VillageInfrConfig.Instance.GetInfrMaxLevel())
		{
			return EVillageInfrPopupMsgType.VillageComplete;
		}
		if (instance.GetCanVillageLevelUp())
		{
			return EVillageInfrPopupMsgType.VillageCanBuild;
		}
		return EVillageInfrPopupMsgType.VillageProgress;
	}

	private void OnClickMaskClose()
	{
		CloseCb?.Invoke();
		CloseMe();
	}

	private void OnClickBack()
	{
		CloseCb?.Invoke();
		CloseMe();
	}

	public void SetCloseCallBack(Action cb)
	{
		CloseCb = cb;
	}

	private void OnSelect(IVillageInfrBuildInfoParam param)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		OpenParam = param;
		SetOpenParam();
		UniTaskExtensions.Forget(RefreshCurrencyList());
		RefreshBuildInfo();
		RefreshChat();
		BuildPanel.Refresh(param);
	}
}
