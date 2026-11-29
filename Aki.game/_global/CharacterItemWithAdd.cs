using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class CharacterItemWithAdd : GridProxyAbstract<CharacterData>
{
	private static class EComponentDefine
	{
		public const int CharacterItem = 0;

		public const int AddText = 1;

		public const int LineItem = 2;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CharacterItemWithAdd _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CharacterItemWithAdd characterItemWithAdd = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					characterItemWithAdd.SequencePlayer = new LevelSequencePlayer(characterItemWithAdd.RootItem);
					characterItemWithAdd.CharacterItem = new CharacterItem();
					UniTask val = characterItemWithAdd.CharacterItem.CreateThenShowByActorAsync(((UActorComponent)characterItemWithAdd.GetItem(0)).GetOwner());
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
				UUIText? text = characterItemWithAdd.GetText(1);
				if (text != null)
				{
					text.SetText("", true);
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

	protected CharacterItem? CharacterItem;

	protected CharacterData Data;

	protected LevelSequencePlayer SequencePlayer;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem))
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

	public void RefreshAddText()
	{
		if (Data.ValueInterval > 0)
		{
			UUIText? text = GetText(1);
			if (text != null)
			{
				text.SetText("+" + Data.ValueInterval, true);
			}
		}
		else
		{
			UUIText? text2 = GetText(1);
			if (text2 != null)
			{
				text2.SetText("", true);
			}
		}
	}

	public override void Refresh(CharacterData data, bool isSelected, int gridIndex)
	{
		Data = data;
		CharacterItem.Refresh(data, isSelected, gridIndex);
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(gridIndex != 0);
		}
	}

	public void RefreshProgress(float percent)
	{
		int value = Data.CurrentValue - Data.ValueInterval + (int)((float)Data.ValueInterval * percent);
		CharacterItem.RefreshProgress(value, Data.MaxValue);
	}

	public void RefreshCurrentValue(float percent)
	{
		int value = Data.CurrentValue - Data.ValueInterval + (int)((float)Data.ValueInterval * percent);
		CharacterItem.RefreshCurrentValue(value);
	}

	public void RefreshProgressAdd(float percent)
	{
		int value = Data.CurrentValue - Data.ValueInterval + (int)((float)Data.ValueInterval * percent);
		CharacterItem.RefreshProgressAdd(value, Data.MaxValue);
	}

	public void PlayStartAction()
	{
		CharacterItem.SetLightProgressWidth();
		SequencePlayer.PlayLevelSequenceByName("Action01");
	}

	public void PlayAddAction()
	{
		SequencePlayer.PlayLevelSequenceByName("Action02");
	}

	public void SetLightProgressWidth()
	{
		CharacterItem.SetLightProgressWidth();
	}

	public void PlayEndAction()
	{
		SequencePlayer.PlayLevelSequenceByName("Action03");
	}
}
