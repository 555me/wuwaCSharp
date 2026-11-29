using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MowingRisk;

public class MowingBuffNewBuffTipsView : UiTickViewBase, INewItemTipsViewLike
{
	private class ENewItemTipsViewLikeComponent
	{
		public const int MainTypeIconTexture = 0;

		public const int ItemNameText = 1;

		public const int ItemIconTexture = 2;

		public const int ItemDescribeText = 3;

		public const int QualityTexture = 4;

		public const int QualityNiagara = 5;

		public const int FlowTexture = 7;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CHandleOnAfterShowAsync_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MowingBuffNewBuffTipsView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MowingBuffNewBuffTipsView mowingBuffNewBuffTipsView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					val = mowingBuffNewBuffTipsView.UiSequencePlayer.LitePlayAsync(mowingBuffNewBuffTipsView.PassData.IsGolden ? "Golden" : "Start01").GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CHandleOnAfterShowAsync_003Ed__16>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				mowingBuffNewBuffTipsView.CloseMe();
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
	private struct _003COnBeforeStartAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MowingBuffNewBuffTipsView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MowingBuffNewBuffTipsView mowingBuffNewBuffTipsView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					mowingBuffNewBuffTipsView.UiSequencePlayer = new UiSequencePlayer(mowingBuffNewBuffTipsView.RootItem);
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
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

	private UiSequencePlayer UiSequencePlayer;

	private IMowingRiskNewBasicBuffTipsData PassData;

	private Nullable Color;

	public MowingBuffNewBuffTipsView(UiViewInfo info)
		: base(info)
	{
	}

	public void RefreshMainTypeIconTexture()
	{
		UUITexture? texture = GetTexture(0);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(false);
		}
	}

	public void RefreshItemNameText()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (Color.HasValue)
		{
			UUIText? text = GetText(1);
			if (text != null)
			{
				((UUIItem)text).SetColor(Color.Value);
			}
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(1), PassData.NameTextId);
	}

	public void RefreshItemIconTexture()
	{
		SetTextureByPath(PassData.IconPath, GetTexture(2));
	}

	public void RefreshItemDescribeText()
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(3), PassData.DescriptionTextId, PassData.DescriptionArgs);
	}

	public void RefreshQualityTexture()
	{
		SetTextureByPath(PassData.QualityTexPath, GetTexture(4));
		SetTextureByPath(PassData.QualityFlowPath, GetTexture(7));
	}

	public void RefreshQualityNiagara()
	{
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(PassData.IsGolden ? "NS_Fx_LGUI_Item_Golden" : "NS_Fx_LGUI_Item_Other");
		ResourceSystem.Instance.LoadAsync<UNiagaraSystem>(resourcePath, (Action<UNiagaraSystem, string>)((UNiagaraSystem? niagaraSystem, string path) =>
		{
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			if (niagaraSystem != null && UiManager.Instance.IsViewOpen(EUiViewName.NewItemTipsView) && RootItem != null)
			{
				UUINiagara uiNiagara = GetUiNiagara(5);
				uiNiagara.SetNiagaraSystem(niagaraSystem);
				if (!PassData.IsGolden && Color.HasValue)
				{
					FKuroCurveLinearColor val = uiNiagara.ColorParameter.Get("Color");
					FColor value = Color.Value;
					val.Constant = FLinearColor.FromSRGBColor(ref value);
				}
			}
		}), 100, MemoryTag);
	}

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		num2++;
		span[num2] = (5, typeof(UUINiagara));
		num2++;
		span[num2] = (7, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		if (OpenParam == null)
		{
			CloseMe();
			return;
		}
		PassData = OpenParam as IMowingRiskNewBasicBuffTipsData;
		Color = FColor.FromHex(PassData.NameHexColor);
		RefreshMainTypeIconTexture();
		RefreshItemNameText();
		RefreshItemIconTexture();
		RefreshItemDescribeText();
		RefreshQualityTexture();
		RefreshQualityNiagara();
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__13))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAfterShow()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(HandleOnAfterShowAsync());
	}

	protected override void OnAfterDestroy()
	{
		EventSystem.Instance.Emit(EEventName.MowingRiskOnBuffTipsAfterDestroy);
	}

	[AsyncStateMachine(typeof(_003CHandleOnAfterShowAsync_003Ed__16))]
	private UniTask HandleOnAfterShowAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CHandleOnAfterShowAsync_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CHandleOnAfterShowAsync_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
