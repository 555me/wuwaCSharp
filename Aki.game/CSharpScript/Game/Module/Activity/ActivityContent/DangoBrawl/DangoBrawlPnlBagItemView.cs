using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Interaction;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlPnlBagItemView : DangoBrawlViewItemBase, ICombineLineOwner
{
	private enum EComponents
	{
		ContentStar = 9,
		TemplateStar = 10,
		ItemCost = 11,
		ContentBlurGrid = 12,
		TemplateBlurGrid = 13,
		ContentLine = 14,
		TemplateLine = 15,
		PnlVfx = 16,
		PnlUniqueWeapon = 17,
		SprIconMask02 = 18,
		ItemCombinFx = 19,
		FxNiagaraType1 = 21,
		FxNiagaraType2 = 22,
		PnlMobileSwitch = 23,
		SprIconMask03 = 24,
		ItemBenchDropFx = 25,
		NiagaraQualityFx = 26
	}

	[Flags]
	private enum EStarShowReason
	{
		None = 0,
		Selected = 1,
		Drag = 2,
		Hover = 4,
		Activating = 8
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateCostPanel_003Ed__49 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlPnlBagItemView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlPnlBagItemView dangoBrawlPnlBagItemView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0097;
				}
				UUIItem item = dangoBrawlPnlBagItemView.GetItem(11);
				if (item != null && ((UnrealObject)item).IsValid())
				{
					dangoBrawlPnlBagItemView.WeightPanel = new DangoBrawlViewCost();
					UniTask val2 = dangoBrawlPnlBagItemView.WeightPanel.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateCostPanel_003Ed__49>(ref val, ref this);
						return;
					}
					goto IL_0097;
				}
				goto end_IL_000e;
				IL_0097:
				val.GetResult();
				dangoBrawlPnlBagItemView.WeightPanel?.BindData(dangoBrawlPnlBagItemView.ItemData.MyConfigId);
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
	private struct _003CCreateStarPanels_003Ed__40 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlPnlBagItemView _003C_003E4__this;

		public int total;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlPnlBagItemView dangoBrawlPnlBagItemView = _003C_003E4__this;
			try
			{
				Awaiter val3;
				if (num != 0)
				{
					UUIItem item = dangoBrawlPnlBagItemView.GetItem(10);
					if (item != null)
					{
						item.SetUIActive(false);
					}
					UUIItem item2 = dangoBrawlPnlBagItemView.GetItem(9);
					if (item2 != null)
					{
						item2.SetAlpha(0f);
					}
					if (item2 != null)
					{
						item2.SetUIActive(true);
					}
					List<UniTask> list = new List<UniTask>(total);
					for (int i = 0; i < total; i++)
					{
						UUIItem val = LguiUtil.Instance.CopyItem(item, (USceneComponent?)(object)item2);
						val.SetUIActive(true);
						DangoBrawlGeneralStar dangoBrawlGeneralStar = new DangoBrawlGeneralStar();
						dangoBrawlPnlBagItemView.StarPanels.Add(dangoBrawlGeneralStar);
						list.Add(dangoBrawlGeneralStar.CreateThenShowByActorAsync(((UActorComponent)val).GetOwner()));
					}
					UniTask val2 = UniTask.WhenAll(list.ToArray());
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateStarPanels_003Ed__40>(ref val3, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlPnlBagItemView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlPnlBagItemView dangoBrawlPnlBagItemView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					int total = dangoBrawlPnlBagItemView.ResolveStarCount();
					UniTask val = UniTask.WhenAll(new UniTask[3]
					{
						((DangoBrawlViewItemBase)dangoBrawlPnlBagItemView).OnBeforeStartAsync(),
						dangoBrawlPnlBagItemView.CreateStarPanels(total),
						dangoBrawlPnlBagItemView.CreateCostPanel()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__19>(ref val2, ref this);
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
				dangoBrawlPnlBagItemView.InitCombineLines();
				dangoBrawlPnlBagItemView.InitFxScale();
				dangoBrawlPnlBagItemView.BindEvents();
				DangoBrawlModel.Instance.GetViewRegistry()?.RegisterLineOwner(dangoBrawlPnlBagItemView.MyUid, dangoBrawlPnlBagItemView);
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
	private struct _003CPlayCombineFinishAsync_003Ed__62 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlPnlBagItemView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlPnlBagItemView dangoBrawlPnlBagItemView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d0;
				}
				if (dangoBrawlPnlBagItemView.SequencePlayer != null)
				{
					CustomPromise<bool> stopPromise = new CustomPromise<bool>();
					Nullable itemConfigById = DangoBrawlConfig.Instance.GetItemConfigById(dangoBrawlPnlBagItemView.MyConfigId);
					int num2;
					if (!itemConfigById.HasValue)
					{
						num2 = 0;
					}
					else
					{
						DangoBrawlItem valueOrDefault = itemConfigById.GetValueOrDefault();
						num2 = valueOrDefault.Quality;
					}
					string sequenceName = ((num2 >= 5) ? "CompNewRG" : "CompNew");
					UniTask val2 = dangoBrawlPnlBagItemView.SequencePlayer.PlaySequenceAsync(sequenceName, stopPromise);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayCombineFinishAsync_003Ed__62>(ref val, ref this);
						return;
					}
					goto IL_00d0;
				}
				goto end_IL_000e;
				IL_00d0:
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
	private struct _003CPlayCombineMainAsync_003Ed__61 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlPnlBagItemView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlPnlBagItemView dangoBrawlPnlBagItemView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0090;
				}
				if (dangoBrawlPnlBagItemView.SequencePlayer != null)
				{
					CustomPromise<bool> stopPromise = new CustomPromise<bool>();
					UniTask val2 = dangoBrawlPnlBagItemView.SequencePlayer.PlaySequenceAsync("Acomp", stopPromise);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayCombineMainAsync_003Ed__61>(ref val, ref this);
						return;
					}
					goto IL_0090;
				}
				goto end_IL_000e;
				IL_0090:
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
	private struct _003CPlayCombineSubAsync_003Ed__60 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlPnlBagItemView _003C_003E4__this;

		public FVector fxTargetAbs;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_020f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0214: Unknown result type (might be due to invalid IL or missing references)
			//IL_021c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Expected Obj, but got Unknown
			//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlPnlBagItemView dangoBrawlPnlBagItemView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_022b;
				}
				UUIItem fx = dangoBrawlPnlBagItemView.GetItem(19);
				UUIItem val2 = fx;
				UUIItem val3 = ((val2 != null) ? val2.GetParentAsUIItem() : null);
				if (fx != null && ((UnrealObject)fx).IsValid() && val3 != null && ((UnrealObject)val3).IsValid())
				{
					FVector lGUISpaceAbsolutePosition = val3.GetLGUISpaceAbsolutePosition();
					UUIItem? rootItem = dangoBrawlPnlBagItemView.RootItem;
					FVector val4 = ((rootItem != null) ? rootItem.GetLGUISpaceAbsolutePosition() : lGUISpaceAbsolutePosition);
					UUIItem? rootItem2 = dangoBrawlPnlBagItemView.RootItem;
					float num2 = ((rootItem2 != null) ? rootItem2.GetWidth() : 0f) * 0.5f;
					UUIItem? rootItem3 = dangoBrawlPnlBagItemView.RootItem;
					float num3 = ((rootItem3 != null) ? rootItem3.GetHeight() : 0f) * 0.5f;
					float startRelX = val4.X + num2 - lGUISpaceAbsolutePosition.X;
					float startRelY = val4.Y - num3 - lGUISpaceAbsolutePosition.Y;
					float endRelX = fxTargetAbs.X - lGUISpaceAbsolutePosition.X;
					float endRelY = fxTargetAbs.Y - lGUISpaceAbsolutePosition.Y;
					fx.SetUIRelativeLocation(new FVector(startRelX, startRelY, 0f));
					fx.SetUIActive(true);
					dangoBrawlPnlBagItemView.SequencePlayer?.PlaySequence("Bcomp");
					dangoBrawlPnlBagItemView.ClearCombineFlyTween();
					dangoBrawlPnlBagItemView.CombineFlyTween = new LguiFloatTween();
					UniTaskCompletionSource tcs = new UniTaskCompletionSource();
					dangoBrawlPnlBagItemView.CombineFlyTween.BindUpdateTween((float t) =>
					{
						//IL_0049: Unknown result type (might be due to invalid IL or missing references)
						if (((UnrealObject)fx).IsValid())
						{
							float num4 = startRelX + (endRelX - startRelX) * t;
							float num5 = startRelY + (endRelY - startRelY) * t;
							fx.SetUIRelativeLocation(new FVector(num4, num5, 0f));
						}
					});
					dangoBrawlPnlBagItemView.CombineFlyTween.BindCompleteTween(() =>
					{
						if (((UnrealObject)fx).IsValid())
						{
							fx.SetUIActive(false);
						}
						tcs.TrySetResult();
					});
					dangoBrawlPnlBagItemView.CombineFlyTween.PlayTween(0f, 1f, 0.5f);
					UniTask task = tcs.Task;
					val = task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayCombineSubAsync_003Ed__60>(ref val, ref this);
						return;
					}
					goto IL_022b;
				}
				goto end_IL_000e;
				IL_022b:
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
	private struct _003CRefreshStarsBag_003Ed__46 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlPnlBagItemView _003C_003E4__this;

		public EDangoBrawlRotate rotate;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlPnlBagItemView dangoBrawlPnlBagItemView = _003C_003E4__this;
			try
			{
				Awaiter val;
				YieldAwaitable val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00cd;
					}
					val2 = UniTask.Yield();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshStarsBag_003Ed__46>(ref val, ref this);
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
				val2 = UniTask.Yield();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshStarsBag_003Ed__46>(ref val, ref this);
					return;
				}
				goto IL_00cd;
				IL_00cd:
				val.GetResult();
				PanelPos[] array = DangoBrawlUtil.RotateStarPanelPosList(dangoBrawlPnlBagItemView.BagItemData.MyConfigId, rotate);
				for (int i = 0; i < array.Length && i < dangoBrawlPnlBagItemView.StarPanels.Count; i++)
				{
					PanelPos panelPos = array[i];
					dangoBrawlPnlBagItemView.StarPanels[i].SetUiRelativeLocation(new FVector2D((float)(panelPos.ColIndex * dangoBrawlPnlBagItemView.GridSize), (float)(-panelPos.RowIndex * dangoBrawlPnlBagItemView.GridSize)));
				}
				dangoBrawlPnlBagItemView.RefreshStarFillByWorldPos();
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
	private struct _003CRefreshStarsBench_003Ed__47 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlPnlBagItemView _003C_003E4__this;

		public EDangoBrawlRotate rotate;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlPnlBagItemView dangoBrawlPnlBagItemView = _003C_003E4__this;
			try
			{
				Awaiter val;
				YieldAwaitable val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00cd;
					}
					val2 = UniTask.Yield();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshStarsBench_003Ed__47>(ref val, ref this);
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
				val2 = UniTask.Yield();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshStarsBench_003Ed__47>(ref val, ref this);
					return;
				}
				goto IL_00cd;
				IL_00cd:
				val.GetResult();
				PanelPos[] array = DangoBrawlUtil.RotateStarPanelPosList(dangoBrawlPnlBagItemView.BenchItemData.MyConfigId, rotate);
				for (int i = 0; i < dangoBrawlPnlBagItemView.StarPanels.Count; i++)
				{
					dangoBrawlPnlBagItemView.StarPanels[i].SetStarVisible(val: false);
					if (i < array.Length)
					{
						PanelPos panelPos = array[i];
						dangoBrawlPnlBagItemView.StarPanels[i].SetUiRelativeLocation(new FVector2D((float)(panelPos.ColIndex * dangoBrawlPnlBagItemView.GridSize), (float)(-panelPos.RowIndex * dangoBrawlPnlBagItemView.GridSize)));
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

	private EStarShowReason StarReasons;

	private readonly List<DangoBrawlGeneralStar> StarPanels = new List<DangoBrawlGeneralStar>();

	private DangoBrawlViewCost? WeightPanel;

	private DangoBrawlCombineGuideLineHost? LineHost;

	private LguiFloatTween? CombineFlyTween;

	private DangoBrawlBackpackItemData? BagItemData => ItemData as DangoBrawlBackpackItemData;

	private DangoBrawlBenchItemData? BenchItemData => ItemData as DangoBrawlBenchItemData;

	private DangoBrawlDataController? DataController => DangoBrawlModel.Instance.GetDataController();

	private UUITexture? SprIconMask02 => GetTexture(18);

	private UUITexture? SprIconMask03 => GetTexture(24);

	protected override EDangoBrawlRotate GetBoundRotate()
	{
		if (BagItemData != null)
		{
			return BagItemData.MyRotation;
		}
		return BenchItemData?.MyRotation ?? EDangoBrawlRotate.Direction0;
	}

	protected override void OnRegisterComponent()
	{
		base.OnRegisterComponent();
		ComponentRegisterInfos.Add((9, typeof(UUIItem)));
		ComponentRegisterInfos.Add((10, typeof(UUIItem)));
		ComponentRegisterInfos.Add((11, typeof(UUIItem)));
		ComponentRegisterInfos.Add((14, typeof(UUIItem)));
		ComponentRegisterInfos.Add((15, typeof(UUIItem)));
		ComponentRegisterInfos.Add((17, typeof(UUIItem)));
		ComponentRegisterInfos.Add((18, typeof(UUITexture)));
		ComponentRegisterInfos.Add((24, typeof(UUITexture)));
		ComponentRegisterInfos.Add((19, typeof(UUIItem)));
		ComponentRegisterInfos.Add((23, typeof(UUIItem)));
		ComponentRegisterInfos.Add((25, typeof(UUIItem)));
		ComponentRegisterInfos.Add((21, typeof(UUIItem)));
		ComponentRegisterInfos.Add((22, typeof(UUIItem)));
		ComponentRegisterInfos.Add((26, typeof(UUINiagara)));
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__19))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		base.OnBeforeDestroy();
		DangoBrawlModel.Instance.GetViewRegistry()?.UnregisterLineOwner(MyUid, this);
		UnBindEvents();
		ClearCombineLines();
		ClearCombineFlyTween();
	}

	private void BindEvents()
	{
		EventSystem.Instance.Add(EEventName.OnDangoBrawlCostChanged, (Action)OnCostChanged);
		EventSystem.Instance.Add(EEventName.OnDangoBrawlInteractionStateChanged, (Delegate)new Action<EInteractionState>(OnInteractionStateChanged));
		EventSystem.Instance.Add(EEventName.OnDangoBrawlItemHoveredChange, (Delegate)new Action<int, EDragSourceKind>(OnItemHoveredChange));
	}

	private void UnBindEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlItemHoveredChange, (Delegate)new Action<int, EDragSourceKind>(OnItemHoveredChange));
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlInteractionStateChanged, (Delegate)new Action<EInteractionState>(OnInteractionStateChanged));
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlCostChanged, (Action)OnCostChanged);
	}

	public override void RefreshView()
	{
		EDangoBrawlRotate boundRotate = GetBoundRotate();
		base.RefreshView();
		RefreshRotation(boundRotate);
		RefreshWeight();
		RefreshUniqueWeapon();
		RefreshMobileTips();
		RefreshQualityFx(GetItem(21), GetItem(22), GetUiNiagara(26));
		if (ShouldLayoutInGrid())
		{
			RefreshBagPosition();
		}
		SetCombineGuideLineReason(ECombineLineShowReason.Drag, show: false);
	}

	protected override void CollectIconTextures(List<UUITexture> textures)
	{
		base.CollectIconTextures(textures);
		if (SprIconMask02 != null)
		{
			textures.Add(SprIconMask02);
		}
		if (SprIconMask03 != null)
		{
			textures.Add(SprIconMask03);
		}
	}

	protected override void RefreshRotation(EDangoBrawlRotate val)
	{
		RefreshPosFromRotate(val);
		RefreshStarsView(val);
	}

	public override void SetSelectedVisualState(bool enable)
	{
		base.SetSelectedVisualState(enable);
		SetStarActiveReason(EStarShowReason.Selected, enable);
	}

	private void InitFxScale()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(25);
		if (item != null)
		{
			((USceneComponent)item).SetRelativeScale3D(DangoBrawlUtil.GetFxScale(ItemData.MyConfigId));
		}
	}

	private void RefreshMobileTips()
	{
		EInputPlatform? eInputPlatform = Touch?.GetInputPlatform();
		UUIItem? item = GetItem(23);
		if (item == null)
		{
			return;
		}
		int uIActive;
		if (eInputPlatform == EInputPlatform.Mobile)
		{
			InteractionStateMachine? fsm = Fsm;
			if (fsm != null && fsm.CheckIsInState(Uid, EInteractionState.Holding))
			{
				uIActive = ((Operations?.CanExecute(EDangoBrawlOptionType.Confim) ?? false) ? 1 : 0);
				goto IL_0077;
			}
		}
		uIActive = 0;
		goto IL_0077;
		IL_0077:
		item.SetUIActive((byte)uIActive != 0);
	}

	public void PlayStarActiveSeq(int idx)
	{
		if (idx >= 0 && idx < StarPanels.Count)
		{
			SetStarActiveReason(EStarShowReason.Activating, on: true);
			StarPanels[idx]?.PlayActiveSeq(() =>
			{
				SetStarActiveReason(EStarShowReason.Activating, on: false);
			});
		}
	}

	public void PlayItemActiveSeq()
	{
		SequencePlayer?.PlaySequence("Activate");
	}

	private void OnInteractionStateChanged(EInteractionState state)
	{
		RefreshMobileTips();
	}

	private void OnItemHoveredChange(int uid, EDragSourceKind source)
	{
		RefreshMobileTips();
	}

	public override void OnDragSourceBegin()
	{
		base.OnDragSourceBegin();
		SetStarActiveReason(EStarShowReason.Drag, on: true);
		SetCombineGuideLineReason(ECombineLineShowReason.Drag, show: true);
		RefreshMobileTips();
	}

	public override void OnDragSourceEnd()
	{
		base.OnDragSourceEnd();
		SetStarActiveReason(EStarShowReason.Drag, on: false);
		SetCombineGuideLineReason(ECombineLineShowReason.Drag, show: false);
		RefreshMobileTips();
	}

	public override void OnMoving()
	{
		base.OnMoving();
		RefreshCombineLineAngles();
		RefreshStarFillByWorldPos();
	}

	protected override void OnPointerEnter(EToggleState _)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		if (Touch?.GetInputPlatform() != EInputPlatform.Mobile && !DangoBrawlViewManager.TryBlockHoverEffect())
		{
			base.OnPointerEnter(_);
			UUIItem? ownerRootItem = GetOwnerRootItem();
			if (ownerRootItem != null)
			{
				ownerRootItem.SetAsLastHierarchy();
			}
			SetStarActiveReason(EStarShowReason.Hover, on: true);
			SetCombineGuideLineReason(ECombineLineShowReason.Hover, show: true);
		}
	}

	protected override void OnPointerExit(EToggleState _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		base.OnPointerExit(_);
		SetStarActiveReason(EStarShowReason.Hover, on: false);
		SetCombineGuideLineReason(ECombineLineShowReason.Hover, show: false);
	}

	protected override void OnDangoBrawlLayerModeChanged(bool isLayerMode)
	{
		base.OnDangoBrawlLayerModeChanged(isLayerMode);
		UUIDraggableComponent? draggableComponent = DraggableComponent;
		if (draggableComponent != null)
		{
			UUIItem rootComponent = ((ULGUIBehaviour)draggableComponent).GetRootComponent();
			if (rootComponent != null)
			{
				rootComponent.SetUIActive(!isLayerMode);
			}
		}
	}

	private void RefreshBagPosition()
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		if (BagItemData != null && RootItem != null && ((UnrealObject)RootItem).IsValid())
		{
			PanelPos myLeftTopPos = BagItemData.MyLeftTopPos;
			RootItem.SetUIRelativeLocation(new FVector((float)(myLeftTopPos.ColIndex * GridSize), (float)(-myLeftTopPos.RowIndex * GridSize), 0f));
		}
	}

	[AsyncStateMachine(typeof(_003CCreateStarPanels_003Ed__40))]
	private UniTask CreateStarPanels(int total)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateStarPanels_003Ed__40 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.total = total;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateStarPanels_003Ed__40>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void SetStarsContentActive(bool val)
	{
		UUIItem? item = GetItem(9);
		if (item != null)
		{
			item.SetAlpha((float)(val ? 1 : 0));
		}
		if (val)
		{
			EDangoBrawlRotate rotate = ResolveVisualRotate();
			RefreshStarsView(rotate);
		}
	}

	private EDangoBrawlRotate ResolveVisualRotate()
	{
		IDragVisual dragVisual = Touch?.DraggingVisual;
		if (dragVisual != null && dragVisual.SourceUid == Uid)
		{
			return dragVisual.Rotate;
		}
		IDragVisual dragVisual2 = Touch?.GetInteractionFsm().GetPayLoad()?.Visual;
		if (dragVisual2 != null && dragVisual2.SourceUid == Uid)
		{
			return dragVisual2.Rotate;
		}
		return GetBoundRotate();
	}

	private void SetStarActiveReason(EStarShowReason reason, bool on)
	{
		EStarShowReason eStarShowReason = (on ? (StarReasons | reason) : (StarReasons & ~reason));
		if (eStarShowReason != StarReasons)
		{
			StarReasons = eStarShowReason;
			SetStarsContentActive(StarReasons != EStarShowReason.None);
		}
	}

	private int ResolveStarCount()
	{
		if (BagItemData != null)
		{
			return BagItemData.MyStarPanelPosList.Length;
		}
		if (BenchItemData != null)
		{
			return DangoBrawlUtil.RotateStarPanelPosList(BenchItemData.MyConfigId, EDangoBrawlRotate.Direction0).Length;
		}
		return 0;
	}

	private void RefreshStarsView(EDangoBrawlRotate rotate)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		if (BagItemData != null && BenchItemData != null)
		{
			Log.Instance.Error((ELogModule)348, (ELogAuthor)107, "[RefreshStars]：背包数据与备战席数据同时存在！", default(ReadOnlySpan<(string, object)>));
		}
		else if (BagItemData != null)
		{
			UniTaskExtensions.Forget(RefreshStarsBag(rotate));
		}
		else if (BenchItemData != null)
		{
			UniTaskExtensions.Forget(RefreshStarsBench(rotate));
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshStarsBag_003Ed__46))]
	private UniTask RefreshStarsBag(EDangoBrawlRotate rotate)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshStarsBag_003Ed__46 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.rotate = rotate;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshStarsBag_003Ed__46>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshStarsBench_003Ed__47))]
	private UniTask RefreshStarsBench(EDangoBrawlRotate rotate)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshStarsBench_003Ed__47 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.rotate = rotate;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshStarsBench_003Ed__47>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshStarFillByWorldPos()
	{
		DangoBrawlStarUtil.RefreshStarFillByWorldPos(StarPanels, Touch?.GetBagDropZoneExtra(), ActData, MyUid);
	}

	[AsyncStateMachine(typeof(_003CCreateCostPanel_003Ed__49))]
	private UniTask CreateCostPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateCostPanel_003Ed__49 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateCostPanel_003Ed__49>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public UUIItem? GetWeightRootItem()
	{
		return GetItem(11);
	}

	private void RefreshWeight()
	{
		if (WeightPanel != null)
		{
			WeightPanel.BindData(ItemData.MyConfigId);
			int num = DataController?.GetDisplayCost() ?? 0;
			int num2 = ActData.FightersServerData.GetSelfFighter()?.Cost ?? 0;
			WeightPanel.RefreshOverLimitView(num > num2);
		}
	}

	private void OnCostChanged()
	{
		if (WeightPanel != null)
		{
			int num = DataController?.GetDisplayCost() ?? 0;
			int num2 = ActData.FightersServerData.GetSelfFighter()?.Cost ?? 0;
			WeightPanel.RefreshOverLimitView(num > num2);
		}
	}

	private void RefreshUniqueWeapon()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		Nullable itemConfigById = DangoBrawlConfig.Instance.GetItemConfigById(ItemData.MyConfigId);
		int num;
		if (!itemConfigById.HasValue)
		{
			num = 0;
		}
		else
		{
			DangoBrawlItem valueOrDefault = itemConfigById.GetValueOrDefault();
			num = (valueOrDefault.IsSpeItem ? 1 : 0);
		}
		bool uIActive = (byte)num != 0;
		UUIItem? item = GetItem(17);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
	}

	private void InitCombineLines()
	{
		UUIItem item = GetItem(15);
		UUIItem item2 = GetItem(14);
		if (item == null || item2 == null)
		{
			Log.Instance.Warn((ELogModule)348, (ELogAuthor)107, $"[BagItemView] InitCombineLines template or container null uid={ItemData?.MyUid}", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			LineHost?.Destroy();
			LineHost = new DangoBrawlCombineGuideLineHost(this, GetDragSourceKind(), ActData, item, item2);
		}
	}

	private void ClearCombineLines()
	{
		LineHost?.Destroy();
		LineHost = null;
	}

	public void RefreshCombineLineAngles()
	{
		LineHost?.RefreshAnglesAndPartners();
	}

	public void RebuildCombineGuideLinesIfShowing()
	{
		LineHost?.RebuildShowing();
	}

	public void SetCombineGuideLineReason(ECombineLineShowReason season, bool show)
	{
		if (show && !DangoBrawlViewManager.TryBlockIfLayerMode(showTips: false))
		{
			LineHost?.SetReason(season, on: true);
		}
		else
		{
			LineHost?.SetReason(season, show);
		}
	}

	public void ClearCombineFlyTween()
	{
		CombineFlyTween?.Destroy();
		CombineFlyTween = null;
	}

	[AsyncStateMachine(typeof(_003CPlayCombineSubAsync_003Ed__60))]
	public UniTask PlayCombineSubAsync(FVector fxTargetAbs)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayCombineSubAsync_003Ed__60 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.fxTargetAbs = fxTargetAbs;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayCombineSubAsync_003Ed__60>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayCombineMainAsync_003Ed__61))]
	public UniTask PlayCombineMainAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayCombineMainAsync_003Ed__61 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayCombineMainAsync_003Ed__61>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayCombineFinishAsync_003Ed__62))]
	public UniTask PlayCombineFinishAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayCombineFinishAsync_003Ed__62 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayCombineFinishAsync_003Ed__62>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public FVector GetCombineFxAbsPos()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? rootItem = RootItem;
		FVector val = (FVector)((rootItem != null) ? rootItem.GetLGUISpaceAbsolutePosition() : new FVector(0f, 0f, 0f));
		UUIItem? rootItem2 = RootItem;
		float num = ((rootItem2 != null) ? rootItem2.GetWidth() : 0f) * 0.5f;
		UUIItem? rootItem3 = RootItem;
		float num2 = ((rootItem3 != null) ? rootItem3.GetHeight() : 0f) * 0.5f;
		return new FVector(val.X + num, val.Y - num2, 0f);
	}

	public int GetOwnerUid()
	{
		return MyUid;
	}

	public int GetOwnerConfigId()
	{
		return MyConfigId;
	}

	public UUIItem? GetOwnerRootItem()
	{
		return RootItem;
	}

	public void NotifyAsPartner(int requesterUid, bool show)
	{
		LineHost?.SetPartnerReason(requesterUid, show);
	}

	public void RefreshLineAngles()
	{
		LineHost?.RefreshAngles();
	}
}
