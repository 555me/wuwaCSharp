using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Marks.MarkItemView;

public class LandscapeMarkItemView : ConfigMarkItemView
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadEffect_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LandscapeMarkItemView _003C_003E4__this;

		private Awaiter<AActor?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LandscapeMarkItemView landscapeMarkItemView = _003C_003E4__this;
			try
			{
				Awaiter<AActor> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a2;
				}
				Nullable config = ConfigMarkEffectByMarkId.GetConfig(landscapeMarkItemView.Holder.MarkId, true);
				if (config.HasValue)
				{
					MarkEffect value = config.Value;
					val = landscapeMarkItemView.LoadPrefabAsync(value.EffectResourcePath, landscapeMarkItemView.RootItem).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<AActor>, _003CLoadEffect_003Ed__4>(ref val, ref this);
						return;
					}
					goto IL_00a2;
				}
				goto end_IL_000e;
				IL_00a2:
				AActor result = val.GetResult();
				AUIBaseActor val2 = (AUIBaseActor)(object)((result is AUIBaseActor) ? result : null);
				UActorComponent componentByClass = ((AActor)val2).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
				landscapeMarkItemView.Effect = (UUIItem?)(object)((componentByClass is UUIItem) ? componentByClass : null);
				UActorComponent componentByClass2 = ((AActor)val2).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUINiagara.StaticClass()));
				UUINiagara val3 = (UUINiagara)(object)((componentByClass2 is UUINiagara) ? componentByClass2 : null);
				CSharpScript.Game.Module.Map.Marks.MarkItem.MarkItem? holder = landscapeMarkItemView.Holder;
				if (holder != null && holder.MapType == EMapType.WorldMap)
				{
					val3.bAdaptPosAndSizeChanged = false;
				}
				else
				{
					val3.bAdaptPosAndSizeChanged = true;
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

	private UUIItem? Effect;

	public LandscapeMarkItemView(LandscapeMarkItem holder)
		: base(holder)
	{
	}

	protected override void OnViewRefresh()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		DestroyEffect();
		LoadEffect();
	}

	public override bool GetInteractiveFlag()
	{
		return false;
	}

	[AsyncStateMachine(typeof(_003CLoadEffect_003Ed__4))]
	private UniTask LoadEffect()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadEffect_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadEffect_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void DestroyEffect()
	{
		if (Effect != null)
		{
			ULGUIBPLibrary.DestroyActorWithHierarchy(((UActorComponent)Effect).GetOwner(), true);
			Effect = null;
		}
	}

	protected override void OnBeforeDestroy()
	{
		DestroyEffect();
		base.OnBeforeDestroy();
	}

	public override void SetScale(float scale)
	{
	}
}
