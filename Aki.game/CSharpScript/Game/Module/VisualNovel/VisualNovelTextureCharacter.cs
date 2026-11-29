using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.VisualNovel;

public sealed class VisualNovelTextureCharacter : VisualNovelCharacter
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass30_0
	{
		public int version;

		public VisualNovelTextureCharacter _003C_003E4__this;

		internal void _003CShowAsync_003Eb__0(float alpha)
		{
			if (version == _003C_003E4__this.VisibilityVersion)
			{
				_003C_003E4__this.SetFadeAlpha(alpha);
			}
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass31_0
	{
		public int version;

		public VisualNovelTextureCharacter _003C_003E4__this;

		internal void _003CHideAsync_003Eb__0(float alpha)
		{
			if (version == _003C_003E4__this.VisibilityVersion)
			{
				_003C_003E4__this.SetFadeAlpha(alpha);
			}
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass32_0
	{
		public int version;

		public VisualNovelTextureCharacter _003C_003E4__this;

		public VisualNovelTransform start;

		public VisualNovelTransform target;

		internal void _003CMoveAsync_003Eb__0(float progress)
		{
			if (version == _003C_003E4__this.TransformVersion)
			{
				float x = MathUtils.Instance.Lerp(start.X, target.X, progress);
				float y = MathUtils.Instance.Lerp(start.Y, target.Y, progress);
				float scale = MathUtils.Instance.Lerp(start.Scale, target.Scale, progress);
				_003C_003E4__this.ApplyTransform(new VisualNovelTransform(x, y, scale));
			}
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass33_0
	{
		public int version;

		public VisualNovelTextureCharacter _003C_003E4__this;

		public Action<float> _003C_003E9__0;

		internal void _003CPlayEffectAsync_003Eb__0(float x)
		{
			if (version == _003C_003E4__this.EffectVersion)
			{
				_003C_003E4__this.SetEffectOffset(x, 0f);
			}
		}

		internal void _003CPlayEffectAsync_003Eb__1(float y)
		{
			if (version == _003C_003E4__this.EffectVersion)
			{
				_003C_003E4__this.SetEffectOffset(0f, y);
			}
		}

		internal void _003CPlayEffectAsync_003Eb__2(float y)
		{
			if (version == _003C_003E4__this.EffectVersion)
			{
				_003C_003E4__this.SetEffectOffset(0f, y);
			}
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass46_0
	{
		public int version;

		public VisualNovelTextureCharacter _003C_003E4__this;

		internal void _003CPlayBrightnessAsync_003Eb__0(float brightness)
		{
			if (version == _003C_003E4__this.ColorVersion)
			{
				_003C_003E4__this.Brightness = brightness;
				_003C_003E4__this.RefreshColor();
			}
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CHideAsync_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisualNovelTextureCharacter _003C_003E4__this;

		public float duration;

		private _003C_003Ec__DisplayClass31_0 _003C_003E8__1;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisualNovelTextureCharacter visualNovelTextureCharacter = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0149;
				}
				_003C_003E8__1 = new _003C_003Ec__DisplayClass31_0();
				_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
				if (visualNovelTextureCharacter.CharacterId.HasValue)
				{
					_003C_003E8__1.version = ++visualNovelTextureCharacter.VisibilityVersion;
					if (duration <= 0f || !visualNovelTextureCharacter.RootItem.IsUIActiveSelf())
					{
						visualNovelTextureCharacter.IsShown = false;
						visualNovelTextureCharacter.SetFadeAlpha(0f);
						visualNovelTextureCharacter.RefreshVisible();
					}
					visualNovelTextureCharacter.StopTweens(TweenDomain.Visibility);
					if (_003C_003E8__1.version == visualNovelTextureCharacter.VisibilityVersion)
					{
						if (visualNovelTextureCharacter.RootItem.IsUIActiveSelf())
						{
							UniTask val2 = visualNovelTextureCharacter.PlayTweenAsync(TweenDomain.Visibility, visualNovelTextureCharacter.FadeAlpha, 0f, duration, (float alpha) =>
							{
								if (_003C_003E8__1.version == _003C_003E8__1._003C_003E4__this.VisibilityVersion)
								{
									_003C_003E8__1._003C_003E4__this.SetFadeAlpha(alpha);
								}
							}, (LTweenEase)12);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CHideAsync_003Ed__31>(ref val, ref this);
								return;
							}
							goto IL_0149;
						}
						goto IL_0150;
					}
				}
				goto end_IL_000e;
				IL_0150:
				if (_003C_003E8__1.version == visualNovelTextureCharacter.VisibilityVersion)
				{
					visualNovelTextureCharacter.IsShown = false;
					visualNovelTextureCharacter.SetFadeAlpha(0f);
					visualNovelTextureCharacter.RefreshVisible();
				}
				goto end_IL_000e;
				IL_0149:
				val.GetResult();
				goto IL_0150;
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
	private struct _003CMoveAsync_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisualNovelTextureCharacter _003C_003E4__this;

		public VisualNovelCharacterMoveParameters parameters;

		private _003C_003Ec__DisplayClass32_0 _003C_003E8__1;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_019a: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisualNovelTextureCharacter visualNovelTextureCharacter = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01a9;
				}
				_003C_003E8__1 = new _003C_003Ec__DisplayClass32_0();
				_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
				VisualNovelCharacterState targetState = parameters.TargetState;
				if (visualNovelTextureCharacter.CharacterId == targetState.CharacterId)
				{
					_003C_003E8__1.version = ++visualNovelTextureCharacter.TransformVersion;
					_003C_003E8__1.start = visualNovelTextureCharacter.GetTransform();
					_003C_003E8__1.target = targetState.Transform;
					visualNovelTextureCharacter.MoveTargetTransform = _003C_003E8__1.target;
					if (parameters.Duration <= 0f)
					{
						visualNovelTextureCharacter.ApplyTransform(_003C_003E8__1.target);
					}
					visualNovelTextureCharacter.StopTweens(TweenDomain.Transform);
					if (_003C_003E8__1.version == visualNovelTextureCharacter.TransformVersion && !(parameters.Duration <= 0f))
					{
						UniTask val2 = visualNovelTextureCharacter.PlayTweenAsync(TweenDomain.Transform, 0f, 1f, parameters.Duration, (float progress) =>
						{
							if (_003C_003E8__1.version == _003C_003E8__1._003C_003E4__this.TransformVersion)
							{
								float x = MathUtils.Instance.Lerp(_003C_003E8__1.start.X, _003C_003E8__1.target.X, progress);
								float y = MathUtils.Instance.Lerp(_003C_003E8__1.start.Y, _003C_003E8__1.target.Y, progress);
								float scale = MathUtils.Instance.Lerp(_003C_003E8__1.start.Scale, _003C_003E8__1.target.Scale, progress);
								_003C_003E8__1._003C_003E4__this.ApplyTransform(new VisualNovelTransform(x, y, scale));
							}
						}, parameters.Ease, parameters.Curve);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CMoveAsync_003Ed__32>(ref val, ref this);
							return;
						}
						goto IL_01a9;
					}
				}
				goto end_IL_000e;
				IL_01a9:
				val.GetResult();
				if (_003C_003E8__1.version == visualNovelTextureCharacter.TransformVersion)
				{
					visualNovelTextureCharacter.ApplyTransform(_003C_003E8__1.target);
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
	private struct _003CPlayBrightnessAsync_003Ed__46 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int version;

		public VisualNovelTextureCharacter _003C_003E4__this;

		public float target;

		private _003C_003Ec__DisplayClass46_0 _003C_003E8__1;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisualNovelTextureCharacter visualNovelTextureCharacter = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003C_003E8__1 = new _003C_003Ec__DisplayClass46_0();
					_003C_003E8__1.version = version;
					_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
					UniTask val = visualNovelTextureCharacter.PlayTweenAsync(TweenDomain.Color, visualNovelTextureCharacter.Brightness, target, 0.2f, (float brightness) =>
					{
						if (_003C_003E8__1.version == _003C_003E8__1._003C_003E4__this.ColorVersion)
						{
							_003C_003E8__1._003C_003E4__this.Brightness = brightness;
							_003C_003E8__1._003C_003E4__this.RefreshColor();
						}
					}, (LTweenEase)12);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayBrightnessAsync_003Ed__46>(ref val2, ref this);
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
				if (_003C_003E8__1.version == visualNovelTextureCharacter.ColorVersion)
				{
					visualNovelTextureCharacter.Brightness = target;
					visualNovelTextureCharacter.RefreshColor();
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
	private struct _003CPlayEffectAsync_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisualNovelTextureCharacter _003C_003E4__this;

		public EVisualNovelPortraitEffectType effect;

		public float distance;

		private _003C_003Ec__DisplayClass33_0 _003C_003E8__1;

		private int _003Cindex_003E5__2;

		private Awaiter _003C_003Eu__1;

		private float _003Ctarget_003E5__3;

		private void MoveNext()
		{
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_024f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0254: Unknown result type (might be due to invalid IL or missing references)
			//IL_025c: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02be: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Invalid comparison between Unknown and I4
			//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c9: Invalid comparison between Unknown and I4
			//IL_0211: Unknown result type (might be due to invalid IL or missing references)
			//IL_0216: Unknown result type (might be due to invalid IL or missing references)
			//IL_021a: Unknown result type (might be due to invalid IL or missing references)
			//IL_021f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0234: Unknown result type (might be due to invalid IL or missing references)
			//IL_0236: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisualNovelTextureCharacter visualNovelTextureCharacter = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				float effectOffsetX;
				float end;
				switch (num)
				{
				default:
					_003C_003E8__1 = new _003C_003Ec__DisplayClass33_0();
					_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
					_003C_003E8__1.version = ++visualNovelTextureCharacter.EffectVersion;
					visualNovelTextureCharacter.SetEffectOffset(0f, 0f);
					visualNovelTextureCharacter.StopTweens(TweenDomain.Effect);
					if (_003C_003E8__1.version == visualNovelTextureCharacter.EffectVersion && visualNovelTextureCharacter.RootItem.IsUIActiveSelf())
					{
						if ((int)effect == 1)
						{
							_003Cindex_003E5__2 = 0;
							goto IL_01a9;
						}
						if ((int)effect != 0 && (int)effect != 2)
						{
							break;
						}
						_003Ctarget_003E5__3 = (((int)effect == 0) ? distance : (0f - distance));
						val2 = visualNovelTextureCharacter.PlayTweenAsync(TweenDomain.Effect, 0f, _003Ctarget_003E5__3, 0.08f, (float y) =>
						{
							if (_003C_003E8__1.version == _003C_003E8__1._003C_003E4__this.EffectVersion)
							{
								_003C_003E8__1._003C_003E4__this.SetEffectOffset(0f, y);
							}
						}, (LTweenEase)11);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayEffectAsync_003Ed__33>(ref val, ref this);
							return;
						}
						goto IL_026b;
					}
					goto end_IL_000e;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_017a;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_026b;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_030a;
					}
					IL_030a:
					val.GetResult();
					break;
					IL_026b:
					val.GetResult();
					if (_003C_003E8__1.version == visualNovelTextureCharacter.EffectVersion)
					{
						val2 = visualNovelTextureCharacter.PlayTweenAsync(TweenDomain.Effect, _003Ctarget_003E5__3, 0f, 0.08f, (float y) =>
						{
							if (_003C_003E8__1.version == _003C_003E8__1._003C_003E4__this.EffectVersion)
							{
								_003C_003E8__1._003C_003E4__this.SetEffectOffset(0f, y);
							}
						}, (LTweenEase)10);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayEffectAsync_003Ed__33>(ref val, ref this);
							return;
						}
						goto IL_030a;
					}
					goto end_IL_000e;
					IL_017a:
					val.GetResult();
					if (_003C_003E8__1.version == visualNovelTextureCharacter.EffectVersion)
					{
						_003Cindex_003E5__2++;
						goto IL_01a9;
					}
					goto end_IL_000e;
					IL_01a9:
					if (_003Cindex_003E5__2 >= 4)
					{
						break;
					}
					effectOffsetX = visualNovelTextureCharacter.EffectOffsetX;
					if (_003Cindex_003E5__2 == 3)
					{
						end = 0f;
					}
					else
					{
						end = ((_003Cindex_003E5__2 % 2 == 0) ? (0f - distance) : distance);
					}
					val2 = visualNovelTextureCharacter.PlayTweenAsync(TweenDomain.Effect, effectOffsetX, end, 0.08f, (float x) =>
					{
						if (_003C_003E8__1.version == _003C_003E8__1._003C_003E4__this.EffectVersion)
						{
							_003C_003E8__1._003C_003E4__this.SetEffectOffset(x, 0f);
						}
					}, (LTweenEase)0);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayEffectAsync_003Ed__33>(ref val, ref this);
						return;
					}
					goto IL_017a;
				}
				if (_003C_003E8__1.version == visualNovelTextureCharacter.EffectVersion)
				{
					visualNovelTextureCharacter.SetEffectOffset(0f, 0f);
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
	private struct _003CShowAsync_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisualNovelTextureCharacter _003C_003E4__this;

		public float duration;

		private _003C_003Ec__DisplayClass30_0 _003C_003E8__1;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisualNovelTextureCharacter visualNovelTextureCharacter = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0160;
				}
				_003C_003E8__1 = new _003C_003Ec__DisplayClass30_0();
				_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
				if (visualNovelTextureCharacter.CharacterId.HasValue)
				{
					_003C_003E8__1.version = ++visualNovelTextureCharacter.VisibilityVersion;
					float num2 = (visualNovelTextureCharacter.IsShown ? visualNovelTextureCharacter.FadeAlpha : 0f);
					visualNovelTextureCharacter.IsShown = true;
					visualNovelTextureCharacter.SetFadeAlpha((duration <= 0f || visualNovelTextureCharacter.IsPortraitHidden) ? 1f : num2);
					visualNovelTextureCharacter.RefreshVisible();
					visualNovelTextureCharacter.StopTweens(TweenDomain.Visibility);
					if (_003C_003E8__1.version == visualNovelTextureCharacter.VisibilityVersion && !(duration <= 0f))
					{
						if (!visualNovelTextureCharacter.IsPortraitHidden)
						{
							UniTask val2 = visualNovelTextureCharacter.PlayTweenAsync(TweenDomain.Visibility, num2, 1f, duration, (float alpha) =>
							{
								if (_003C_003E8__1.version == _003C_003E8__1._003C_003E4__this.VisibilityVersion)
								{
									_003C_003E8__1._003C_003E4__this.SetFadeAlpha(alpha);
								}
							}, (LTweenEase)12);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowAsync_003Ed__30>(ref val, ref this);
								return;
							}
							goto IL_0160;
						}
						goto IL_0167;
					}
				}
				goto end_IL_000e;
				IL_0160:
				val.GetResult();
				goto IL_0167;
				IL_0167:
				if (_003C_003E8__1.version == visualNovelTextureCharacter.VisibilityVersion)
				{
					visualNovelTextureCharacter.SetFadeAlpha(1f);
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

	private const float COLOR_TRANSITION_DURATION = 0.2f;

	private const float EFFECT_SEGMENT_DURATION = 0.08f;

	private readonly UUIItem RootItem;

	private readonly UUITexture Texture;

	private readonly Func<VisualNovelAssetCache> GetAssetCache;

	private readonly float TextureOriginX;

	private readonly float TextureOriginY;

	private FVector TempScale = new FVector(1f, 1f, 1f);

	private FVector TempPortraitScale = new FVector(1f, 1f, 1f);

	private VisualNovelTransform CurrentTransform = new VisualNovelTransform(0f, 0f, 1f);

	private VisualNovelTransform MoveTargetTransform = new VisualNovelTransform(0f, 0f, 1f);

	private float EffectOffsetX;

	private float EffectOffsetY;

	private float Brightness = 1f;

	private float TargetBrightness = 1f;

	private float FadeAlpha = 1f;

	private int ColorVersion;

	private bool IsShown;

	private bool IsPortraitHidden;

	private bool IsTemporarilyHidden;

	public override int? CharacterId { get; protected set; }

	public VisualNovelTextureCharacter(UUIItem rootItem, UUITexture texture, Func<VisualNovelAssetCache> getAssetCache)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		RootItem = rootItem;
		Texture = texture;
		GetAssetCache = getAssetCache;
		TextureOriginX = ((UUIItem)texture).GetAnchorOffsetX();
		TextureOriginY = ((UUIItem)texture).GetAnchorOffsetY();
		Reset();
	}

	public override bool Load(int characterId)
	{
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		Reset();
		VisualNovelAssetCache visualNovelAssetCache = GetAssetCache();
		UTexture characterTexture = visualNovelAssetCache.GetCharacterTexture(characterId);
		if (characterTexture == null)
		{
			return false;
		}
		CharacterId = characterId;
		((UUITextureBase)Texture).SetTexture(characterTexture);
		((UUITextureBase)Texture).SetSizeFromTexture();
		((UUIItem)Texture).SetUIActive(true);
		VisualNovelTransform? visualNovelTransform = visualNovelAssetCache.ConfigCenter.GetCharacterResource(characterId)?.PortraitTransform;
		((UUIItem)Texture).SetAnchorOffsetX(TextureOriginX + (visualNovelTransform?.X ?? 0f));
		((UUIItem)Texture).SetAnchorOffsetY(TextureOriginY + (visualNovelTransform?.Y ?? 0f));
		TempPortraitScale.X = (TempPortraitScale.Y = visualNovelTransform?.Scale ?? 1f);
		((UUIItem)Texture).SetUIItemScale(TempPortraitScale);
		State = new VisualNovelCharacterState(characterId, visualNovelAssetCache.ConfigCenter.GetAvgTalkerId(characterId))
		{
			Transform = GetTransform()
		};
		ApplyBrightness(State);
		return true;
	}

	public override void ApplyState(VisualNovelCharacterState state)
	{
		if (CharacterId == state.CharacterId)
		{
			TransformVersion++;
			State = state.Clone();
			IsPortraitHidden = State.IsPortraitHidden;
			ApplyTransform(State.Transform);
			ApplyBrightness(State);
			RefreshVisible();
			StopTweens(TweenDomain.Transform);
		}
	}

	public override VisualNovelTransform GetTransform()
	{
		return CurrentTransform;
	}

	public override void Modify(float? x, float? y, float? scale, int? animationId, Nullable visualEffect, bool? hidePortrait)
	{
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
			ApplyTransform(State.Transform);
		}
		if (visualEffect.HasValue)
		{
			ApplyBrightness(State);
		}
		if (hidePortrait.HasValue)
		{
			IsPortraitHidden = State.IsPortraitHidden;
			RefreshVisible();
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
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		if (State != null)
		{
			EAvgVisualEffect val = (EAvgVisualEffect)(speaking ? 1 : 2);
			if (State.IsSpeaking != speaking || State.VisualEffect != val)
			{
				State.IsSpeaking = speaking;
				State.VisualEffect = val;
				ApplyBrightness(State);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CShowAsync_003Ed__30))]
	public override UniTask ShowAsync(float duration)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CShowAsync_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.duration = duration;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowAsync_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CHideAsync_003Ed__31))]
	public override UniTask HideAsync(float duration)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CHideAsync_003Ed__31 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.duration = duration;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CHideAsync_003Ed__31>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CMoveAsync_003Ed__32))]
	public override UniTask MoveAsync(VisualNovelCharacterMoveParameters parameters)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CMoveAsync_003Ed__32 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.parameters = parameters;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CMoveAsync_003Ed__32>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayEffectAsync_003Ed__33))]
	public override UniTask PlayEffectAsync(EVisualNovelPortraitEffectType effect, float distance)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayEffectAsync_003Ed__33 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.effect = effect;
		obj.distance = distance;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayEffectAsync_003Ed__33>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void FinishShow(int version)
	{
		if (version == VisibilityVersion)
		{
			VisibilityVersion++;
			IsShown = true;
			SetFadeAlpha(1f);
			RefreshVisible();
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
			RefreshVisible();
			StopTweens(TweenDomain.Visibility);
		}
	}

	public override void FinishMove(int version)
	{
		if (version == TransformVersion)
		{
			TransformVersion++;
			ApplyTransform(MoveTargetTransform);
			StopTweens(TweenDomain.Transform);
		}
	}

	public override void FinishEffect(int version)
	{
		if (version == EffectVersion)
		{
			EffectVersion++;
			SetEffectOffset(0f, 0f);
			StopTweens(TweenDomain.Effect);
		}
	}

	public override void SetTemporarilyHidden(bool hidden)
	{
		IsTemporarilyHidden = hidden;
		RefreshVisible();
	}

	public override void Reset()
	{
		InvalidateOperations();
		State = null;
		CharacterId = null;
		IsShown = false;
		IsPortraitHidden = false;
		IsTemporarilyHidden = false;
		Brightness = (TargetBrightness = 1f);
		FadeAlpha = 1f;
		EffectOffsetX = (EffectOffsetY = 0f);
		((UUITextureBase)Texture).SetTexture((UTexture)null);
		ApplyTransform(new VisualNovelTransform(0f, 0f, 1f));
		RefreshColor();
		RefreshVisible();
		StopTweens();
	}

	public override void Destroy()
	{
		Reset();
	}

	private void InvalidateOperations()
	{
		VisibilityVersion++;
		TransformVersion++;
		ColorVersion++;
		EffectVersion++;
	}

	private void ApplyTransform(VisualNovelTransform transform)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		CurrentTransform = transform;
		if (State != null)
		{
			State.Transform = transform;
		}
		RefreshPosition();
		TempScale.X = (TempScale.Y = transform.Scale);
		RootItem.SetUIItemScale(TempScale);
	}

	private void SetEffectOffset(float x, float y)
	{
		EffectOffsetX = x;
		EffectOffsetY = y;
		RefreshPosition();
	}

	private void RefreshPosition()
	{
		RootItem.SetAnchorOffsetX(CurrentTransform.X + EffectOffsetX);
		RootItem.SetAnchorOffsetY(CurrentTransform.Y + EffectOffsetY);
	}

	private void ApplyBrightness(VisualNovelCharacterState state)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		float num = (((int)state.VisualEffect == 2 || ((int)state.VisualEffect == 0 && !state.IsSpeaking)) ? (128f / 255f) : 1f);
		if (TargetBrightness == num)
		{
			return;
		}
		TargetBrightness = num;
		int num2 = ++ColorVersion;
		if (!IsShown || !RootItem.IsUIActiveSelf())
		{
			Brightness = num;
			RefreshColor();
			StopTweens(TweenDomain.Color);
			return;
		}
		StopTweens(TweenDomain.Color);
		if (num2 == ColorVersion)
		{
			UniTaskExtensions.Forget(PlayBrightnessAsync(num, num2));
		}
	}

	[AsyncStateMachine(typeof(_003CPlayBrightnessAsync_003Ed__46))]
	private UniTask PlayBrightnessAsync(float target, int version)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayBrightnessAsync_003Ed__46 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.target = target;
		obj.version = version;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayBrightnessAsync_003Ed__46>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void SetFadeAlpha(float alpha)
	{
		FadeAlpha = alpha;
		RefreshColor();
	}

	private void RefreshColor()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		byte b = (byte)(255f * Brightness * FadeAlpha);
		byte b2 = (byte)(255f * FadeAlpha);
		((UUIItem)Texture).SetColor(new FColor(b, b, b, b2));
	}

	private void RefreshVisible()
	{
		bool flag = IsShown && !IsPortraitHidden && !IsTemporarilyHidden;
		RootItem.SetAlpha(flag ? 1f : 0f);
		RootItem.SetUIActive(flag);
	}
}
