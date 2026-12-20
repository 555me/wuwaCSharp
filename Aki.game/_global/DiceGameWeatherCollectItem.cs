using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

internal sealed class DiceGameWeatherCollectItem : MediumItemGrid, ISyncGridProxy<DiceGameWeatherCollectData>, ISyncGridProxy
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

	private DiceGameWeatherCollectData? CollectData;

	private int UnlockAnimItemId;

	public int GridIndex { get; set; }

	public DiceGameWeatherCollectItem()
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
		if ((int)callback.State == 1 && CollectData != null)
		{
			CollectData.OnSelect(CollectData.Id);
		}
	}

	public void Refresh(DiceGameWeatherCollectData data)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		CollectData = data;
		Nullable weather = DiceGameConfig.Instance.GetWeather(data.Id);
		DiceGameConfig instance = DiceGameConfig.Instance;
		int id;
		if (!weather.HasValue)
		{
			id = 0;
		}
		else
		{
			DiceGameWeather valueOrDefault = weather.GetValueOrDefault();
			id = valueOrDefault.Rarity;
		}
		Nullable rarity = instance.GetRarity(id);
		string nameKey = data.NameKey;
		PropMediumItemGrid propMediumItemGrid = new PropMediumItemGrid
		{
			Data = data,
			IconPath = data.Icon,
			IsIconHide = string.IsNullOrEmpty(data.Icon)
		};
		object qualityIcon;
		DiceGameRarity valueOrDefault2;
		if (!rarity.HasValue)
		{
			qualityIcon = null;
		}
		else
		{
			valueOrDefault2 = rarity.GetValueOrDefault();
			qualityIcon = valueOrDefault2.CollectItemBg;
		}
		propMediumItemGrid.QualityIcon = (string?)qualityIcon;
		object path;
		if (!rarity.HasValue)
		{
			path = null;
		}
		else
		{
			valueOrDefault2 = rarity.GetValueOrDefault();
			path = valueOrDefault2.CollectItemBg;
		}
		propMediumItemGrid.IsQualityHidden = !DiceGamePresentationConfig.IsValidAssetPath((string?)path);
		propMediumItemGrid.BottomTextId = nameKey;
		propMediumItemGrid.IsDisable = !data.Unlocked;
		Apply(propMediumItemGrid);
		SetSelected(data.IsSelected, bForce: true);
		RefreshUnlockAnim(data);
	}

	private void RefreshUnlockAnim(DiceGameWeatherCollectData data)
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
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
		Refresh((DiceGameWeatherCollectData)data);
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
