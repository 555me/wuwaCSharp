using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Kurotato.View.Pause;

public class KurotatoPopupSaveView(UiViewInfo info) : UiViewBase(info), IExtraUiPopFrameType
{
	private enum EComps
	{
		BtnHelp,
		TextSaveExpireTime,
		TextSaveTip,
		OldSavePanel,
		NewSavePanel,
		PanelOverwriteConfirm,
		ToggleOverwriteConfirm,
		BtnLeft,
		BtnRight
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateButton_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<ConfirmBoxButton> _003C_003Et__builder;

		public UUIItem uiItem;

		public KurotatoPopupSaveView _003C_003E4__this;

		public int index;

		public Action clickFunction;

		private ConfirmBoxButton _003Cbutton_003E5__2;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0207: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KurotatoPopupSaveView kurotatoPopupSaveView = _003C_003E4__this;
			ConfirmBoxButton result;
			try
			{
				Awaiter<bool> val;
				Awaiter val3;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0216;
					}
					_003Cbutton_003E5__2 = new ConfirmBoxButton();
					UniTask val2 = _003Cbutton_003E5__2.CreateByActorAsync(((UActorComponent)uiItem).GetOwner());
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateButton_003Ed__24>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val3.GetResult();
				ConfirmBox value = kurotatoPopupSaveView.Config.Value;
				List<string> list = new List<string>(value.ButtonTextIter());
				if (list.Count > index)
				{
					_003Cbutton_003E5__2.SetClickFunction(clickFunction);
					int num2 = index + 1;
					value = kurotatoPopupSaveView.Config.Value;
					if (num2 == value.DelayButtonIndex)
					{
						value = kurotatoPopupSaveView.Config.Value;
						if (value.DelayTime > 0)
						{
							ConfirmBoxButton confirmBoxButton = _003Cbutton_003E5__2;
							string textId = list[index];
							value = kurotatoPopupSaveView.Config.Value;
							confirmBoxButton.SetTimer(textId, value.DelayTime, kurotatoPopupSaveView.ConfirmBoxData.CanClickDuringTimer);
							goto IL_0182;
						}
					}
					string btnText = kurotatoPopupSaveView.ConfirmBoxData.GetBtnText(index);
					if (!StringUtils.IsBlank(btnText))
					{
						_003Cbutton_003E5__2.SetText(btnText);
					}
					else
					{
						_003Cbutton_003E5__2.SetTextById(list[index]);
					}
				}
				goto IL_0182;
				IL_0216:
				val.GetResult();
				goto IL_021e;
				IL_0182:
				if (kurotatoPopupSaveView.ConfirmBoxData.InteractionMap.TryGetValue(index, out var value2))
				{
					_003Cbutton_003E5__2.SetBtnCanClick(value2);
				}
				if (list.Count >= index + 1)
				{
					val = _003Cbutton_003E5__2.ShowAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCreateButton_003Ed__24>(ref val, ref this);
						return;
					}
					goto IL_0216;
				}
				goto IL_021e;
				IL_021e:
				result = _003Cbutton_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cbutton_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cbutton_003E5__2 = null;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003CDoSaveRecord_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KurotatoPopupSaveView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KurotatoPopupSaveView CS_0024_003C_003E8__locals2 = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					val = KurotatoController.Instance.RequestKurotatoRoleRecord().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CDoSaveRecord_003Ed__28>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				if (val.GetResult())
				{
					CS_0024_003C_003E8__locals2.CloseMe((bool _) =>
					{
						CS_0024_003C_003E8__locals2.ConfirmBoxData.GetCloseFunction()?.Invoke();
					});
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
	private struct _003CInitButton_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KurotatoPopupSaveView _003C_003E4__this;

		private Awaiter<ConfirmBoxButton[]> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KurotatoPopupSaveView kurotatoPopupSaveView = _003C_003E4__this;
			try
			{
				Awaiter<ConfirmBoxButton[]> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_010d;
				}
				ConfirmBox value = kurotatoPopupSaveView.Config.Value;
				if (new List<string>(value.ButtonTextIter()).Count > 0)
				{
					List<UniTask<ConfirmBoxButton>> list = new List<UniTask<ConfirmBoxButton>>();
					int i = 0;
					for (int count = kurotatoPopupSaveView.ButtonComponentList.Count; i < count; i++)
					{
						KurotatoPopupSaveView kurotatoPopupSaveView2 = kurotatoPopupSaveView;
						UUIButtonComponent val2 = kurotatoPopupSaveView.ButtonComponentList[i];
						int capturedIndex = i;
						Action clickFunction = () =>
						{
							kurotatoPopupSaveView2.SelectedIndex = capturedIndex + 1;
							kurotatoPopupSaveView2.OnConfirmBoxButtonClick(capturedIndex);
						};
						list.Add(kurotatoPopupSaveView.CreateButton(TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)val2).RootUIComp), capturedIndex, clickFunction));
					}
					val = UniTask.WhenAll<ConfirmBoxButton>((IEnumerable<UniTask<ConfirmBoxButton>>)list).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ConfirmBoxButton[]>, _003CInitButton_003Ed__23>(ref val, ref this);
						return;
					}
					goto IL_010d;
				}
				goto end_IL_000e;
				IL_010d:
				ConfirmBoxButton[] result = val.GetResult();
				kurotatoPopupSaveView.ButtonList.AddRange(result);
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

		public KurotatoPopupSaveView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KurotatoPopupSaveView kurotatoPopupSaveView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					ConfirmBoxDataNew confirmBoxDataNew = (kurotatoPopupSaveView.ConfirmBoxData = (ConfirmBoxDataNew)kurotatoPopupSaveView.OpenParam);
					kurotatoPopupSaveView.Config = ConfirmBoxConfig.Instance.GetConfirmBoxConfig((int)confirmBoxDataNew.ConfigId);
					object[] textArgs = confirmBoxDataNew.TextArgs;
					object[] args = textArgs ?? Array.Empty<object>();
					LguiUtil instance = LguiUtil.Instance;
					UUIText? text = kurotatoPopupSaveView.GetText(2);
					ConfirmBox value = kurotatoPopupSaveView.Config.Value;
					instance.SetLocalTextNew(text, value.Content, args);
					kurotatoPopupSaveView.ButtonComponentList.Add(kurotatoPopupSaveView.GetButton(7));
					kurotatoPopupSaveView.ButtonComponentList.Add(kurotatoPopupSaveView.GetButton(8));
					UniTask val = UniTask.WhenAll(new UniTask[3]
					{
						kurotatoPopupSaveView.OldSavePanel.CreateThenShowByActorAsync(((UActorComponent)kurotatoPopupSaveView.GetItem(3)).GetOwner()),
						kurotatoPopupSaveView.NewSavePanel.CreateThenShowByActorAsync(((UActorComponent)kurotatoPopupSaveView.GetItem(4)).GetOwner()),
						kurotatoPopupSaveView.InitButton()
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

	private readonly KurotatoSaveArchivePanel OldSavePanel = new KurotatoSaveArchivePanel();

	private readonly KurotatoSaveArchivePanel NewSavePanel = new KurotatoSaveArchivePanel();

	private bool HasOldSave;

	private ConfirmBoxDataNew? ConfirmBoxData;

	private Nullable Config;

	private int SelectedIndex = -1;

	private readonly List<ConfirmBoxButton> ButtonList = new List<ConfirmBoxButton>();

	private readonly List<UUIButtonComponent> ButtonComponentList = new List<UUIButtonComponent>();

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (8, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickBtnHelp));
		BtnBindInfo = list2;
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

	protected override void OnStart()
	{
		RefreshSaveState();
		RefreshOverwriteConfirmPanel();
	}

	protected override void OnBeforeShow()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		IUiPopFrameInterface? childPopView = ChildPopView;
		ConfirmBox value;
		if (childPopView != null)
		{
			value = Config.Value;
			childPopView.SetBackBtnShowState(value.NeedClose);
		}
		IUiPopFrameInterface? childPopView2 = ChildPopView;
		if (childPopView2 != null)
		{
			CommonPopViewBase? popItem = childPopView2.PopItem;
			value = Config.Value;
			popItem.SetMaskResponsibleState(value.NeedMaskClose);
		}
		ChildPopView?.PopItem.OverrideBackBtnCallBack(OnClose);
	}

	protected override void OnAfterShow()
	{
		ConfirmBoxData.GetAfterShowFunction()?.Invoke();
	}

	protected override void OnBeforeHide()
	{
		if (LastHide)
		{
			ConfirmBoxData?.BeforePlayCloseFunction?.Invoke();
		}
	}

	protected override void OnBeforeDestroy()
	{
		ResetButtonList();
		HandleSelectedIndexWhenClose();
		if (ConfirmBoxData != null && ConfirmBoxData.FunctionMap.TryGetValue(SelectedIndex, out Action value))
		{
			value();
		}
		ConfirmBoxData?.DestroyFunction?.Invoke();
	}

	private void RefreshSaveState()
	{
		List<KurotatoInstInfo> roleSaveInstInfos = KurotatoModel.Instance.GetRoleSaveInstInfos();
		KurotatoInstInfo val = ((roleSaveInstInfos.Count > 0) ? roleSaveInstInfos[0] : null);
		KurotatoInstInfo val2 = ((roleSaveInstInfos.Count > 1) ? roleSaveInstInfos[1] : null);
		HasOldSave = val2 != null;
		NewSavePanel.RefreshSaveInfo((val != null) ? new KurotatoSaveData
		{
			SaveTimestamp = val.SaveTimestamp,
			RoleLevel = val.RoleLevel,
			WaveNum = val.CurWave
		} : null, 0);
		OldSavePanel.RefreshSaveInfo((val2 != null) ? new KurotatoSaveData
		{
			SaveTimestamp = val2.SaveTimestamp,
			RoleLevel = val2.RoleLevel,
			WaveNum = val2.CurWave
		} : null, 1);
	}

	private void RefreshOverwriteConfirmPanel()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		GetItem(5).SetUIActive(HasOldSave);
		UUIItem val = ((ULGUIBehaviour)GetButton(7)).RootUIComp.Get();
		if (val != null)
		{
			val.SetUIActive(HasOldSave);
		}
	}

	private bool IsOverwriteConfirmChecked()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		return (int)GetExtendToggle(6).ToggleState == 1;
	}

	private void OnClose()
	{
		SelectedIndex = -1;
		CloseMe((bool _) =>
		{
			ConfirmBoxData.GetCloseFunction()?.Invoke();
		});
	}

	private void HandleSelectedIndexWhenClose()
	{
		if (SelectedIndex == -1)
		{
			SelectedIndex = 0;
		}
	}

	private void OnClickBtnHelp()
	{
		int valueOrDefault = ConfigCommonParamById.GetIntConfig("KurotatoSavePopupHelpId").GetValueOrDefault();
		HelpController.Instance.OpenHelpById(valueOrDefault);
	}

	[AsyncStateMachine(typeof(_003CInitButton_003Ed__23))]
	private UniTask InitButton()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitButton_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitButton_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateButton_003Ed__24))]
	private UniTask<ConfirmBoxButton> CreateButton(UUIItem uiItem, int index, Action clickFunction)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateButton_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<ConfirmBoxButton>.Create();
		obj._003C_003E4__this = this;
		obj.uiItem = uiItem;
		obj.index = index;
		obj.clickFunction = clickFunction;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateButton_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ResetButtonList()
	{
		int i = 0;
		for (int count = ButtonList.Count; i < count; i++)
		{
			ButtonList[i].Destroy();
		}
		ButtonList.Clear();
	}

	private void OnConfirmBoxButtonClick(int buttonIndex)
	{
		if (buttonIndex == 1)
		{
			HandleSaveAction();
			return;
		}
		Func<int, bool> func = ConfirmBoxData?.CanExecuteCloseFunc;
		if (func != null && !func(SelectedIndex))
		{
			if (ConfirmBoxData != null && ConfirmBoxData.FunctionMap.TryGetValue(SelectedIndex, out Action value))
			{
				value();
			}
		}
		else
		{
			CloseMe((bool _) =>
			{
				ConfirmBoxData.GetCloseFunction()?.Invoke();
			});
		}
	}

	private void HandleSaveAction()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		if (!HasOldSave)
		{
			UniTaskExtensions.Forget(DoSaveRecord());
			return;
		}
		if (!IsOverwriteConfirmChecked())
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Kurotato_Character_Save_File_Tips");
			return;
		}
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.KurotatoOverwriteSave);
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			UniTaskExtensions.Forget(DoSaveRecord());
		};
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	[AsyncStateMachine(typeof(_003CDoSaveRecord_003Ed__28))]
	private UniTask DoSaveRecord()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CDoSaveRecord_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CDoSaveRecord_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public EUiBehaviourPopType? GetExtraPopFrameType(object? param = null)
	{
		return EUiBehaviourPopType.Middle;
	}
}
