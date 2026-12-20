using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Menu.SubViews;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ConfirmBoxView(UiViewInfo viewInfo) : UiViewBase(viewInfo), IExtraUiPopFrameType, IUiViewResource
{
	private class EConfirmBoxViewDefine
	{
		public const int TitleText = 0;

		public const int ContentText = 1;

		public const int ButtonRootItem = 2;

		public const int PropScrollView = 3;

		public const int ButtonCancel = 4;

		public const int ButtonConfirm = 5;

		public const int Toggle = 6;

		public const int ToggleText = 7;

		public const int TipBar = 8;

		public const int TipTxt = 9;

		public const int SprTipBarBg = 10;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateButton_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<ConfirmBoxButton> _003C_003Et__builder;

		public UUIItem uiItem;

		public ConfirmBoxView _003C_003E4__this;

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
			//IL_0261: Unknown result type (might be due to invalid IL or missing references)
			//IL_0266: Unknown result type (might be due to invalid IL or missing references)
			//IL_026e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_0226: Unknown result type (might be due to invalid IL or missing references)
			//IL_022b: Unknown result type (might be due to invalid IL or missing references)
			//IL_022f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0234: Unknown result type (might be due to invalid IL or missing references)
			//IL_0249: Unknown result type (might be due to invalid IL or missing references)
			//IL_024b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ConfirmBoxView confirmBoxView = _003C_003E4__this;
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
						goto IL_027d;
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
				ref Nullable config = ref confirmBoxView.Config;
				ConfirmBox val4;
				if (config.HasValue)
				{
					val4 = config.GetValueOrDefault();
					if (val4.ButtonTextLength > index)
					{
						_003Cbutton_003E5__2.SetClickFunction(clickFunction);
						int num2 = index + 1;
						val4 = confirmBoxView.Config.Value;
						if (num2 == val4.DelayButtonIndex)
						{
							val4 = confirmBoxView.Config.Value;
							if (val4.DelayTime > 0)
							{
								ConfirmBoxButton confirmBoxButton = _003Cbutton_003E5__2;
								val4 = confirmBoxView.Config.Value;
								string textId = val4.ButtonText(index);
								val4 = confirmBoxView.Config.Value;
								confirmBoxButton.SetTimer(textId, val4.DelayTime, confirmBoxView.ConfirmBoxData.CanClickDuringTimer);
								goto IL_01a0;
							}
						}
						string btnText = confirmBoxView.ConfirmBoxData.GetBtnText(index);
						if (!StringUtils.IsBlank(btnText))
						{
							_003Cbutton_003E5__2.SetText(btnText);
						}
						else
						{
							ConfirmBoxButton confirmBoxButton2 = _003Cbutton_003E5__2;
							val4 = confirmBoxView.Config.Value;
							confirmBoxButton2.SetTextById(val4.ButtonText(index));
						}
					}
				}
				goto IL_01a0;
				IL_0285:
				result = _003Cbutton_003E5__2;
				goto end_IL_000e;
				IL_027d:
				val.GetResult();
				goto IL_0285;
				IL_01a0:
				if (confirmBoxView.ConfirmBoxData != null && confirmBoxView.ConfirmBoxData.InteractionMap.TryGetValue(index, out var value))
				{
					_003Cbutton_003E5__2.SetBtnCanClick(value);
				}
				ref Nullable config2 = ref confirmBoxView.Config;
				int? num3;
				if (!config2.HasValue)
				{
					num3 = null;
				}
				else
				{
					val4 = config2.GetValueOrDefault();
					num3 = val4.ButtonTextLength;
				}
				if (num3 >= index + 1)
				{
					val = _003Cbutton_003E5__2.ShowAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCreateButton_003Ed__24>(ref val, ref this);
						return;
					}
					goto IL_027d;
				}
				goto IL_0285;
				end_IL_000e:;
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
	private struct _003CInitButton_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ConfirmBoxView _003C_003E4__this;

		private Awaiter<ConfirmBoxButton[]> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ConfirmBoxView confirmBoxView = _003C_003E4__this;
			try
			{
				Awaiter<ConfirmBoxButton[]> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0122;
				}
				UUIItem? item = confirmBoxView.GetItem(2);
				ref Nullable config = ref confirmBoxView.Config;
				int num2;
				if (!config.HasValue)
				{
					num2 = 0;
				}
				else
				{
					ConfirmBox valueOrDefault = config.GetValueOrDefault();
					num2 = valueOrDefault.ButtonTextLength;
				}
				int num3 = num2;
				item.SetUIActive(num3 > 0);
				if (num3 != 0)
				{
					List<UniTask<ConfirmBoxButton>> list = new List<UniTask<ConfirmBoxButton>>();
					int i = 0;
					for (int count = confirmBoxView.ButtonComponentList.Count; i < count; i++)
					{
						ConfirmBoxView confirmBoxView2 = confirmBoxView;
						UUIButtonComponent val2 = confirmBoxView.ButtonComponentList[i];
						int localIndex = i;
						list.Add(confirmBoxView.CreateButton(TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)val2).RootUIComp), i, ButtonFunction));
						void ButtonFunction()
						{
							confirmBoxView2.SelectedIndex = localIndex + 1;
							confirmBoxView2.ConfirmBoxButtonClick();
						}
					}
					val = UniTask.WhenAll<ConfirmBoxButton>((IEnumerable<UniTask<ConfirmBoxButton>>)list).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ConfirmBoxButton[]>, _003CInitButton_003Ed__23>(ref val, ref this);
						return;
					}
					goto IL_0122;
				}
				confirmBoxView.ButtonList = Array.Empty<ConfirmBoxButton>();
				goto end_IL_000e;
				IL_0122:
				ConfirmBoxButton[] result = val.GetResult();
				confirmBoxView.ButtonList = result;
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
	private struct _003COnBeforeStartAsync_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ConfirmBoxView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0309: Unknown result type (might be due to invalid IL or missing references)
			//IL_030e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0316: Unknown result type (might be due to invalid IL or missing references)
			//IL_039e: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_0445: Unknown result type (might be due to invalid IL or missing references)
			//IL_044a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0452: Unknown result type (might be due to invalid IL or missing references)
			//IL_040a: Unknown result type (might be due to invalid IL or missing references)
			//IL_040f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0413: Unknown result type (might be due to invalid IL or missing references)
			//IL_0418: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0360: Unknown result type (might be due to invalid IL or missing references)
			//IL_0365: Unknown result type (might be due to invalid IL or missing references)
			//IL_0369: Unknown result type (might be due to invalid IL or missing references)
			//IL_036e: Unknown result type (might be due to invalid IL or missing references)
			//IL_042d: Unknown result type (might be due to invalid IL or missing references)
			//IL_042f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0383: Unknown result type (might be due to invalid IL or missing references)
			//IL_0385: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_026b: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ConfirmBoxView confirmBoxView = _003C_003E4__this;
			try
			{
				UniTask val3;
				Awaiter val;
				switch (num)
				{
				default:
				{
					confirmBoxView.ButtonComponentList.Add(confirmBoxView.GetButton(4));
					confirmBoxView.ButtonComponentList.Add(confirmBoxView.GetButton(5));
					confirmBoxView.PropScrollView = new GenericScrollView<CommonItemSmallItemGrid>(confirmBoxView.GetScrollViewWithScrollbar(3), confirmBoxView.CreatePropItem);
					ConfirmBoxDataNew confirmBoxDataNew = (confirmBoxView.ConfirmBoxData = confirmBoxView.OpenParam as ConfirmBoxDataNew);
					confirmBoxView.Config = ConfirmBoxConfig.Instance.GetConfirmBoxConfig((int)confirmBoxDataNew.ConfigId);
					string title;
					ConfirmBox value;
					if (!StringUtils.IsBlank(confirmBoxDataNew.GetTitle()))
					{
						title = confirmBoxDataNew.GetTitle();
					}
					else
					{
						ConfirmBoxConfig instance = ConfirmBoxConfig.Instance;
						value = confirmBoxView.Config.Value;
						title = instance.GetTitle(value.Title);
					}
					string text = title;
					confirmBoxView.GetText(0).SetText(text, true);
					if (!string.IsNullOrEmpty(confirmBoxDataNew.CustomContentText))
					{
						confirmBoxView.GetText(1).SetText(confirmBoxDataNew.CustomContentText, true);
					}
					else
					{
						string[] args = confirmBoxDataNew.TextArgs ?? Array.Empty<string>();
						LguiUtil instance2 = LguiUtil.Instance;
						UUIText? text2 = confirmBoxView.GetText(1);
						value = confirmBoxView.Config.Value;
						instance2.SetLocalTextNew(text2, value.Content, args);
					}
					if (confirmBoxDataNew.ConfigId == EConfirmBoxConfigId.PlayEnd)
					{
						Log instance3 = Log.Instance;
						_003C_003Ey__InlineArray6<(string, object)> buffer = default;
						buffer[0] = ("ViewId", confirmBoxView.GetViewId());
						buffer[1] = ("ConfigId", (int)confirmBoxDataNew.ConfigId);
						buffer[2] = ("UseCustomContent", !string.IsNullOrEmpty(confirmBoxDataNew.CustomContentText));
						buffer[3] = ("CustomContentText", confirmBoxDataNew.CustomContentText);
						ref(string, object) reference = ref buffer[4];
						value = confirmBoxView.Config.Value;
						reference = ("DefaultContentKey", value.Content);
						buffer[5] = ("DisplayText", confirmBoxDataNew.GetContentText());
						instance3.Info((ELogModule)41, (ELogAuthor)96, "[GiveUpConfirm] 确认框已设置正文", (ReadOnlySpan<(string, object)>)buffer);
					}
					bool uIActive = !string.IsNullOrEmpty(confirmBoxDataNew.Tip) || confirmBoxDataNew.TableTxtArgNew != null;
					confirmBoxView.GetItem(8).SetUIActive(uIActive);
					if (confirmBoxDataNew.SetTipsBgRed)
					{
						UUISprite sprite = confirmBoxView.GetSprite(10);
						Nullable val2 = ((UUIItem)sprite).changeColor;
						((UUIItem)sprite).SetChangeColor(true, ref val2);
					}
					if (confirmBoxDataNew.Tip != null)
					{
						confirmBoxView.GetText(9).SetText(confirmBoxDataNew.Tip, true);
					}
					if (confirmBoxDataNew.TableTxtArgNew != null)
					{
						LguiUtil.Instance.SetLocalTextNew(confirmBoxView.GetText(9), confirmBoxDataNew.TableTxtArgNew.TextKey, confirmBoxDataNew.TableTxtArgNew.Params);
					}
					val3 = confirmBoxView.InitButton();
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__18>(ref val, ref this);
						return;
					}
					goto IL_0325;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0325;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_03ba;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_03ba:
					val.GetResult();
					confirmBoxView.OverPowerCurrencyItem.ShowWithoutText(6);
					confirmBoxView.OverPowerCurrencyItem.RefreshAddButtonActive();
					confirmBoxView.OverPowerCurrencyItem.SetActive(FunctionModel.Instance.IsOpen(EFunctionType.PowerStore));
					confirmBoxView.PowerCurrencyItem = new PowerCurrencyItem();
					val3 = confirmBoxView.PowerCurrencyItem.CreateThenShowByResourceIdAsync("UIItem_CommonCurrencyItem");
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__18>(ref val, ref this);
						return;
					}
					break;
					IL_0325:
					val.GetResult();
					confirmBoxView.InitPropItem();
					confirmBoxView.InitToggle();
					if (confirmBoxView.ConfirmBoxData.ShowPowerItem)
					{
						confirmBoxView.OverPowerCurrencyItem = new PowerCurrencyItem();
						val3 = confirmBoxView.OverPowerCurrencyItem.CreateThenShowByResourceIdAsync("UIItem_CommonCurrencyItem");
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__18>(ref val, ref this);
							return;
						}
						goto IL_03ba;
					}
					goto end_IL_000e;
				}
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

	protected ConfirmBoxButton[] ButtonList = Array.Empty<ConfirmBoxButton>();

	protected GenericScrollView<CommonItemSmallItemGrid>? PropScrollView;

	protected Nullable Config;

	protected ConfirmBoxDataNew? ConfirmBoxData;

	protected int SelectedIndex;

	protected readonly List<UUIButtonComponent> ButtonComponentList = new List<UUIButtonComponent>();

	private PowerCurrencyItem? PowerCurrencyItem;

	private PowerCurrencyItem? OverPowerCurrencyItem;

	protected Action<bool>? ToggleFunction;

	protected override void OnRegisterComponent()
	{
		int num = 11;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUISprite));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (6, new Action<EToggleState>(ToggleClick));
		BtnBindInfo = list2;
	}

	public EUiBehaviourPopType? GetExtraPopFrameType(object? param)
	{
		if (param == null)
		{
			return null;
		}
		return (param as ConfirmBoxDataNew).CustomPopType;
	}

	public string GetExtraResourceId(object? param)
	{
		return (param as ConfirmBoxDataNew)?.CustomResourceId ?? "";
	}

	protected void OnClose()
	{
		SelectedIndex = -1;
		ConfirmBoxButtonClick();
	}

	protected void ConfirmBoxButtonClick()
	{
		Func<int, bool> func = ConfirmBoxData?.CanExecuteCloseFunc;
		if (func != null && !func(SelectedIndex))
		{
			if (ConfirmBoxData != null && ConfirmBoxData.FunctionMap.TryGetValue(SelectedIndex, out Action value))
			{
				value?.Invoke();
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

	private void TryUploadLog()
	{
		UiManager.Instance.OpenView(EUiViewName.LogUploadView, new LogUploadOpenParam
		{
			OpenSourceType = EKuroSdkOpenCustomerServerType.Setting,
			AutoStartUpload = true,
			ErrorCode = ConfirmBoxData?.ErrorCode
		});
	}

	private void HandleSelectedIndexWhenClose()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if (SelectedIndex != -1)
		{
			return;
		}
		ref Nullable config = ref Config;
		if (config.HasValue)
		{
			ConfirmBox valueOrDefault = config.GetValueOrDefault();
			if (valueOrDefault.ButtonTextLength == 1)
			{
				goto IL_003b;
			}
		}
		if (!ConfirmBoxData.IsEscViewTriggerCallBack)
		{
			SelectedIndex = 0;
			return;
		}
		goto IL_003b;
		IL_003b:
		SelectedIndex = 1;
	}

	protected override float OnGetTimeDilation()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		if (!(OpenParam is ConfirmBoxDataNew confirmBoxDataNew))
		{
			return 1f;
		}
		Nullable confirmBoxConfig = ConfirmBoxConfig.Instance.GetConfirmBoxConfig((int)confirmBoxDataNew.ConfigId);
		int num;
		if (!confirmBoxConfig.HasValue)
		{
			num = 1;
		}
		else
		{
			ConfirmBox valueOrDefault = confirmBoxConfig.GetValueOrDefault();
			num = valueOrDefault.TimeDilation;
		}
		return num;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__18))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		UUIItem val = (OpenParam as ConfirmBoxDataNew).AttachView?.GetRootItem();
		if (val != null)
		{
			UActorComponent componentByClass = ChildPopView.GetPopViewOriginalActor().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
			((UUIItem)((componentByClass is UUIItem) ? componentByClass : null)).SetUIParent(val, false);
		}
	}

	protected override void OnBeforeShow()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		IUiPopFrameInterface? childPopView = ChildPopView;
		ConfirmBox valueOrDefault;
		if (childPopView != null)
		{
			ref Nullable config = ref Config;
			int backBtnShowState;
			if (!config.HasValue)
			{
				backBtnShowState = 0;
			}
			else
			{
				valueOrDefault = config.GetValueOrDefault();
				backBtnShowState = (valueOrDefault.NeedClose ? 1 : 0);
			}
			childPopView.SetBackBtnShowState((byte)backBtnShowState != 0);
		}
		IUiPopFrameInterface? childPopView2 = ChildPopView;
		if (childPopView2 != null)
		{
			CommonPopViewBase? popItem = childPopView2.PopItem;
			ref Nullable config2 = ref Config;
			int maskResponsibleState;
			if (!config2.HasValue)
			{
				maskResponsibleState = 0;
			}
			else
			{
				valueOrDefault = config2.GetValueOrDefault();
				maskResponsibleState = (valueOrDefault.NeedMaskClose ? 1 : 0);
			}
			popItem.SetMaskResponsibleState((byte)maskResponsibleState != 0);
		}
		ChildPopView?.PopItem.OverrideBackBtnCallBack(OnClose);
		if (!ConfirmBoxData.ShowPowerItem)
		{
			return;
		}
		PowerCurrencyItem? overPowerCurrencyItem = OverPowerCurrencyItem;
		if (overPowerCurrencyItem != null)
		{
			UUIItem? originalItem = overPowerCurrencyItem.GetOriginalItem();
			if (originalItem != null)
			{
				originalItem.SetUIParent(ChildPopView?.PopItem?.GetCostParent(), false);
			}
		}
		PowerCurrencyItem? powerCurrencyItem = PowerCurrencyItem;
		if (powerCurrencyItem != null)
		{
			UUIItem? originalItem2 = powerCurrencyItem.GetOriginalItem();
			if (originalItem2 != null)
			{
				originalItem2.SetUIParent(ChildPopView?.PopItem?.GetCostParent(), false);
			}
		}
		PowerCurrencyItem.ShowWithoutText(5);
		PowerCurrencyItem?.SetButtonFunction((int _) =>
		{
			PowerController.Instance.OpenPowerView();
		});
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

	[AsyncStateMachine(typeof(_003CInitButton_003Ed__23))]
	protected UniTask InitButton()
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
		for (int num = ButtonList.Length; i < num; i++)
		{
			ButtonList[i].Destroy();
		}
		ButtonList = new ConfirmBoxButton[0];
	}

	protected void InitPropItem()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(3);
		int count = ConfirmBoxData.ItemIdMap.Count;
		UUIItem val = ((ULGUIBehaviour)scrollViewWithScrollbar).RootUIComp.Get();
		if (val != null)
		{
			val.SetUIActive(count > 0);
		}
		if (count == 0)
		{
			return;
		}
		List<(int, int)> list = new List<(int, int)>();
		foreach (KeyValuePair<int, int> item in ConfirmBoxData.ItemIdMap)
		{
			list.Add((item.Key, item.Value));
		}
		PropScrollView.RefreshByData(list);
	}

	private ILayoutItem<CommonItemSmallItemGrid> CreatePropItem(object tempData, UUIItem uiItem, int index)
	{
		(int, int) tuple = ((int, int))tempData;
		CommonItemSmallItemGrid commonItemSmallItemGrid = new CommonItemSmallItemGrid();
		commonItemSmallItemGrid.Initialize(((UActorComponent)uiItem).GetOwner());
		commonItemSmallItemGrid.RefreshByConfigId(tuple.Item1, tuple.Item2);
		return new LayoutItem<CommonItemSmallItemGrid>
		{
			Key = index,
			Value = commonItemSmallItemGrid
		};
	}

	private void ToggleClick(EToggleState toggleState)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		if (ToggleFunction != null)
		{
			ToggleFunction((int)toggleState == 1);
		}
	}

	private void InitToggle()
	{
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		ConfirmBoxDataNew data = OpenParam as ConfirmBoxDataNew;
		if (data != null && !data.HasToggle)
		{
			Nullable confirmBoxConfig = ConfirmBoxConfig.Instance.GetConfirmBoxConfig((int)data.ConfigId);
			if (confirmBoxConfig.HasValue)
			{
				ConfirmBox valueOrDefault = confirmBoxConfig.GetValueOrDefault();
				if (valueOrDefault.ToggleType == 1)
				{
					data.HasToggle = true;
					data.ToggleTextKey = "Text_Confirmation_Box_Prompt";
					data.SetToggleFunction((bool isSelectOn) =>
					{
						ConfirmBoxModel instance = ConfirmBoxModel.Instance;
						if (instance != null)
						{
							if (isSelectOn)
							{
								instance.NotShowAgainSet.Add(data.ConfigId);
							}
							else
							{
								instance.NotShowAgainSet.Remove(data.ConfigId);
							}
						}
					});
					goto IL_00d1;
				}
			}
			if (confirmBoxConfig.HasValue)
			{
				ConfirmBox valueOrDefault2 = confirmBoxConfig.GetValueOrDefault();
				if (valueOrDefault2.ToggleType == 2)
				{
					data.HasToggle = true;
					data.ToggleTextKey = "PrefabTextItem_136241376_Text";
				}
			}
		}
		goto IL_00d1;
		IL_00d1:
		UUIExtendToggle extendToggle = GetExtendToggle(6);
		UUIText text = GetText(7);
		UUIItem val = ((ULGUIBehaviour)extendToggle).RootUIComp.Get();
		if (val != null)
		{
			val.SetUIActive(data?.HasToggle ?? false);
		}
		ToggleFunction = null;
		if (data == null || !data.HasToggle || text == null)
		{
			return;
		}
		if (StringUtils.IsBlank(data.ToggleText))
		{
			if (!StringUtils.IsBlank(data.ToggleTextKey))
			{
				LguiUtil.Instance.SetLocalTextNew(text, data.ToggleTextKey);
			}
			else
			{
				UUIItem val2 = ((ULGUIBehaviour)extendToggle).RootUIComp.Get();
				if (val2 != null)
				{
					val2.SetUIActive(false);
				}
			}
		}
		else
		{
			text.SetText(data.ToggleText, true);
		}
		ToggleFunction = data.GetToggleFunction();
	}

	protected override void OnBeforeDestroy()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Invalid comparison between Unknown and I4
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		ResetButtonList();
		PropScrollView?.ClearChildren();
		HandleSelectedIndexWhenClose();
		UUIExtendToggle? extendToggle = GetExtendToggle(6);
		bool flag = extendToggle != null && (int)extendToggle.GetToggleState() == 1;
		Nullable config = Config;
		int num;
		if (config.HasValue)
		{
			ConfirmBox valueOrDefault = config.GetValueOrDefault();
			num = ((valueOrDefault.ToggleType == 2) ? 1 : 0);
		}
		else
		{
			num = 0;
		}
		if (((uint)num & (flag ? 1u : 0u)) != 0)
		{
			TryUploadLog();
		}
		if (ConfirmBoxData != null && ConfirmBoxData.FunctionMap.TryGetValue(SelectedIndex, out Action value))
		{
			value?.Invoke();
		}
		ConfirmBoxData?.DestroyFunction?.Invoke();
		PowerCurrencyItem?.Destroy();
		OverPowerCurrencyItem?.Destroy();
	}
}
