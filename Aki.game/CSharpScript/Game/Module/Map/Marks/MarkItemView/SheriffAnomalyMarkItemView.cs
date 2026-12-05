using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.Map.Marks.SubPanel;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Marks.MarkItemView;

public class SheriffAnomalyMarkItemView : ConfigMarkItemView
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SheriffAnomalyMarkItemView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SheriffAnomalyMarkItemView sheriffAnomalyMarkItemView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					sheriffAnomalyMarkItemView.SheriffAnomalyMarkUi = new SheriffAnomalyMarkUi();
					SheriffAnomalyMarkUi? sheriffAnomalyMarkUi = sheriffAnomalyMarkItemView.SheriffAnomalyMarkUi;
					UUISprite? sprite = sheriffAnomalyMarkItemView.GetSprite(1);
					UniTask val = sheriffAnomalyMarkUi.CreateThenShowByResourceIdAsync("UiItem_SkyEyeMapNpc", (sprite != null) ? ((UUIItem)sprite).GetParentAsUIItem() : null);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__2>(ref val2, ref this);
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
				SheriffAnomalyMarkUi? sheriffAnomalyMarkUi2 = sheriffAnomalyMarkItemView.SheriffAnomalyMarkUi;
				if (sheriffAnomalyMarkUi2 != null)
				{
					sheriffAnomalyMarkUi2.GetRootItem().SetAnchorOffsetY(-20f);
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

	private SheriffAnomalyMarkUi? SheriffAnomalyMarkUi;

	public SheriffAnomalyMarkItemView(SheriffAnomalyMarkItem markItem)
		: base(markItem)
	{
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__2))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__2 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__2>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		SheriffAnomalyMarkUi?.Destroy();
		base.OnBeforeDestroy();
	}

	protected override void OnViewRefresh()
	{
		if (Holder.NeedPlayStartSequence)
		{
			Holder.NeedPlayStartSequence = false;
			Holder.NeedPlayShowOrHideSeq = null;
			LevelSequencePlayer?.StopCurrentSequence();
			LevelSequencePlayer?.PlayLevelSequenceByName("Start");
		}
	}

	protected override void OnSafeUpdate(Vector playerLocation, bool bDragging = false, bool bIsScale = false)
	{
		MapModel instance = MapModel.Instance;
		if (instance != null && instance.IsExtraUiMarkType(Holder.MapType, Holder.MarkType))
		{
			SheriffAnomalyMarkUi?.SetData(Holder.MarkId);
			SheriffAnomalyMarkUi?.SetUiActive(visibility: true);
			UUISprite? sprite = GetSprite(1);
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(false);
			}
		}
		else
		{
			SheriffAnomalyMarkUi?.SetUiActive(visibility: false);
			UUISprite? sprite2 = GetSprite(1);
			if (sprite2 != null)
			{
				((UUIItem)sprite2).SetUIActive(true);
			}
		}
	}

	public override UUIItem? GetIconItem()
	{
		MapModel instance = MapModel.Instance;
		if (instance != null && instance.IsExtraUiMarkType(Holder.MapType, Holder.MarkType))
		{
			return SheriffAnomalyMarkUi?.GetRootItem();
		}
		return base.GetIconItem();
	}
}
