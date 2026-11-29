using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ScreenShotManager : IStaticVariableResetter
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CTakeFullScreenShotToTextureAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<UTexture2D> _003C_003Et__builder;

		public bool bContainUi;

		private UTexture2D _003Ctexture_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UTexture2D result;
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
						goto IL_00d2;
					}
					_003Ctexture_003E5__2 = ULGUIBPLibrary.CreateTextureFromScreenShot(bContainUi);
					val2 = GameUtils.WaitFrame();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CTakeFullScreenShotToTextureAsync_003Ed__8>(ref val, ref this);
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
				val2 = GameUtils.WaitFrame();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CTakeFullScreenShotToTextureAsync_003Ed__8>(ref val, ref this);
					return;
				}
				goto IL_00d2;
				IL_00d2:
				val.GetResult();
				result = _003Ctexture_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ctexture_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ctexture_003E5__2 = null;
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

	private static UGameScreenshotTask? GameScreenshotTask;

	static ScreenShotManager()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		GameScreenshotTask = null;
	}

	public static void ResetStaticDefaultValue()
	{
		ResetScreenShot();
		GameScreenshotTask = null;
	}

	public static void Clear()
	{
		ResetScreenShot();
	}

	public static UGameScreenshotTask? PrepareTakeScreenshot(string relativePath, float minX, float minY, float maxX, float maxY, bool saveFile, float screenshotResolutionX = 0f, float screenshotResolutionY = 0f, int resolutionMultiplier = 1)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		ResetScreenShot();
		Vector2D val = Vector2D.Create((double)minX, (double)minY);
		Vector2D val2 = Vector2D.Create((double)maxX, (double)maxY);
		GameScreenshotTask = UKuroGameScreenshotBPLibrary.PrepareTakeScreenshot((UObject)(object)GlobalData.World, relativePath, val.ToUeVector2D(false), val2.ToUeVector2D(false), screenshotResolutionX, screenshotResolutionY, saveFile, resolutionMultiplier);
		return GameScreenshotTask;
	}

	public static void ResetScreenShot()
	{
		if (GameScreenshotTask != null && ((UnrealObject)GameScreenshotTask).IsValid())
		{
			GameScreenshotTask.Reset();
		}
		GameScreenshotTask = null;
	}

	public static void RequestIOSPhotoLibraryAuthorization()
	{
		UGameScreenshotTask? gameScreenshotTask = GameScreenshotTask;
		if (gameScreenshotTask != null)
		{
			gameScreenshotTask.RequestIOSPhotoLibraryAuthorization();
		}
	}

	[AsyncStateMachine(typeof(_003CTakeFullScreenShotToTextureAsync_003Ed__8))]
	public static UniTask<UTexture2D> TakeFullScreenShotToTextureAsync(bool bContainUi = true)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CTakeFullScreenShotToTextureAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<UTexture2D>.Create();
		obj.bContainUi = bContainUi;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTakeFullScreenShotToTextureAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public static UTexture2D CreateTextureFromBuffer(int minX, int minY, int maxX, int maxY)
	{
		return ULGUIBPLibrary.CreateTexture2DFromBuffer(minX, maxX, minY, maxY);
	}
}
