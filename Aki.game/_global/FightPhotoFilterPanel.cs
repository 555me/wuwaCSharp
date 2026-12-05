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

public class FightPhotoFilterPanel : FightPhotoTabPanelBase
{
	private enum EComponents
	{
		SvFilter,
		TogBattlePhotoFilter,
		SpriteArrowUp,
		SpriteArrowDown
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FightPhotoFilterPanel _003C_003E4__this;

		private IReadOnlyList<FightPhotoOption> _003CfilterList_003E5__2;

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
			FightPhotoFilterPanel CS_0024_003C_003E8__locals12 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals12.FilterLayout = new GenericScrollViewNew<FightPhotoOptionItem, FightPhotoOption>(CS_0024_003C_003E8__locals12.GetScrollViewWithScrollbar(0), CS_0024_003C_003E8__locals12.CreateFilterItem);
					_003CfilterList_003E5__2 = PhotographConfig.Instance.GetAllFightPhotoOptionConfig() ?? new List<FightPhotoOption>();
					UniTask val = CS_0024_003C_003E8__locals12.FilterLayout.RefreshByDataAsync(_003CfilterList_003E5__2);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__3>(ref val2, ref this);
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
				int? fightPhotoExtraOption = FightPhotoModel.Instance.GetFightPhotoExtraOption(EFightPhotoExtraOptionType.Filter);
				if (fightPhotoExtraOption.HasValue && fightPhotoExtraOption != 0)
				{
					CS_0024_003C_003E8__locals12.FilterLayout.GetGenericLayout().SelectGridProxyByKey(fightPhotoExtraOption.Value);
					CS_0024_003C_003E8__locals12.ScrollToSelectedItem(fightPhotoExtraOption.Value);
				}
				else if (_003CfilterList_003E5__2.Count > 0)
				{
					CS_0024_003C_003E8__locals12.FilterLayout.SelectGridProxy(0);
				}
				((UUIItem)CS_0024_003C_003E8__locals12.GetSprite(2)).SetUIActive(false);
				((UUIItem)CS_0024_003C_003E8__locals12.GetSprite(3)).SetUIActive(true);
				CS_0024_003C_003E8__locals12.FilterLayout.BindScrollValueChange((FVector2D progress) =>
				{
					//IL_0007: Unknown result type (might be due to invalid IL or missing references)
					//IL_0020: Unknown result type (might be due to invalid IL or missing references)
					((UUIItem)CS_0024_003C_003E8__locals12.GetSprite(2)).SetUIActive(progress.Y > 0f);
					((UUIItem)CS_0024_003C_003E8__locals12.GetSprite(3)).SetUIActive(progress.Y < 1f);
				});
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CfilterList_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CfilterList_003E5__2 = null;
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

	private GenericScrollViewNew<FightPhotoOptionItem, FightPhotoOption>? FilterLayout;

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

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__3))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private FightPhotoOptionItem CreateFilterItem()
	{
		return new FightPhotoOptionItem
		{
			OnToggleClick = OnToggleClick
		};
	}

	private void OnToggleClick(FightPhotoOption data)
	{
		FilterLayout.GetGenericLayout().SelectGridProxyByKey(data.Id);
		PhotographController.SetFightPhotographExtraOption(EFightPhotoExtraOptionType.Filter, data.Id);
	}

	private void ScrollToSelectedItem(object key)
	{
		UUIItem val = FilterLayout?.GetItemByKey(key);
		if (val != null)
		{
			FilterLayout.LateScrollTo(val);
		}
	}
}
