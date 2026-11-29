using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Morale;

public class MoraleBuffInfoPanel : UiPanelBase
{
	private class EChildType
	{
		public const int ItemDesc = 0;

		public const int TextureBg = 1;

		public const int TextName = 2;

		public const int TextDesc = 3;

		public const int TextureIcon = 4;

		public const int NiagaraLock = 5;

		public const int ItemLock = 6;

		public const int NiagaraActive = 7;

		public const int NiagaraTempActive = 8;

		public const int ItemTempActive = 9;

		public const int ItemActiveStateTag = 10;

		public const int SpriteActiveStateBg = 11;

		public const int TextActiveState = 12;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MoraleBuffInfoPanel _003C_003E4__this;

		public UUIItem item;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MoraleBuffInfoPanel moraleBuffInfoPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = moraleBuffInfoPanel.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__2>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MoraleBuffInfoPanel _003C_003E4__this;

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
			MoraleBuffInfoPanel moraleBuffInfoPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = ((UiPanelBase)moraleBuffInfoPanel).OnBeforeStartAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__4>(ref val2, ref this);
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
				UUIItem? item = moraleBuffInfoPanel.GetItem(0);
				if (item != null)
				{
					item.SetUIActive(false);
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

	public MoraleBuffData BuffData;

	[AsyncStateMachine(typeof(_003CInit_003Ed__2))]
	public UniTask Init(UUIItem item)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__2 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.item = item;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__2>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText)),
			(4, typeof(UUITexture)),
			(5, typeof(UUINiagara)),
			(6, typeof(UUIItem)),
			(7, typeof(UUINiagara)),
			(8, typeof(UUINiagara)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem)),
			(11, typeof(UUISprite)),
			(12, typeof(UUIText))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__4))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void UpdateData(MoraleBuffData data)
	{
		BuffData = data;
		UpdateState();
		UUIText? text = GetText(2);
		if (text != null)
		{
			text.ShowTextNew(data.Config.BuffName);
		}
		UUIText? text2 = GetText(3);
		if (text2 != null)
		{
			text2.ShowTextNew(data.Config.BuffDescDetail);
		}
	}

	public void UpdateState()
	{
		switch (BuffData.GetActiveState())
		{
		case EMoraleBuffState.Active:
			SetStateActive();
			break;
		case EMoraleBuffState.TempActive:
			SetStateTempActive();
			break;
		case EMoraleBuffState.NotActive:
			SetStateNotActive();
			break;
		}
	}

	public void SetStateActive()
	{
		SetActiveStateText("Morale_title_11");
		SetActiveStateBg("SP_FrameActivated");
		SetIcon(BuffData.Config.IconPathActive);
		SetIconChangeColor(useChangeColor: true);
		SetBg("T_MoraleBuffBgActivate");
		SetStateNiagaraShow(7);
		SetStateItemShow();
	}

	public void SetStateTempActive()
	{
		SetActiveStateText("Morale_title_10");
		SetActiveStateBg("SP_FrameActivated");
		SetIcon(BuffData.Config.IconPathActive);
		SetIconChangeColor(useChangeColor: true);
		SetBg("T_MoraleBuffBgActivateTemp");
		SetStateNiagaraShow(8);
		SetStateItemShow(9);
	}

	public void SetStateNotActive()
	{
		SetActiveStateText("Morale_title_12", useChangeColor: true);
		SetActiveStateBg("SP_FrameUnactivated");
		SetIcon(BuffData.Config.IconPathNormal);
		SetIconChangeColor(useChangeColor: false);
		SetBg("T_MoraleBuffBgUnactivated");
		SetStateNiagaraShow(5);
		SetStateItemShow(6);
	}

	private void SetActiveStateText(string key, bool useChangeColor = false)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		UUIText text = GetText(12);
		if (text != null)
		{
			text.ShowTextNew(key);
		}
		if (text != null)
		{
			bool flag = useChangeColor;
			Nullable val = ((UUIItem)text).changeColor;
			((UUIItem)text).SetChangeColor(flag, ref val);
		}
	}

	private void SetActiveStateBg(string resId)
	{
		UUISprite sprite = GetSprite(11);
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resId);
		SetSpriteByPath(resourcePath, sprite, setSize: false);
	}

	private void SetIcon(string path)
	{
		UUITexture texture = GetTexture(4);
		SetTextureByPath(path, texture);
	}

	private void SetIconChangeColor(bool useChangeColor)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		UUITexture texture = GetTexture(4);
		bool flag = useChangeColor;
		Nullable val = ((UUIItem)texture).changeColor;
		((UUIItem)texture).SetChangeColor(flag, ref val);
	}

	private void SetBg(string resId)
	{
		UUITexture texture = GetTexture(1);
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resId);
		SetTextureByPath(resourcePath, texture);
	}

	private void SetStateNiagaraShow(int index)
	{
		int[] array = new int[3] { 7, 8, 5 };
		foreach (int num in array)
		{
			UUINiagara? uiNiagara = GetUiNiagara(num);
			if (uiNiagara != null)
			{
				((UUIItem)uiNiagara).SetUIActive(index == num);
			}
		}
	}

	private void SetStateItemShow(int? index = null)
	{
		int[] array = new int[2] { 9, 6 };
		foreach (int num in array)
		{
			UUIItem? item = GetItem(num);
			if (item != null)
			{
				item.SetUIActive(index == num);
			}
		}
	}
}
