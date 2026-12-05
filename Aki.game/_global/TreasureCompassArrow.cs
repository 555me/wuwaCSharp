using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class TreasureCompassArrow : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayCloseAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TreasureCompassArrow _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TreasureCompassArrow treasureCompassArrow = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008e;
				}
				if (treasureCompassArrow.LevelSequencePlayer != null)
				{
					UniTask val2 = treasureCompassArrow.LevelSequencePlayer.PlaySequenceAsync("Close", new CustomPromise<bool>());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayCloseAsync_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_008e;
				}
				goto end_IL_000e;
				IL_008e:
				val.GetResult();
				if (!treasureCompassArrow.IsVisible)
				{
					UUIItem? rootItem = treasureCompassArrow.RootItem;
					if (rootItem != null)
					{
						rootItem.SetUIActive(false);
					}
				}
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

	private UUIItem? ArrowItem;

	private UUIItem? HighLightArrowItem;

	private readonly Vector ScaleVec = Vector.Create();

	private bool IsHighLight;

	private bool IsVisible = true;

	private LevelSequencePlayer? LevelSequencePlayer;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		base.OnStart();
		IsVisible = false;
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetUIActive(false);
		}
		ArrowItem = GetItem(0);
		UUIItem? arrowItem = ArrowItem;
		if (arrowItem != null)
		{
			arrowItem.SetUIActive(true);
		}
		HighLightArrowItem = GetItem(1);
		UUIItem? highLightArrowItem = HighLightArrowItem;
		if (highLightArrowItem != null)
		{
			highLightArrowItem.SetUIActive(false);
		}
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
	}

	public void Clean()
	{
		LevelSequencePlayer?.Clear();
		LevelSequencePlayer = null;
	}

	public void SetVisible(bool isVisible)
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		if (isVisible == IsVisible)
		{
			return;
		}
		IsVisible = isVisible;
		if (isVisible)
		{
			UUIItem? rootItem = RootItem;
			if (rootItem != null)
			{
				rootItem.SetUIActive(true);
			}
			LevelSequencePlayer?.StopCurrentSequence();
			LevelSequencePlayer?.PlaySequencePurely("Start");
		}
		else
		{
			LevelSequencePlayer?.StopCurrentSequence();
			UniTaskExtensions.Forget(PlayCloseAsync());
		}
	}

	[AsyncStateMachine(typeof(_003CPlayCloseAsync_003Ed__10))]
	private UniTask PlayCloseAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayCloseAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayCloseAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetRotation(FRotator rotator)
	{
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetUIRelativeRotation(ref rotator);
		}
	}

	public void SetArrowScale(double scale)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		ScaleVec.X = scale;
		ScaleVec.Y = scale;
		UUIItem? arrowItem = ArrowItem;
		if (arrowItem != null)
		{
			arrowItem.SetUIItemScale(ScaleVec.ToUeVectorOld());
		}
	}

	public void SetHighLight(bool isHighLight)
	{
		if (isHighLight != IsHighLight)
		{
			IsHighLight = isHighLight;
			UUIItem? arrowItem = ArrowItem;
			if (arrowItem != null)
			{
				arrowItem.SetUIActive(!isHighLight);
			}
			UUIItem? highLightArrowItem = HighLightArrowItem;
			if (highLightArrowItem != null)
			{
				highLightArrowItem.SetUIActive(isHighLight);
			}
			LevelSequencePlayer?.StopCurrentSequence();
			LevelSequencePlayer?.PlaySequencePurely("Start");
		}
	}
}
