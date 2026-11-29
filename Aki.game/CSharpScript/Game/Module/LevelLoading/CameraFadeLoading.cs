using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using CSharpScript.Core.Extension;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.LevelLoading;

public class CameraFadeLoading
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CAddBlackScreen_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public float num;

		public bool needBackToFight;

		public bool needCheckOpenView;

		public int? treeId;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009a;
				}
				BlackScreenFadeController.Instance.AddFadeBlackScreen(this.num, needBackToFight, needCheckOpenView, treeId, "CameraFadeLoading:FadeIn");
				if (LevelLoadingModel.Instance.CameraFadeShowPromise != null)
				{
					UniTask promise = LevelLoadingModel.Instance.CameraFadeShowPromise.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CAddBlackScreen_003Ed__12>(ref val, ref this);
						return;
					}
					goto IL_009a;
				}
				goto end_IL_0007;
				IL_009a:
				val.GetResult();
				end_IL_0007:;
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
	private struct _003CRemoveBlackScreen_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public float num;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0088;
				}
				BlackScreenFadeController.Instance.RemoveFadeBlackScreen(this.num, "CameraFadeLoading:FadeOut");
				if (LevelLoadingModel.Instance.CameraFadeHidePromise != null)
				{
					UniTask promise = LevelLoadingModel.Instance.CameraFadeHidePromise.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRemoveBlackScreen_003Ed__13>(ref val, ref this);
						return;
					}
					goto IL_0088;
				}
				goto end_IL_0007;
				IL_0088:
				val.GetResult();
				end_IL_0007:;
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

	private bool LoadingFade;

	private readonly FLinearColor ColorBlack = new FLinearColor(0f, 0f, 0f, 1f);

	private readonly FLinearColor ColorWhite = new FLinearColor(1f, 1f, 1f, 1f);

	private const float INTERLUDE_FADE_IN_TIME = 1f;

	private const float INTERLUDE_FADE_OUT_TIME = 1f;

	private const float INTERLUDE_LIMIT_TIME = 30f;

	public void EnterInterlude(float? duration = null, bool needBackToFight = false, bool? needCheckOpenView = null, int? treeId = null, EFadeInScreenShowType screenType = (EFadeInScreenShowType)1, Action? callback = null)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		float num = Math.Clamp(duration ?? 1f, 0f, 30f);
		FadeIn(num * (float)TimeUtil.Instance.InverseMillisecond, needBackToFight, needCheckOpenView ?? true, treeId, screenType, callback);
	}

	public void ExitInterlude(float duration = 1f, Action? callback = null)
	{
		float num = Math.Clamp(duration, 0f, 30f);
		FadeOut(num * (float)TimeUtil.Instance.InverseMillisecond, callback);
	}

	public bool IsInFade()
	{
		return LoadingFade;
	}

	public bool IsInFadeOut()
	{
		return LevelLoadingModel.Instance.CameraFadeHidePromise != null;
	}

	private void FadeIn(float duration = 1f, bool needBackToFight = false, bool needCheckOpenView = true, int? treeId = null, EFadeInScreenShowType screenType = (EFadeInScreenShowType)1, Action? callback = null)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Invalid comparison between Unknown and I4
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (LoadingFade)
		{
			return;
		}
		LoadingFade = true;
		APlayerCameraManager characterCameraManager = Global.CharacterCameraManager;
		if ((int)screenType != 0)
		{
			if ((int)screenType == 1)
			{
				characterCameraManager.FadeColor = ColorBlack;
			}
		}
		else
		{
			characterCameraManager.FadeColor = ColorWhite;
		}
		BlackScreenFadeController.Instance.ChangeColor(screenType);
		UniTaskExtensions.Forget(UniTaskExtension.Finally(AddBlackScreen(duration, needBackToFight, needCheckOpenView, treeId), (Action)(() =>
		{
			callback?.Invoke();
		})));
	}

	private void FadeOut(float duration = 1f, Action? callback = null)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(UniTaskExtension.Finally(RemoveBlackScreen(duration), (Action)(() =>
		{
			LoadingFade = false;
			callback?.Invoke();
		})));
	}

	[AsyncStateMachine(typeof(_003CAddBlackScreen_003Ed__12))]
	private UniTask AddBlackScreen(float num, bool needBackToFight = false, bool needCheckOpenView = true, int? treeId = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		_003CAddBlackScreen_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.num = num;
		obj.needBackToFight = needBackToFight;
		obj.needCheckOpenView = needCheckOpenView;
		obj.treeId = treeId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAddBlackScreen_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRemoveBlackScreen_003Ed__13))]
	private UniTask RemoveBlackScreen(float num)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRemoveBlackScreen_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.num = num;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRemoveBlackScreen_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public EFadeInScreenShowType ColorSearch()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (Global.CharacterCameraManager.FadeColor.R >= 0.5f && Global.CharacterCameraManager.FadeColor.G >= 0.5f && Global.CharacterCameraManager.FadeColor.B >= 0.5f)
		{
			return (EFadeInScreenShowType)0;
		}
		return (EFadeInScreenShowType)1;
	}

	public bool SetColor(EFadeInScreenShowType type)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (!IsInFade())
		{
			return false;
		}
		APlayerCameraManager characterCameraManager = Global.CharacterCameraManager;
		if ((int)type != 0)
		{
			if ((int)type == 1)
			{
				characterCameraManager.FadeColor = ColorBlack;
			}
		}
		else
		{
			characterCameraManager.FadeColor = ColorWhite;
		}
		BlackScreenFadeController.Instance.ChangeColorByForce(type);
		return true;
	}

	public CameraFadeLoading()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
	}
}
