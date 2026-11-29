using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.VisualNovel;

public sealed class VisualNovelSpineCharacter : VisualNovelCharacter
{
	private static class ESpineTrack
	{
		public const int Body = 0;

		public const int Mouth = 1;

		public const int Eye = 2;

		public const int Blink = 3;
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass67_0
	{
		public VisualNovelSpineCharacter _003C_003E4__this;

		public int visibilityVersion;

		internal void _003CShowAsync_003Eb__0(float progress)
		{
			if (_003C_003E4__this.VisibilityVersion == visibilityVersion)
			{
				_003C_003E4__this.SetFadeAlpha(progress);
			}
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass68_0
	{
		public VisualNovelSpineCharacter _003C_003E4__this;

		public int visibilityVersion;

		internal void _003CHideAsync_003Eb__0(float progress)
		{
			if (_003C_003E4__this.VisibilityVersion == visibilityVersion)
			{
				_003C_003E4__this.SetFadeAlpha(progress);
			}
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass69_0
	{
		public VisualNovelSpineCharacter _003C_003E4__this;

		public int transformVersion;

		public VisualNovelTransform startTransform;

		public VisualNovelTransform targetTransform;

		internal void _003CMoveAsync_003Eb__0(float progress)
		{
			if (_003C_003E4__this.TransformVersion == transformVersion)
			{
				_003C_003E4__this.ApplyLerp(startTransform, targetTransform, progress);
			}
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass85_0
	{
		public VisualNovelSpineCharacter _003C_003E4__this;

		public int colorVersion;

		public FColor start;

		public FColor target;

		internal void _003CPlayColorTransitionAsync_003Eb__0(float progress)
		{
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			if (_003C_003E4__this.ColorVersion == colorVersion)
			{
				byte b = (byte)MathUtils.Instance.Lerp((float)(int)start.R, (float)(int)target.R, progress);
				byte b2 = (byte)MathUtils.Instance.Lerp((float)(int)start.G, (float)(int)target.G, progress);
				byte b3 = (byte)MathUtils.Instance.Lerp((float)(int)start.B, (float)(int)target.B, progress);
				_003C_003E4__this.CurrentColor = new FColor(b, b2, b3, target.A);
				_003C_003E4__this.RefreshColor();
			}
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass88_0
	{
		public VisualNovelSpineCharacter _003C_003E4__this;

		public int effectVersion;

		internal void _003CPlayEffectYAsync_003Eb__0(float progress)
		{
			if (_003C_003E4__this.EffectVersion == effectVersion)
			{
				_003C_003E4__this.SetEffectOffset(0f, progress);
			}
		}

		internal void _003CPlayEffectYAsync_003Eb__1(float progress)
		{
			if (_003C_003E4__this.EffectVersion == effectVersion)
			{
				_003C_003E4__this.SetEffectOffset(0f, progress);
			}
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CFollowVoiceAsync_003Ed__62 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisualNovelAudioEvent voice;

		public VisualNovelSpineCharacter _003C_003E4__this;

		public int version;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisualNovelSpineCharacter visualNovelSpineCharacter = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_010c;
					}
					val2 = voice.Started;
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CFollowVoiceAsync_003Ed__62>(ref val, ref this);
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
				if (visualNovelSpineCharacter.VoiceVersion == version)
				{
					if (!voice.IsCompleted)
					{
						visualNovelSpineCharacter.IsTalking = true;
						visualNovelSpineCharacter.StartMouthAnimation();
						val2 = voice.Completion;
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CFollowVoiceAsync_003Ed__62>(ref val, ref this);
							return;
						}
						goto IL_010c;
					}
					visualNovelSpineCharacter.StopTalking();
				}
				goto end_IL_000e;
				IL_010c:
				val.GetResult();
				if (visualNovelSpineCharacter.VoiceVersion == version)
				{
					visualNovelSpineCharacter.StopTalking();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CHideAsync_003Ed__68 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisualNovelSpineCharacter _003C_003E4__this;

		public float fadeDuration;

		private _003C_003Ec__DisplayClass68_0 _003C_003E8__1;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisualNovelSpineCharacter visualNovelSpineCharacter = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_015e;
				}
				_003C_003E8__1 = new _003C_003Ec__DisplayClass68_0();
				_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
				if (visualNovelSpineCharacter.CharacterId.HasValue)
				{
					_003C_003E8__1.visibilityVersion = ++visualNovelSpineCharacter.VisibilityVersion;
					if (fadeDuration <= 0f || !visualNovelSpineCharacter.CharacterRootItem.IsUIActiveSelf())
					{
						visualNovelSpineCharacter.IsShown = false;
						visualNovelSpineCharacter.SetFadeAlpha(0f);
						visualNovelSpineCharacter.SetVisible(visible: false);
					}
					visualNovelSpineCharacter.StopTweens(TweenDomain.Visibility);
					if (visualNovelSpineCharacter.VisibilityVersion == _003C_003E8__1.visibilityVersion)
					{
						if (fadeDuration > 0f && visualNovelSpineCharacter.CharacterRootItem.IsUIActiveSelf())
						{
							float fadeAlpha = visualNovelSpineCharacter.FadeAlpha;
							UniTask val2 = visualNovelSpineCharacter.PlayTweenAsync(TweenDomain.Visibility, fadeAlpha, 0f, fadeDuration, (float progress) =>
							{
								if (_003C_003E8__1._003C_003E4__this.VisibilityVersion == _003C_003E8__1.visibilityVersion)
								{
									_003C_003E8__1._003C_003E4__this.SetFadeAlpha(progress);
								}
							}, (LTweenEase)12);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CHideAsync_003Ed__68>(ref val, ref this);
								return;
							}
							goto IL_015e;
						}
						goto IL_0165;
					}
				}
				goto end_IL_000e;
				IL_015e:
				val.GetResult();
				goto IL_0165;
				IL_0165:
				if (visualNovelSpineCharacter.VisibilityVersion == _003C_003E8__1.visibilityVersion)
				{
					visualNovelSpineCharacter.IsShown = false;
					visualNovelSpineCharacter.SetFadeAlpha(0f);
					visualNovelSpineCharacter.SetVisible(visible: false);
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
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
	private struct _003CMoveAsync_003Ed__69 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisualNovelSpineCharacter _003C_003E4__this;

		public VisualNovelCharacterMoveParameters parameters;

		private _003C_003Ec__DisplayClass69_0 _003C_003E8__1;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0195: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_016d: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisualNovelSpineCharacter visualNovelSpineCharacter = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01a4;
				}
				_003C_003E8__1 = new _003C_003Ec__DisplayClass69_0();
				_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
				VisualNovelCharacterState targetState = parameters.TargetState;
				if (visualNovelSpineCharacter.CharacterId == targetState.CharacterId)
				{
					_003C_003E8__1.transformVersion = ++visualNovelSpineCharacter.TransformVersion;
					_003C_003E8__1.startTransform = visualNovelSpineCharacter.GetTransform();
					_003C_003E8__1.targetTransform = targetState.Transform;
					visualNovelSpineCharacter.MoveTargetTransform = _003C_003E8__1.targetTransform;
					if (parameters.Duration <= 0f)
					{
						visualNovelSpineCharacter.SetTransform(visualNovelSpineCharacter.MoveTargetTransform);
					}
					visualNovelSpineCharacter.StopTweens(TweenDomain.Transform);
					if (visualNovelSpineCharacter.TransformVersion == _003C_003E8__1.transformVersion && !(parameters.Duration <= 0f))
					{
						UniTask val2 = visualNovelSpineCharacter.PlayTweenAsync(TweenDomain.Transform, 0f, 1f, parameters.Duration, (float progress) =>
						{
							if (_003C_003E8__1._003C_003E4__this.TransformVersion == _003C_003E8__1.transformVersion)
							{
								_003C_003E8__1._003C_003E4__this.ApplyLerp(_003C_003E8__1.startTransform, _003C_003E8__1.targetTransform, progress);
							}
						}, parameters.Ease, parameters.Curve);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CMoveAsync_003Ed__69>(ref val, ref this);
							return;
						}
						goto IL_01a4;
					}
				}
				goto end_IL_000e;
				IL_01a4:
				val.GetResult();
				if (visualNovelSpineCharacter.TransformVersion == _003C_003E8__1.transformVersion)
				{
					visualNovelSpineCharacter.SetTransform(_003C_003E8__1.targetTransform);
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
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
	private struct _003CPlayColorTransitionAsync_003Ed__85 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisualNovelSpineCharacter _003C_003E4__this;

		public int colorVersion;

		public FColor start;

		public FColor target;

		private _003C_003Ec__DisplayClass85_0 _003C_003E8__1;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisualNovelSpineCharacter visualNovelSpineCharacter = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003C_003E8__1 = new _003C_003Ec__DisplayClass85_0();
					_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
					_003C_003E8__1.colorVersion = colorVersion;
					_003C_003E8__1.start = start;
					_003C_003E8__1.target = target;
					UniTask val = visualNovelSpineCharacter.PlayTweenAsync(TweenDomain.Color, 0f, 1f, 0.2f, (float progress) =>
					{
						//IL_0097: Unknown result type (might be due to invalid IL or missing references)
						//IL_009c: Unknown result type (might be due to invalid IL or missing references)
						if (_003C_003E8__1._003C_003E4__this.ColorVersion == _003C_003E8__1.colorVersion)
						{
							byte b = (byte)MathUtils.Instance.Lerp((float)(int)_003C_003E8__1.start.R, (float)(int)_003C_003E8__1.target.R, progress);
							byte b2 = (byte)MathUtils.Instance.Lerp((float)(int)_003C_003E8__1.start.G, (float)(int)_003C_003E8__1.target.G, progress);
							byte b3 = (byte)MathUtils.Instance.Lerp((float)(int)_003C_003E8__1.start.B, (float)(int)_003C_003E8__1.target.B, progress);
							_003C_003E8__1._003C_003E4__this.CurrentColor = new FColor(b, b2, b3, _003C_003E8__1.target.A);
							_003C_003E8__1._003C_003E4__this.RefreshColor();
						}
					}, (LTweenEase)12);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayColorTransitionAsync_003Ed__85>(ref val2, ref this);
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
				if (visualNovelSpineCharacter.ColorVersion == _003C_003E8__1.colorVersion)
				{
					visualNovelSpineCharacter.CurrentColor = _003C_003E8__1.target;
					visualNovelSpineCharacter.RefreshColor();
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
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
	private struct _003CPlayEffectAsync_003Ed__70 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisualNovelSpineCharacter _003C_003E4__this;

		public EVisualNovelPortraitEffectType effect;

		public float distance;

		private int _003CeffectVersion_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01de: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Expected I4, but got Unknown
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_0196: Unknown result type (might be due to invalid IL or missing references)
			//IL_019b: Unknown result type (might be due to invalid IL or missing references)
			//IL_019f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisualNovelSpineCharacter visualNovelSpineCharacter = _003C_003E4__this;
			try
			{
				UniTask val3;
				Awaiter val;
				switch (num)
				{
				default:
					_003CeffectVersion_003E5__2 = ++visualNovelSpineCharacter.EffectVersion;
					visualNovelSpineCharacter.SetEffectOffset(0f, 0f);
					visualNovelSpineCharacter.StopTweens(TweenDomain.Effect, visualNovelSpineCharacter.FinishShake);
					if (visualNovelSpineCharacter.EffectVersion == _003CeffectVersion_003E5__2 && visualNovelSpineCharacter.CharacterRootItem.IsUIActiveSelf())
					{
						EVisualNovelPortraitEffectType val2 = effect;
						switch ((int)val2)
						{
						case 1:
							break;
						case 0:
							goto IL_0104;
						case 2:
							goto IL_017e;
						default:
							goto end_IL_000f;
						}
						val3 = visualNovelSpineCharacter.PlayShakeAsync();
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayEffectAsync_003Ed__70>(ref val, ref this);
							return;
						}
						goto IL_00f8;
					}
					goto end_IL_000e;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f8;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0175;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01ed;
					}
					IL_0104:
					val3 = visualNovelSpineCharacter.PlayEffectYAsync(0f, distance, 0f, _003CeffectVersion_003E5__2);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayEffectAsync_003Ed__70>(ref val, ref this);
						return;
					}
					goto IL_0175;
					IL_00f8:
					val.GetResult();
					break;
					IL_017e:
					val3 = visualNovelSpineCharacter.PlayEffectYAsync(0f, 0f - distance, 0f, _003CeffectVersion_003E5__2);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayEffectAsync_003Ed__70>(ref val, ref this);
						return;
					}
					goto IL_01ed;
					IL_0175:
					val.GetResult();
					break;
					IL_01ed:
					val.GetResult();
					break;
					end_IL_000f:
					break;
				}
				if (visualNovelSpineCharacter.EffectVersion == _003CeffectVersion_003E5__2)
				{
					visualNovelSpineCharacter.SetEffectOffset(0f, 0f);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayEffectYAsync_003Ed__88 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisualNovelSpineCharacter _003C_003E4__this;

		public int effectVersion;

		public float origin;

		public float target;

		private _003C_003Ec__DisplayClass88_0 _003C_003E8__1;

		public float end;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisualNovelSpineCharacter visualNovelSpineCharacter = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_015e;
					}
					_003C_003E8__1 = new _003C_003Ec__DisplayClass88_0();
					_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
					_003C_003E8__1.effectVersion = effectVersion;
					val2 = visualNovelSpineCharacter.PlayTweenAsync(TweenDomain.Effect, origin, target, 0.08f, (float progress) =>
					{
						if (_003C_003E8__1._003C_003E4__this.EffectVersion == _003C_003E8__1.effectVersion)
						{
							_003C_003E8__1._003C_003E4__this.SetEffectOffset(0f, progress);
						}
					}, (LTweenEase)11);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayEffectYAsync_003Ed__88>(ref val, ref this);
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
				if (visualNovelSpineCharacter.EffectVersion == _003C_003E8__1.effectVersion)
				{
					val2 = visualNovelSpineCharacter.PlayTweenAsync(TweenDomain.Effect, target, end, 0.08f, (float progress) =>
					{
						if (_003C_003E8__1._003C_003E4__this.EffectVersion == _003C_003E8__1.effectVersion)
						{
							_003C_003E8__1._003C_003E4__this.SetEffectOffset(0f, progress);
						}
					}, (LTweenEase)10);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayEffectYAsync_003Ed__88>(ref val, ref this);
						return;
					}
					goto IL_015e;
				}
				goto end_IL_000e;
				IL_015e:
				val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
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
	private struct _003CShowAsync_003Ed__67 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisualNovelSpineCharacter _003C_003E4__this;

		public float fadeDuration;

		private _003C_003Ec__DisplayClass67_0 _003C_003E8__1;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_0168: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisualNovelSpineCharacter visualNovelSpineCharacter = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_017f;
				}
				_003C_003E8__1 = new _003C_003Ec__DisplayClass67_0();
				_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
				if (visualNovelSpineCharacter.CharacterId.HasValue)
				{
					_003C_003E8__1.visibilityVersion = ++visualNovelSpineCharacter.VisibilityVersion;
					visualNovelSpineCharacter.IsShown = true;
					if (!visualNovelSpineCharacter.ShouldShowPortrait)
					{
						visualNovelSpineCharacter.SetFadeAlpha(1f);
						visualNovelSpineCharacter.SetVisible(visible: false);
						visualNovelSpineCharacter.StopTweens(TweenDomain.Visibility);
					}
					else
					{
						float num2 = (visualNovelSpineCharacter.CharacterRootItem.IsUIActiveSelf() ? visualNovelSpineCharacter.FadeAlpha : 0f);
						visualNovelSpineCharacter.SetFadeAlpha((fadeDuration > 0f) ? num2 : 1f);
						visualNovelSpineCharacter.SetVisible(visible: true);
						visualNovelSpineCharacter.StopTweens(TweenDomain.Visibility);
						if (visualNovelSpineCharacter.VisibilityVersion == _003C_003E8__1.visibilityVersion && !(fadeDuration <= 0f))
						{
							UniTask val2 = visualNovelSpineCharacter.PlayTweenAsync(TweenDomain.Visibility, num2, 1f, fadeDuration, (float progress) =>
							{
								if (_003C_003E8__1._003C_003E4__this.VisibilityVersion == _003C_003E8__1.visibilityVersion)
								{
									_003C_003E8__1._003C_003E4__this.SetFadeAlpha(progress);
								}
							}, (LTweenEase)12);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowAsync_003Ed__67>(ref val, ref this);
								return;
							}
							goto IL_017f;
						}
					}
				}
				goto end_IL_000e;
				IL_017f:
				val.GetResult();
				if (visualNovelSpineCharacter.VisibilityVersion == _003C_003E8__1.visibilityVersion)
				{
					visualNovelSpineCharacter.SetFadeAlpha(1f);
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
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

	private const float EFFECT_SEGMENT_DURATION = 0.08f;

	private const float BLINK_FALLBACK_DURATION = 0.2f;

	private const float BLINK_INTERVAL_MIN = 3f;

	private const float BLINK_INTERVAL_MAX = 6f;

	private const float MOUTH_REFRESH_INTERVAL = 33.333332f;

	private const float COLOR_TRANSITION_DURATION = 0.2f;

	private const string DEFAULT_BODY_ANIMATION = "1_1";

	private const string SHAKE_SEQUENCE = "shake";

	private static readonly FColor HighlightColor = FColor.White;

	private static readonly FColor DarkenColor = new FColor((byte)128, (byte)128, (byte)128, byte.MaxValue);

	private readonly USpineSkeletonAnimationComponent CharacterSpine;

	private readonly UUIItem CharacterRootItem;

	private readonly UUIItem SpineParentItem;

	private readonly LevelSequencePlayer SequencePlayer;

	private readonly bool ShouldApplyPortraitTransform;

	private readonly bool ShouldPinRootToOrigin;

	private readonly UUISpineRenderable CharacterRenderable;

	private FVector TempScale = new FVector(1f, 1f, 1f);

	private FVector TempPortraitScale = new FVector(1f, 1f, 1f);

	private bool IsTemporarilyHidden;

	private int ColorVersion;

	private VisualNovelTransform CurrentTransform;

	private readonly VisualNovelTransform RootOriginTransform;

	private VisualNovelTransform MoveTargetTransform;

	private float EffectOffsetX;

	private float EffectOffsetY;

	private FColor CurrentColor = HighlightColor;

	private FColor TargetColor = HighlightColor;

	private float FadeAlpha = 1f;

	private bool IsShown;

	private bool ShouldShowPortrait = true;

	private float CurrentScale = 1f;

	private float SpinePlaybackRate = 1f;

	private bool IsPaused;

	private string? CurrentBodyAnimation;

	private string? CurrentMouthAnimation;

	private string? ClosedMouthAnimation;

	private string? SmallMouthAnimation;

	private string? LargeMouthAnimation;

	private string? CurrentEyeAnimation;

	private string? CurrentBlinkAnimation;

	private bool BlinkEnabled;

	private TimerHandle? BlinkIntervalTimer;

	private TimerHandle? BlinkDurationTimer;

	private TimerHandle? MouthRefreshTimer;

	private VisualNovelAudioEvent? Voice;

	private bool IsTalking;

	private int VoiceVersion;

	private EVisualNovelMouthShape CurrentMouthShape;

	private readonly Func<VisualNovelAssetCache?> GetAssetCache;

	private readonly float SpineParentOriginX;

	private readonly float SpineParentOriginY;

	private readonly FVector SpineParentOriginScale;

	public override int? CharacterId { get; protected set; }

	public VisualNovelSpineCharacter(UUIItem characterRootItem, UUIItem spineParentItem, USpineSkeletonAnimationComponent characterSpine, LevelSequencePlayer sequencePlayer, Func<VisualNovelAssetCache?> getAssetCache, bool shouldApplyPortraitTransform, bool shouldPinRootToOrigin = false)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		CharacterRootItem = characterRootItem;
		SpineParentItem = spineParentItem;
		CharacterSpine = characterSpine;
		SequencePlayer = sequencePlayer;
		GetAssetCache = getAssetCache;
		ShouldApplyPortraitTransform = shouldApplyPortraitTransform;
		ShouldPinRootToOrigin = shouldPinRootToOrigin;
		SpineParentOriginX = spineParentItem.GetAnchorOffsetX();
		SpineParentOriginY = spineParentItem.GetAnchorOffsetY();
		SpineParentOriginScale = ((USceneComponent)spineParentItem).RelativeScale3D;
		CurrentTransform = new VisualNovelTransform(characterRootItem.GetAnchorOffsetX(), characterRootItem.GetAnchorOffsetY(), 1f);
		RootOriginTransform = CurrentTransform;
		MoveTargetTransform = CurrentTransform;
		UActorComponent componentByClass = ((UActorComponent)characterSpine).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUISpineRenderable.StaticClass()));
		CharacterRenderable = (UUISpineRenderable)(object)((componentByClass is UUISpineRenderable) ? componentByClass : null);
		Reset();
	}

