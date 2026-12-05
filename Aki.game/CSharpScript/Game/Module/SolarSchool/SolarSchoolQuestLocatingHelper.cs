using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public sealed class SolarSchoolQuestLocatingHelper
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass7_0
	{
		public CustomPromise<bool> completion;

		internal void _003CMoveToQuestAsync_003Eb__0()
		{
			completion.SetResult(true);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CMoveToQuestAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public SolarSchoolQuestLocatingHelper _003C_003E4__this;

		public UUIItem target;

		private _003C_003Ec__DisplayClass7_0 _003C_003E8__1;

		private UUIItem _003Ccontent_003E5__2;

		private float _003Cdestination_003E5__3;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_0168: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_0186: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolQuestLocatingHelper solarSchoolQuestLocatingHelper = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01bd;
				}
				_003C_003E8__1 = new _003C_003Ec__DisplayClass7_0();
				solarSchoolQuestLocatingHelper.CancelMove();
				((UUIScrollViewComponent)solarSchoolQuestLocatingHelper.Scroll).StopMovement();
				_003Ccontent_003E5__2 = ((UUIScrollViewComponent)solarSchoolQuestLocatingHelper.Scroll).GetContent().GetUIItem();
				_003Cdestination_003E5__3 = solarSchoolQuestLocatingHelper.GetTargetAnchorOffsetX(target);
				if (Math.Abs(_003Cdestination_003E5__3 - _003Ccontent_003E5__2.GetAnchorOffsetX()) < 0.5f)
				{
					_003Ccontent_003E5__2.SetAnchorOffsetX(_003Cdestination_003E5__3);
					result = true;
				}
				else
				{
					_003C_003E8__1.completion = new CustomPromise<bool>();
					solarSchoolQuestLocatingHelper.MoveCompletion = _003C_003E8__1.completion;
					FLTweenFloatSetterDynamic val2 = DelegateUtils.ToManualReleaseDelegate<FLTweenFloatSetterDynamic>((Delegate)new Action<float>(solarSchoolQuestLocatingHelper.UpdateMove));
					solarSchoolQuestLocatingHelper.MoveTweener = ULTweenBPLibrary.FloatTo((UObject)(object)GlobalData.World, val2, _003Ccontent_003E5__2.GetAnchorOffsetX(), _003Cdestination_003E5__3, 0.5f, 0f, (LTweenEase)5);
					if (solarSchoolQuestLocatingHelper.MoveTweener != null)
					{
						solarSchoolQuestLocatingHelper.MoveTweener.OnCompleteCallBack.Bind((Action)(() =>
						{
							_003C_003E8__1.completion.SetResult(true);
						}));
						val = _003C_003E8__1.completion.Promise.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CMoveToQuestAsync_003Ed__7>(ref val, ref this);
							return;
						}
						goto IL_01bd;
					}
					solarSchoolQuestLocatingHelper.CancelMove();
					Log.Instance.Error((ELogModule)352, (ELogAuthor)38, "[SolarSchool] 任务树定位 Tween 创建失败", new ReadOnlySpan<(string, object)>(("target", (object)((UnrealUObject)target).GetName())));
					result = false;
				}
				goto end_IL_000e;
				IL_01bd:
				bool result2 = val.GetResult();
				if (solarSchoolQuestLocatingHelper.MoveCompletion != _003C_003E8__1.completion)
				{
					result = false;
				}
				else
				{
					if (result2)
					{
						_003Ccontent_003E5__2.SetAnchorOffsetX(_003Cdestination_003E5__3);
					}
					solarSchoolQuestLocatingHelper.CancelMove();
					result = result2;
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003Ccontent_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003Ccontent_003E5__2 = null;
			_003C_003Et__builder.SetResult(result);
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

	private const float MoveDuration = 0.5f;

	private readonly UUIScrollViewWithScrollbarComponent Scroll;

	private ULTweener? MoveTweener;

	private CustomPromise<bool>? MoveCompletion;

	public SolarSchoolQuestLocatingHelper(UUIScrollViewWithScrollbarComponent scroll)
	{
		Scroll = scroll;
	}

	private float GetTargetAnchorOffsetX(UUIItem target)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		UUIItem uIItem = ((UUIScrollViewComponent)Scroll).GetContent().GetUIItem();
		UUIItem uIItem2 = Scroll.GetViewport().GetUIItem();
		FVector val = new FVector((0.5f - target.GetPivot().X) * target.GetWidth(), (0.5f - target.GetPivot().Y) * target.GetHeight(), 0f);
		FTransform val2 = ((USceneComponent)target).K2_GetComponentToWorld();
		FVector val3 = UKismetMathLibrary.TransformLocation(ref val2, val);
		val2 = ((USceneComponent)uIItem).K2_GetComponentToWorld();
		FVector val4 = UKismetMathLibrary.InverseTransformLocation(ref val2, val3);
		FTransform relativeTransform = ((USceneComponent)uIItem).GetRelativeTransform();
		float width = uIItem2.GetWidth();
		float num = uIItem.GetWidth() * relativeTransform.Scale3D.X;
		float num2 = relativeTransform.Translation.X - uIItem.GetAnchorOffsetX();
		float num3 = (0f - uIItem2.GetPivot().X) * width;
		float num4 = num3 + uIItem.GetPivot().X * num - num2;
		return Math.Clamp(min: num4 - Math.Max(num - width, 0f), value: num3 + width * 0.5f - val4.X * relativeTransform.Scale3D.X - num2, max: num4);
	}

	public void SnapToQuest(UUIItem target)
	{
		CancelMove();
		((UUIScrollViewComponent)Scroll).StopMovement();
		((UUIScrollViewComponent)Scroll).GetContent().GetUIItem().SetAnchorOffsetX(GetTargetAnchorOffsetX(target));
	}

	[AsyncStateMachine(typeof(_003CMoveToQuestAsync_003Ed__7))]
	public UniTask<bool> MoveToQuestAsync(UUIItem target)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CMoveToQuestAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.target = target;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CMoveToQuestAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void UpdateMove(float value)
	{
		((UUIScrollViewComponent)Scroll).GetContent().GetUIItem().SetAnchorOffsetX(value);
	}

	public void CancelMove()
	{
		if (MoveTweener != null)
		{
			((FScriptDelegate)MoveTweener.OnCompleteCallBack).Unbind();
			MoveTweener.Kill(false);
			MoveTweener = null;
		}
		DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<float>(UpdateMove));
		CustomPromise<bool>? moveCompletion = MoveCompletion;
		MoveCompletion = null;
		moveCompletion?.SetResult(false);
	}
}
