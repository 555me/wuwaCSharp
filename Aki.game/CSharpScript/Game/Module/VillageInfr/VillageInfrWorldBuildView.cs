using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Plot;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.VillageInfr;

public class VillageInfrWorldBuildView(UiViewInfo viewInfo) : UiViewBase(viewInfo), IUiViewCameraBehavior
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateBuildPanel_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VillageInfrWorldBuildView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VillageInfrWorldBuildView villageInfrWorldBuildView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = villageInfrWorldBuildView.BuildPanel.CreateThenShowByActorAsync(((UActorComponent)villageInfrWorldBuildView.GetItem(1)).GetOwner(), new VillageInfrBuildInfoParam
					{
						SelectType = villageInfrWorldBuildView.SelectType,
						SelectId = ((villageInfrWorldBuildView.SelectType == EVillageInfrSelectType.Tree) ? villageInfrWorldBuildView.SelectId : VillageInfrModel.Instance.GetVillageLevel()),
						IsDelivery = true
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateBuildPanel_003Ed__12>(ref val2, ref this);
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
	private struct _003CCreateCaption_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VillageInfrWorldBuildView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_020b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0210: Unknown result type (might be due to invalid IL or missing references)
			//IL_0217: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VillageInfrWorldBuildView CS_0024_003C_003E8__locals15 = _003C_003E4__this;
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
						goto IL_0226;
					}
					val2 = CS_0024_003C_003E8__locals15.Caption.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals15.GetItem(0)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateCaption_003Ed__11>(ref val, ref this);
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
				List<int> list = new List<int>();
				if (CS_0024_003C_003E8__locals15.SelectType == EVillageInfrSelectType.Tree)
				{
					Nullable infrTreeBuild = VillageInfrConfig.Instance.GetInfrTreeBuild(CS_0024_003C_003E8__locals15.SelectId);
					object obj;
					InfrV2TreeBuild val3;
					if (!infrTreeBuild.HasValue)
					{
						obj = null;
					}
					else
					{
						val3 = infrTreeBuild.GetValueOrDefault();
						obj = val3.Requirement();
					}
					if (obj != null)
					{
						val3 = infrTreeBuild.Value;
						Dictionary<int, int>.KeyCollection.Enumerator enumerator = val3.Requirement().Keys.GetEnumerator();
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
					CS_0024_003C_003E8__locals15.Caption.SetTitleByTextIdAndArgNew("VillageInfr_Tree_Tag");
				}
				else
				{
					Nullable infrLevel = VillageInfrConfig.Instance.GetInfrLevel(CS_0024_003C_003E8__locals15.SelectId);
					object obj2;
					InfrV2Level val4;
					if (!infrLevel.HasValue)
					{
						obj2 = null;
					}
					else
					{
						val4 = infrLevel.GetValueOrDefault();
						obj2 = val4.Requirement();
					}
					if (obj2 != null)
					{
						val4 = infrLevel.Value;
						Dictionary<int, int>.KeyCollection.Enumerator enumerator = val4.Requirement().Keys.GetEnumerator();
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
					CS_0024_003C_003E8__locals15.Caption.SetTitleByTextIdAndArgNew("VillageInfr_Village_Tag");
				}
				val2 = CS_0024_003C_003E8__locals15.Caption.SetCurrencyItemList(list.ToArray());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateCaption_003Ed__11>(ref val, ref this);
					return;
				}
				goto IL_0226;
				IL_0226:
				val.GetResult();
				CS_0024_003C_003E8__locals15.Caption.SetCloseCallBack(() =>
				{
					CS_0024_003C_003E8__locals15.CloseMe();
				});
				if (CS_0024_003C_003E8__locals15.SelectType == EVillageInfrSelectType.Tree)
				{
					CS_0024_003C_003E8__locals15.Caption.SetTitleByTextIdAndArgNew("VillageInfr_Tree_Tag");
					CS_0024_003C_003E8__locals15.Caption.SetTitleIcon("/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity33/ActivityInfrastructure/SP_IconActivityTree.SP_IconActivityTree");
				}
				else
				{
					CS_0024_003C_003E8__locals15.Caption.SetTitleByTextIdAndArgNew("VillageInfr_Village_Tag");
					CS_0024_003C_003E8__locals15.Caption.SetTitleIcon("/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity33/ActivityInfrastructure/SP_IconActivityMain.SP_IconActivityMain");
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VillageInfrWorldBuildView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VillageInfrWorldBuildView villageInfrWorldBuildView = _003C_003E4__this;
			try
			{
				Awaiter val;
				Awaiter<bool> val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00f8;
					}
					val2 = VillageInfrController.Instance.RequestInfrV2Info().GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnBeforeStartAsync_003Ed__9>(ref val2, ref this);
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
				villageInfrWorldBuildView.SetOpenParam();
				UniTask val3 = UniTask.WhenAll(new UniTask[2]
				{
					villageInfrWorldBuildView.CreateCaption(),
					villageInfrWorldBuildView.CreateBuildPanel()
				});
				val = val3.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
					return;
				}
				goto IL_00f8;
				IL_00f8:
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
	private struct _003COnClickBuild_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VillageInfrWorldBuildView _003C_003E4__this;

		private int _003CcurLevel_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VillageInfrWorldBuildView villageInfrWorldBuildView = _003C_003E4__this;
			try
			{
				bool flag;
				Awaiter<bool> val;
				if (num != 0)
				{
					if (num != 1)
					{
						VillageInfrModel instance = VillageInfrModel.Instance;
						_003CcurLevel_003E5__2 = instance.GetVillageLevel();
						Nullable infrTreeBuild = VillageInfrConfig.Instance.GetInfrTreeBuild(villageInfrWorldBuildView.SelectId);
						flag = false;
						if (villageInfrWorldBuildView.SelectType == EVillageInfrSelectType.Tree)
						{
							if (!instance.GetTreeIsUnlock(villageInfrWorldBuildView.SelectId))
							{
								InfrV2TreeBuild value = infrTreeBuild.Value;
								SkipTaskManager.RunByConfigId(value.LockJumpId);
							}
							else if (instance.GetCanTreeLevelUp(villageInfrWorldBuildView.SelectId))
							{
								val = VillageInfrController.Instance.RequestInfrV2TreeBuild(villageInfrWorldBuildView.SelectId).GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnClickBuild_003Ed__20>(ref val, ref this);
									return;
								}
								goto IL_00ec;
							}
						}
						else if (VillageInfrModel.Instance.GetCanVillageLevelUp())
						{
							val = VillageInfrController.Instance.RequestInfrV2LevelUp().GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnClickBuild_003Ed__20>(ref val, ref this);
								return;
							}
							goto IL_0162;
						}
						goto IL_016b;
					}
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0162;
				}
				val = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_00ec;
				IL_016b:
				if (flag)
				{
					int infrMaxLevel = VillageInfrConfig.Instance.GetInfrMaxLevel();
					if (villageInfrWorldBuildView.SelectType == EVillageInfrSelectType.Village)
					{
						villageInfrWorldBuildView.SelectId = VillageInfrModel.Instance.GetVillageLevel();
						if (villageInfrWorldBuildView.SelectId != infrMaxLevel)
						{
							villageInfrWorldBuildView.BuildPanel.Refresh(new VillageInfrBuildInfoParam
							{
								SelectType = villageInfrWorldBuildView.SelectType,
								SelectId = VillageInfrModel.Instance.GetVillageLevel(),
								IsDelivery = true
							});
						}
					}
					if (villageInfrWorldBuildView.SelectType == EVillageInfrSelectType.Tree)
					{
						villageInfrWorldBuildView.CloseMe();
						EventSystem.Instance.Emit(EEventName.VillageDeliverySuccess);
					}
					else if (_003CcurLevel_003E5__2 + 1 < infrMaxLevel)
					{
						EventSystem.Instance.Emit(EEventName.VillageDeliverySuccess);
					}
					else
					{
						villageInfrWorldBuildView.CloseMe();
						EventSystem.Instance.Emit(EEventName.VillageCompleteDelivery);
					}
				}
				goto end_IL_000e;
				IL_00ec:
				flag = val.GetResult();
				goto IL_016b;
				IL_0162:
				flag = val.GetResult();
				goto IL_016b;
				end_IL_000e:;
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

	private string UiCameraName = "";

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)> { (2, new Action(OnClickBtnFunction)) };
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnAntiqueShopUpgradeSequenceFinished, (Action)OnSequenceFinished);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnAntiqueShopUpgradeSequenceFinished, (Action)OnSequenceFinished);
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

	private void SetOpenParam()
	{
		IVillageInfrDeliveryParam villageInfrDeliveryParam = OpenParam as IVillageInfrDeliveryParam;
		SelectType = villageInfrDeliveryParam.SelectType;
		SelectId = villageInfrDeliveryParam.SelectId;
		UiCameraName = villageInfrDeliveryParam.UiCameraName;
		if (SelectType == EVillageInfrSelectType.Village)
		{
			SelectId = VillageInfrModel.Instance.GetVillageLevel();
		}
	}

	[AsyncStateMachine(typeof(_003CCreateCaption_003Ed__11))]
	private UniTask CreateCaption()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateCaption_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateCaption_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateBuildPanel_003Ed__12))]
	private UniTask CreateBuildPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateBuildPanel_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateBuildPanel_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		RefreshBuildInfo();
		if (SelectType == EVillageInfrSelectType.Village)
		{
			EventSystem.Instance.Emit(EEventName.OnGuideTriggerEvent, "VillageInfrWorldBuildVillage");
		}
		else if (SelectType == EVillageInfrSelectType.Tree)
		{
			EventSystem.Instance.Emit(EEventName.OnGuideTriggerEvent, "VillageInfrWorldBuildTree");
		}
	}

	protected override void OnBeforeShow()
	{
		if (SelectType == EVillageInfrSelectType.Village)
		{
			UiCameraModel.Instance.DisablePlayerActor();
		}
	}

	protected override void OnAfterDestroy()
	{
		if (SelectType == EVillageInfrSelectType.Village)
		{
			UiCameraModel.Instance.EnablePlayerActor();
		}
	}

	public void PushCameraHandleByOpenView(EUiViewName viewName, int viewId, EUiCameraHandleOperationType operationType)
	{
		if (UiCameraName.Length > 0)
		{
			UiCameraController.Instance.PushCameraHandleByOpenView((EUiViewName)UiCameraName, viewId, operationType);
		}
	}

	public void PopCameraHandleByCloseView(EUiViewName viewName, EUiViewName? nextViewName, int closeViewId, EUiCameraHandleOperationType operationType)
	{
		if (UiCameraName.Length > 0)
		{
			UiCameraController.Instance.PopCameraHandleByCloseView((EUiViewName)UiCameraName, nextViewName, closeViewId, operationType);
		}
	}

	protected override void OnBeforeDestroy()
	{
		SelectId = 1;
	}

	private void RefreshBuildInfo()
	{
		BuildPanel.SetBottomBtnClickCb(() =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			UniTaskExtensions.Forget(OnClickBuild());
		});
	}

	[AsyncStateMachine(typeof(_003COnClickBuild_003Ed__20))]
	private UniTask OnClickBuild()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnClickBuild_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnClickBuild_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickBtnFunction()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget<int?>(VillageInfrController.Instance.OpenVillageInfrMainView());
	}

	private void OnSequenceFinished()
	{
		PlotController.Instance.PlotViewManager.HangPlotViewHud(isHang: false);
	}
}
