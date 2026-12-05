using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.MoonChasing;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class BusinessTipsShopView(UiViewInfo info) : UiViewBase(info)
{
	private static class EComponentDefine
	{
		public const int Title = 0;

		public const int CharacterListItem = 1;

		public const int SingleLevelItem = 2;

		public const int SingleLevel = 3;

		public const int MultiLevelItem = 4;

		public const int MultiLevelBefore = 5;

		public const int MultiLevelAfter = 6;

		public const int ConfirmBtn = 7;

		public const int BestSuccessItem = 8;

		public const int ShoppingItem = 9;

		public const int PlayerRoleItem = 10;

		public const int HelpRoleItem = 11;

		public const int SkipBtn = 12;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitCharacterListModule_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BusinessTipsShopView _003C_003E4__this;

		private IBusinessTipsShopData _003CopenParam_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BusinessTipsShopView businessTipsShopView = _003C_003E4__this;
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
						goto IL_012b;
					}
					businessTipsShopView.CharacterListModule = new CharacterListModule<CharacterItemWithAdd>(businessTipsShopView.InitCharacterItemWithAdd);
					val2 = businessTipsShopView.CharacterListModule.CreateByActorAsync(((UActorComponent)businessTipsShopView.GetItem(1)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitCharacterListModule_003Ed__16>(ref val, ref this);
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
				_003CopenParam_003E5__2 = (IBusinessTipsShopData)businessTipsShopView.OpenParam;
				businessTipsShopView.CharacterList = _003CopenParam_003E5__2.LastData.GetCharacterDataList();
				val2 = businessTipsShopView.CharacterListModule.RefreshByDataAsync(businessTipsShopView.CharacterList);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitCharacterListModule_003Ed__16>(ref val, ref this);
					return;
				}
				goto IL_012b;
				IL_012b:
				val.GetResult();
				EditTeamData editTeamDataById = MoonChasingBusinessModel.Instance.GetEditTeamDataById(_003CopenParam_003E5__2.RoleId);
				_003CopenParam_003E5__2.LastData.SetCharacterDataByEditTeamData(editTeamDataById);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CopenParam_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CopenParam_003E5__2 = null;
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
	private struct _003CInitHelperRoleItem_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BusinessTipsShopView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BusinessTipsShopView businessTipsShopView = _003C_003E4__this;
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
						goto IL_010b;
					}
					IBusinessTipsShopData businessTipsShopData = (IBusinessTipsShopData)businessTipsShopView.OpenParam;
					businessTipsShopView.HelperRoleItem = new BusinessShopRoleItem();
					businessTipsShopView.HelperRoleItem.Refresh(businessTipsShopData.RoleId);
					val2 = businessTipsShopView.HelperRoleItem.CreateThenShowByActorAsync(((UActorComponent)businessTipsShopView.GetItem(11)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitHelperRoleItem_003Ed__19>(ref val, ref this);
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
				val2 = businessTipsShopView.HelperRoleItem.RefreshAsync();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitHelperRoleItem_003Ed__19>(ref val, ref this);
					return;
				}
				goto IL_010b;
				IL_010b:
				val.GetResult();
				businessTipsShopView.HelperRoleItem.SwitchRoleSpineAnim(ESpineAnimation.Working, 0.1f);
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
	private struct _003CInitPlayerRoleItem_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BusinessTipsShopView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BusinessTipsShopView businessTipsShopView = _003C_003E4__this;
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
						goto IL_0105;
					}
					businessTipsShopView.PlayerRoleItem = new BusinessShopRoleItem();
					int playerRoleId = MoonChasingBusinessModel.Instance.GetPlayerRoleId();
					businessTipsShopView.PlayerRoleItem.Refresh(playerRoleId);
					val2 = businessTipsShopView.PlayerRoleItem.CreateThenShowByActorAsync(((UActorComponent)businessTipsShopView.GetItem(10)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitPlayerRoleItem_003Ed__20>(ref val, ref this);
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
				val2 = businessTipsShopView.PlayerRoleItem.RefreshAsync();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitPlayerRoleItem_003Ed__20>(ref val, ref this);
					return;
				}
				goto IL_0105;
				IL_0105:
				val.GetResult();
				businessTipsShopView.PlayerRoleItem.SwitchRoleSpineAnim(ESpineAnimation.Working, 0.1f);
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
	private struct _003CInitRoleList_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BusinessTipsShopView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BusinessTipsShopView businessTipsShopView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						businessTipsShopView.InitHelperRoleItem(),
						businessTipsShopView.InitPlayerRoleItem()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitRoleList_003Ed__22>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BusinessTipsShopView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BusinessTipsShopView businessTipsShopView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIItem? item = businessTipsShopView.GetItem(2);
					if (item != null)
					{
						item.SetUIActive(false);
					}
					UUIItem? item2 = businessTipsShopView.GetItem(4);
					if (item2 != null)
					{
						item2.SetUIActive(false);
					}
					UUIButtonComponent? button = businessTipsShopView.GetButton(7);
					if (button != null)
					{
						((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
					}
					UUIItem? item3 = businessTipsShopView.GetItem(8);
					if (item3 != null)
					{
						item3.SetUIActive(false);
					}
					UUIItem? item4 = businessTipsShopView.GetItem(9);
					if (item4 != null)
					{
						item4.SetUIActive(false);
					}
					businessTipsShopView.Delegate = DelegateUtils.ToManualReleaseDelegate<FLTweenFloatSetterDynamic>((Delegate)new Action<float>(businessTipsShopView.PlayFillAmount));
					businessTipsShopView.ValueDelegate = DelegateUtils.ToManualReleaseDelegate<FLTweenFloatSetterDynamic>((Delegate)new Action<float>(businessTipsShopView.PlayCurrentValue));
					businessTipsShopView.InitLevelItem();
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						businessTipsShopView.InitCharacterListModule(),
						businessTipsShopView.InitRoleList()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__23>(ref val2, ref this);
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
				AudioSystem.Instance.PostEvent("play_ui_zuiyuejie_loading");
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

	protected CharacterListModule<CharacterItemWithAdd>? CharacterListModule;

	protected BusinessShopRoleItem? HelperRoleItem;

	protected BusinessShopRoleItem? PlayerRoleItem;

	protected List<int> RoleIdList = new List<int>();

	private List<CharacterData> CharacterList = new List<CharacterData>();

	protected ULTweener? ExpTweener;

	protected FLTweenFloatSetterDynamic? Delegate;

	protected FLTweenFloatSetterDynamic? ValueDelegate;

	protected TimerHandle? TimeHandle;

	private bool IsShoppingLevelUp;

	private const float SHOP_TWEEN_TIME = 1f;

	private const float VALUE_TIME = 0.5f;

	private const int SHOPPING_TIME = 2000;

	private bool IsShoppingMoreSuccessful => ((IBusinessTipsShopData)OpenParam).IsMoreSuccessful;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIText)),
			(6, typeof(UUIText)),
			(7, typeof(UUIButtonComponent)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(11, typeof(UUIItem)),
			(10, typeof(UUIItem)),
			(12, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(7, new Action(OnConfirm)),
			(12, new Action(OnSkip))
		};
	}

	[AsyncStateMachine(typeof(_003CInitCharacterListModule_003Ed__16))]
	private UniTask InitCharacterListModule()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitCharacterListModule_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitCharacterListModule_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitHelperRoleItem_003Ed__19))]
	private UniTask InitHelperRoleItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitHelperRoleItem_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitHelperRoleItem_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitPlayerRoleItem_003Ed__20))]
	private UniTask InitPlayerRoleItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitPlayerRoleItem_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitPlayerRoleItem_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitLevelItem()
	{
		IBusinessTipsShopData businessTipsShopData = (IBusinessTipsShopData)OpenParam;
		int roleId = businessTipsShopData.RoleId;
		EditTeamData editTeamDataById = MoonChasingBusinessModel.Instance.GetEditTeamDataById(roleId);
		IsShoppingLevelUp = editTeamDataById.Level > businessTipsShopData.LastData.Level;
		if (IsShoppingLevelUp)
		{
			UUIText? text = GetText(5);
			if (text != null)
			{
				text.SetText(businessTipsShopData.LastData.Level.ToString(), true);
			}
			UUIText? text2 = GetText(6);
			if (text2 != null)
			{
				text2.SetText(editTeamDataById.Level.ToString(), true);
			}
		}
		else
		{
			UUIText? text3 = GetText(3);
			if (text3 != null)
			{
				text3.SetText(editTeamDataById.Level.ToString(), true);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CInitRoleList_003Ed__22))]
	private UniTask InitRoleList()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitRoleList_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitRoleList_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__23))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected Obj, but got Unknown
		UUIItem? item = GetItem(9);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(0), "Moonfiesta_PartnerTip5");
		TimeHandle = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
		{
			TimeHandle = null;
			OnShoppingFinish();
		}), 2000f, (Stat)null, (string)null, true, 1f);
	}

	protected override void OnBeforeDestroy()
	{
		if (Delegate != null)
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<float>(PlayFillAmount));
			Delegate = null;
		}
		if (ValueDelegate != null)
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<float>(PlayCurrentValue));
			ValueDelegate = null;
		}
		StopTween();
	}

	private void PlayFillAmount(float value)
	{
		foreach (CharacterItemWithAdd item in CharacterListModule.GetItemList())
		{
			item.RefreshProgressAdd(value);
			if (value == 1f)
			{
				item.RefreshProgress(value);
				item.SetLightProgressWidth();
			}
		}
	}

	private void OnConfirm()
	{
		CloseMe();
	}

	private void OnSkip()
	{
		if (RemoveTimerHandle())
		{
			OnShoppingFinish();
		}
	}

	private CharacterItemWithAdd InitCharacterItemWithAdd()
	{
		return new CharacterItemWithAdd();
	}

	private void OnShoppingFinish()
	{
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		if (IsShoppingLevelUp)
		{
			UiViewSequence?.PlaySequencePurely("Success");
			UUIItem? item = GetItem(4);
			if (item != null)
			{
				item.SetUIActive(true);
			}
		}
		else
		{
			UiViewSequence?.PlaySequencePurely("Fail");
			UUIItem? item2 = GetItem(2);
			if (item2 != null)
			{
				item2.SetUIActive(true);
			}
		}
		if (IsShoppingMoreSuccessful)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(0), "Moonfiesta_TravelGreatSuccess");
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(0), "Moonfiesta_PartnerTip4");
		}
		IBusinessTipsShopData businessTipsShopData = (IBusinessTipsShopData)OpenParam;
		CharacterListModule?.SetActive(visibility: true);
		RefreshAddText();
		UUIButtonComponent? button = GetButton(7);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(true);
		}
		TrainRoleDialog trainRoleDialogByIdAndType = BusinessConfig.Instance.GetTrainRoleDialogByIdAndType(businessTipsShopData.RoleId, businessTipsShopData.TrainType);
		HelperRoleItem?.ShowDialog(trainRoleDialogByIdAndType.Dialog);
		HelperRoleItem?.SwitchRoleSpineAnim(ESpineAnimation.Success, 0f);
		PlayerRoleItem?.SwitchRoleSpineAnim(ESpineAnimation.Success, 0f);
		AudioSystem.Instance.ExecuteAction("play_ui_zuiyuejie_loading", (EAudioActionType)0, (Nullable)null);
		PlayCharacterRunFinishAction();
	}

	protected bool RemoveTimerHandle()
	{
		if (TimeHandle != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(TimeHandle);
			TimeHandle = null;
			return true;
		}
		return false;
	}

	private void RefreshAddText()
	{
		foreach (CharacterItemWithAdd item in CharacterListModule.GetItemList())
		{
			item.RefreshAddText();
		}
	}

	private void StopTween()
	{
		if (ExpTweener != null)
		{
			ExpTweener.Kill(false);
			ExpTweener = null;
		}
	}

	private void PlayCharacterRunFinishAction()
	{
		foreach (CharacterItemWithAdd item in CharacterListModule.GetItemList())
		{
			item.SetLightProgressWidth();
			item.PlayAddAction();
			item.RefreshAddText();
		}
		ExpTweener = ULTweenBPLibrary.FloatTo((UObject)(object)GlobalData.World, Delegate, 0f, 1f, 1f, 0f, (LTweenEase)5);
		ULTweener? expTweener = ExpTweener;
		if (expTweener != null)
		{
			expTweener.OnCompleteCallBack.Bind((Action)OnComplete);
		}
		AudioSystem.Instance.PostEvent("play_ui_zhuiyuejie_favorability");
	}

	private void PlayCharacterEndAction()
	{
		foreach (CharacterItemWithAdd item in CharacterListModule.GetItemList())
		{
			item.PlayEndAction();
		}
	}

	private void PlayCurrentValueTween()
	{
		ExpTweener = ULTweenBPLibrary.FloatTo((UObject)(object)GlobalData.World, ValueDelegate, 0f, 1f, 0.5f, 0f, (LTweenEase)5);
	}

	private void OnComplete()
	{
		PlayCharacterEndAction();
		PlayCurrentValueTween();
	}

	private void PlayCurrentValue(float value)
	{
		foreach (CharacterItemWithAdd item in CharacterListModule.GetItemList())
		{
			item.RefreshCurrentValue(value);
		}
	}
}
