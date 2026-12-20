using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Menu.DropDownLogic;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Menu.Views;

public class MenuScrollSettingDropDown : MenuScrollSettingBaseItem
{
	private class ECompDefine
	{
		public const int Title = 0;

		public const int DropDown = 1;

		public const int DetailItem = 2;

		public const int DetailText = 3;

		public const int DetailSprite = 4;

		public const int DetailToggleTransition = 5;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CClearAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MenuScrollSettingDropDown _003C_003E4__this;

		private Awaiter<bool[]> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MenuScrollSettingDropDown menuScrollSettingDropDown = _003C_003E4__this;
			try
			{
				Awaiter<bool[]> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c5;
				}
				if (menuScrollSettingDropDown.DropDown != null)
				{
					List<UniTask<bool>> list = new List<UniTask<bool>>();
					List<DropDownItemBase<TableTextArgNew>>.Enumerator enumerator = menuScrollSettingDropDown.DropDown.GetDropDownItemList().GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							DropDownItemBase<TableTextArgNew> current = enumerator.Current;
							list.Add(current.DestroyAsync());
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					val = UniTask.WhenAll<bool>((IEnumerable<UniTask<bool>>)list).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool[]>, _003CClearAsync_003Ed__11>(ref val, ref this);
						return;
					}
					goto IL_00c5;
				}
				goto end_IL_000e;
				IL_00c5:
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
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MenuScrollSettingDropDown _003C_003E4__this;

		private Action<int, object> _003ConSelectChange_003E5__2;

		private Func<int, int, bool> _003ConCanChange_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MenuScrollSettingDropDown CS_0024_003C_003E8__locals9 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003ConSelectChange_003E5__2 = (int index, object data) =>
					{
						CS_0024_003C_003E8__locals9.Logic.TriggerSelectChange(data, CS_0024_003C_003E8__locals9.Data);
					};
					_003ConCanChange_003E5__3 = (int curIndex, int newIndex) => CS_0024_003C_003E8__locals9.Logic.CanSelectChange(curIndex, newIndex, CS_0024_003C_003E8__locals9.Data);
					Func<UUIItem, object, OneTextDropDownItem> createDropDownItem = (UUIItem uiItem, object _) => new OneTextDropDownItem(uiItem);
					Func<UUIItem, OneTextTitleItem> createTitleItem = (UUIItem uiItem) => new OneTextTitleItem(uiItem);
					CS_0024_003C_003E8__locals9.DropDown = new CommonDropDown<TableTextArgNew, object>(CS_0024_003C_003E8__locals9.GetItem(1), createDropDownItem, createTitleItem);
					UniTask val = CS_0024_003C_003E8__locals9.DropDown.Init();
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
				CS_0024_003C_003E8__locals9.DropDown.SetOnSelectCall(_003ConSelectChange_003E5__2);
				CS_0024_003C_003E8__locals9.DropDown.SetOnCanChangeCall(_003ConCanChange_003E5__3);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003ConSelectChange_003E5__2 = null;
				_003ConCanChange_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003ConSelectChange_003E5__2 = null;
			_003ConCanChange_003E5__3 = null;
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
	private struct _003CRefreshDetailSprite_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MenuScrollSettingDropDown _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MenuScrollSettingDropDown menuScrollSettingDropDown = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0092;
				}
				if (menuScrollSettingDropDown.Data != null)
				{
					(string, string) detailSpritePath = menuScrollSettingDropDown.Data.GetDetailSpritePath();
					string item = detailSpritePath.Item1;
					string item2 = detailSpritePath.Item2;
					UniTask val2 = menuScrollSettingDropDown.SetToggleSprite(item, item2, 5, 4);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshDetailSprite_003Ed__16>(ref val, ref this);
						return;
					}
					goto IL_0092;
				}
				goto end_IL_000e;
				IL_0092:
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

	private CommonDropDown<TableTextArgNew, object>? DropDown;

	private DropDownLogicBase? Logic;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText)),
			(4, typeof(UUISprite)),
			(5, typeof(UUIExtendToggleSpriteTransition))
		};
	}

	private TableTextArgNew GetDropDownTextId(object data)
	{
		return Logic.GetDataTextId(data, Data);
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
	}

	protected override void OnBeforeDestroy()
	{
		DropDown.Destroy();
	}

	private void RefreshTitle()
	{
		GetText(0).ShowTextNew(Data.FunctionName ?? "");
	}

	private void RefreshDropDown()
	{
		Logic = DropDownLogicCreator.GetDropDownLogic(Data.FunctionId);
		if (Logic != null)
		{
			IReadOnlyList<object> dropDownDataList = Logic.GetDropDownDataList();
			int defaultIndex = Logic.GetDefaultIndex(Data);
			DropDown.InitScroll(dropDownDataList, GetDropDownTextId, defaultIndex);
		}
	}

	public override void Update(MenuData data, bool bGameSettingsUpdate)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		RefreshTitle();
		RefreshDropDown();
		RefreshDetailText();
		RefreshDetailSpriteVisible();
		UniTaskExtensions.Forget(RefreshDetailSprite());
	}

	[AsyncStateMachine(typeof(_003CClearAsync_003Ed__11))]
	public override UniTask ClearAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CClearAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CClearAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void SetInteractionActive(bool val)
	{
	}

	protected override void OnSetDetailVisible(bool bVisible)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(bVisible);
		}
		if (Data != null && Data.CanClickWhenDisable && !Data.GetEnable())
		{
			FColor color = (bVisible ? FColor.FromHex("FFF7B6FF") : FColor.FromHex("FFFFFFFF"));
			((UUIItem)GetSprite(4)).SetColor(color);
			GetUiExtendToggleSpriteTransition(5).TransitionState.UnDetermineUnHoverState.Color = color;
			GetUiExtendToggleSpriteTransition(5).TransitionState.UnDetermineHoverState.Color = color;
			GetUiExtendToggleSpriteTransition(5).TransitionState.UnDeterminePressedState.Color = color;
		}
	}

	private void RefreshDetailText()
	{
		if (Data != null && Data.HasDetailText())
		{
			UUIText text = GetText(3);
			string detailTextId = Data.GetDetailTextId();
			LguiUtil.Instance.SetLocalTextNew(text, detailTextId);
		}
	}

	private void RefreshDetailSpriteVisible()
	{
		if (Data != null)
		{
			UUISprite? sprite = GetSprite(4);
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(Data.ShowHelpBtn());
			}
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshDetailSprite_003Ed__16))]
	public UniTask RefreshDetailSprite()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshDetailSprite_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshDetailSprite_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
