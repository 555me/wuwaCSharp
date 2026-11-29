using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Marks.MarkItemView;

public class SoundBoxMarkItemView : ServerMarkItemView
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnCreateAsync_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SoundBoxMarkItemView _003C_003E4__this;

		private Awaiter<AActor?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SoundBoxMarkItemView soundBoxMarkItemView = _003C_003E4__this;
			try
			{
				Awaiter<AActor> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0089;
				}
				if (soundBoxMarkItemView.RadarEffect == null)
				{
					string resourcePath = UiResourceConfig.Instance.GetResourcePath("UiItem_Mark_Radar_Effect");
					val = soundBoxMarkItemView.LoadPrefabAsync(resourcePath).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<AActor>, _003COnCreateAsync_003Ed__3>(ref val, ref this);
						return;
					}
					goto IL_0089;
				}
				goto end_IL_000e;
				IL_0089:
				AActor result = val.GetResult();
				AUIBaseActor val2 = (AUIBaseActor)(object)((result is AUIBaseActor) ? result : null);
				UActorComponent componentByClass = ((AActor)val2).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
				soundBoxMarkItemView.RadarEffect = (UUIItem?)(object)((componentByClass is UUIItem) ? componentByClass : null);
				bool bAdaptPosAndSizeChanged = soundBoxMarkItemView.Holder.MapType == EMapType.WorldMap;
				USceneComponent childComponent = ((USceneComponent)soundBoxMarkItemView.RadarEffect).GetChildComponent(0);
				UUINiagara val3 = (UUINiagara)(object)((childComponent is UUINiagara) ? childComponent : null);
				if (val3 != null)
				{
					val3.bAdaptPosAndSizeChanged = bAdaptPosAndSizeChanged;
					val3.bResetNiagara = true;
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

	private UUIItem? RadarEffect;

	private bool IsSleepState;

	public SoundBoxMarkItemView(SoundBoxMarkItem holder)
		: base(holder)
	{
	}

	[AsyncStateMachine(typeof(_003COnCreateAsync_003Ed__3))]
	protected override UniTask OnCreateAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnCreateAsync_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnCreateAsync_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		RadarEffect.SetUIParent(GetRootItem(), false);
		base.OnStart();
	}

	protected override void OnViewRefresh()
	{
		OnIconPathChanged(Holder.IconPath);
	}

	protected override void OnSafeUpdate(Vector playerLocation, bool bDragging = false, bool bIsScale = false)
	{
		int? soundBoxEntityId = ((SoundBoxMarkItem)Holder).GetSoundBoxEntityId();
		if (soundBoxEntityId.HasValue)
		{
			object entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(soundBoxEntityId.Value);
			SwitchSleepState(entityByPbDataId == null);
		}
	}

	public void SwitchSleepState(bool isSleep)
	{
		if (IsSleepState != isSleep)
		{
			IsSleepState = isSleep;
			if (isSleep)
			{
				SetSpriteByPath(UiResourceConfig.Instance.GetResourcePath(isSleep ? "SP_MarkSleep" : "SP_MarkNormal"), GetSprite(2), setSize: false);
				((UUIItem)GetSprite(2)).SetUIActive(true);
			}
			else
			{
				((UUIItem)GetSprite(2)).SetUIActive(false);
			}
		}
	}

	public override bool GetInteractiveFlag()
	{
		return false;
	}

	protected override void OnBeforeDestroy()
	{
		if (RadarEffect != null)
		{
			ULGUIBPLibrary.DestroyActorWithHierarchy(((UActorComponent)RadarEffect).GetOwner(), true);
		}
		RadarEffect = null;
		base.OnBeforeDestroy();
	}
}
