using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlOutBackpackBagItem : DangoBrawlOutBackpackItemBase
{
	private enum EComponents
	{
		ContentStar = 9,
		ItemStar = 10,
		CostNumItem = 11,
		ContentBlurGrid = 12,
		TemplateBlurGrid = 13,
		UniqueWeaponItem = 17,
		SprIconMask02 = 18,
		FxNiagaraType1 = 21,
		FxNiagaraType2 = 22,
		SprIconMask03 = 24,
		NiagaraQualityFx = 26
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateCostItem_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlOutBackpackBagItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlOutBackpackBagItem dangoBrawlOutBackpackBagItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIItem item = dangoBrawlOutBackpackBagItem.GetItem(11);
					dangoBrawlOutBackpackBagItem.CostItem = new DangoBrawlOutBackpackCostItem();
					UniTask val = dangoBrawlOutBackpackBagItem.CostItem.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateCostItem_003Ed__17>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateStarPanels_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlOutBackpackBagItem _003C_003E4__this;

		public int count;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlOutBackpackBagItem dangoBrawlOutBackpackBagItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f6;
				}
				UUIItem item = dangoBrawlOutBackpackBagItem.GetItem(10);
				UUIItem item2 = dangoBrawlOutBackpackBagItem.GetItem(9);
				item.SetUIActive(false);
				List<UniTask> list = new List<UniTask>();
				for (int i = 0; i < count; i++)
				{
					UUIItem val2 = LguiUtil.Instance.CopyItem(item, (USceneComponent?)(object)item2);
					if (val2 != null)
					{
						val2.SetUIActive(true);
						DangoBrawlGeneralStar dangoBrawlGeneralStar = new DangoBrawlGeneralStar();
						dangoBrawlOutBackpackBagItem.StarPanels.Add(dangoBrawlGeneralStar);
						list.Add(dangoBrawlGeneralStar.CreateThenShowByActorAsync(((UActorComponent)val2).GetOwner()));
					}
				}
				if (list.Count > 0)
				{
					UniTask val3 = UniTask.WhenAll(list.ToArray());
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateStarPanels_003Ed__26>(ref val, ref this);
						return;
					}
					goto IL_00f6;
				}
				goto end_IL_000e;
				IL_00f6:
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
	private struct _003CEnsureStarPanelsAsync_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlOutBackpackBagItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlOutBackpackBagItem dangoBrawlOutBackpackBagItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a0;
				}
				UUIItem? item = dangoBrawlOutBackpackBagItem.GetItem(10);
				if (item != null)
				{
					item.SetUIActive(false);
				}
				int num2 = (dangoBrawlOutBackpackBagItem.MyItemData?.StarPanelPosList.Length ?? 0) - dangoBrawlOutBackpackBagItem.StarPanels.Count;
				if (num2 > 0)
				{
					UniTask val2 = dangoBrawlOutBackpackBagItem.CreateStarPanels(num2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CEnsureStarPanelsAsync_003Ed__25>(ref val, ref this);
						return;
					}
					goto IL_00a0;
				}
				goto end_IL_000e;
				IL_00a0:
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
	private struct _003COnBeforeStartAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlOutBackpackBagItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlOutBackpackBagItem dangoBrawlOutBackpackBagItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIItem? item = dangoBrawlOutBackpackBagItem.GetItem(10);
					if (item != null)
					{
						item.SetUIActive(false);
					}
					UUIItem? item2 = dangoBrawlOutBackpackBagItem.GetItem(13);
					if (item2 != null)
					{
						item2.SetUIActive(false);
					}
					UUIItem? item3 = dangoBrawlOutBackpackBagItem.GetItem(9);
					if (item3 != null)
					{
						item3.SetUIActive(false);
					}
					UUIItem? item4 = dangoBrawlOutBackpackBagItem.GetItem(12);
					if (item4 != null)
					{
						item4.SetUIActive(false);
					}
					dangoBrawlOutBackpackBagItem.HideWeaponQualityFx();
					UniTask val = dangoBrawlOutBackpackBagItem.CreateCostItem();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CShowStarsDisplayAsync_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlOutBackpackBagItem _003C_003E4__this;

		public bool showIcon;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlOutBackpackBagItem dangoBrawlOutBackpackBagItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = dangoBrawlOutBackpackBagItem.EnsureStarPanelsAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowStarsDisplayAsync_003Ed__23>(ref val2, ref this);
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
				dangoBrawlOutBackpackBagItem.RefreshStars(showIcon);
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
	private struct _003CShowStarsDisplayWithFillAsync_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlOutBackpackBagItem _003C_003E4__this;

		public IReadOnlyList<DangoBrawlOutBackpackItemData> allItems;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlOutBackpackBagItem dangoBrawlOutBackpackBagItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = dangoBrawlOutBackpackBagItem.EnsureStarPanelsAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowStarsDisplayWithFillAsync_003Ed__24>(ref val2, ref this);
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
				List<PanelPos> list = dangoBrawlOutBackpackBagItem.RefreshStars(showIcon: false);
				if (dangoBrawlOutBackpackBagItem.MyItemData != null && list.Count != 0)
				{
					DangoBrawlStarUtil.RefreshStarFillByOutLayout(dangoBrawlOutBackpackBagItem.StarPanels, list, dangoBrawlOutBackpackBagItem.MyItemData, allItems);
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

	private readonly List<DangoBrawlGeneralStar> StarPanels = new List<DangoBrawlGeneralStar>();

	private readonly List<UUIItem> BlurGridPool = new List<UUIItem>();

	private DangoBrawlOutBackpackCostItem? CostItem;

	private UUITexture? SprIconMask02 => GetTexture(18);

	private UUITexture? SprIconMask03 => GetTexture(24);

	private UUIItem? UniqueWeaponItem => GetItem(17);

	protected override void OnRegisterComponent()
	{
		base.OnRegisterComponent();
		ComponentRegisterInfos.Add((9, typeof(UUIItem)));
		ComponentRegisterInfos.Add((10, typeof(UUIItem)));
		ComponentRegisterInfos.Add((11, typeof(UUIItem)));
		ComponentRegisterInfos.Add((12, typeof(UUIItem)));
		ComponentRegisterInfos.Add((13, typeof(UUIItem)));
		ComponentRegisterInfos.Add((17, typeof(UUIItem)));
		ComponentRegisterInfos.Add((18, typeof(UUITexture)));
		ComponentRegisterInfos.Add((24, typeof(UUITexture)));
		ComponentRegisterInfos.Add((21, typeof(UUIItem)));
		ComponentRegisterInfos.Add((22, typeof(UUIItem)));
		ComponentRegisterInfos.Add((26, typeof(UUINiagara)));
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

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__12))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void RefreshView()
	{
		base.RefreshView();
		RefreshCost();
		RefreshUniqueWeapon();
		SetSelected(selected: false);
	}

	public override void ResetOnInit()
	{
		SetStarsContentActive(val: false);
		SetBlurContentActive(val: false);
		HideWeaponQualityFx();
		base.ResetOnInit();
	}

	public override void SetSelected(bool selected)
	{
		SetSelected(selected, null);
	}

	public void SetSelected(bool selected, IReadOnlyList<DangoBrawlOutBackpackItemData>? fillStarByLayout)
	{
		if (CanSelect)
		{
			base.SetSelected(selected);
			if (!selected)
			{
				ShowStarsDisplay(isShow: false);
			}
			else if (fillStarByLayout != null)
			{
				ShowStarsDisplayWithFill(fillStarByLayout);
			}
			else
			{
				ShowStarsDisplay(isShow: true);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CCreateCostItem_003Ed__17))]
	private UniTask CreateCostItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateCostItem_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateCostItem_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshCost()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		if (CostItem != null && MyItemData != null && MyItemData.MyConfigId > 0)
		{
			Nullable dangoBrawlItemById = DangoBrawlConfig.Instance.GetDangoBrawlItemById(MyItemData.MyConfigId);
			if (dangoBrawlItemById.HasValue)
			{
				DangoBrawlItem value = dangoBrawlItemById.Value;
				int cost = value.Cost;
				CostItem.SetUiActive(cost > 0);
				CostItem.SetCostNum(cost);
			}
		}
	}

	private void RefreshUniqueWeapon()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		if (UniqueWeaponItem != null && MyItemData != null && MyItemData.MyConfigId > 0)
		{
			Nullable dangoBrawlItemById = DangoBrawlConfig.Instance.GetDangoBrawlItemById(MyItemData.MyConfigId);
			if (dangoBrawlItemById.HasValue)
			{
				UUIItem? uniqueWeaponItem = UniqueWeaponItem;
				DangoBrawlItem value = dangoBrawlItemById.Value;
				uniqueWeaponItem.SetUIActive(value.IsSpeItem);
			}
		}
	}

	public void SetStarsContentActive(bool val)
	{
		UUIItem? item = GetItem(9);
		if (item != null)
		{
			item.SetUIActive(val);
		}
	}

	public void ShowStarsDisplay(bool isShow, bool showIcon = true)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(10);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		if (!isShow || (MyItemData?.StarPanelPosList.Length ?? 0) <= 0)
		{
			SetStarsContentActive(val: false);
			return;
		}
		SetStarsContentActive(val: true);
		UniTaskExtensions.Forget(ShowStarsDisplayAsync(showIcon));
	}

	public void ShowStarsDisplayWithFill(IReadOnlyList<DangoBrawlOutBackpackItemData> allItems)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(10);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		if ((MyItemData?.StarPanelPosList.Length ?? 0) <= 0)
		{
			SetStarsContentActive(val: false);
			return;
		}
		SetStarsContentActive(val: true);
		UniTaskExtensions.Forget(ShowStarsDisplayWithFillAsync(allItems));
	}

	[AsyncStateMachine(typeof(_003CShowStarsDisplayAsync_003Ed__23))]
	private UniTask ShowStarsDisplayAsync(bool showIcon)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CShowStarsDisplayAsync_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.showIcon = showIcon;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowStarsDisplayAsync_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CShowStarsDisplayWithFillAsync_003Ed__24))]
	private UniTask ShowStarsDisplayWithFillAsync(IReadOnlyList<DangoBrawlOutBackpackItemData> allItems)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CShowStarsDisplayWithFillAsync_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.allItems = allItems;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowStarsDisplayWithFillAsync_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CEnsureStarPanelsAsync_003Ed__25))]
	private UniTask EnsureStarPanelsAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CEnsureStarPanelsAsync_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CEnsureStarPanelsAsync_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateStarPanels_003Ed__26))]
	private UniTask CreateStarPanels(int count)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateStarPanels_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.count = count;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateStarPanels_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private List<PanelPos> RefreshStars(bool showIcon = true)
	{
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		if (MyItemData == null)
		{
			return new List<PanelPos>();
		}
		PanelPos[] starPanelPosList = MyItemData.StarPanelPosList;
		PanelPos leftTopPos = MyItemData.LeftTopPos;
		List<PanelPos> list = new List<PanelPos>(starPanelPosList.Length);
		PanelPos[] array = starPanelPosList;
		for (int i = 0; i < array.Length; i++)
		{
			PanelPos panelPos = array[i];
			list.Add(new PanelPos(leftTopPos.RowIndex + panelPos.RowIndex, leftTopPos.ColIndex + panelPos.ColIndex));
		}
		list.Sort((PanelPos a, PanelPos b) => (a.RowIndex == b.RowIndex) ? (a.ColIndex - b.ColIndex) : (a.RowIndex - b.RowIndex));
		for (int num = 0; num < StarPanels.Count; num++)
		{
			DangoBrawlGeneralStar dangoBrawlGeneralStar = StarPanels[num];
			if (num >= list.Count)
			{
				UUIItem? rootItem = dangoBrawlGeneralStar.GetRootItem();
				if (rootItem != null)
				{
					rootItem.SetUIActive(false);
				}
				dangoBrawlGeneralStar.SetStarVisible(val: false);
				continue;
			}
			PanelPos panelPos2 = list[num];
			UUIItem? rootItem2 = dangoBrawlGeneralStar.GetRootItem();
			if (rootItem2 != null)
			{
				rootItem2.SetUIActive(true);
			}
			dangoBrawlGeneralStar.SetStarVisible(showIcon);
			dangoBrawlGeneralStar.SetUiRelativeLocation(new FVector2D((float)(panelPos2.ColIndex - leftTopPos.ColIndex) * OutGridSize, (float)(-(panelPos2.RowIndex - leftTopPos.RowIndex)) * OutGridSize));
		}
		return list;
	}

	public void SetBlurContentActive(bool val)
	{
		UUIItem? item = GetItem(12);
		if (item != null)
		{
			item.SetUIActive(val);
		}
	}

	public void ShowBlurGridsDisplay(bool isShow)
	{
		SetBlurContentActive(isShow);
		if (isShow)
		{
			EnsureBlurGrids();
			RefreshBlurGrids();
		}
	}

	private void EnsureBlurGrids()
	{
		int num = MyItemData?.PanelPosList.Length ?? 0;
		UUIItem item = GetItem(13);
		UUIItem item2 = GetItem(12);
		if (item == null || item2 == null || num <= 0)
		{
			return;
		}
		item.SetUIActive(false);
		while (BlurGridPool.Count < num)
		{
			UUIItem val = LguiUtil.Instance.CopyItem(item, (USceneComponent?)(object)item2);
			if (val != null)
			{
				val.SetUIActive(false);
				BlurGridPool.Add(val);
				continue;
			}
			break;
		}
	}

	private void RefreshBlurGrids()
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		if (MyItemData == null)
		{
			return;
		}
		PanelPos[] panelPosList = MyItemData.PanelPosList;
		for (int i = 0; i < BlurGridPool.Count; i++)
		{
			bool flag = i < panelPosList.Length;
			BlurGridPool[i].SetUIActive(flag);
			if (flag)
			{
				PanelPos panelPos = panelPosList[i];
				BlurGridPool[i].SetUIRelativeLocation(new FVector((float)panelPos.ColIndex * OutGridSize, (float)(-panelPos.RowIndex) * OutGridSize, 0f));
			}
		}
	}

	public void RefreshWeaponQualityFx()
	{
		RefreshQualityFx(GetItem(21), GetItem(22), GetUiNiagara(26));
	}

	private void HideWeaponQualityFx()
	{
		UUIItem? item = GetItem(21);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(22);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		UUINiagara? uiNiagara = GetUiNiagara(26);
		if (uiNiagara != null)
		{
			((UUIItem)uiNiagara).SetUIActive(false);
		}
	}
}
