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

public class MotorcycleDropBuffGateHeadState : UiPanelBase
{
	private static class EComponentDefine
	{
		public const int TextureQuality = 0;

		public const int TextIcon = 1;

		public const int TextDialogue = 2;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorcycleDropBuffGateHeadState _003C_003E4__this;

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
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorcycleDropBuffGateHeadState motorcycleDropBuffGateHeadState = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = ((UiPanelBase)motorcycleDropBuffGateHeadState).OnBeforeStartAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val2, ref this);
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
				motorcycleDropBuffGateHeadState.RefreshHeadStateRotation();
				if (motorcycleDropBuffGateHeadState.BuffGateInfo != null)
				{
					LguiUtil.Instance.SetLocalTextNew(motorcycleDropBuffGateHeadState.GetText(2), motorcycleDropBuffGateHeadState.BuffGateInfo.Desc.Item1, motorcycleDropBuffGateHeadState.BuffGateInfo.Desc.Item2);
					Nullable buffGateConfigById = MotorcycleArrowConfig.Instance.GetBuffGateConfigById(motorcycleDropBuffGateHeadState.BuffGateInfo.BuffGateId);
					MotorFightBuffGate value = buffGateConfigById.Value;
					Nullable config = ConfigMotorFightQualityById.GetConfig(value.Quality, true);
					MotorFightQuality value2 = config.Value;
					motorcycleDropBuffGateHeadState.SetTextureByPath(value2.DropBuffGateBg, motorcycleDropBuffGateHeadState.GetTexture(0));
					MotorcycleArrowConfig instance = MotorcycleArrowConfig.Instance;
					value = buffGateConfigById.Value;
					Nullable collectionTypeConfigById = instance.GetCollectionTypeConfigById(value.Type);
					MotorFightItemType value3 = collectionTypeConfigById.Value;
					motorcycleDropBuffGateHeadState.SetTextureByPath(value3.DropBuffGateIcon, motorcycleDropBuffGateHeadState.GetTexture(1));
					if (motorcycleDropBuffGateHeadState.Location.HasValue)
					{
						motorcycleDropBuffGateHeadState.UpdateHeadStateLocation(motorcycleDropBuffGateHeadState.Location.Value);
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

	private UCurveFloat? DropHeadStateScaleCurve;

	protected virtual string GetResourceId()
	{
		return "UiItem_WorldPosBuff1";
	}

	public void CreateHeadStateView(USceneComponent parentComponent, IBuffGateDesc? buffGateInfo = null, UCurveFloat? dropHeadStateScaleCurve = null)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected Obj, but got Unknown
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		string resourceId = GetResourceId();
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
		UniTaskExtensions.Forget(CreateThenShowByPathAsync(resourcePath, (UUIItem)parentComponent, usePool: true));
		BuffGateInfo = buffGateInfo;
		DropHeadStateScaleCurve = dropHeadStateScaleCurve;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIText))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__7))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__7>(ref obj);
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
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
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
		float num = CalculateScaleByDistance(commonTempVector);
		RootItem.SetUIItemScale(new FVector(num, num, num));
	}

	private float CalculateScaleByDistance(Vector worldLocation)
	{
		double num = Vector.DistSquared(CameraController.Instance.MainModel.CameraLocation, worldLocation);
		if (DropHeadStateScaleCurve == null)
		{
			return 1f;
		}
		return DropHeadStateScaleCurve.GetFloatValue((float)num);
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
