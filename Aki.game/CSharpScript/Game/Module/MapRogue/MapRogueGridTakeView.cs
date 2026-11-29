using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.MapRogue;

public class MapRogueGridTakeView : UiViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MapRogueGridTakeView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MapRogueGridTakeView mapRogueGridTakeView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					mapRogueGridTakeView.BgItem = new MapRoguePopupBase();
					UniTask val = mapRogueGridTakeView.BgItem.CreateThenShowByActorAsync(((UActorComponent)mapRogueGridTakeView.GetItem(0)).GetOwner());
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
				mapRogueGridTakeView.BgItem.OnMaskClick = mapRogueGridTakeView.OnMaskBtnClick;
				mapRogueGridTakeView.BgItem.SetMaskButtonVisible(bVisible: true);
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

	protected int OpIncId;

	protected MapRoguePopupBase? BgItem;

	protected GenericLayout<RewardItem, ChangeItemInfoData>? RewardLayout;

	public MapRogueGridTakeView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIArtText)),
			(3, typeof(UUIArtText)),
			(4, typeof(UUIVerticalLayout)),
			(5, typeof(UUIItem))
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

	protected override void OnStart()
	{
		RewardLayout = new GenericLayout<RewardItem, ChangeItemInfoData>((UUILayoutBase)(object)GetVerticalLayout(4), OnCreateRewardItem);
	}

	protected override void OnBeforeShow()
	{
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		int? num = OpenParam as int?;
		if (!num.HasValue || num == 0)
		{
			return;
		}
		OpIncId = num.Value;
		MapRogueOp opData = MapRogueModel.Instance.GetOpData(OpIncId);
		if (opData == null)
		{
			return;
		}
		ShowViewOp showViewOp = opData.Data.ShowViewOp;
		GridTakeView val = ((showViewOp != null) ? showViewOp.GridTakeView : null);
		if (val == null)
		{
			return;
		}
		GetArtText(2).SetText(val.OldTeamLevel.ToString());
		GetArtText(3).SetText(val.NewTeamLevel.ToString());
		List<ChangeItemInfoData> list = new List<ChangeItemInfoData>();
		foreach (int effect in val.Effects)
		{
			Nullable rogueEffectById = MapRogueConfig.Instance.GetRogueEffectById(effect);
			if (!rogueEffectById.HasValue)
			{
				continue;
			}
			MapRogueConfig instance = MapRogueConfig.Instance;
			RogueResEffect value = rogueEffectById.Value;
			Nullable rogueEffectTagById = instance.GetRogueEffectTagById(value.Tag);
			if (rogueEffectTagById.HasValue)
			{
				RogueResEffectTag value2 = rogueEffectTagById.Value;
				string text;
				if (!value2.IsRatio)
				{
					value = rogueEffectById.Value;
					text = value.DescIntParam.ToString();
				}
				else
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 1);
					value = rogueEffectById.Value;
					defaultInterpolatedStringHandler.AppendFormatted(value.DescIntParam);
					defaultInterpolatedStringHandler.AppendLiteral("%");
					text = defaultInterpolatedStringHandler.ToStringAndClear();
				}
				string value3 = text;
				ChangeItemInfoData changeItemInfoData = new ChangeItemInfoData();
				value2 = rogueEffectTagById.Value;
				changeItemInfoData.TitleId = value2.Text;
				changeItemInfoData.Value = value3;
				ChangeItemInfoData item = changeItemInfoData;
				list.Add(item);
			}
		}
		RewardLayout?.RefreshByData(list);
	}

	protected override void OnAfterShow()
	{
		MapRogueOp opData = MapRogueModel.Instance.GetOpData(OpIncId);
		if (opData != null)
		{
			ShowViewOp showViewOp = opData.Data.ShowViewOp;
			GridTakeView val = ((showViewOp != null) ? showViewOp.GridTakeView : null);
			if (val != null)
			{
				int mood = MapRogueModel.Instance.GameInfo.Mood;
				int preChangeMood = val.PreChangeMood;
				int currentValue = mood - preChangeMood;
				BgItem?.MoodBar?.SetCurrentValue(currentValue);
				BgItem?.MoodBar?.ShowPreviewValue(preChangeMood, mood);
			}
		}
	}

	private RewardItem OnCreateRewardItem()
	{
		return new RewardItem();
	}

	private void OnMaskBtnClick()
	{
		MapRogueModel.Instance.ExecuteOpData(OpIncId, (bool success) =>
		{
			if (success)
			{
				CloseMe();
			}
		});
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length == 0)
		{
			return null;
		}
		return BgItem?.GetGuideUiItemAndUiItemForShowEx(configParams);
	}
}
