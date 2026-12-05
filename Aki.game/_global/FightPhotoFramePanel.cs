using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class FightPhotoFramePanel : FightPhotoTabPanelBase
{
	private enum EComponents
	{
		SvFrame,
		TogBattlePhotoFilter,
		SpriteArrowUp,
		SpriteArrowDown
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FightPhotoFramePanel _003C_003E4__this;

		private IReadOnlyList<FightPhotoFrameStyle> _003CframeStyleList_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FightPhotoFramePanel CS_0024_003C_003E8__locals10 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals10.FrameLayout = new GenericScrollViewNew<FightPhotoFrameItem, FightPhotoFrameStyle>(CS_0024_003C_003E8__locals10.GetScrollViewWithScrollbar(0), CS_0024_003C_003E8__locals10.CreateFrameItem);
					_003CframeStyleList_003E5__2 = PhotographConfig.Instance.GetAllFightPhotoFrameStyleConfig() ?? new List<FightPhotoFrameStyle>();
					UniTask val = CS_0024_003C_003E8__locals10.FrameLayout.RefreshByDataAsync(_003CframeStyleList_003E5__2);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__4>(ref val2, ref this);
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
				int? fightPhotoExtraOption = FightPhotoModel.Instance.GetFightPhotoExtraOption(EFightPhotoExtraOptionType.Frame);
				if (fightPhotoExtraOption.HasValue && fightPhotoExtraOption != 0)
				{
					CS_0024_003C_003E8__locals10.FrameLayout.GetGenericLayout().SelectGridProxyByKey(fightPhotoExtraOption.Value);
					CS_0024_003C_003E8__locals10.ScrollToSelectedItem(fightPhotoExtraOption.Value);
				}
				else if (_003CframeStyleList_003E5__2.Count > 0)
				{
					CS_0024_003C_003E8__locals10.FrameLayout.SelectGridProxy(0);
				}
				CS_0024_003C_003E8__locals10.RefreshArrows(null);
				CS_0024_003C_003E8__locals10.FrameLayout.BindScrollValueChange((FVector2D progress) =>
				{
					//IL_0001: Unknown result type (might be due to invalid IL or missing references)
					CS_0024_003C_003E8__locals10.RefreshArrows(progress);
				});
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CframeStyleList_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CframeStyleList_003E5__2 = null;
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

	private GenericScrollViewNew<FightPhotoFrameItem, FightPhotoFrameStyle>? FrameLayout;

	public Action? OnFrameSwitched;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIScrollViewWithScrollbarComponent)),
			(1, typeof(UUIItem)),
			(2, typeof(UUISprite)),
			(3, typeof(UUISprite))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__4))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshArrows(Nullable progress)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		GenericScrollViewNew<FightPhotoFrameItem, FightPhotoFrameStyle>? frameLayout = FrameLayout;
		if (frameLayout == null || !frameLayout.IsExpand)
		{
			((UUIItem)GetSprite(2)).SetUIActive(false);
			((UUIItem)GetSprite(3)).SetUIActive(false);
		}
		else
		{
			float num = progress?.Y ?? 0f;
			((UUIItem)GetSprite(2)).SetUIActive(num > 0f);
			((UUIItem)GetSprite(3)).SetUIActive(num < 1f);
		}
	}

	private FightPhotoFrameItem CreateFrameItem()
	{
		return new FightPhotoFrameItem
		{
			OnToggleClick = OnToggleClick
		};
	}

	private void OnToggleClick(FightPhotoFrameStyle data)
	{
		FrameLayout.GetGenericLayout().SelectGridProxyByKey(data.Id);
		PhotographController.SetFightPhotographExtraOption(EFightPhotoExtraOptionType.Frame, data.Id);
		OnFrameSwitched?.Invoke();
	}

	private void ScrollToSelectedItem(object key)
	{
		UUIItem val = FrameLayout?.GetItemByKey(key);
		if (val != null)
		{
			FrameLayout.LateScrollTo(val);
		}
	}
}
