using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class PartState : BattleVisibleChildView
{
	private enum EChildComponentType
	{
		HpBarSprite,
		BarBufferSprite,
		HpLight
	}

	private enum EVisibleReason
	{
		Default,
		Outside,
		Hp,
		HitTimer
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass18_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003C_002Dctor_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass18_0 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0064: Unknown result type (might be due to invalid IL or missing references)
				//IL_0069: Unknown result type (might be due to invalid IL or missing references)
				//IL_0070: Unknown result type (might be due to invalid IL or missing references)
				//IL_002c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0031: Unknown result type (might be due to invalid IL or missing references)
				//IL_0034: Unknown result type (might be due to invalid IL or missing references)
				//IL_0039: Unknown result type (might be due to invalid IL or missing references)
				//IL_004d: Unknown result type (might be due to invalid IL or missing references)
				//IL_004e: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass18_0 obj = _003C_003E4__this;
				try
				{
					try
					{
						Awaiter val2;
						if (num != 0)
						{
							UniTask val = obj._003C_003E4__this.CreateByPathAsync(obj.path, UiLayer.Instance.GetBattleViewUnit(2), usePool: true);
							val2 = val.GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003C_002Dctor_003Eb__0_003Ed>(ref val2, ref this);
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
					}
					finally
					{
						if (num < 0)
						{
							obj._003C_003E4__this.InitializePartState(obj.entity, obj.part);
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

		public PartState _003C_003E4__this;

		public Entity entity;

		public CharacterPart part;

		public string path;

		[AsyncStateMachine(typeof(_003C_003C_002Dctor_003Eb__0_003Ed))]
		internal UniTask _003C_002Ector_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003C_002Dctor_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003C_002Dctor_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	private const float PERCENT_TOLERATION = 0.01f;

	private Entity? Entity;

	private CharacterPart? Part;

	private APlayerController? PlayerController;

	private Nullable SocketName;

	private FVector2D PositionRef;

	private USkeletalMeshComponent? SkeletalMesh;

	private bool IsPartValid;

	private float HitTimerRemaining;

	private double? CurrentBarPercent;

	private double TargetBarPercent;

	private double SourceBarPercent;

	private float AnimTime = -1f;

	private double BufferPercent;

	private readonly HpBufferStateMachine HpMachine = new HpBufferStateMachine();

	private float HpParentWidth;

	public PartState(Entity entity, CharacterPart part)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass18_0 obj = new _003C_003Ec__DisplayClass18_0();
		obj.entity = entity;
		obj.part = part;
		base._002Ector();
		obj._003C_003E4__this = this;
		obj.path = UiResourceConfig.Instance.GetResourcePath("UiItem_PartState_Prefab");
		UniTask.Create((Func<UniTask>)([AsyncStateMachine(typeof(_003C_003Ec__DisplayClass18_0._003C_003C_002Dctor_003Eb__0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass18_0._003C_003C_002Dctor_003Eb__0_003Ed obj2 = default;
			obj2._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj2._003C_003E4__this = obj;
			obj2._003C_003E1__state = -1;
			obj2._003C_003Et__builder.Start<_003C_003Ec__DisplayClass18_0._003C_003C_002Dctor_003Eb__0_003Ed>(ref obj2);
			return obj2._003C_003Et__builder.Task;
		}));
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		UseRenderableOnStart();
		HpParentWidth = ((UUIItem)GetSprite(2)).GetParentAsUIItem().GetWidth();
	}

	protected override void OnBeforeDestroy()
	{
		ResetPartState();
	}

	public void InitializePartState(Entity entity, CharacterPart part)
	{
		UUIItem? rootItem = RootItem;
		if (rootItem == null || !((UnrealObject)rootItem).IsValid())
		{
			return;
		}
		Entity = entity;
		Part = part;
		PlayerController = (APlayerController?)(object)Global.CharacterController;
		SocketName = part.PartSocketName;
		TsBaseCharacter actor = Entity.GetComponent<CharacterActorComponent>().Actor;
		SkeletalMesh = ((ACharacter)actor).Mesh;
		InitChildType(EBattleUiChild.PartState);
		RefreshValid();
		if (!IsPartValid)
		{
			HideBattleVisibleChildView();
			return;
		}
		RefreshHpBar();
		RefreshPosition();
		ShowBattleVisibleChildView();
		if (part.HitPartStateVisibleDuration > 0f)
		{
			SetVisible(3, bVisible: false);
		}
		AddEvents();
	}

	private void RefreshValid()
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		if (Entity == null)
		{
			IsPartValid = false;
			Log.Instance.Warn((ELogModule)35, (ELogAuthor)17, "怪物部位血条非法：不存在Entity", default(ReadOnlySpan<(string, object)>));
		}
		else if (SkeletalMesh == null)
		{
			IsPartValid = false;
			Log.Instance.Warn((ELogModule)35, (ELogAuthor)17, "怪物部位血条非法：不存在SkeletalMesh", default(ReadOnlySpan<(string, object)>));
		}
		else if (!((USceneComponent)SkeletalMesh).DoesSocketExist(SocketName.Value))
		{
			IsPartValid = false;
			Log.Instance.Warn((ELogModule)35, (ELogAuthor)17, "怪物部位血条非法：不存在SocketName", new ReadOnlySpan<(string, object)>((string.Empty, (object)SocketName.Value)));
		}
		else
		{
			IsPartValid = true;
		}
	}

	public void ResetPartState()
	{
		if (IsPartValid)
		{
			RemoveEvents();
			StopBarLerpAnimation();
		}
		Entity = null;
		Part = null;
		PlayerController = null;
		SkeletalMesh = null;
		CurrentBarPercent = null;
		IsPartValid = false;
	}

	private void AddEvents()
	{
		if (!EventSystem.Instance.HasWithTarget<float, CharacterPart>(Entity, EEventName.CharPartDamage, OnCharacterApplyDamage))
		{
			EventSystem.Instance.AddWithTarget<float, CharacterPart>(Entity, EEventName.CharPartDamage, OnCharacterApplyDamage);
		}
	}

	private void RemoveEvents()
	{
		EventSystem.Instance.RemoveWithTarget<float, CharacterPart>(Entity, EEventName.CharPartDamage, OnCharacterApplyDamage);
	}

	private void OnCharacterApplyDamage(float damage, CharacterPart part)
	{
		float life = Part.Life;
		SetVisible(2, life > 0f);
		RefreshHpBar(bPlayBarAnimation: true);
		HandleHitTimerOnDamage(part, damage);
	}

	private void HandleHitTimerOnDamage(CharacterPart part, float damage)
	{
		if (part.Index == Part.Index && !(damage <= 0f))
		{
			float hitPartStateVisibleDuration = Part.HitPartStateVisibleDuration;
			if (hitPartStateVisibleDuration > 0f)
			{
				HitTimerRemaining = hitPartStateVisibleDuration * 1000f;
				SetVisible(3, bVisible: true);
			}
		}
	}

	private void RefreshHpBar(bool bPlayBarAnimation = false)
	{
		UUISprite sprite = GetSprite(0);
		if (sprite == null)
		{
			return;
		}
		float life = Part.Life;
		float lifeMax = Part.LifeMax;
		float num = life / lifeMax;
		sprite.SetFillAmount(life / lifeMax);
		if (bPlayBarAnimation)
		{
			double valueOrDefault = CurrentBarPercent.GetValueOrDefault();
			if (!CurrentBarPercent.HasValue)
			{
				valueOrDefault = num;
				CurrentBarPercent = valueOrDefault;
			}
			PlayBarAnimation(num);
		}
		else
		{
			StopBarLerpAnimation();
			CurrentBarPercent = num;
		}
	}

	private void PlayBarAnimation(double hpPercent)
	{
		double value = CurrentBarPercent.Value;
		bool flag = HpMachine.IsOriginState();
		if (hpPercent >= value)
		{
			if (flag)
			{
				CurrentBarPercent = hpPercent;
			}
			return;
		}
		HpMachine.GetHit((float)hpPercent, (float)value);
		TargetBarPercent = hpPercent;
		SourceBarPercent = value;
		CurrentBarPercent = hpPercent;
		AnimTime = 0f;
		if (flag && !HpMachine.IsOriginState())
		{
			OnBeginBarAnimation(value);
		}
	}

	private void OnBeginBarAnimation(double hpPercent)
	{
		SetBarBufferPercent(hpPercent);
	}

	private void StopBarLerpAnimation()
	{
		TargetBarPercent = 0.0;
		SourceBarPercent = 0.0;
		AnimTime = -1f;
		HpMachine.Reset();
		((UUIItem)GetSprite(1)).SetUIActive(false);
	}

	private void RefreshBarBuffPercent(double? percent = null)
	{
		if (!percent.HasValue || !(Math.Abs(BufferPercent - percent.Value) < 0.009999999776482582))
		{
			if (!percent.HasValue)
			{
				OnLerpBarBufferPercent(CurrentBarPercent.Value);
			}
			else
			{
				OnLerpBarBufferPercent(percent.Value);
			}
			BufferPercent = percent.GetValueOrDefault();
		}
	}

	private void OnLerpBarBufferPercent(double percent)
	{
		SetBarBufferPercent(percent);
	}

	private void SetBarBufferPercent(double percent)
	{
		UUISprite sprite = GetSprite(1);
		sprite.SetFillAmount((float)percent);
		if (!((UUIItem)sprite).IsUIActiveSelf())
		{
			((UUIItem)sprite).SetUIActive(true);
		}
		UUISprite? sprite2 = GetSprite(2);
		((UUIItem)sprite2).SetStretchLeft((float)((double)HpParentWidth * CurrentBarPercent - 2.0).Value);
		((UUIItem)sprite2).SetStretchRight((float)((double)HpParentWidth * (1.0 - percent) - 2.0));
	}

	public void RefreshPosition()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		if (!IsPartValid)
		{
			return;
		}
		UUIItem uiRootItem = UiLayer.Instance.UiRootItem;
		if (uiRootItem != null)
		{
			FVectorDouble val = ((USceneComponent)SkeletalMesh).D_GetSocketLocation(SocketName.Value);
			if (!UGameplayStatics.D_ProjectWorldToScreen(PlayerController, ref val, ref PositionRef, false))
			{
				SetVisible(1, bVisible: false);
				return;
			}
			FVector2D anchorOffset = uiRootItem.GetCanvasScaler().ConvertPositionFromViewportToLGUICanvas(ref PositionRef);
			RootItem.SetAnchorOffset(anchorOffset);
			SetVisible(1, bVisible: true);
		}
	}

	public void Tick(float delta)
	{
		if (!IsPartValid)
		{
			return;
		}
		RefreshPosition();
		LerpBarPercent(delta);
		if (HitTimerRemaining > 0f)
		{
			HitTimerRemaining -= delta;
			if (HitTimerRemaining <= 0f)
			{
				HitTimerRemaining = 0f;
				SetVisible(3, bVisible: false);
			}
		}
	}

	private void LerpBarPercent(float delta)
	{
		if (AnimTime != -1f)
		{
			float num = HpMachine.UpdatePercent(delta);
			if (num < 0f)
			{
				StopBarLerpAnimation();
			}
			else
			{
				RefreshBarBuffPercent(num);
			}
			if (!(TargetBarPercent >= SourceBarPercent))
			{
				AnimTime += delta;
			}
		}
	}
}
