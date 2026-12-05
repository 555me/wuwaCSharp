using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Anniversary;

public class AnniversaryPersonalRewardItem : GridProxyAbstract<AnniversaryPersonalRewardItemData>
{
	private class EComponents
	{
		public const int ItemBase = 0;

		public const int SprNor = 1;

		public const int SprCanGet = 2;

		public const int SprFinished = 3;

		public const int TxtValue = 4;

		public const int SprProgressFill = 5;

		public const int PnlProgress = 6;

		public const int FxGlow = 7;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AnniversaryPersonalRewardItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			AnniversaryPersonalRewardItem anniversaryPersonalRewardItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					anniversaryPersonalRewardItem.RewardItem = new SmallItemGrid();
					anniversaryPersonalRewardItem.RewardItem.BindOnExtendToggleClicked(anniversaryPersonalRewardItem.OnClick);
					anniversaryPersonalRewardItem.RewardItem.BindOnCanExecuteChange((object? _, bool _, EToggleState _) => false);
					UniTask val = anniversaryPersonalRewardItem.RewardItem.CreateThenShowByActorAsync(((UActorComponent)anniversaryPersonalRewardItem.GetItem(0)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val2, ref this);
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

	private AnniversaryPersonalRewardItemData? Data;

	private SmallItemGrid? RewardItem;

	private Action<int>? ClickCallback;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIText)),
			(5, typeof(UUISprite)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__5))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetClickCallback(Action<int> callback)
	{
		ClickCallback = callback;
	}

	public override void Refresh(AnniversaryPersonalRewardItemData data, bool isSelected, int gridIndex)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		if (data == null)
		{
			return;
		}
		Data = data;
		Nullable personProgressCurveById = AnniversaryActivityConfig.Instance.GetPersonProgressCurveById(data.CfgId);
		if (!personProgressCurveById.HasValue)
		{
			return;
		}
		EAnniversaryProgressRewardState valueOrDefault = data.State.GetValueOrDefault();
		UUIText? text = GetText(4);
		PersonProgressCurve value;
		if (text != null)
		{
			value = personProgressCurveById.Value;
			text.SetText(value.Progress.ToString(), true);
		}
		UUIText? text2 = GetText(4);
		if (text2 != null)
		{
			((UUIItem)text2).SetColor(GetProgressTextColor(valueOrDefault));
		}
		UUISprite? sprite = GetSprite(5);
		if (sprite != null)
		{
			sprite.SetFillAmount(data.CurProgress);
		}
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(valueOrDefault == EAnniversaryProgressRewardState.Lock);
		}
		UUIItem? item2 = GetItem(2);
		if (item2 != null)
		{
			item2.SetUIActive(valueOrDefault == EAnniversaryProgressRewardState.CanReceive);
		}
		UUIItem? item3 = GetItem(3);
		if (item3 != null)
		{
			item3.SetUIActive(valueOrDefault == EAnniversaryProgressRewardState.Rewarded);
		}
		UUIItem? item4 = GetItem(7);
		if (item4 != null)
		{
			value = personProgressCurveById.Value;
			item4.SetUIActive(value.ShowEffect);
		}
		if (RewardItem == null)
		{
			return;
		}
		value = personProgressCurveById.Value;
		if (value.DropId <= 0)
		{
			return;
		}
		RewardConfig instance = RewardConfig.Instance;
		value = personProgressCurveById.Value;
		Dictionary<int, int> dropPackagePreview = instance.GetDropPackagePreview(value.DropId);
		if (dropPackagePreview == null || dropPackagePreview.Count <= 0)
		{
			return;
		}
		using Dictionary<int, int>.Enumerator enumerator = dropPackagePreview.GetEnumerator();
		if (enumerator.MoveNext())
		{
			KeyValuePair<int, int> current = enumerator.Current;
			PropSmallItemGrid parameters = new PropSmallItemGrid
			{
				Data = null,
				ItemConfigId = current.Key,
				BottomText = current.Value.ToString(),
				IsReceivableVisible = (valueOrDefault == EAnniversaryProgressRewardState.CanReceive),
				IsReceivedVisible = (valueOrDefault == EAnniversaryProgressRewardState.Rewarded)
			};
			RewardItem.ApplyPropSmallItemGrid(parameters);
		}
	}

	private FColor GetProgressTextColor(EAnniversaryProgressRewardState state)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		return state switch
		{
			EAnniversaryProgressRewardState.CanReceive => FColor.FromHex("#010100FF"), 
			EAnniversaryProgressRewardState.Rewarded => FColor.FromHex("#9EFF2BFF"), 
			_ => FColor.FromHex("#FFFFFFFF"), 
		};
	}

	private void OnClick(MediumItemGridExtendCallback _)
	{
		if (Data != null)
		{
			ClickCallback?.Invoke(Data.CfgId);
		}
	}
}
