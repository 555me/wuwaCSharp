using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.Plot.Avg;
using CSharpScript.Game.Module.Plot.PlotView.PlotComponent;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Plot;

public class PinballAvgCharacter : IPlotAvgCharacterMove
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayMovePerformAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballAvgCharacter _003C_003E4__this;

		public UUIItem targetPositionItem;

		public IEaseData easeData;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballAvgCharacter pinballAvgCharacter = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e1;
				}
				if (pinballAvgCharacter.Item != null)
				{
					PlotAvgMoveComponentPlayContext context = new PlotAvgMoveComponentPlayContext
					{
						AvgCharacter = pinballAvgCharacter.Item,
						StartPosition = pinballAvgCharacter.Item.GetOriginalItem().GetAnchorOffsetX(),
						EndPosition = targetPositionItem.GetAnchorOffsetX(),
						Ease = LguiUtil.Instance.CoverEaseTypeToTweenEase(easeData.Type),
						Duration = easeData.Duration
					};
					val = pinballAvgCharacter.MoveComponent.PlayCharacterMoveAsync(context).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPlayMovePerformAsync_003Ed__6>(ref val, ref this);
						return;
					}
					goto IL_00e1;
				}
				goto end_IL_000e;
				IL_00e1:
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

	private PinballPlotSpineItem? Item;

	private bool IsSpeaking;

	public PlotAvgCharacterMoveComponent MoveComponent;

	public PinballAvgCharacter()
	{
		MoveComponent = new PlotAvgCharacterMoveComponent();
	}

	public void Init(PinballPlotSpineItem item)
	{
		Item = item;
	}

	public void PlayEnterPerform(EPlotAvgCharacterSpineDirection direction, UUIItem postionItem, EAvgRoleAnimationType animationType, bool isLoop)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		if (Item != null)
		{
			Item.SetUiActive(visibility: true);
			Item.SetAnchorOffsetX(postionItem.GetAnchorOffsetX());
			Item.SetAnchorOffsetY(postionItem.GetAnchorOffsetY());
			PlayAnimation(direction, animationType, isLoop);
		}
	}

	[AsyncStateMachine(typeof(_003CPlayMovePerformAsync_003Ed__6))]
	public UniTask PlayMovePerformAsync(UUIItem targetPositionItem, IEaseData easeData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayMovePerformAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.targetPositionItem = targetPositionItem;
		obj.easeData = easeData;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayMovePerformAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void PlayExitPerform()
	{
		if (Item != null)
		{
			Item.SetUiActive(visibility: false);
		}
	}

	public void PlayAnimation(EPlotAvgCharacterSpineDirection direction, EAvgRoleAnimationType animationType, bool isLoop)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		if (Item != null)
		{
			string spineAnimation = PinballAvgUtils.GetSpineAnimation(direction, animationType);
			Item.PlayAnimation(spineAnimation, isLoop);
			string spineAnimationAkEvent = PinballAvgUtils.GetSpineAnimationAkEvent(spineAnimation);
			if (spineAnimationAkEvent != null && spineAnimationAkEvent != "")
			{
				AudioSystem.Instance.PostEvent(spineAnimationAkEvent);
			}
		}
	}

	public void SetPosition(float position)
	{
		if (Item != null)
		{
			Item.SetPosition(position);
		}
	}

	public float GetPosition()
	{
		if (Item == null)
		{
			return 0f;
		}
		return Item.GetPosition();
	}

	public void UpdateSpeakStatus(bool isSpeaking)
	{
		IsSpeaking = isSpeaking;
		Item?.UpdateSpeakStatus(isSpeaking);
	}

	public void Destroy()
	{
		MoveComponent.Clear();
	}

	public bool GetIsSpeaking()
	{
		return IsSpeaking;
	}
}
