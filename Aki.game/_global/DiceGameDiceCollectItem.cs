using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

internal sealed class DiceGameDiceCollectItem : MediumItemGrid, ISyncGridProxy<DiceGameDiceCollectData>, ISyncGridProxy
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayUnlockAnimAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ItemGridComponent component;

		private Awaiter<ItemGridComponent> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<ItemGridComponent> val;
				if (num != 0)
				{
					val = component.GetAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ItemGridComponent>, _003CPlayUnlockAnimAsync_003Ed__11>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				if (val.GetResult() is DiceGameCollectUnlockComponent diceGameCollectUnlockComponent)
				{
					diceGameCollectUnlockComponent.Play();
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

	private DiceGameDiceCollectData? CollectData;

	private int UnlockAnimItemId;

	public int GridIndex { get; set; }

	public DiceGameDiceCollectItem()
	{
		SetUseFixedAsync(bUseFixedAsync: true);
	}

	protected override void OnStart()
	{
		BindOnExtendToggleStateChanged(OnToggleChanged);
	}

	private void OnToggleChanged(MediumItemGridExtendCallback callback)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)callback.State == 1 && CollectData.HasValue)
		{
			DiceGameDiceCollectData value = CollectData.Value;
			value.OnSelect?.Invoke(value.Id);
		}
	}

	public void Refresh(DiceGameDiceCollectData data)
	{
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		CollectData = data;
		PropMediumItemGrid propMediumItemGrid = new PropMediumItemGrid
		{
			Data = data,
			IsDisable = !data.Unlocked
		};
		int id;
		if (data.Kind == DiceGameCollectItemKind.Badge)
		{
			Nullable badge = DiceGameConfig.Instance.GetBadge(data.Id);
			int num;
			if (!badge.HasValue)
			{
				num = 0;
			}
			else
			{
				DiceGameBadge valueOrDefault = badge.GetValueOrDefault();
				num = valueOrDefault.Rarity;
			}
			id = num;
			propMediumItemGrid.IconPath = DiceGamePresentationConfig.GetBadgeAssemblyIcon(data.Id);
		}
		else
		{
			Nullable dice = DiceGameConfig.Instance.GetDice(data.Id);
			int num2;
			if (!dice.HasValue)
			{
				num2 = 0;
			}
			else
			{
				DiceGameDice valueOrDefault2 = dice.GetValueOrDefault();
				num2 = valueOrDefault2.Rarity;
			}
			id = num2;
			propMediumItemGrid.IconPath = DiceGamePresentationConfig.GetDiceDetailedIcon(data.Id);
		}
		Nullable rarity = DiceGameConfig.Instance.GetRarity(id);
		object qualityIcon;
		if (!rarity.HasValue)
		{
			qualityIcon = null;
		}
		else
		{
			DiceGameRarity valueOrDefault3 = rarity.GetValueOrDefault();
			qualityIcon = valueOrDefault3.CollectItemBg;
		}
		propMediumItemGrid.QualityIcon = (string?)qualityIcon;
		propMediumItemGrid.IsQualityHidden = !DiceGamePresentationConfig.IsValidAssetPath(propMediumItemGrid.QualityIcon);
		propMediumItemGrid.BottomTextId = data.NameKey;
		Apply(propMediumItemGrid);
		SetSelected(data.IsSelected, bForce: true);
		RefreshUnlockAnim(data);
	}

	private void RefreshUnlockAnim(DiceGameDiceCollectData data)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		bool flag = data.Unlocked && data.ActivityId > 0 && DiceGameModel.Instance.TryTakeCollectUnlockAnim(data.ActivityId, data.Id);
		if (flag)
		{
			UnlockAnimItemId = data.Id;
		}
		ItemGridComponent itemGridComponent = RefreshComponent(typeof(DiceGameCollectUnlockComponent), flag, UnlockAnimItemId == data.Id);
		if (flag && itemGridComponent != null)
		{
			UniTaskExtensions.Forget(PlayUnlockAnimAsync(itemGridComponent));
		}
	}

	[AsyncStateMachine(typeof(_003CPlayUnlockAnimAsync_003Ed__11))]
	private static UniTask PlayUnlockAnimAsync(ItemGridComponent component)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayUnlockAnimAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.component = component;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayUnlockAnimAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Clear()
	{
		UnlockAnimItemId = 0;
		CollectData = null;
		Apply(new PropMediumItemGrid
		{
			IsIconHide = true,
			IsQualityHidden = true,
			IsDisable = false
		});
		SetSelected(bSelected: false, bForce: true);
	}

	void ISyncGridProxy.Refresh(object data)
	{
		Refresh((DiceGameDiceCollectData)data);
	}

	void ISyncGridProxy.CreateByActor(AActor actor)
	{
		CreateByActor(actor);
	}

	void ISyncGridProxy.CreateThenShowByActor(AActor actor)
	{
		CreateThenShowByActor(actor);
	}
}
