using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

public class UiMotorStickerComponent : UiModelComponentBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CAddStickerMaterialAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int stickerId;

		public UiMotorStickerComponent _003C_003E4__this;

		private Nullable _003CstickerConfig_003E5__2;

		private Awaiter<PD_CharacterControllerData_C> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiMotorStickerComponent uiMotorStickerComponent = _003C_003E4__this;
			try
			{
				Awaiter<PD_CharacterControllerData_C> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ad;
				}
				_003CstickerConfig_003E5__2 = MotorDiyConfig.Instance.GetMotorStickerConfig(stickerId);
				MotorSticker value;
				if (_003CstickerConfig_003E5__2.HasValue)
				{
					value = _003CstickerConfig_003E5__2.Value;
					val = new LoadAsyncPromise<PD_CharacterControllerData_C>(value.MaterialDA, (EResourceLoadPriority)102).Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<PD_CharacterControllerData_C>, _003CAddStickerMaterialAsync_003Ed__6>(ref val, ref this);
						return;
					}
					goto IL_00ad;
				}
				goto end_IL_000e;
				IL_00ad:
				PD_CharacterControllerData_C result = val.GetResult();
				if (result != null)
				{
					value = _003CstickerConfig_003E5__2.Value;
					uiMotorStickerComponent.RemoveStickerMaterial(value.PartId);
					int value2 = uiMotorStickerComponent.RenderingMaterialComponent.AddRenderingMaterialByData(result);
					Dictionary<int, int> motorStickerMaterialIdMap = uiMotorStickerComponent.MotorStickerMaterialIdMap;
					value = _003CstickerConfig_003E5__2.Value;
					motorStickerMaterialIdMap[value.PartId] = value2;
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CstickerConfig_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CstickerConfig_003E5__2 = null;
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

	private readonly Dictionary<int, int> MotorStickerMaterialIdMap = new Dictionary<int, int>();

	private UiModelLoadComponent? LoadComponent;

	private UiModelRenderingMaterialComponent? RenderingMaterialComponent;

	protected override void OnInit()
	{
		LoadComponent = Owner.CheckGetComponent<UiModelLoadComponent>();
		RenderingMaterialComponent = Owner.CheckGetComponent<UiModelRenderingMaterialComponent>();
	}

	public void RemoveStickerMaterial(int stickerPart)
	{
		if (MotorStickerMaterialIdMap.TryGetValue(stickerPart, out var value) && RenderingMaterialComponent != null)
		{
			RenderingMaterialComponent.RemoveRenderingMaterial(value);
			MotorStickerMaterialIdMap.Remove(stickerPart);
		}
	}

	public void AddStickerMaterial(int stickerId)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		Nullable motorStickerConfig = MotorDiyConfig.Instance.GetMotorStickerConfig(stickerId);
		if (motorStickerConfig.HasValue)
		{
			UiModelLoadComponent? loadComponent = LoadComponent;
			MotorSticker value = motorStickerConfig.Value;
			if (!(loadComponent.GetLoadedResource(value.MaterialDA) is PD_CharacterControllerData_C data))
			{
				AddStickerMaterialAsync(stickerId);
				return;
			}
			value = motorStickerConfig.Value;
			RemoveStickerMaterial(value.PartId);
			int value2 = RenderingMaterialComponent.AddRenderingMaterialByData(data);
			Dictionary<int, int> motorStickerMaterialIdMap = MotorStickerMaterialIdMap;
			value = motorStickerConfig.Value;
			motorStickerMaterialIdMap[value.PartId] = value2;
		}
	}

	[AsyncStateMachine(typeof(_003CAddStickerMaterialAsync_003Ed__6))]
	public UniTask AddStickerMaterialAsync(int stickerId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CAddStickerMaterialAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.stickerId = stickerId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAddStickerMaterialAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