	public override bool Load(int characterId)
	{
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		PrepareLoad(characterId);
		VisualNovelSpineCharacterAssets visualNovelSpineCharacterAssets = GetAssetCache()?.GetSpineAssets(characterId);
		if (visualNovelSpineCharacterAssets == null || !((UnrealObject)CharacterSpine).IsValid())
		{
			Reset();
			return false;
		}
		((USpineSkeletonComponent)CharacterSpine).Atlas = visualNovelSpineCharacterAssets.Atlas;
		((USpineSkeletonComponent)CharacterSpine).SkeletonData = visualNovelSpineCharacterAssets.SkeletonData;
		if (ShouldPinRootToOrigin)
		{
			SetTransform(new VisualNovelTransform(0f, 0f, 1f));
		}
		if (ShouldApplyPortraitTransform)
		{
			ApplyPortraitTransform(visualNovelSpineCharacterAssets.PortraitTransform);
		}
		CharacterSpine.ClearTracks();
		((USpineSkeletonComponent)CharacterSpine).SetToSetupPose();
		CurrentBodyAnimation = null;
		CurrentMouthAnimation = null;
		ClosedMouthAnimation = null;
		SmallMouthAnimation = null;
		LargeMouthAnimation = null;
		CurrentEyeAnimation = null;
		CurrentBlinkAnimation = null;
		State = new VisualNovelCharacterState(characterId, GetAssetCache()?.ConfigCenter.GetAvgTalkerId(characterId) ?? 0)
		{
			Transform = GetTransform(),
			VisualEffect = (EAvgVisualEffect)1
		};
		ApplyAnimation(State.AnimationId, State.AvgTalkerId);
		ApplyColor(ResolveColor(State), immediately: true);
		return true;
	}

