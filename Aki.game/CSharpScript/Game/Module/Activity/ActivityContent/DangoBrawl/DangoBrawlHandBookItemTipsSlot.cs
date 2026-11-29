using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlHandBookItemTipsSlot : UiPanelBase
{
	private enum EItemComponents
	{
		TogItem,
		ContentBlurGrid,
		TemplateBlurGrid,
		TexIcon,
		PnlRaycast,
		ContentStar,
		StarItem,
		PnlLine,
		PnlCombineLine,
		PnlFrame
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CEnsureStarPanelsAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int need;

		public DangoBrawlHandBookItemTipsSlot _003C_003E4__this;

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
			DangoBrawlHandBookItemTipsSlot dangoBrawlHandBookItemTipsSlot = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0109;
				}
				int num2 = need - dangoBrawlHandBookItemTipsSlot.StarPanels.Count;
				if (num2 > 0)
				{
					UUIItem item = dangoBrawlHandBookItemTipsSlot.GetItem(6);
					UUIItem item2 = dangoBrawlHandBookItemTipsSlot.GetItem(5);
					item.SetUIActive(false);
					List<UniTask> list = new List<UniTask>(num2);
					for (int i = 0; i < num2; i++)
					{
						UUIItem val2 = LguiUtil.Instance.CopyItem(item, (USceneComponent?)(object)item2);
						if (val2 != null)
						{
							val2.SetUIActive(false);
							DangoBrawlGeneralStar dangoBrawlGeneralStar = new DangoBrawlGeneralStar();
							dangoBrawlHandBookItemTipsSlot.StarPanels.Add(dangoBrawlGeneralStar);
							list.Add(dangoBrawlGeneralStar.CreateThenShowByActorAsync(((UActorComponent)val2).GetOwner()));
						}
					}
					if (list.Count > 0)
					{
						UniTask val3 = UniTask.WhenAll((IEnumerable<UniTask>)list);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CEnsureStarPanelsAsync_003Ed__10>(ref val, ref this);
							return;
						}
						goto IL_0109;
					}
				}
				goto end_IL_000e;
				IL_0109:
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
	private struct _003CRefreshAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlHandBookItemTipsSlot _003C_003E4__this;

		public int itemId;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlHandBookItemTipsSlot dangoBrawlHandBookItemTipsSlot = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					dangoBrawlHandBookItemTipsSlot.ItemId = itemId;
					PanelPos[] posList = DangoBrawlUtil.RotatePanelPosList(itemId, EDangoBrawlRotate.Direction0);
					PanelPos[] starPosList = DangoBrawlUtil.RotateStarPanelPosList(itemId, EDangoBrawlRotate.Direction0);
					dangoBrawlHandBookItemTipsSlot.RefreshBlurGrids(posList);
					dangoBrawlHandBookItemTipsSlot.RefreshSize(posList);
					dangoBrawlHandBookItemTipsSlot.ApplyIconScale();
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						dangoBrawlHandBookItemTipsSlot.RefreshIconAsync(),
						dangoBrawlHandBookItemTipsSlot.RefreshStarsAsync(starPosList)
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAsync_003Ed__6>(ref val2, ref this);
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
				UUIExtendToggle? extendToggle = dangoBrawlHandBookItemTipsSlot.GetExtendToggle(0);
				if (extendToggle != null)
				{
					extendToggle.SetToggleState((EToggleState)2, false, false, false);
				}
				UUIItem? item = dangoBrawlHandBookItemTipsSlot.GetItem(5);
				if (item != null)
				{
					item.SetUIActive(true);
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
	private struct _003CRefreshIconAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlHandBookItemTipsSlot _003C_003E4__this;

		private UUITexture _003CtexIcon_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlHandBookItemTipsSlot dangoBrawlHandBookItemTipsSlot = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d6;
				}
				_003CtexIcon_003E5__2 = dangoBrawlHandBookItemTipsSlot.GetTexture(3);
				if (_003CtexIcon_003E5__2 != null)
				{
					((UUIItem)_003CtexIcon_003E5__2).SetUIActive(false);
					Nullable dangoBrawlItemById = DangoBrawlConfig.Instance.GetDangoBrawlItemById(dangoBrawlHandBookItemTipsSlot.ItemId);
					if (dangoBrawlItemById.HasValue)
					{
						DangoBrawlItem value = dangoBrawlItemById.Value;
						string icon = value.Icon;
						if (!string.IsNullOrEmpty(icon))
						{
							UniTask val2 = dangoBrawlHandBookItemTipsSlot.SetTextureAsync(icon, _003CtexIcon_003E5__2);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshIconAsync_003Ed__12>(ref val, ref this);
								return;
							}
							goto IL_00d6;
						}
					}
				}
				goto end_IL_000e;
				IL_00d6:
				val.GetResult();
				((UUITextureBase)_003CtexIcon_003E5__2).SetSizeFromTexture();
				((UUIItem)_003CtexIcon_003E5__2).SetUIActive(true);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CtexIcon_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CtexIcon_003E5__2 = null;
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
	private struct _003CRefreshStarsAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlHandBookItemTipsSlot _003C_003E4__this;

		public PanelPos[] starPosList;

		private int _003CloadId_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlHandBookItemTipsSlot dangoBrawlHandBookItemTipsSlot = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CloadId_003E5__2 = dangoBrawlHandBookItemTipsSlot.ItemId;
					UniTask val = dangoBrawlHandBookItemTipsSlot.EnsureStarPanelsAsync(starPosList.Length);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshStarsAsync_003Ed__9>(ref val2, ref this);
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
				if (_003CloadId_003E5__2 == dangoBrawlHandBookItemTipsSlot.ItemId)
				{
					dangoBrawlHandBookItemTipsSlot.ApplyStarLayout(starPosList);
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

	private int ItemId = -1;

	private readonly List<UUIItem> BlurGridPool = new List<UUIItem>();

	private readonly List<DangoBrawlGeneralStar> StarPanels = new List<DangoBrawlGeneralStar>();

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(6);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		UUIItem? item3 = GetItem(5);
		if (item3 != null)
		{
			item3.SetUIActive(false);
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshAsync_003Ed__6))]
	public UniTask RefreshAsync(int itemId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.itemId = itemId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private float GetGridSize()
	{
		return GetItem(2).GetHeight();
	}

	private void RefreshBlurGrids(PanelPos[] posList)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		UUIItem item = GetItem(2);
		UUIItem item2 = GetItem(1);
		float gridSize = GetGridSize();
		item.SetUIActive(false);
		item2.SetUIActive(true);
		for (int i = 0; i < posList.Length; i++)
		{
			PanelPos panelPos = posList[i];
			FVector uIRelativeLocation = new FVector((float)panelPos.ColIndex * gridSize, (float)(-panelPos.RowIndex) * gridSize, 0f);
			UUIItem val = ((i < BlurGridPool.Count) ? BlurGridPool[i] : null);
			if (val == null)
			{
				val = LguiUtil.Instance.CopyItem(item, (USceneComponent?)(object)item2);
				BlurGridPool.Add(val);
			}
			val.SetUIActive(true);
			val.SetUIRelativeLocation(uIRelativeLocation);
		}
		for (int j = posList.Length; j < BlurGridPool.Count; j++)
		{
			BlurGridPool[j].SetUIActive(false);
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshStarsAsync_003Ed__9))]
	private UniTask RefreshStarsAsync(PanelPos[] starPosList)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshStarsAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.starPosList = starPosList;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshStarsAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CEnsureStarPanelsAsync_003Ed__10))]
	private UniTask EnsureStarPanelsAsync(int need)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CEnsureStarPanelsAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.need = need;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CEnsureStarPanelsAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ApplyStarLayout(PanelPos[] starPosList)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		float gridSize = GetGridSize();
		for (int i = 0; i < StarPanels.Count; i++)
		{
			DangoBrawlGeneralStar dangoBrawlGeneralStar = StarPanels[i];
			if (i >= starPosList.Length)
			{
				UUIItem? rootItem = dangoBrawlGeneralStar.GetRootItem();
				if (rootItem != null)
				{
					rootItem.SetUIActive(false);
				}
				dangoBrawlGeneralStar.SetStarVisible(val: false);
				continue;
			}
			PanelPos panelPos = starPosList[i];
			UUIItem? rootItem2 = dangoBrawlGeneralStar.GetRootItem();
			if (rootItem2 != null)
			{
				rootItem2.SetUIActive(true);
			}
			dangoBrawlGeneralStar.SetUiRelativeLocation(new FVector2D((float)panelPos.ColIndex * gridSize, (float)(-panelPos.RowIndex) * gridSize));
			dangoBrawlGeneralStar.SetStarVisible(val: false);
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshIconAsync_003Ed__12))]
	private UniTask RefreshIconAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshIconAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshIconAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ApplyIconScale()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		Nullable dangoBrawlItemById = DangoBrawlConfig.Instance.GetDangoBrawlItemById(ItemId);
		float num;
		if (!dangoBrawlItemById.HasValue)
		{
			num = 1f;
		}
		else
		{
			DangoBrawlItem valueOrDefault = dangoBrawlItemById.GetValueOrDefault();
			num = valueOrDefault.IconHandBookScale2;
		}
		float num2 = num;
		UUITexture? texture = GetTexture(3);
		if (texture != null)
		{
			((USceneComponent)texture).SetRelativeScale3D(new FVector(num2, num2, num2));
		}
	}

	private void RefreshSize(PanelPos[] posList)
	{
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < posList.Length; i++)
		{
			PanelPos panelPos = posList[i];
			if (panelPos.ColIndex > num)
			{
				num = panelPos.ColIndex;
			}
			if (panelPos.RowIndex > num2)
			{
				num2 = panelPos.RowIndex;
			}
		}
		float gridSize = GetGridSize();
		UUIItem? rootItem = GetRootItem();
		if (rootItem != null)
		{
			rootItem.SetWidth((float)(num + 1) * gridSize);
		}
		if (rootItem != null)
		{
			rootItem.SetHeight((float)(num2 + 1) * gridSize);
		}
	}
}
