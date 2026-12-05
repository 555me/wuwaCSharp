using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.MoonChasing;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class BusinessTipsTravelView(UiViewInfo info) : UiViewBase(info)
{
	private static class EComponentDefine
	{
		public const int Title = 0;

		public const int CharacterListItem = 1;

		public const int SkipBtn = 2;

		public const int RoleLayout = 3;

		public const int RoleItem = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitCharacterListModule_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BusinessTipsTravelView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BusinessTipsTravelView businessTipsTravelView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					businessTipsTravelView.CharacterListModule = new CharacterListModule<CharacterItemWithAdd>(businessTipsTravelView.InitCharacterItemWithAdd);
					UniTask val = businessTipsTravelView.CharacterListModule.CreateByActorAsync(((UActorComponent)businessTipsTravelView.GetItem(1)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitCharacterListModule_003Ed__24>(ref val2, ref this);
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
	private struct _003CInitRoleItemList_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BusinessTipsTravelView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BusinessTipsTravelView businessTipsTravelView = _003C_003E4__this;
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
						goto IL_0186;
					}
					IBusinessTipsTravelData businessTipsTravelData = (IBusinessTipsTravelData)businessTipsTravelView.OpenParam;
					List<int> roleList = businessTipsTravelData.RoleList;
					businessTipsTravelView.DelegateId = businessTipsTravelData.DelegateId;
					UUILayoutBase? layoutBase = businessTipsTravelView.GetLayoutBase(3);
					Func<BusinessTravelRoleItem> gridProxyCreateFunction = businessTipsTravelView.InitRoleItem;
					AActor owner = ((UActorComponent)businessTipsTravelView.GetItem(4)).GetOwner();
					businessTipsTravelView.RoleLayout = new GenericLayout<BusinessTravelRoleItem, int>(layoutBase, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
					val2 = businessTipsTravelView.RoleLayout.RefreshByDataAsync(roleList);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitRoleItemList_003Ed__25>(ref val, ref this);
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
				List<UniTask> list = new List<UniTask>();
				List<BusinessTravelRoleItem>.Enumerator enumerator = businessTipsTravelView.RoleLayout.GetLayoutItemList().GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						BusinessTravelRoleItem current = enumerator.Current;
						list.Add(current.RefreshAsync());
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
				}
				val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitRoleItemList_003Ed__25>(ref val, ref this);
					return;
				}
				goto IL_0186;
				IL_0186:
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
	private struct _003CInitRoleList_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BusinessTipsTravelView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BusinessTipsTravelView businessTipsTravelView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = businessTipsTravelView.InitRoleItemList();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitRoleList_003Ed__26>(ref val2, ref this);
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
	private struct _003COnBeforeShowAsyncImplementImplement_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BusinessTipsTravelView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BusinessTipsTravelView businessTipsTravelView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = businessTipsTravelView.OnPreparingFestival();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeShowAsyncImplementImplement_003Ed__28>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BusinessTipsTravelView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BusinessTipsTravelView businessTipsTravelView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIButtonComponent? button = businessTipsTravelView.GetButton(2);
					if (button != null)
					{
						((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
					}
					UUILayoutBase? layoutBase = businessTipsTravelView.GetLayoutBase(3);
					if (layoutBase != null)
					{
						((ULGUIBehaviour)layoutBase).RootUIComp.Get().SetUIActive(false);
					}
					businessTipsTravelView.Delegate = DelegateUtils.ToManualReleaseDelegate<FLTweenFloatSetterDynamic>((Delegate)new Action<float>(businessTipsTravelView.PlayFillAmount));
					businessTipsTravelView.ValueDelegate = DelegateUtils.ToManualReleaseDelegate<FLTweenFloatSetterDynamic>((Delegate)new Action<float>(businessTipsTravelView.PlayCurrentValue));
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						businessTipsTravelView.InitCharacterListModule(),
						businessTipsTravelView.InitRoleList()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__27>(ref val2, ref this);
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
	private struct _003COnPreparingFestival_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BusinessTipsTravelView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BusinessTipsTravelView businessTipsTravelView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					businessTipsTravelView.CharacterList = MoonChasingBusinessModel.Instance.GetCharacterValueListByRoleIds(new List<int>(), useScoreName: true);
					TrackMoonEntrust delegationConfig = BusinessConfig.Instance.GetDelegationConfig(businessTipsTravelView.DelegateId);
					List<CharacterData>.Enumerator enumerator = businessTipsTravelView.CharacterList.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							enumerator.Current.SetMaxValue(delegationConfig.AttributeMaxValue);
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					LguiUtil.Instance.SetLocalTextNew(businessTipsTravelView.GetText(0), "Moonfiesta_PartnerTip3");
					UUILayoutBase? layoutBase = businessTipsTravelView.GetLayoutBase(3);
					if (layoutBase != null)
					{
						((ULGUIBehaviour)layoutBase).RootUIComp.Get().SetUIActive(true);
					}
					UniTask val = businessTipsTravelView.CharacterListModule.RefreshByDataAsync(businessTipsTravelView.CharacterList);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnPreparingFestival_003Ed__34>(ref val2, ref this);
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
				businessTipsTravelView.CharacterListModule?.SetActive(visibility: true);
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

	protected GenericLayout<BusinessTravelRoleItem, int>? RoleLayout;

	protected List<int> RoleIdList = new List<int>();

	protected int DelegateId;

	protected int ShowIndex = -1;

	private List<CharacterData> CharacterList = new List<CharacterData>();

	protected ULTweener? ExpTweener;

	protected FLTweenFloatSetterDynamic? Delegate;

	protected FLTweenFloatSetterDynamic? ValueDelegate;

	protected TimerHandle? SkipAnimDelayTimerHandle;

	protected TimerHandle? RunTimerHandle;

	protected bool IsLastFinishShow;

	protected bool IsInResult;

	protected TimerHandle? SkipResultTimeHandle;

	protected TimerHandle? TimerHandle;

	private const float TWEEN_TIME = 1f;

	private const float VALUE_TIME = 0.5f;

	private const int RUN_TIME = 2000;

	private const int LAST_SHOW = 2000;

	private const int NORMAL_SHOW = 1000;

	private const int SKIP_RESULT_DELAY = 800;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIButtonComponent)),
			(3, typeof(UUILayoutBase)),
			(4, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (2, new Action(OnSkip)) };
	}

	[AsyncStateMachine(typeof(_003CInitCharacterListModule_003Ed__24))]
	private UniTask InitCharacterListModule()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitCharacterListModule_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitCharacterListModule_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitRoleItemList_003Ed__25))]
	private UniTask InitRoleItemList()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitRoleItemList_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitRoleItemList_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitRoleList_003Ed__26))]
	private UniTask InitRoleList()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitRoleList_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitRoleList_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__27))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__27>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnBeforeShowAsyncImplementImplement_003Ed__28))]
	protected override UniTask OnBeforeShowAsyncImplementImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeShowAsyncImplementImplement_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeShowAsyncImplementImplement_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAfterPlayStartSequence()
	{
		ShowAddCharacter();
	}

	protected override void OnBeforeDestroy()
	{
		RemoveTimerHandle();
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
		RemoveSkipAnimDelayTimerHandle();
		RemoveRunTimerHandle();
		RemoveSkipResultTimeHandle();
	}

	protected void ShowAddCharacter()
	{
		if (!IsFinishShowLastRole())
		{
			ShowIndex++;
			DelegationResultData resultData = MoonChasingBusinessModel.Instance.GetResultData();
			RoleIdList = resultData.GetRoleIdList();
			int roleId = RoleIdList[ShowIndex];
			IRoleResultData roleResultDataById = resultData.GetRoleResultDataById(roleId);
			for (int i = 0; i < 3; i++)
			{
				int currentValue = CharacterList[i].CurrentValue + roleResultDataById.CharacterValueList[i];
				CharacterList[i].SetCurrentValue(currentValue);
			}
			PlayStartAction();
			PlayCharacterStartAction();
			AddSkipAnimDelayTimerHandle();
			AddRunTimerHandle();
		}
	}

	private CharacterItemWithAdd InitCharacterItemWithAdd()
	{
		return new CharacterItemWithAdd();
	}

	private BusinessTravelRoleItem InitRoleItem()
	{
		return new BusinessTravelRoleItem();
	}

	[AsyncStateMachine(typeof(_003COnPreparingFestival_003Ed__34))]
	private UniTask OnPreparingFestival()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnPreparingFestival_003Ed__34 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnPreparingFestival_003Ed__34>(ref obj);
		return obj._003C_003Et__builder.Task;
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

	private void PlayCurrentValue(float value)
	{
		foreach (CharacterItemWithAdd item in CharacterListModule.GetItemList())
		{
			item.RefreshCurrentValue(value);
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

	private void PlayStartAction()
	{
		RoleLayout.GetLayoutItemByKey(ShowIndex)?.PlayStartAction();
	}

	private void PlayCharacterStartAction()
	{
		foreach (CharacterItemWithAdd item in CharacterListModule.GetItemList())
		{
			item.PlayStartAction();
		}
	}

	private void PlayRunFinishAction()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		BusinessTravelRoleItem layoutItemByKey = RoleLayout.GetLayoutItemByKey(ShowIndex);
		DelegationResultData resultData = MoonChasingBusinessModel.Instance.GetResultData();
		int roleId = layoutItemByKey.GetRoleId();
		IRoleResultData roleResultDataById = resultData.GetRoleResultDataById(roleId);
		List<int> lastLevelList = ((IBusinessTipsTravelData)OpenParam).LastLevelList;
		layoutItemByKey?.PlayRunFinishAction(roleResultDataById.SuccessResult, lastLevelList[ShowIndex]);
		AddSkipResultTimeHandle();
	}

	private void PlayStopRunAction()
	{
		RoleLayout.GetLayoutItemByKey(ShowIndex)?.StopRunToLastFrame();
	}

	private void PlayCharacterRunFinishAction()
	{
		foreach (CharacterItemWithAdd item in CharacterListModule.GetItemList())
		{
			item.PlayAddAction();
			item.RefreshAddText();
		}
	}

	private void PlayEndAction()
	{
		IsInResult = false;
		RoleLayout.GetLayoutItemByKey(ShowIndex)?.PlayEndAction();
	}

	private void PlayCharacterEndAction()
	{
		foreach (CharacterItemWithAdd item in CharacterListModule.GetItemList())
		{
			item.PlayEndAction();
		}
	}

	private bool IsFinishShowLastRole()
	{
		List<int> roleIdList = MoonChasingBusinessModel.Instance.GetResultData().GetRoleIdList();
		if (ShowIndex >= roleIdList.Count - 1)
		{
			return true;
		}
		return false;
	}

	private void SkipToNextStep()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(2);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
		}
		MoonChasingBusinessModel.Instance.GetResultData().SetResultCharacterList(CharacterList);
		MoonChasingController.Instance.TipsTravelSkipToNextStep();
	}

	private void AddSkipAnimDelayTimerHandle()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected Obj, but got Unknown
		UUIButtonComponent? button = GetButton(2);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
		}
		int skipAnimDelayTime = BusinessConfig.Instance.GetSkipAnimDelayTime();
		SkipAnimDelayTimerHandle = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			UUIButtonComponent? button2 = GetButton(2);
			if (button2 != null)
			{
				((ULGUIBehaviour)button2).RootUIComp.Get().SetUIActive(true);
			}
			SkipAnimDelayTimerHandle = null;
		}), (float)skipAnimDelayTime, (Stat)null, (string)null, true, 1f);
	}

	private void RemoveSkipAnimDelayTimerHandle()
	{
		if (SkipAnimDelayTimerHandle != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(SkipAnimDelayTimerHandle);
			SkipAnimDelayTimerHandle = null;
		}
	}

	private void AddRunTimerHandle()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		RunTimerHandle = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
		{
			RunFinishCallback();
		}), 2000f, (Stat)null, (string)null, true, 1f);
	}

	private bool RemoveRunTimerHandle()
	{
		if (RunTimerHandle != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(RunTimerHandle);
			RunTimerHandle = null;
			return true;
		}
		return false;
	}

	private void AddSkipResultTimeHandle()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		SkipResultTimeHandle = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
		{
			RemoveSkipResultTimeHandle();
			IsInResult = true;
		}), 800f, (Stat)null, (string)null, true, 1f);
	}

	private bool RemoveSkipResultTimeHandle()
	{
		if (SkipResultTimeHandle != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(SkipResultTimeHandle);
			SkipResultTimeHandle = null;
			return true;
		}
		return false;
	}

	private void RunFinishCallback()
	{
		RunTimerHandle = null;
		PlayRunFinishAction();
		PlayCharacterRunFinishAction();
		ExpTweener = ULTweenBPLibrary.FloatTo((UObject)(object)GlobalData.World, Delegate, 0f, 1f, 1f, 0f, (LTweenEase)5);
		ULTweener? expTweener = ExpTweener;
		if (expTweener != null)
		{
			expTweener.OnCompleteCallBack.Bind((Action)OnCompleteDelegate);
		}
		AudioSystem.Instance.PostEvent("play_ui_figure_up_1s");
	}

	private void PlayCurrentValueTween()
	{
		ExpTweener = ULTweenBPLibrary.FloatTo((UObject)(object)GlobalData.World, ValueDelegate, 0f, 1f, 0.5f, 0f, (LTweenEase)5);
	}

	private void OnCompleteDelegate()
	{
		OnComplete(isSkip: false);
	}

	private void OnComplete(bool isSkip)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected Obj, but got Unknown
		PlayCharacterEndAction();
		PlayCurrentValueTween();
		RemoveTimerHandle();
		if (isSkip)
		{
			if (IsFinishShowLastRole())
			{
				DelayToSkipToNextStep();
				return;
			}
			PlayEndAction();
			ShowAddCharacter();
			return;
		}
		TimerHandle = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
		{
			TimerHandle = null;
			if (IsFinishShowLastRole())
			{
				DelayToSkipToNextStep();
			}
			else
			{
				PlayEndAction();
				ShowAddCharacter();
			}
		}), 1000f, (Stat)null, (string)null, true, 1f);
	}

	private void DelayToSkipToNextStep()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected Obj, but got Unknown
		IsLastFinishShow = true;
		IsInResult = false;
		TimerHandle = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
		{
			TimerHandle = null;
			SkipToNextStep();
		}), 2000f, (Stat)null, (string)null, true, 1f);
	}

	private bool RemoveTimerHandle()
	{
		if (TimerHandle != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(TimerHandle);
			TimerHandle = null;
			return true;
		}
		return false;
	}

	private void OnSkip()
	{
		if (IsLastFinishShow)
		{
			RemoveTimerHandle();
			SkipToNextStep();
		}
		else if (IsInResult)
		{
			PlayStopRunAction();
			if (RemoveTimerHandle())
			{
				if (IsFinishShowLastRole())
				{
					DelayToSkipToNextStep();
					return;
				}
				PlayEndAction();
				ShowAddCharacter();
				return;
			}
			if (ExpTweener != null)
			{
				ExpTweener.Kill(false);
				ExpTweener = null;
			}
			OnComplete(isSkip: true);
		}
		else if (RemoveRunTimerHandle())
		{
			RunFinishCallback();
		}
	}
}
