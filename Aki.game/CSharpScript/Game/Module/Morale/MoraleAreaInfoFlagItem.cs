using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Morale.Data;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Morale;

public class MoraleAreaInfoFlagItem : UiPanelBase
{
	private enum EChildType
	{
		ToggleSelf,
		TextureIcon,
		TxtTitle,
		ItemSelect,
		SpriteTitleBg,
		ItemBoxShow
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MoraleAreaInfoFlagItem _003C_003E4__this;

		public MoraleAreaFlagData flagData;

		public string path;

		public UUIItem parentItem;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MoraleAreaInfoFlagItem moraleAreaInfoFlagItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					moraleAreaInfoFlagItem.FlagData = flagData;
					UniTask val = moraleAreaInfoFlagItem.CreateThenShowByPathAsync(path, parentItem);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__4>(ref val2, ref this);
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
				UUIItem? rootItem = moraleAreaInfoFlagItem.RootItem;
				if (rootItem != null)
				{
					rootItem.SetPivot(new FVector2D(0.5f, 0f));
				}
				moraleAreaInfoFlagItem.Sequence = new LevelSequencePlayer(moraleAreaInfoFlagItem.RootItem);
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

	public MoraleAreaFlagData FlagData;

	public Action<MoraleAreaFlagData>? ClickCallback;

	public LevelSequencePlayer? Sequence;

	[AsyncStateMachine(typeof(_003CInit_003Ed__4))]
	public UniTask Init(string path, UUIItem parentItem, MoraleAreaFlagData flagData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.path = path;
		obj.parentItem = parentItem;
		obj.flagData = flagData;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnBtnSelf));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		UUIText? text = GetText(2);
		if (text != null)
		{
			text.ShowTextNew(FlagData.Config.Index);
		}
	}

	[Conditional("WITH_EDITOR")]
	private void EditorShowFlagInfo()
	{
	}

	private void OnBtnSelf(EToggleState toggleState)
	{
		ClickCallback?.Invoke(FlagData);
	}

	public void UpdateData()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		UpdateSelectState();
		bool uIActive = FlagData.HasBoxCanGet();
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
		bool isActive = FlagData.IsActive;
		MoraleFlagType value = FlagData.TypeConfig.Value;
		string[] array = value.IconPathNormal();
		value = FlagData.TypeConfig.Value;
		string[] array2 = value.IconPathActive();
		UUITexture texture = GetTexture(1);
		SetTextureByPath(isActive ? array2[0] : array[0], texture);
		UUISprite sprite = GetSprite(4);
		SetSpriteByPath(isActive ? array2[1] : array[1], sprite, setSize: false);
	}

	public void UpdatePosition(UUIItem item)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		FVector uIWorldPosition = item.GetUIWorldPosition();
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetUIWorldLocation(ref uIWorldPosition);
		}
	}

	public void UpdateSelectState()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(FlagData.IsSelect ? 1 : 0);
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce(val, false, false, false);
		}
	}

	public void PlayStartSequence()
	{
		Sequence?.PlaySequencePurely("Start");
		if (FlagData.IsSelect)
		{
			Sequence?.PlaySequencePurely("Select");
		}
	}
}
