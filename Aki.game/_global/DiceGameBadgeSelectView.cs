using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public sealed class DiceGameBadgeSelectView : UiViewBase
{
	private class EComponents
	{
		public const int UiItemCaption = 0;

		public const int TxtTitle = 1;

		public const int BtnArrowL = 2;

		public const int BtnArrowR = 3;

		public const int PnlDrag = 4;

		public const int TogCoreBadge = 5;

		public const int PnlDotLayout = 6;

		public const int TogDot = 7;

		public const int TxtName = 8;

		public const int TxtLevel = 9;

		public const int TexBadgeIcon = 10;

		public const int SvDefault = 11;

		public const int PnlLevelItem = 12;

		public const int PnlLevelUp = 13;

		public const int BtnLevelUp = 14;

		public const int BtnConfirmL = 15;

		public const int BtnConfirmR = 16;

		public const int TexBadgeIconPoint = 17;

		public const int BtnArrowLRedDot = 18;

		public const int BtnArrowRRedDot = 19;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CConfirmAsync_003Ed__49 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameBadgeSelectView _003C_003E4__this;

		private int _003CselectedId_003E5__2;

		private Action<int> _003ConConfirm_003E5__3;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBadgeSelectView diceGameBadgeSelectView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a8;
				}
				if (!(diceGameBadgeSelectView.Parameters == null) && diceGameBadgeSelectView.TryGetOwnedSelection(out _003CselectedId_003E5__2))
				{
					_003ConConfirm_003E5__3 = diceGameBadgeSelectView.Parameters.OnConfirm;
					diceGameBadgeSelectView.Pending = true;
					diceGameBadgeSelectView.ChoiceCompleted = true;
					val = diceGameBadgeSelectView.CloseMeAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CConfirmAsync_003Ed__49>(ref val, ref this);
						return;
					}
					goto IL_00a8;
				}
				goto end_IL_000e;
				IL_00a8:
				if (!val.GetResult())
				{
					diceGameBadgeSelectView.Pending = false;
					diceGameBadgeSelectView.ChoiceCompleted = false;
					diceGameBadgeSelectView.Refresh();
				}
				else
				{
					_003ConConfirm_003E5__3(_003CselectedId_003E5__2);
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003ConConfirm_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003ConConfirm_003E5__3 = null;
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
	private struct _003CLoadBadgeMoveCurveAsync_003Ed__45 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<UCurveFloat> _003C_003Et__builder;

		public DiceGameBadgeSelectView _003C_003E4__this;

		private string _003Cpath_003E5__2;

		private Awaiter<UCurveFloat?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBadgeSelectView diceGameBadgeSelectView = _003C_003E4__this;
			UCurveFloat result;
			try
			{
				Awaiter<UCurveFloat> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d2;
				}
				_003Cpath_003E5__2 = UiResourceConfig.Instance.GetResourcePath("DiceGameCurve_BadgeSelectScale");
				if (!string.IsNullOrEmpty(_003Cpath_003E5__2))
				{
					UniTaskCompletionSource<UCurveFloat?> completion = new UniTaskCompletionSource<UCurveFloat>();
					ResourceSystem.Instance.LoadAsync<UCurveFloat>(_003Cpath_003E5__2, (Action<UCurveFloat, string>)((UCurveFloat? curve, string _) =>
					{
						completion.TrySetResult(curve);
					}), (EResourceLoadPriority)102, "js_undefined");
					val = completion.Task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UCurveFloat>, _003CLoadBadgeMoveCurveAsync_003Ed__45>(ref val, ref this);
						return;
					}
					goto IL_00d2;
				}
				result = null;
				goto end_IL_000e;
				IL_00d2:
				UCurveFloat result2 = val.GetResult();
				if (diceGameBadgeSelectView.IsDestroyOrDestroying)
				{
					result = null;
				}
				else if (result2 == null || !((UnrealObject)result2).IsValid())
				{
					Log.Instance.Error((ELogModule)202, (ELogAuthor)38, "[DiceGameBadgeSelectView] 徽章滑动曲线加载失败", new ReadOnlySpan<(string, object)>(("Path", (object)_003Cpath_003E5__2)));
					result = null;
				}
				else
				{
					result = result2;
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cpath_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cpath_003E5__2 = null;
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
	private struct _003COnBeforeStartAsync_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameBadgeSelectView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private Awaiter<UCurveFloat?> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0260: Unknown result type (might be due to invalid IL or missing references)
			//IL_0265: Unknown result type (might be due to invalid IL or missing references)
			//IL_0281: Unknown result type (might be due to invalid IL or missing references)
			//IL_0286: Unknown result type (might be due to invalid IL or missing references)
			//IL_028b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0290: Unknown result type (might be due to invalid IL or missing references)
			//IL_0294: Unknown result type (might be due to invalid IL or missing references)
			//IL_0299: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBadgeSelectView CS_0024_003C_003E8__locals35 = _003C_003E4__this;
			try
			{
				UniTask val3;
				Awaiter val;
				Awaiter<UCurveFloat> val2;
				UCurveFloat result;
				UUIItem rootComponent;
				UUIHorizontalLayout? horizontalLayout;
				Func<DiceGameBadgeSelectDotItem> gridProxyCreateFunction;
				AActor owner;
				UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar;
				Func<DiceGameBadgeSelectDescriptionItem> gridProxyCreateFunction2;
				AActor owner2;
				switch (num)
				{
				default:
					CS_0024_003C_003E8__locals35.Caption = new PopupCaptionItem();
					val3 = CS_0024_003C_003E8__locals35.Caption.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals35.GetItem(0)).GetOwner());
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__28>(ref val, ref this);
						return;
					}
					goto IL_0097;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0097;
				case 1:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_011c;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_011c:
					result = val2.GetResult();
					CS_0024_003C_003E8__locals35.BadgeMoveCurve = result;
					CS_0024_003C_003E8__locals35.BadgeItems = new NoCircleAttachView<DiceGameBadgeSelectItemData, DiceGameBadgeSelectItem>(((UActorComponent)CS_0024_003C_003E8__locals35.GetDraggable(4)).GetOwner(), isNeedScrollCallback: true);
					CS_0024_003C_003E8__locals35.BadgeItems.SetMoveItemsCallback(CS_0024_003C_003E8__locals35.RefreshArrows);
					rootComponent = ((ULGUIBehaviour)CS_0024_003C_003E8__locals35.GetExtendToggle(5)).GetRootComponent();
					rootComponent.SetUIActive(false);
					CS_0024_003C_003E8__locals35.BadgeItems.CreateItems(((UActorComponent)rootComponent).GetOwner(), 0f, CS_0024_003C_003E8__locals35.CreateBadgeItem);
					horizontalLayout = CS_0024_003C_003E8__locals35.GetHorizontalLayout(6);
					gridProxyCreateFunction = () => new DiceGameBadgeSelectDotItem();
					owner = ((UActorComponent)((ULGUIBehaviour)CS_0024_003C_003E8__locals35.GetExtendToggle(7)).RootUIComp.Get()).GetOwner();
					CS_0024_003C_003E8__locals35.Dots = new GenericLayout<DiceGameBadgeSelectDotItem, DiceGameBadgeSelectDotData>((UUILayoutBase)(object)horizontalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
					scrollViewWithScrollbar = CS_0024_003C_003E8__locals35.GetScrollViewWithScrollbar(11);
					gridProxyCreateFunction2 = () => new DiceGameBadgeSelectDescriptionItem();
					owner2 = ((UActorComponent)CS_0024_003C_003E8__locals35.GetItem(12)).GetOwner();
					CS_0024_003C_003E8__locals35.Descriptions = new GenericScrollViewNew<DiceGameBadgeSelectDescriptionItem, DiceGameBadgeSelectDescriptionData>(scrollViewWithScrollbar, gridProxyCreateFunction2, (AUIBaseActor?)(object)((owner2 is AUIBaseActor) ? owner2 : null));
					CS_0024_003C_003E8__locals35.UsePlanButton = new ButtonItem();
					CS_0024_003C_003E8__locals35.ConfirmButton = new ButtonItem();
					val3 = UniTask.WhenAll(new UniTask[2]
					{
						CS_0024_003C_003E8__locals35.UsePlanButton.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals35.GetItem(15)).GetOwner()),
						CS_0024_003C_003E8__locals35.ConfirmButton.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals35.GetItem(16)).GetOwner())
					});
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__28>(ref val, ref this);
						return;
					}
					break;
					IL_0097:
					val.GetResult();
					CS_0024_003C_003E8__locals35.Caption.SetCloseCallBack(CS_0024_003C_003E8__locals35.CloseSelection);
					CS_0024_003C_003E8__locals35.Caption.SetHomeBtnShowState(state: true);
					val2 = CS_0024_003C_003E8__locals35.LoadBadgeMoveCurveAsync().GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UCurveFloat>, _003COnBeforeStartAsync_003Ed__28>(ref val2, ref this);
						return;
					}
					goto IL_011c;
				}
				val.GetResult();
				CS_0024_003C_003E8__locals35.UsePlanButton.SetFunction((int _) =>
				{
					CS_0024_003C_003E8__locals35.QuickBuild();
				});
				CS_0024_003C_003E8__locals35.ConfirmButton.SetFunction((int _) =>
				{
					//IL_0001: Unknown result type (might be due to invalid IL or missing references)
					UniTaskExtensions.Forget(CS_0024_003C_003E8__locals35.ConfirmAsync());
				});
				CS_0024_003C_003E8__locals35.UsePlanButton.SetLocalTextNew("FateDice_Build_UsePlan");
				CS_0024_003C_003E8__locals35.ConfirmButton.SetLocalTextNew("PrefabTextItem_2791791944_Text");
				UUIItem? item = CS_0024_003C_003E8__locals35.GetItem(13);
				if (item != null)
				{
					item.SetUIActive(false);
				}
				UUIItem? item2 = CS_0024_003C_003E8__locals35.GetItem(14);
				if (item2 != null)
				{
					item2.SetUIActive(false);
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
	private struct _003CRefreshAsync_003Ed__40 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameBadgeSelectView _003C_003E4__this;

		public bool reloadBadgeItems;

		private int _003Cgeneration_003E5__2;

		private int _003CopenGeneration_003E5__3;

		private bool _003CownedCore_003E5__4;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_033b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0340: Unknown result type (might be due to invalid IL or missing references)
			//IL_0348: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01be: Unknown result type (might be due to invalid IL or missing references)
			//IL_02de: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0302: Unknown result type (might be due to invalid IL or missing references)
			//IL_0306: Unknown result type (might be due to invalid IL or missing references)
			//IL_030b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0320: Unknown result type (might be due to invalid IL or missing references)
			//IL_0322: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBadgeSelectView diceGameBadgeSelectView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0357;
				}
				if (diceGameBadgeSelectView.Visible && !diceGameBadgeSelectView.IsDestroyOrDestroying)
				{
					_003Cgeneration_003E5__2 = ++diceGameBadgeSelectView.RefreshGeneration;
					_003CopenGeneration_003E5__3 = diceGameBadgeSelectView.OpenGeneration;
					List<DiceGameBadgeSelectItemData> list = new List<DiceGameBadgeSelectItemData>(diceGameBadgeSelectView.CandidateIds.Count);
					List<DiceGameBadgeSelectDotData> list2 = new List<DiceGameBadgeSelectDotData>(diceGameBadgeSelectView.CandidateIds.Count);
					for (int i = 0; i < diceGameBadgeSelectView.CandidateIds.Count; i++)
					{
						list.Add(new DiceGameBadgeSelectItemData(diceGameBadgeSelectView.CandidateIds[i], _003CopenGeneration_003E5__3, diceGameBadgeSelectView.Snapshot?.ActivityId ?? 0));
						list2.Add(new DiceGameBadgeSelectDotData(i == diceGameBadgeSelectView.SelectedIndex));
					}
					if (reloadBadgeItems && diceGameBadgeSelectView.BadgeItems != null)
					{
						if (list.Count > 0)
						{
							diceGameBadgeSelectView.BadgeItems.ReloadView(list.Count, list.ToArray(), Math.Max(diceGameBadgeSelectView.SelectedIndex, 0));
						}
						else
						{
							List<DiceGameBadgeSelectItem>.Enumerator enumerator = diceGameBadgeSelectView.BadgeItems.GetItems().GetEnumerator();
							try
							{
								while (enumerator.MoveNext())
								{
									enumerator.Current.SetUiActive(visibility: false);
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
					UniTask val2 = diceGameBadgeSelectView.Dots?.RefreshByDataAsync(list2) ?? UniTask.CompletedTask;
					bool hasSelection = diceGameBadgeSelectView.HasSelection;
					int selectedId = diceGameBadgeSelectView.SelectedId;
					Nullable coreConfig = (hasSelection ? DiceGameConfig.Instance.GetCoreBadge(selectedId) : ((Nullable)null));
					UUIText? text = diceGameBadgeSelectView.GetText(8);
					if (text != null)
					{
						object obj;
						if (!coreConfig.HasValue)
						{
							obj = null;
						}
						else
						{
							DiceGameCoreBadge valueOrDefault = coreConfig.GetValueOrDefault();
							obj = valueOrDefault.Name;
						}
						if (obj == null)
						{
							obj = string.Empty;
						}
						text.SetText(ConfigMultiTextLang.GetLocalTextNew((string)obj, (string)null) ?? string.Empty, true);
					}
					_003CownedCore_003E5__4 = hasSelection && diceGameBadgeSelectView.Snapshot != null && DiceGameLoadoutRules.OwnsCoreBadge(diceGameBadgeSelectView.Snapshot, selectedId);
					int level = ((diceGameBadgeSelectView.Snapshot != null) ? DiceGameLoadoutRules.CoreBadgeLevel(diceGameBadgeSelectView.Snapshot, selectedId) : 0);
					UUIText? text2 = diceGameBadgeSelectView.GetText(9);
					if (text2 != null)
					{
						text2.SetText(hasSelection ? StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("PrefabTextItem_2457107650_Text", (string)null) ?? string.Empty, new string[1] { level.ToString() }) : string.Empty, true);
					}
					string text3 = (hasSelection ? DiceGamePresentationConfig.GetCoreBadgeIcon(selectedId, level) : string.Empty);
					UUITexture texture = diceGameBadgeSelectView.GetTexture(10);
					if (texture != null)
					{
						((UUIItem)texture).SetUIActive(!string.IsNullOrEmpty(text3));
					}
					if (!string.IsNullOrEmpty(text3) && texture != null)
					{
						diceGameBadgeSelectView.SetTextureByPath(text3, texture);
					}
					UniTask val3 = diceGameBadgeSelectView.Descriptions?.RefreshByDataAsync(diceGameBadgeSelectView.BuildDescriptions(coreConfig, selectedId, level)) ?? UniTask.CompletedTask;
					UniTask val4 = UniTask.WhenAll(new UniTask[2] { val2, val3 });
					val = val4.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAsync_003Ed__40>(ref val, ref this);
						return;
					}
					goto IL_0357;
				}
				goto end_IL_000e;
				IL_0357:
				val.GetResult();
				if (!diceGameBadgeSelectView.IsDestroyOrDestroying && diceGameBadgeSelectView.Visible && _003Cgeneration_003E5__2 == diceGameBadgeSelectView.RefreshGeneration && _003CopenGeneration_003E5__3 == diceGameBadgeSelectView.OpenGeneration)
				{
					bool flag = diceGameBadgeSelectView.Parameters?.OnQuickBuild != null;
					ButtonItem? usePlanButton = diceGameBadgeSelectView.UsePlanButton;
					if (usePlanButton != null)
					{
						UUIItem? rootItem = usePlanButton.GetRootItem();
						if (rootItem != null)
						{
							rootItem.SetUIActive(flag);
						}
					}
					diceGameBadgeSelectView.UsePlanButton?.SetEnableClick((_003CownedCore_003E5__4 & flag) && !diceGameBadgeSelectView.Pending);
					diceGameBadgeSelectView.ConfirmButton?.SetEnableClick(_003CownedCore_003E5__4 && !diceGameBadgeSelectView.Pending);
					diceGameBadgeSelectView.RefreshArrows();
				}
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

	private const string LevelTextId = "PrefabTextItem_2457107650_Text";

	private const string LevelDescriptionTitleTextId = "PrefabTextItem_26098518_Text";

	private const string UsePlanTextId = "FateDice_Build_UsePlan";

	private const string ConfirmTextId = "PrefabTextItem_2791791944_Text";

	private const string BadgeMoveCurveResourceId = "DiceGameCurve_BadgeSelectScale";

	private PopupCaptionItem? Caption;

	private UCurveFloat? BadgeMoveCurve;

	private NoCircleAttachView<DiceGameBadgeSelectItemData, DiceGameBadgeSelectItem>? BadgeItems;

	private GenericLayout<DiceGameBadgeSelectDotItem, DiceGameBadgeSelectDotData>? Dots;

	private GenericScrollViewNew<DiceGameBadgeSelectDescriptionItem, DiceGameBadgeSelectDescriptionData>? Descriptions;

	private ButtonItem? UsePlanButton;

	private ButtonItem? ConfirmButton;

	private readonly List<int> CandidateIds = new List<int>();

	private DiceGameBadgeSelectParam? Parameters;

	private DiceGameViewData? Snapshot;

	private int OpenGeneration;

	private int RefreshGeneration;

	private int SelectedIndex = -1;

	private bool Visible;

	private bool Pending;

	private bool ChoiceCompleted;

	private bool HasSelection
	{
		get
		{
			if (SelectedIndex >= 0)
			{
				return SelectedIndex < CandidateIds.Count;
			}
			return false;
		}
	}

	private int SelectedId
	{
		get
		{
			if (!HasSelection)
			{
				return 0;
			}
			return CandidateIds[SelectedIndex];
		}
	}

	public DiceGameBadgeSelectView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 20;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIDraggableComponent));
		num2++;
		span[num2] = (5, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (6, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (7, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUITexture));
		num2++;
		span[num2] = (11, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUITexture));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		num2++;
		span[num2] = (19, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, (Action)(() =>
		{
			MoveSelection(-1);
		}));
		num++;
		span2[num] = (3, (Action)(() =>
		{
			MoveSelection(1);
		}));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__28))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		base.OnBeforeShow();
		OpenGeneration++;
		Visible = true;
		Pending = false;
		ChoiceCompleted = false;
		Parameters = OpenParam as DiceGameBadgeSelectParam;
		Snapshot = ((Parameters != null) ? DiceGameModel.Instance.GetViewData(Parameters.ActivityId) : null);
		CandidateIds.Clear();
		SelectedIndex = -1;
		if (Parameters == null || Snapshot == null)
		{
			Log instance = Log.Instance;
			(string, object) reference = ("ActivityId", Parameters?.ActivityId ?? 0);
			instance.Error((ELogModule)202, (ELogAuthor)38, "[DiceGameBadgeSelectView] 打开参数或活动数据缺失", new ReadOnlySpan<(string, object)>(in reference));
			return;
		}
		foreach (DiceGameCoreBadge coreBadge in DiceGameConfig.Instance.GetCoreBadges(Snapshot.ActivityId))
		{
			DiceGameCoreBadge current = coreBadge;
			if (current.Obtainable && current.Id > 0 && DiceGameLoadoutRules.OwnsCoreBadge(Snapshot, current.Id) && !CandidateIds.Contains(current.Id))
			{
				CandidateIds.Add(current.Id);
			}
		}
		CandidateIds.Sort(CompareCoreBadge);
		SelectedIndex = CandidateIds.IndexOf(Parameters.EquippedCoreBadgeId);
		if (SelectedIndex < 0 && CandidateIds.Count > 0)
		{
			SelectedIndex = 0;
		}
		UniTaskExtensions.Forget(RefreshAsync(reloadBadgeItems: true));
	}

	protected override void OnAfterHideImplementImplement()
	{
		Action obj = (ChoiceCompleted ? null : Parameters?.OnClose);
		ResetState();
		obj?.Invoke();
	}

	protected override void OnAddEventListener()
	{
		DiceGameModel.Instance.ViewDataChanged += OnSnapshotChanged;
	}

	protected override void OnRemoveEventListener()
	{
		DiceGameModel.Instance.ViewDataChanged -= OnSnapshotChanged;
	}

	private void OnSnapshotChanged(int activityId)
	{
		if (!Visible)
		{
			return;
		}
		DiceGameBadgeSelectParam? parameters = Parameters;
		if ((object)parameters != null && parameters.ActivityId == activityId)
		{
			DiceGameViewData viewData = DiceGameModel.Instance.GetViewData(activityId);
			if (viewData != null && Snapshot != viewData)
			{
				Snapshot = viewData;
				Refresh();
			}
		}
	}

	private void CloseSelection()
	{
		if (!Pending)
		{
			CloseMe();
		}
	}

	private void ResetState()
	{
		MarkAllCandidatesRead();
		Visible = false;
		OpenGeneration++;
		RefreshGeneration++;
		UUIItem? item = GetItem(18);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(19);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		CandidateIds.Clear();
		SelectedIndex = -1;
		Parameters = null;
		Snapshot = null;
		UsePlanButton?.SetEnableClick(state: false);
		ConfirmButton?.SetEnableClick(state: false);
	}

	private void RefreshArrowRedDots()
	{
		bool flag = false;
		bool flag2 = false;
		if (Visible && CandidateIds.Count > 0 && Snapshot != null)
		{
			int num = ((BadgeItems != null) ? (BadgeItems.GetShowItemNum() / 2) : 0);
			int num2 = BadgeItems?.GetCurrentSelectIndex() ?? SelectedIndex;
			foreach (int candidateId in CandidateIds)
			{
				int num3 = CandidateIds.IndexOf(candidateId);
				if (DiceGameModel.Instance.IsCoreBadgeNew(Snapshot.ActivityId, candidateId))
				{
					if (num3 < num2 - num)
					{
						flag = true;
					}
					else if (num3 > num2 + num)
					{
						flag2 = true;
					}
					if (flag & flag2)
					{
						break;
					}
				}
			}
		}
		UUIItem? item = GetItem(18);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		UUIItem? item2 = GetItem(19);
		if (item2 != null)
		{
			item2.SetUIActive(flag2);
		}
	}

	private void MarkAllCandidatesRead()
	{
		if (Snapshot != null && CandidateIds.Count != 0)
		{
			DiceGameModel.Instance.MarkItemsRead(Snapshot.ActivityId, CandidateIds);
		}
	}

	private void MarkCandidateRead(int configId)
	{
		if (Snapshot != null && DiceGameModel.Instance.IsCoreBadgeNew(Snapshot.ActivityId, configId))
		{
			DiceGameModel.Instance.MarkItemRead(Snapshot.ActivityId, configId);
			BadgeItems?.RefreshItems();
			RefreshArrowRedDots();
		}
	}

	private void Refresh()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(RefreshAsync(reloadBadgeItems: false));
	}

	[AsyncStateMachine(typeof(_003CRefreshAsync_003Ed__40))]
	private UniTask RefreshAsync(bool reloadBadgeItems)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshAsync_003Ed__40 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.reloadBadgeItems = reloadBadgeItems;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshAsync_003Ed__40>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshArrows()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		int num = BadgeItems?.GetCurrentSelectIndex() ?? SelectedIndex;
		bool flag = Visible && CandidateIds.Count > 1;
		UUIButtonComponent? button = GetButton(2);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(flag && num > 0);
			}
		}
		UUIButtonComponent? button2 = GetButton(3);
		if (button2 != null)
		{
			UUIItem val2 = ((ULGUIBehaviour)button2).RootUIComp.Get();
			if (val2 != null)
			{
				val2.SetUIActive(flag && num < CandidateIds.Count - 1);
			}
		}
		RefreshArrowRedDots();
	}

	private List<DiceGameBadgeSelectDescriptionData> BuildDescriptions(Nullable coreConfig, int selectedId, int level)
	{
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		List<DiceGameBadgeSelectDescriptionData> list = new List<DiceGameBadgeSelectDescriptionData>();
		if (!coreConfig.HasValue)
		{
			return list;
		}
		if (level > 0)
		{
			string title = StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("PrefabTextItem_26098518_Text", (string)null) ?? string.Empty, new string[1] { level.ToString() });
			foreach (DiceGameCoreBadgeLevel coreBadgeLevel in DiceGameConfig.Instance.GetCoreBadgeLevels(selectedId))
			{
				DiceGameCoreBadgeLevel current = coreBadgeLevel;
				if (current.ActivityId == Snapshot?.ActivityId && current.Level == level)
				{
					list.Add(new DiceGameBadgeSelectDescriptionData(title, DiceGameTipsText.BuildCoreLevelDescription(current)));
				}
			}
		}
		if (list.Count == 0)
		{
			string empty = string.Empty;
			DiceGameCoreBadge value = coreConfig.Value;
			list.Add(new DiceGameBadgeSelectDescriptionData(empty, ConfigMultiTextLang.GetLocalTextNew(value.Desc, (string)null) ?? string.Empty));
		}
		return list;
	}

	private void SelectBadge(int configId, int generation)
	{
		if (!Visible || generation != OpenGeneration)
		{
			return;
		}
		int num = CandidateIds.IndexOf(configId);
		if (num >= 0)
		{
			MarkCandidateRead(configId);
			if (num != SelectedIndex)
			{
				SelectedIndex = num;
				Refresh();
			}
		}
	}

	private void MoveSelection(int offset)
	{
		if (Visible && CandidateIds.Count != 0)
		{
			BadgeItems?.AttachToNextItem(offset);
		}
	}

	[AsyncStateMachine(typeof(_003CLoadBadgeMoveCurveAsync_003Ed__45))]
	private UniTask<UCurveFloat?> LoadBadgeMoveCurveAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadBadgeMoveCurveAsync_003Ed__45 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<UCurveFloat>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadBadgeMoveCurveAsync_003Ed__45>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private DiceGameBadgeSelectItem CreateBadgeItem(AActor actor, int index, int showNum)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		DiceGameBadgeSelectItem diceGameBadgeSelectItem = new DiceGameBadgeSelectItem
		{
			OnClick = OnClickBadgeItem,
			OnSelected = SelectBadge,
			MoveCurve = BadgeMoveCurve
		};
		UniTaskExtensions.Forget(diceGameBadgeSelectItem.CreateByActorAsync(actor));
		return diceGameBadgeSelectItem;
	}

	private void OnClickBadgeItem(DiceGameBadgeSelectItem item)
	{
		if (!item.GetSelectedState())
		{
			BadgeItems?.AttachToIndex(item.GetCurrentShowItemIndex());
		}
	}

	private bool TryGetOwnedSelection(out int selectedId)
	{
		selectedId = SelectedId;
		if (Visible && !Pending && HasSelection && Snapshot != null)
		{
			return DiceGameLoadoutRules.OwnsCoreBadge(Snapshot, selectedId);
		}
		return false;
	}

	[AsyncStateMachine(typeof(_003CConfirmAsync_003Ed__49))]
	private UniTask ConfirmAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CConfirmAsync_003Ed__49 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CConfirmAsync_003Ed__49>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void QuickBuild()
	{
		if (TryGetOwnedSelection(out var selectedId))
		{
			Parameters?.OnQuickBuild?.Invoke(selectedId);
		}
	}

	private static int CompareCoreBadge(int left, int right)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		Nullable coreBadge = DiceGameConfig.Instance.GetCoreBadge(left);
		int num;
		DiceGameCoreBadge valueOrDefault;
		if (!coreBadge.HasValue)
		{
			num = 0;
		}
		else
		{
			valueOrDefault = coreBadge.GetValueOrDefault();
			num = valueOrDefault.SortIndex;
		}
		int num2 = num;
		coreBadge = DiceGameConfig.Instance.GetCoreBadge(right);
		int num3;
		if (!coreBadge.HasValue)
		{
			num3 = 0;
		}
		else
		{
			valueOrDefault = coreBadge.GetValueOrDefault();
			num3 = valueOrDefault.SortIndex;
		}
		int value = num3;
		int num4 = num2.CompareTo(value);
		if (num4 == 0)
		{
			return left.CompareTo(right);
		}
		return num4;
	}

	protected override void OnBeforeDestroy()
	{
		Action obj = ((!Visible || ChoiceCompleted) ? null : Parameters?.OnClose);
		ResetState();
		obj?.Invoke();
		BadgeItems?.DisableDragEvent();
		BadgeItems?.Clear();
		BadgeItems = null;
		BadgeMoveCurve = null;
		Dots?.ClearChildren();
		Dots = null;
		Descriptions = null;
	}
}
