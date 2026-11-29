using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Gamepad;
using CSharpScript.Game.Module.SkillButtonUi;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.FirstPersonTurret.View;

public class FirstPersonTurretView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateRoleHpPanelAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FirstPersonTurretView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FirstPersonTurretView firstPersonTurretView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b3;
				}
				UUIItem? item = firstPersonTurretView.GetItem(Info.Instance.IsInTouch() ? 7 : 6);
				AActor val2 = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
				if (val2 != null)
				{
					firstPersonTurretView.RoleHpPanel = new FirstPersonTurretRoleHpPanel();
					firstPersonTurretView.AddChild(firstPersonTurretView.RoleHpPanel);
					UniTask val3 = firstPersonTurretView.RoleHpPanel.OnlyCreateByActorAsync(val2);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateRoleHpPanelAsync_003Ed__17>(ref val, ref this);
						return;
					}
					goto IL_00b3;
				}
				goto end_IL_000e;
				IL_00b3:
				val.GetResult();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateSkillItemAsync_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UUIButtonComponent button;

		public FirstPersonTurretSkillItemParam param;

		public FirstPersonTurretView _003C_003E4__this;

		private FirstPersonTurretSkillItem _003CskillItem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FirstPersonTurretView firstPersonTurretView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009e;
				}
				UUIButtonComponent val2 = button;
				AActor val3 = ((val2 != null) ? ((UActorComponent)val2).GetOwner() : null);
				if (val3 != null)
				{
					_003CskillItem_003E5__2 = new FirstPersonTurretSkillItem();
					UniTask val4 = _003CskillItem_003E5__2.NewByRootActorAsync(val3, param);
					val = val4.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateSkillItemAsync_003Ed__23>(ref val, ref this);
						return;
					}
					goto IL_009e;
				}
				goto end_IL_000e;
				IL_009e:
				val.GetResult();
				firstPersonTurretView.SkillItemList.Add(_003CskillItem_003E5__2);
				ESkillButtonType? turretButtonType = _003CskillItem_003E5__2.GetTurretButtonType();
				if (turretButtonType.HasValue)
				{
					if (firstPersonTurretView.SkillItemMap.TryGetValue(turretButtonType.Value, out List<FirstPersonTurretSkillItem> value))
					{
						value.Add(_003CskillItem_003E5__2);
					}
					else
					{
						firstPersonTurretView.SkillItemMap[turretButtonType.Value] = new List<FirstPersonTurretSkillItem>(1) { _003CskillItem_003E5__2 };
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CskillItem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CskillItem_003E5__2 = null;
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
	private struct _003CCreateSkillItemsAsync_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FirstPersonTurretView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			//IL_019f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FirstPersonTurretView firstPersonTurretView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0122;
				}
				if (num != 1)
				{
					UniTask val2;
					if (Info.Instance.IsInTouch())
					{
						val2 = UniTask.WhenAll(new UniTask[4]
						{
							firstPersonTurretView.CreateSkillItemAsync(firstPersonTurretView.GetButton(2), new FirstPersonTurretSkillItemParam
							{
								InputIndex = 0,
								ButtonType = ESkillButtonType.攻击
							}),
							firstPersonTurretView.CreateSkillItemAsync(firstPersonTurretView.GetButton(3), new FirstPersonTurretSkillItemParam
							{
								InputIndex = 1,
								ButtonType = ESkillButtonType.攻击
							}),
							firstPersonTurretView.CreateSkillItemAsync(firstPersonTurretView.GetButton(4), new FirstPersonTurretSkillItemParam
							{
								InputIndex = 2,
								ButtonType = ESkillButtonType.技能1
							}),
							firstPersonTurretView.CreateSkillItemAsync(firstPersonTurretView.GetButton(5), new FirstPersonTurretSkillItemParam
							{
								InputIndex = 3,
								ButtonType = ESkillButtonType.大招
							})
						});
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateSkillItemsAsync_003Ed__22>(ref val, ref this);
							return;
						}
						goto IL_0122;
					}
					val2 = UniTask.WhenAll(new UniTask[3]
					{
						firstPersonTurretView.CreateSkillItemAsync(firstPersonTurretView.GetButton(2), new FirstPersonTurretSkillItemParam
						{
							InputIndex = 0,
							ButtonType = ESkillButtonType.攻击
						}),
						firstPersonTurretView.CreateSkillItemAsync(firstPersonTurretView.GetButton(3), new FirstPersonTurretSkillItemParam
						{
							InputIndex = 1,
							ButtonType = ESkillButtonType.技能1
						}),
						firstPersonTurretView.CreateSkillItemAsync(firstPersonTurretView.GetButton(4), new FirstPersonTurretSkillItemParam
						{
							InputIndex = 2,
							ButtonType = ESkillButtonType.大招
						})
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateSkillItemsAsync_003Ed__22>(ref val, ref this);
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
				goto end_IL_000e;
				IL_0122:
				val.GetResult();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FirstPersonTurretView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FirstPersonTurretView firstPersonTurretView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIItem? item = firstPersonTurretView.GetItem(Info.Instance.IsInTouch() ? 0 : 0);
					if (item != null)
					{
						item.SetUIActive(false);
					}
					firstPersonTurretView.ExitButton = firstPersonTurretView.GetButton(Info.Instance.IsInTouch() ? 6 : 5);
					UUIButtonComponent? exitButton = firstPersonTurretView.ExitButton;
					if (exitButton != null)
					{
						exitButton.OnClickCallBack.Bind((Action)firstPersonTurretView.OnSignoutClicked);
					}
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						firstPersonTurretView.CreateRoleHpPanelAsync(),
						firstPersonTurretView.CreateSkillItemsAsync()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val2, ref this);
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
				firstPersonTurretView.RefreshGamepadPsFeedback();
				firstPersonTurretView.RefreshAllSkillItems();
				List<FirstPersonTurretSkillItem>.Enumerator enumerator = firstPersonTurretView.SkillItemList.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						FirstPersonTurretSkillItem current = enumerator.Current;
						current.RefreshEnable(bForce: true);
						current.RefreshSkillCoolDownOnShow();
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

	public Action? OnExitClicked;

	private const string PS_FEEDBACK_ID = "FirstPersonTurret";

	private UUIButtonComponent? ExitButton;

	private readonly List<FirstPersonTurretSkillItem> SkillItemList = new List<FirstPersonTurretSkillItem>();

	private readonly Dictionary<ESkillButtonType, List<FirstPersonTurretSkillItem>> SkillItemMap = new Dictionary<ESkillButtonType, List<FirstPersonTurretSkillItem>>();

	private FirstPersonTurretRoleHpPanel? RoleHpPanel;

	private TMap<EKSC_AttrType, int>? AttrMap;

	private int? LastSyncHp;

	private int? LastSyncMaxHp;

	protected override void OnRegisterComponent()
	{
		if (Info.Instance.IsInTouch())
		{
			int num = 8;
			List<(int, Type)> list = new List<(int, Type)>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
			int num2 = 0;
			span[num2] = (0, typeof(UUIItem));
			num2++;
			span[num2] = (1, typeof(UUIItem));
			num2++;
			span[num2] = (2, typeof(UUIButtonComponent));
			num2++;
			span[num2] = (3, typeof(UUIButtonComponent));
			num2++;
			span[num2] = (4, typeof(UUIButtonComponent));
			num2++;
			span[num2] = (5, typeof(UUIButtonComponent));
			num2++;
			span[num2] = (6, typeof(UUIButtonComponent));
			num2++;
			span[num2] = (7, typeof(UUIItem));
			ComponentRegisterInfos = list;
		}
		else
		{
			int num2 = 7;
			List<(int, Type)> list2 = new List<(int, Type)>(num2);
			CollectionsMarshal.SetCount(list2, num2);
			Span<(int, Type)> span = CollectionsMarshal.AsSpan(list2);
			int num = 0;
			span[num] = (0, typeof(UUIItem));
			num++;
			span[num] = (1, typeof(UUIItem));
			num++;
			span[num] = (2, typeof(UUIButtonComponent));
			num++;
			span[num] = (3, typeof(UUIButtonComponent));
			num++;
			span[num] = (4, typeof(UUIButtonComponent));
			num++;
			span[num] = (5, typeof(UUIButtonComponent));
			num++;
			span[num] = (6, typeof(UUIItem));
			ComponentRegisterInfos = list2;
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__11))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<ESkillButtonRefreshReason>(EEventName.OnSkillButtonDataRefresh, OnSkillButtonDataRefresh);
		EventSystem.Instance.Add<ESkillButtonType, int>(EEventName.OnSkillButtonEnableRefresh, OnSkillButtonEnableRefresh);
		EventSystem.Instance.Add<ESkillButtonType>(EEventName.OnSkillButtonVisibleRefresh, OnSkillButtonVisibleRefresh);
		EventSystem.Instance.Add<ESkillButtonType>(EEventName.OnSkillButtonDynamicEffectRefresh, OnSkillButtonDynamicEffectRefresh);
		EventSystem.Instance.Add<ESkillButtonType, int, int>(EEventName.OnSkillButtonCustomRefresh, OnSkillButtonCustomRefresh);
		EventSystem.Instance.Add<ESkillButtonType>(EEventName.OnSkillButtonSkillIdRefresh, OnSkillButtonSkillIdRefresh);
		EventSystem.Instance.Add<ESkillButtonType>(EEventName.OnSkillButtonAttributeRefresh, OnSkillButtonAttributeRefresh);
		EventSystem.Instance.Add<ESkillButtonType>(EEventName.OnSkillButtonIconPathRefresh, OnSkillButtonIconPathRefresh);
		EventSystem.Instance.Add<ESkillButtonType>(EEventName.OnSkillButtonCdRefresh, OnSkillButtonCdRefresh);
		EventSystem.Instance.Add<ESkillButtonType>(EEventName.OnSkillButtonLongPressRefresh, OnSkillButtonLongPressRefresh);
		EventSystem.Instance.Add<ESkillButtonType>(EEventName.OnSkillButtonExtraEffectRefresh, OnSkillButtonExtraEffectRefresh);
		EventSystem.Instance.Add<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, OnInputControllerChange);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnSkillButtonDataRefresh, (Delegate)new Action<ESkillButtonRefreshReason>(OnSkillButtonDataRefresh));
		EventSystem.Instance.Remove(EEventName.OnSkillButtonEnableRefresh, (Delegate)new Action<ESkillButtonType, int>(OnSkillButtonEnableRefresh));
		EventSystem.Instance.Remove(EEventName.OnSkillButtonVisibleRefresh, (Delegate)new Action<ESkillButtonType>(OnSkillButtonVisibleRefresh));
		EventSystem.Instance.Remove(EEventName.OnSkillButtonDynamicEffectRefresh, (Delegate)new Action<ESkillButtonType>(OnSkillButtonDynamicEffectRefresh));
		EventSystem.Instance.Remove(EEventName.OnSkillButtonCustomRefresh, (Delegate)new Action<ESkillButtonType, int, int>(OnSkillButtonCustomRefresh));
		EventSystem.Instance.Remove(EEventName.OnSkillButtonSkillIdRefresh, (Delegate)new Action<ESkillButtonType>(OnSkillButtonSkillIdRefresh));
		EventSystem.Instance.Remove(EEventName.OnSkillButtonAttributeRefresh, (Delegate)new Action<ESkillButtonType>(OnSkillButtonAttributeRefresh));
		EventSystem.Instance.Remove(EEventName.OnSkillButtonIconPathRefresh, (Delegate)new Action<ESkillButtonType>(OnSkillButtonIconPathRefresh));
		EventSystem.Instance.Remove(EEventName.OnSkillButtonCdRefresh, (Delegate)new Action<ESkillButtonType>(OnSkillButtonCdRefresh));
		EventSystem.Instance.Remove(EEventName.OnSkillButtonLongPressRefresh, (Delegate)new Action<ESkillButtonType>(OnSkillButtonLongPressRefresh));
		EventSystem.Instance.Remove(EEventName.OnSkillButtonExtraEffectRefresh, (Delegate)new Action<ESkillButtonType>(OnSkillButtonExtraEffectRefresh));
		EventSystem.Instance.Remove<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, OnInputControllerChange);
	}

	protected override void OnAfterShow()
	{
		RefreshGamepadPsFeedback();
	}

	protected override void OnTick(float delta)
	{
		InitPlayerData();
		RefreshKscPlayerHp();
		RoleHpPanel?.Tick(delta);
		foreach (FirstPersonTurretSkillItem skillItem in SkillItemList)
		{
			skillItem.Tick(delta);
		}
	}

	protected override void OnBeforeDestroy()
	{
		GamepadController.Instance.RemoveFeedbackReason(EGamepadPsFeedbackReason.FirstPersonTurret);
		RoleHpPanel = null;
		foreach (FirstPersonTurretSkillItem skillItem in SkillItemList)
		{
			skillItem.RestoreActionInput();
			skillItem.Destroy();
		}
		SkillItemList.Clear();
		SkillItemMap.Clear();
		ClearKscPlayerData();
	}

	[AsyncStateMachine(typeof(_003CCreateRoleHpPanelAsync_003Ed__17))]
	private UniTask CreateRoleHpPanelAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateRoleHpPanelAsync_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateRoleHpPanelAsync_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ClearKscPlayerData()
	{
		AttrMap = null;
		LastSyncHp = null;
		LastSyncMaxHp = null;
	}

	private void InitPlayerData()
	{
		AKSC_Entity val = KuroSimpleCombatController.Instance.CurSubModel?.KscPlayerEntity;
		if (val == null)
		{
			AttrMap = null;
			return;
		}
		UKSC_SkillComp skillComp = val.GetSkillComp();
		object obj;
		if (skillComp == null)
		{
			obj = null;
		}
		else
		{
			UKSC_AttrSet attrSet_ = skillComp.AttrSet_;
			obj = ((attrSet_ != null) ? attrSet_.Attrs_ : null);
		}
		TMap<EKSC_AttrType, int> val2 = (TMap<EKSC_AttrType, int>)obj;
		if (val2 == null)
		{
			AttrMap = null;
		}
		else
		{
			AttrMap = val2;
		}
	}

	private void RefreshKscPlayerHp()
	{
		if (AttrMap != null)
		{
			int num = default;
			int hp = (AttrMap.TryGetValue((EKSC_AttrType)3, ref num) ? num : 0);
			int num2 = default;
			int maxHp = (AttrMap.TryGetValue((EKSC_AttrType)2, ref num2) ? num2 : 0);
			TrySyncKscPlayerHp(hp, maxHp);
		}
	}

	private void TrySyncKscPlayerHp(int hp, int maxHp)
	{
		if (LastSyncHp != hp || LastSyncMaxHp != maxHp)
		{
			LastSyncHp = hp;
			LastSyncMaxHp = maxHp;
			RoleHpPanel?.Refresh(LastSyncHp.Value, LastSyncMaxHp.Value);
		}
	}

	[AsyncStateMachine(typeof(_003CCreateSkillItemsAsync_003Ed__22))]
	private UniTask CreateSkillItemsAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateSkillItemsAsync_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateSkillItemsAsync_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateSkillItemAsync_003Ed__23))]
	private UniTask CreateSkillItemAsync(UUIButtonComponent? button, FirstPersonTurretSkillItemParam param)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateSkillItemAsync_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.button = button;
		obj.param = param;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateSkillItemAsync_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshAllSkillItems()
	{
		RefreshSkillItemsByButtonType(ESkillButtonType.攻击);
		RefreshSkillItemsByButtonType(ESkillButtonType.技能1);
		RefreshSkillItemsByButtonType(ESkillButtonType.大招);
	}

	private void RefreshSkillItemsByButtonType(ESkillButtonType buttonType)
	{
		ForEachSkillItem(buttonType, (FirstPersonTurretSkillItem skillItem) =>
		{
			SkillButtonData skillButtonDataByButton = SkillButtonUiModel.Instance.GetSkillButtonDataByButton(buttonType);
			if (skillButtonDataByButton == null || skillButtonDataByButton.GetSkillId() == 0)
			{
				skillItem.Deactivate();
			}
			else
			{
				skillItem.Refresh(skillButtonDataByButton);
			}
		});
	}

	private void ForEachSkillItem(ESkillButtonType buttonType, Action<FirstPersonTurretSkillItem> callback)
	{
		if (!SkillItemMap.TryGetValue(buttonType, out List<FirstPersonTurretSkillItem> value))
		{
			return;
		}
		foreach (FirstPersonTurretSkillItem item in value)
		{
			callback(item);
		}
	}

	private void OnSignoutClicked()
	{
		OnExitClicked?.Invoke();
	}

	private void RefreshGamepadPsFeedback()
	{
		if (Info.Instance.IsInGamepad())
		{
			GamepadController.Instance.TryAddFeedbackReason(EGamepadPsFeedbackReason.FirstPersonTurret, "FirstPersonTurret");
		}
		else
		{
			GamepadController.Instance.RemoveFeedbackReason(EGamepadPsFeedbackReason.FirstPersonTurret);
		}
	}

	private void OnInputControllerChange(EInputControllerType _1, EInputControllerType _2)
	{
		RefreshGamepadPsFeedback();
	}

	private void OnSkillButtonDataRefresh(ESkillButtonRefreshReason refreshReason)
	{
		RefreshAllSkillItems();
	}

	private void OnSkillButtonEnableRefresh(ESkillButtonType buttonType, int extendCoolDown)
	{
		ForEachSkillItem(buttonType, (FirstPersonTurretSkillItem skillItem) =>
		{
			if (skillItem.GetSkillButtonData() != null)
			{
				skillItem.RefreshEnable();
			}
		});
	}

	private void OnSkillButtonVisibleRefresh(ESkillButtonType buttonType)
	{
		ForEachSkillItem(buttonType, (FirstPersonTurretSkillItem skillItem) =>
		{
			if (skillItem.GetSkillButtonData() != null)
			{
				skillItem.RefreshVisible();
				skillItem.RefreshKey();
			}
		});
	}

	private void OnSkillButtonDynamicEffectRefresh(ESkillButtonType buttonType)
	{
		ForEachSkillItem(buttonType, (FirstPersonTurretSkillItem skillItem) =>
		{
			if (skillItem.GetSkillButtonData() != null)
			{
				skillItem.RefreshDynamicEffect();
			}
		});
	}

	private void OnSkillButtonCustomRefresh(ESkillButtonType buttonType, int from, int param)
	{
		ForEachSkillItem(buttonType, (FirstPersonTurretSkillItem skillItem) =>
		{
			if (skillItem.GetSkillButtonData() != null)
			{
				skillItem.RefreshCustomHdData(from, param);
			}
		});
	}

	private void OnSkillButtonSkillIdRefresh(ESkillButtonType buttonType)
	{
		RefreshSkillItemsByButtonType(buttonType);
	}

	private void OnSkillButtonAttributeRefresh(ESkillButtonType buttonType)
	{
		ForEachSkillItem(buttonType, (FirstPersonTurretSkillItem skillItem) =>
		{
			skillItem.RefreshAttribute();
		});
	}

	private void OnSkillButtonIconPathRefresh(ESkillButtonType buttonType)
	{
		ForEachSkillItem(buttonType, (FirstPersonTurretSkillItem skillItem) =>
		{
			skillItem.RefreshSkillIcon();
			skillItem.RefreshSkillName();
		});
	}

	private void OnSkillButtonCdRefresh(ESkillButtonType buttonType)
	{
		ForEachSkillItem(buttonType, (FirstPersonTurretSkillItem skillItem) =>
		{
			skillItem.RefreshSkillCoolDown();
		});
	}

	private void OnSkillButtonLongPressRefresh(ESkillButtonType buttonType)
	{
		ForEachSkillItem(buttonType, (FirstPersonTurretSkillItem skillItem) =>
		{
			skillItem.RefreshSkillButtonLongPress();
			skillItem.RefreshConfigLongPress();
		});
	}

	private void OnSkillButtonExtraEffectRefresh(ESkillButtonType buttonType)
	{
		ForEachSkillItem(buttonType, (FirstPersonTurretSkillItem skillItem) =>
		{
			skillItem.RefreshExtraEffect();
		});
	}
}
