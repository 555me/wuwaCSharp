using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class FloatTipsItem : SliderItem
{
	private class EFloatTipsItemCom
	{
		public const int TxtTips = 0;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CAsyncLoadUiResource_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FloatTipsItem _003C_003E4__this;

		private void MoveNext()
		{
			FloatTipsItem floatTipsItem = _003C_003E4__this;
			try
			{
				floatTipsItem.Data = RoverlikeModel.Instance.ShiftFloatText();
				if (floatTipsItem.Data != null)
				{
					LguiUtil.Instance.SetLocalTextNew(floatTipsItem.GetText(0), floatTipsItem.Data.TextKey, floatTipsItem.Data.TextParam);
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

	private LevelSequencePlayer? LevelSequencePlayer;

	private IRoverlikeFloatTextData? Data;

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		LevelSequencePlayer.BindSequenceCloseEvent(FinishSequenceEvent);
	}

	protected override void OnBeforeDestroy()
	{
		if (LevelSequencePlayer != null)
		{
			LevelSequencePlayer.Clear();
			LevelSequencePlayer = null;
		}
	}

	private void FinishSequenceEvent(string sequenceName)
	{
		if (sequenceName == "Start")
		{
			FinishPlayStart();
		}
		else if (sequenceName == "Close")
		{
			FinishPlayEnd();
		}
	}

	protected override void PlayStart()
	{
		LevelSequencePlayer.PlayLevelSequenceByName("Start");
	}

	public override void PlayEnd()
	{
		LevelSequencePlayer.PlayLevelSequenceByName("Close");
	}

	protected override void OnActiveStatusChange(bool value)
	{
	}

	[AsyncStateMachine(typeof(_003CAsyncLoadUiResource_003Ed__10))]
	public override UniTask AsyncLoadUiResource()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CAsyncLoadUiResource_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAsyncLoadUiResource_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