	public void SetBlinkEnabled(bool enabled)
	{
		if (BlinkEnabled != enabled)
		{
			BlinkEnabled = enabled;
			if (enabled)
			{
				ScheduleBlink();
			}
			else
			{
				StopBlinking();
			}
		}
	}

	public override void SetVoice(VisualNovelAudioEvent voice)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		if (CharacterId.HasValue && Voice != voice)
		{
			StopTalking();
			if (!voice.IsCompleted)
			{
				Voice = voice;
				UniTaskExtensions.Forget(FollowVoiceAsync(voice, VoiceVersion));
			}
		}
	}

	[AsyncStateMachine(typeof(_003CFollowVoiceAsync_003Ed__62))]
	private UniTask FollowVoiceAsync(VisualNovelAudioEvent voice, int version)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CFollowVoiceAsync_003Ed__62 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.voice = voice;
		obj.version = version;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CFollowVoiceAsync_003Ed__62>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void ApplyState(VisualNovelCharacterState state)
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		if (CharacterId == state.CharacterId)
		{
			TransformVersion++;
			State = state.Clone();
			ShouldShowPortrait = !State.IsPortraitHidden;
			SetTransform(State.Transform);
			ApplyColor(ResolveColor(State));
			ApplyAnimation(State.AnimationId, State.AvgTalkerId);
			if (IsShown)
			{
				SetVisible(ShouldShowPortrait);
			}
			StopTweens(TweenDomain.Transform);
		}
	}

	public override VisualNovelTransform GetTransform()
	{
		return CurrentTransform;
	}

	public override void Modify(float? x, float? y, float? scale, int? animationId, Nullable visualEffect, bool? hidePortrait)
	{
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		if (State == null)
		{
			return;
		}
		int num;
		if (!x.HasValue && !y.HasValue)
		{
			num = (scale.HasValue ? 1 : 0);
			if (num == 0)
			{
				goto IL_0038;
			}
		}
		else
		{
			num = 1;
		}
		TransformVersion++;
		goto IL_0038;
		IL_0038:
		State.Apply(x, y, scale, animationId, visualEffect, hidePortrait);
		if (num != 0)
		{
			SetTransform(State.Transform);
		}
		if (animationId.HasValue)
		{
			ApplyAnimation(State.AnimationId, State.AvgTalkerId);
		}
		if (visualEffect.HasValue)
		{
			ApplyColor(ResolveColor(State));
		}
		if (hidePortrait.HasValue)
		{
			ShouldShowPortrait = !State.IsPortraitHidden;
			SetVisible(IsShown && ShouldShowPortrait);
		}
		if (num != 0)
		{
			StopTweens(TweenDomain.Transform);
		}
	}

	public override void SetSpeaking(bool speaking)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		if (State != null)
		{
			EAvgVisualEffect val = (EAvgVisualEffect)(speaking ? 1 : 2);
			if (State.IsSpeaking != speaking || State.VisualEffect != val)
			{
				State.IsSpeaking = speaking;
				State.VisualEffect = val;
				ApplyColor(ResolveColor(State));
			}
		}
	}

	[AsyncStateMachine(typeof(_003CShowAsync_003Ed__67))]
	public override UniTask ShowAsync(float fadeDuration)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CShowAsync_003Ed__67 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.fadeDuration = fadeDuration;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowAsync_003Ed__67>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CHideAsync_003Ed__68))]
	public override UniTask HideAsync(float fadeDuration)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CHideAsync_003Ed__68 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.fadeDuration = fadeDuration;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CHideAsync_003Ed__68>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CMoveAsync_003Ed__69))]
	public override UniTask MoveAsync(VisualNovelCharacterMoveParameters parameters)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CMoveAsync_003Ed__69 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.parameters = parameters;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CMoveAsync_003Ed__69>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayEffectAsync_003Ed__70))]
	public override UniTask PlayEffectAsync(EVisualNovelPortraitEffectType effect, float distance)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayEffectAsync_003Ed__70 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.effect = effect;
		obj.distance = distance;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayEffectAsync_003Ed__70>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void FinishShow(int version)
	{
		if (version == VisibilityVersion)
		{
			VisibilityVersion++;
			IsShown = true;
			SetFadeAlpha(1f);
			SetVisible(ShouldShowPortrait);
			StopTweens(TweenDomain.Visibility);
		}
	}

	public override void FinishHide(int version)
	{
		if (version == VisibilityVersion)
		{
			VisibilityVersion++;
			IsShown = false;
			SetFadeAlpha(0f);
			SetVisible(visible: false);
			StopTweens(TweenDomain.Visibility);
		}
	}

	public override void FinishMove(int version)
	{
		if (version == TransformVersion)
		{
			TransformVersion++;
			SetTransform(MoveTargetTransform);
			StopTweens(TweenDomain.Transform);
		}
	}

	public override void FinishEffect(int version)
	{
		if (version == EffectVersion)
		{
			EffectVersion++;
			SetEffectOffset(0f, 0f);
			StopTweens(TweenDomain.Effect, FinishShake);
		}
	}

	public override void SetTemporarilyHidden(bool hidden)
	{
		if (IsTemporarilyHidden != hidden)
		{
			IsTemporarilyHidden = hidden;
			SetVisible(IsShown && ShouldShowPortrait);
		}
	}

	public override void Reset()
	{
		InvalidateOperations();
		State = null;
		SetEffectOffset(0f, 0f);
		SetTransform(RootOriginTransform);
		ResetRuntimeState();
		ResetAppearance();
		SetVisible(visible: false);
		StopTalking();
		StopBlinking();
		((USpineSkeletonComponent)CharacterSpine).Atlas = null;
		((USpineSkeletonComponent)CharacterSpine).SkeletonData = null;
		CharacterSpine.ClearTracks();
		System.Action beforeComplete = FinishShake;
		StopTweens(null, beforeComplete);
	}

	public void ApplyInitialVisibility(bool visible)
	{
		bool visible2 = visible && CharacterId.HasValue && ShouldShowPortrait;
		SetFadeAlpha(1f);
		SetVisible(visible2);
	}

	public override void Destroy()
	{
		Reset();
	}

	public override void SetPaused(bool paused)
	{
		base.SetPaused(paused);
		IsPaused = paused;
		CharacterSpine.SetTimeScale(paused ? 0f : SpinePlaybackRate);
		SetTimerPaused(BlinkIntervalTimer, paused);
		SetTimerPaused(BlinkDurationTimer, paused);
		SetTimerPaused(MouthRefreshTimer, paused);
		if (!paused)
		{
			StartMouthAnimation();
		}
		RefreshShakePlayback();
	}

	public override void SetPlaybackRate(float playbackRate)
	{
		base.SetPlaybackRate(playbackRate);
		SpinePlaybackRate = playbackRate;
		if (!IsPaused)
		{
			CharacterSpine.SetTimeScale(SpinePlaybackRate);
		}
		TimerHandle? blinkDurationTimer = BlinkDurationTimer;
		if (blinkDurationTimer != null)
		{
			blinkDurationTimer.ChangeDilation(SpinePlaybackRate);
		}
		RefreshShakePlayback();
	}

	private void InvalidateOperations()
	{
		VisibilityVersion++;
		TransformVersion++;
		EffectVersion++;
		ColorVersion++;
	}

	private void ResetRuntimeState()
	{
		CharacterId = null;
		IsShown = false;
		IsTemporarilyHidden = false;
		ShouldShowPortrait = true;
		CurrentScale = 1f;
		CurrentBodyAnimation = null;
		CurrentMouthAnimation = null;
		ClosedMouthAnimation = null;
		SmallMouthAnimation = null;
		LargeMouthAnimation = null;
		CurrentEyeAnimation = null;
		CurrentBlinkAnimation = null;
		CurrentMouthShape = EVisualNovelMouthShape.Closed;
	}

	private void ResetAppearance()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		SetFadeAlpha(1f);
		ApplyColor(HighlightColor, immediately: true);
	}

	private void ApplyColor(FColor color, bool immediately = false)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		if (!immediately && TargetColor == color)
		{
			return;
		}
		TargetColor = color;
		int num = ++ColorVersion;
		if (immediately || !IsShown || !CharacterRootItem.IsUIActiveSelf())
		{
			CurrentColor = color;
			RefreshColor();
			StopTweens(TweenDomain.Color);
			return;
		}
		StopTweens(TweenDomain.Color);
		if (ColorVersion == num)
		{
			UniTaskExtensions.Forget(PlayColorTransitionAsync(CurrentColor, color, num));
		}
	}

	[AsyncStateMachine(typeof(_003CPlayColorTransitionAsync_003Ed__85))]
	private UniTask PlayColorTransitionAsync(FColor start, FColor target, int colorVersion)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayColorTransitionAsync_003Ed__85 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.start = start;
		obj.target = target;
		obj.colorVersion = colorVersion;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayColorTransitionAsync_003Ed__85>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void SetFadeAlpha(float alpha)
	{
		FadeAlpha = alpha;
		RefreshColor();
	}

	private void RefreshColor()
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		byte b = (byte)((float)(int)CurrentColor.R * FadeAlpha);
		byte b2 = (byte)((float)(int)CurrentColor.G * FadeAlpha);
		byte b3 = (byte)((float)(int)CurrentColor.B * FadeAlpha);
		byte b4 = (byte)((float)(int)CurrentColor.A * FadeAlpha);
		((UUIItem)CharacterRenderable).SetColor(new FColor(b, b2, b3, b4));
	}

	[AsyncStateMachine(typeof(_003CPlayEffectYAsync_003Ed__88))]
	private UniTask PlayEffectYAsync(float origin, float target, float end, int effectVersion)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayEffectYAsync_003Ed__88 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.origin = origin;
		obj.target = target;
		obj.end = end;
		obj.effectVersion = effectVersion;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayEffectYAsync_003Ed__88>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private UniTask PlayShakeAsync()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		CustomPromise<bool> stopPromise = new CustomPromise<bool>();
		UniTask result = SequencePlayer.PlaySequenceAsync("shake", stopPromise, blockClick: false, playReverse: false, SpinePlaybackRate);
		RefreshShakePlayback();
		return result;
	}

	private void FinishShake()
	{
		if (SequencePlayer.IsPlayingSequence("shake"))
		{
			SequencePlayer.StopSequenceByKey("shake", needEvent: false, toLastFrame: true);
		}
	}

	private void RefreshShakePlayback()
	{
		if (!SequencePlayer.IsPlayingSequence("shake"))
		{
			return;
		}
		AActor owner = ((UActorComponent)CharacterRootItem).GetOwner();
		ALevelSequenceActor sequencePlayerByKey = ((AUIBaseActor)((owner is AUIBaseActor) ? owner : null)).GetSequencePlayerByKey("shake");
		ULevelSequencePlayer val = ((sequencePlayerByKey != null) ? sequencePlayerByKey.SequencePlayer : null);
		if (val != null)
		{
			((UMovieSceneSequencePlayer)val).SetPlayRate(SpinePlaybackRate);
			if (IsPaused)
			{
				((UMovieSceneSequencePlayer)val).Pause();
			}
			else if (((UMovieSceneSequencePlayer)val).IsPaused())
			{
				((UMovieSceneSequencePlayer)val).Play();
			}
		}
	}

	private void SetTransform(VisualNovelTransform transform)
	{
		CurrentTransform = transform;
		if (State != null)
		{
			State.Transform = transform;
		}
		RefreshPosition();
		SetScale(transform.Scale);
	}

	private void SetEffectOffset(float x, float y)
	{
		EffectOffsetX = x;
		EffectOffsetY = y;
		RefreshPosition();
	}

	private void RefreshPosition()
	{
		CharacterRootItem.SetAnchorOffsetX(CurrentTransform.X + EffectOffsetX);
		CharacterRootItem.SetAnchorOffsetY(CurrentTransform.Y + EffectOffsetY);
	}

	private void ApplyLerp(VisualNovelTransform start, VisualNovelTransform target, float progress)
	{
		float x = MathUtils.Instance.Lerp(start.X, target.X, progress);
		float y = MathUtils.Instance.Lerp(start.Y, target.Y, progress);
		float scale = MathUtils.Instance.Lerp(start.Scale, target.Scale, progress);
		SetTransform(new VisualNovelTransform(x, y, scale));
	}

	public void ApplyAnimation(int animationId)
	{
		if (State != null)
		{
			State.AnimationId = animationId;
		}
		int avgTalkerId = (CharacterId.HasValue ? (GetAssetCache()?.ConfigCenter.GetAvgTalkerId(CharacterId.Value) ?? 0) : 0);
		ApplyAnimation(animationId, avgTalkerId);
	}

	private void ApplyAnimation(int animationId, int avgTalkerId)
	{
		VisualNovelConfigCenter visualNovelConfigCenter = GetAssetCache()?.ConfigCenter;
		if (animationId == 0 && CharacterId.HasValue)
		{
			animationId = visualNovelConfigCenter?.GetDefaultCharacterAnimationId(CharacterId.Value) ?? 0;
		}
		if (animationId == 0)
		{
			ApplyDefaultAnimation();
			return;
		}
		VisualNovelCharacterAnimation? visualNovelCharacterAnimation = visualNovelConfigCenter?.GetCharacterAnimation(animationId);
		if (!visualNovelCharacterAnimation.HasValue)
		{
			Log.Instance.Error((ELogModule)356, (ELogAuthor)44, "视觉小说角色组合动画配置不存在", new ReadOnlySpan<(string, object)>(("animationId", (object)animationId)));
			ApplyDefaultAnimation();
		}
		else if (avgTalkerId != 0 && visualNovelCharacterAnimation.Value.AvgTalkerId != avgTalkerId)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("animationId", animationId);
			buffer[1] = ("expectedAvgTalkerId", avgTalkerId);
			buffer[2] = ("configuredAvgTalkerId", visualNovelCharacterAnimation.Value.AvgTalkerId);
			instance.Error((ELogModule)356, (ELogAuthor)44, "视觉小说角色组合动画与 AVG 对话人不匹配", (ReadOnlySpan<(string, object)>)buffer);
			ApplyDefaultAnimation();
		}
		else
		{
			PlayTrackAnimation(0, string.IsNullOrEmpty(visualNovelCharacterAnimation.Value.Body) ? "1_1" : visualNovelCharacterAnimation.Value.Body, ref CurrentBodyAnimation);
			SetMouthAnimations(visualNovelCharacterAnimation.Value.Mouth, visualNovelCharacterAnimation.Value.MouthOpenSmall, visualNovelCharacterAnimation.Value.MouthOpenLarge);
			ApplyOptionalTrack(2, visualNovelCharacterAnimation.Value.Eye, ref CurrentEyeAnimation);
			SetBlinkAnimation(visualNovelCharacterAnimation.Value.Blink);
		}
	}

	private void SetScale(float scale)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		CurrentScale = scale;
		TempScale.X = scale;
		TempScale.Y = scale;
		CharacterRootItem.SetUIItemScale(TempScale);
	}

	private void ApplyPortraitTransform(VisualNovelTransform? transform)
	{
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		SpineParentItem.SetAnchorOffsetX(SpineParentOriginX + (transform?.X ?? 0f));
		SpineParentItem.SetAnchorOffsetY(SpineParentOriginY + (transform?.Y ?? 0f));
		float num = transform?.Scale ?? 1f;
		TempPortraitScale.X = num;
		TempPortraitScale.Y = num;
		SpineParentItem.SetUIItemScale(TempPortraitScale);
	}

	public void ApplyHeadIconTransform(VisualNovelTransform transform)
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		SpineParentItem.SetAnchorOffsetX(SpineParentOriginX + transform.X);
		SpineParentItem.SetAnchorOffsetY(SpineParentOriginY + transform.Y);
		TempPortraitScale.X = SpineParentOriginScale.X * transform.Scale;
		TempPortraitScale.Y = SpineParentOriginScale.Y * transform.Scale;
		TempPortraitScale.Z = SpineParentOriginScale.Z;
		SpineParentItem.SetUIItemScale(TempPortraitScale);
	}

	private void PlayTrackAnimation(int track, string animation, ref string? currentAnimation)
	{
		if (!(currentAnimation == animation))
		{
			CharacterSpine.SetAnimation(track, animation, true);
			currentAnimation = animation;
		}
	}

	private void ApplyDefaultAnimation()
	{
		PlayTrackAnimation(0, "1_1", ref CurrentBodyAnimation);
		ClearTrack(1, ref CurrentMouthAnimation);
		ClosedMouthAnimation = null;
		SmallMouthAnimation = null;
		LargeMouthAnimation = null;
		RemoveTimer(ref MouthRefreshTimer);
		CurrentMouthShape = EVisualNovelMouthShape.Closed;
		ClearTrack(2, ref CurrentEyeAnimation);
		StopBlinking();
		CurrentBlinkAnimation = null;
	}

	private void ApplyOptionalTrack(int track, string? animation, ref string? currentAnimation)
	{
		if (string.IsNullOrEmpty(animation))
		{
			ClearTrack(track, ref currentAnimation);
		}
		else
		{
			PlayTrackAnimation(track, animation, ref currentAnimation);
		}
	}

	private void ClearTrack(int track, ref string? currentAnimation)
	{
		if (currentAnimation != null)
		{
			CharacterSpine.ClearTrack(track);
			currentAnimation = null;
		}
	}

	private void SetBlinkAnimation(string? animation)
	{
		if (!(CurrentBlinkAnimation == animation))
		{
			StopBlinking();
			CurrentBlinkAnimation = (string.IsNullOrEmpty(animation) ? null : animation);
			ScheduleBlink();
		}
	}

	private void ScheduleBlink()
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Expected Obj, but got Unknown
		if (BlinkEnabled && CurrentBlinkAnimation != null && CharacterId.HasValue && CharacterRootItem.IsUIActiveSelf() && !IsTemporarilyHidden && BlinkIntervalTimer == null && BlinkDurationTimer == null)
		{
			float num = 3f + Random.Shared.NextSingle() * 3f;
			BlinkIntervalTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				PlayBlink();
			}), num * 1000f, (Stat)null, "VisualNovelCharacterBlinkDelay", true, 1f);
			SetTimerPaused(BlinkIntervalTimer, IsPaused);
		}
	}

	private void PlayBlink()
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Expected Obj, but got Unknown
		BlinkIntervalTimer = null;
		if (BlinkEnabled && CurrentBlinkAnimation != null && CharacterId.HasValue && CharacterRootItem.IsUIActiveSelf() && !IsTemporarilyHidden)
		{
			CharacterSpine.SetAnimation(3, CurrentBlinkAnimation, false);
			float num = ((USpineSkeletonComponent)CharacterSpine).GetAnimationDuration(CurrentBlinkAnimation);
			if (num <= 0f)
			{
				num = 0.2f;
			}
			BlinkDurationTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				FinishBlink();
			}), Math.Max(num * 1000f, 20f), (Stat)null, "VisualNovelCharacterBlinkDuration", true, SpinePlaybackRate);
			SetTimerPaused(BlinkDurationTimer, IsPaused);
		}
	}

	private void FinishBlink()
	{
		BlinkDurationTimer = null;
		CharacterSpine.ClearTrack(3);
		ScheduleBlink();
	}

	private void StopBlinking()
	{
		RemoveTimer(ref BlinkIntervalTimer);
		RemoveTimer(ref BlinkDurationTimer);
		CharacterSpine.ClearTrack(3);
	}

	private void SetMouthAnimations(string? closed, string? small, string? large)
	{
		if (!(ClosedMouthAnimation == closed) || !(SmallMouthAnimation == small) || !(LargeMouthAnimation == large))
		{
			ClosedMouthAnimation = closed;
			SmallMouthAnimation = small;
			LargeMouthAnimation = large;
			ApplyMouthShape(CurrentMouthShape);
			StartMouthAnimation();
		}
	}

	private void StartMouthAnimation()
	{
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Expected Obj, but got Unknown
		if (!IsTalking)
		{
			return;
		}
		VisualNovelAudioEvent? voice = Voice;
		if (voice == null || voice.IsCompleted || !Voice.HasMouthAnimation() || !CharacterRootItem.IsUIActiveSelf() || IsTemporarilyHidden)
		{
			return;
		}
		if (string.IsNullOrEmpty(SmallMouthAnimation) && string.IsNullOrEmpty(LargeMouthAnimation))
		{
			RemoveTimer(ref MouthRefreshTimer);
			ApplyMouthShape(EVisualNovelMouthShape.Closed);
			return;
		}
		RefreshMouthShape();
		if (MouthRefreshTimer == null)
		{
			MouthRefreshTimer = TimerSystem.Instance.Forever((TTimerAction)((float _) =>
			{
				RefreshMouthShape();
			}), 33.333332f, 1f, (Stat)null, "VisualNovelCharacterMouth", true);
			SetTimerPaused(MouthRefreshTimer, IsPaused);
		}
	}

	private void RefreshMouthShape()
	{
		if (IsTalking)
		{
			VisualNovelAudioEvent? voice = Voice;
			if (voice != null && !voice.IsCompleted)
			{
				ApplyMouthShape(Voice.GetMouthShape());
			}
		}
	}

	private void StopTalking()
	{
		VoiceVersion++;
		Voice = null;
		IsTalking = false;
		RemoveTimer(ref MouthRefreshTimer);
		ApplyMouthShape(EVisualNovelMouthShape.Closed);
	}

	private void ApplyMouthShape(EVisualNovelMouthShape shape)
	{
		CurrentMouthShape = shape;
		string text = shape switch
		{
			EVisualNovelMouthShape.Small => SmallMouthAnimation, 
			EVisualNovelMouthShape.Large => LargeMouthAnimation, 
			_ => ClosedMouthAnimation, 
		};
		if (shape != EVisualNovelMouthShape.Closed && string.IsNullOrEmpty(text))
		{
			text = ((shape == EVisualNovelMouthShape.Small) ? LargeMouthAnimation : SmallMouthAnimation);
		}
		if (string.IsNullOrEmpty(text))
		{
			text = ClosedMouthAnimation;
		}
		ApplyOptionalTrack(1, text, ref CurrentMouthAnimation);
	}

	private static void SetTimerPaused(TimerHandle? timer, bool paused)
	{
		if (timer != null && timer.IsPause() != paused)
		{
			if (paused)
			{
				timer.Pause();
			}
			else
			{
				timer.Resume();
			}
		}
	}

	private static void RemoveTimer(ref TimerHandle? timer)
	{
		TimerHandle? obj = timer;
		if (obj != null && obj.Valid())
		{
			timer.Remove();
		}
		timer = null;
	}

	private void PrepareLoad(int characterId)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		Reset();
		CharacterId = characterId;
		IsShown = false;
		SetFadeAlpha(1f);
		ApplyColor(HighlightColor, immediately: true);
		SetVisible(visible: false);
	}

	private void SetVisible(bool visible)
	{
		bool flag = visible && !IsTemporarilyHidden;
		CharacterRootItem.SetAlpha(flag ? 1f : 0f);
		CharacterRootItem.SetUIActive(flag);
		if (flag)
		{
			ScheduleBlink();
			StartMouthAnimation();
		}
		else
		{
			StopBlinking();
			RemoveTimer(ref MouthRefreshTimer);
			ApplyMouthShape(EVisualNovelMouthShape.Closed);
		}
	}

	private static FColor ResolveColor(VisualNovelCharacterState state)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		EAvgVisualEffect visualEffect = state.VisualEffect;
		if ((int)visualEffect != 2 && ((int)visualEffect != 0 || state.IsSpeaking))
		{
			return HighlightColor;
		}
		return DarkenColor;
	}

	static VisualNovelSpineCharacter()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
	}
}
