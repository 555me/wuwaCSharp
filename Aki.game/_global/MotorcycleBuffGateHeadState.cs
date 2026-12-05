using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class MotorcycleBuffGateHeadState : UiPanelBase
{
	private static class EComponentDefine
	{
		public const int TextureQuality = 0;

		public const int TextDialogue = 1;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorcycleBuffGateHeadState _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorcycleBuffGateHeadState motorcycleBuffGateHeadState = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = ((UiPanelBase)motorcycleBuffGateHeadState).OnBeforeStartAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val2, ref this);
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
				motorcycleBuffGateHeadState.RefreshHeadStateRotation();
				if (motorcycleBuffGateHeadState.BuffGateInfo != null)
				{
					LguiUtil.Instance.SetLocalTextNew(motorcycleBuffGateHeadState.GetText(1), motorcycleBuffGateHeadState.BuffGateInfo.Desc.Item1, motorcycleBuffGateHeadState.BuffGateInfo.Desc.Item2);
					MotorFightBuffGate value = MotorcycleArrowConfig.Instance.GetBuffGateConfigById(motorcycleBuffGateHeadState.BuffGateInfo.BuffGateId).Value;
					Nullable config = ConfigMotorFightQualityById.GetConfig(value.Quality, true);
					MotorFightQuality value2 = config.Value;
					motorcycleBuffGateHeadState.SetTextureByPath(value2.DoorBuffGateBg, motorcycleBuffGateHeadState.GetTexture(0));
					if (motorcycleBuffGateHeadState.Location.HasValue)
					{
						motorcycleBuffGateHeadState.UpdateHeadStateLocation(motorcycleBuffGateHeadState.Location.Value);
					}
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

	private IBuffGateDesc? BuffGateInfo;

	private Nullable Location;

	protected virtual string GetResourceId()
	{
		return "UiItem_WorldPosBuff2";
	}

	public void CreateHeadStateView(USceneComponent parentComponent, IBuffGateDesc? buffGateInfo = null)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected Obj, but got Unknown
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		string resourceId = GetResourceId();
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
		UniTaskExtensions.Forget(CreateThenShowByPathAsync(resourcePath, (UUIItem)parentComponent, usePool: true));
		BuffGateInfo = buffGateInfo;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIText))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__6))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void UpdateByHeadInfo(FKSC_HeadHpContext headInfo)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		UpdateHeadStateLocation(headInfo.Location);
	}

	private void UpdateHeadStateLocation(FVectorDouble location)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		if (RootItem == null)
		{
			Location = location;
			return;
		}
		Vector commonTempVector = MathUtils.Instance.CommonTempVector;
		commonTempVector.FromUeVector(ref location);
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetUIRelativeLocation(commonTempVector.ToUeVectorOld());
		}
	}

	protected void RefreshHeadStateRotation()
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		Rotator cameraRotator = CameraController.Instance.MainModel.CameraRotator;
		Rotator commonTempRotator = MathUtils.Instance.CommonTempRotator;
		commonTempRotator.Yaw = cameraRotator.Yaw + 90f;
		commonTempRotator.Roll = cameraRotator.Pitch - 90f;
		commonTempRotator.Pitch = 0f;
		UUIItem? rootItem = RootItem;
		FRotator val = commonTempRotator.ToUeRotator();
		rootItem.SetUIRelativeRotation(ref val);
	}
}
