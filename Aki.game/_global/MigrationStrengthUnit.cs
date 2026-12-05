using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.BattleUi;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class MigrationStrengthUnit : HudUnitBase
{
	private enum EChildType
	{
		BgTextureNormal,
		BgTextureLow,
		EffectTexture,
		BarTexture,
		StrengthLineItem,
		StrengthSingleLineItem,
		LightTexture,
		AnimStart,
		AnimClose,
		AnimRecoverIn,
		AnimRecoverOut
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeHideAsync_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MigrationStrengthUnit _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MigrationStrengthUnit migrationStrengthUnit = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = migrationStrengthUnit.PlayCloseAnim();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeHideAsync_003Ed__34>(ref val2, ref this);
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
	private struct _003CPlayCloseAnim_003Ed__49 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MigrationStrengthUnit _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Expected Obj, but got Unknown
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Expected Obj, but got Unknown
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MigrationStrengthUnit migrationStrengthUnit = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					MigrationStrengthUnit migrationStrengthUnit2 = _003C_003E4__this;
					CustomPromise promise = new CustomPromise();
					migrationStrengthUnit.PlayTweenAnim(8);
					migrationStrengthUnit.DestroyCloseAnimTimer();
					migrationStrengthUnit.CloseAnimTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
					{
						migrationStrengthUnit2.CloseAnimTimer = null;
						migrationStrengthUnit2.SetVisible(bVisible: false);
						promise.SetResult();
					}), 250f, (Stat)null, (string)null, true, 1f);
					UniTask promise2 = promise.Promise;
					val = promise2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayCloseAnim_003Ed__49>(ref val, ref this);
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

	private const float NORMAL_PERCENT = 0.2f;

	private const int PRELOAD_SINGLE_STRENGTH_ITEM_COUNT = 4;

	private const float MAX_DELTA_TIME = 200f;

	private const float MIN_DELTA_OFFSET = 0.5f;

	private const float RECOVER_ANIM_TIME = 250f;

	private const float RECOVER_STAY_TIME = 1400f;

	private const float CLOSE_ANIM_TIME = 250f;

	private readonly Vector2D ScreenPos = new Vector2D();

	private readonly List<UUIItem> StrengthSingleLineActorList = new List<UUIItem>();

	private readonly List<UUISprite> StrengthSingleLineSpriteList = new List<UUISprite>();

	private FRotator RotationCache = new FRotator(0f, 0f, 0f);

	[StaticVariableRuleIgnore]
	private static readonly FColor[] BarColor = new FColor[2]
	{
		FColor.FromHex("#3db9cb"),
		FColor.FromHex("#cb3d55")
	};

	[StaticVariableRuleIgnore]
	private static readonly FColor[] LineColor = new FColor[2]
	{
		FColor.FromHex("#234063"),
		FColor.FromHex("#633323")
	};

	public EntityHandle? EntityHandle;

	public CharacterActorComponent? ActorComponent;

	private float TargetStrengthPercent = -1f;

	private float CurStrengthPercent;

	private bool IsRecover;

	private int RecoverAnimState;

	private float RecoverAnimStayTime;

	private float RecoverPercentAnimSpeed;

	private float RecoverBottomLimitPercent;

	private int StrengthItemCount = 1;

	private bool IsNormalState;

	private float OffsetX;

	private float OffsetY;

	private float SpeedX;

	private float SpeedY;

	private TimerHandle? CloseAnimTimer;

	public void InitData(int strengthLineCount)
	{
		StrengthItemCount = strengthLineCount;
		RefreshSingleStrengthItemRotation(StrengthItemCount);
		RefreshSingleStrengthItemVisible(StrengthItemCount);
	}

	protected override void OnRegisterComponent()
	{
		int num = 11;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUITexture));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		RootItem.SetAnchorAlign((UIAnchorHorizontalAlign)2, (UIAnchorVerticalAlign)2);
		for (int i = 0; i < 4; i++)
		{
			AddSingleStrengthItem(i == 0);
		}
		((UUIItem)GetTexture(2)).SetUIActive(false);
		SetNormal(bNormal: true);
		InitAllTweenAnim();
	}

	protected override void OnAfterShow()
	{
		PlayStartAnim();
	}

	[AsyncStateMachine(typeof(_003COnBeforeHideAsync_003Ed__34))]
	protected override UniTask OnBeforeHideAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeHideAsync_003Ed__34 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeHideAsync_003Ed__34>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		RefreshEntity(null);
		DestroyCloseAnimTimer();
		base.OnBeforeDestroy();
	}

	public void SetNormal(bool bNormal)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		if (IsNormalState == bNormal)
		{
			return;
		}
		IsNormalState = bNormal;
		((UUIItem)GetTexture(0)).SetUIActive(bNormal);
		((UUIItem)GetTexture(1)).SetUIActive(!bNormal);
		int num = ((!IsNormalState) ? 1 : 0);
		((UUIItem)GetTexture(3)).SetColor(BarColor[num]);
		foreach (UUISprite strengthSingleLineSprite in StrengthSingleLineSpriteList)
		{
			((UUIItem)strengthSingleLineSprite).SetColor(LineColor[num]);
		}
	}

	private void RefreshSingleStrengthItemRotation(int count)
	{
		float num = 360f / (float)count;
		float num2 = 0f;
		for (int i = 0; i < count; i++)
		{
			UUIItem val = ((i < StrengthSingleLineActorList.Count) ? GetSingleStrengthItem(i) : null);
			if (val == null)
			{
				val = AddSingleStrengthItem();
			}
			RotationCache.Yaw = num2;
			val.SetUIRelativeRotation(ref RotationCache);
			num2 += num;
		}
	}

	private void RefreshSingleStrengthItemVisible(int count)
	{
		for (int i = 0; i < StrengthSingleLineActorList.Count; i++)
		{
			UUIItem val = StrengthSingleLineActorList[i];
			bool flag = i < count;
			if (val.IsUIActiveSelf() != flag)
			{
				val.SetUIActive(flag);
			}
		}
	}

	private UUIItem AddSingleStrengthItem(bool isFirst = false)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		UUIItem item = GetItem(4);
		UUIItem item2 = GetItem(5);
		UUIItem val = null;
		if (isFirst)
		{
			val = item2;
		}
		else
		{
			UActorComponent componentByClass = LguiUtil.Instance.DuplicateActor(((UActorComponent)item2).GetOwner(), (USceneComponent?)(object)item).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
			val = (UUIItem)(object)((componentByClass is UUIItem) ? componentByClass : null);
		}
		UActorComponent componentByClass2 = ((UActorComponent)val.GetAttachUIChild(0)).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUISprite.StaticClass()));
		UUISprite item3 = (UUISprite)(object)((componentByClass2 is UUISprite) ? componentByClass2 : null);
		StrengthSingleLineActorList.Add(val);
		StrengthSingleLineSpriteList.Add(item3);
		return val;
	}

	private UUIItem GetSingleStrengthItem(int index)
	{
		return StrengthSingleLineActorList[index];
	}

	public void RefreshEntity(BattleUiRoleData? roleData)
	{
		if (roleData == null)
		{
			EntityHandle = null;
			ActorComponent = null;
		}
		else
		{
			EntityHandle = roleData.EntityHandle;
			ActorComponent = ((Entity)roleData.EntityHandle.Entity).GetComponent<CharacterActorComponent>();
		}
	}

	public void SetStrengthPercent(float strength, float maxStrength)
	{
		float num = ((maxStrength <= 0f) ? 0f : (strength / maxStrength));
		if (TargetStrengthPercent != num)
		{
			if (CurStrengthPercent < num && TargetStrengthPercent != -1f)
			{
				RecoverPercentAnimSpeed = (num - CurStrengthPercent) / 250f;
			}
			else
			{
				CurStrengthPercent = num;
				RecoverPercentAnimSpeed = 0f;
				GetTexture(3).SetFillAmount(CurStrengthPercent);
			}
			TargetStrengthPercent = num;
			SetNormal(num >= 0.2f);
		}
	}

	public void SetRecoverState(bool isRecover)
	{
		if (IsRecover != isRecover)
		{
			IsRecover = isRecover;
			UUITexture texture = GetTexture(2);
			if (isRecover)
			{
				RecoverAnimState = 1;
				PlayRecoverInAnim();
				RecoverBottomLimitPercent = CurStrengthPercent;
				RotationCache.Yaw = 360f * RecoverBottomLimitPercent;
				((UUIItem)texture).SetUIRelativeRotation(ref RotationCache);
				((UUIItem)GetTexture(6)).SetUIRelativeRotation(ref RotationCache);
				((UUIItem)texture).SetUIActive(true);
			}
			else
			{
				RecoverAnimState = 0;
				PlayRecoverOutAnim();
				((UUIItem)texture).SetUIActive(false);
			}
		}
	}

	public void TickRecoverAnim(float delta)
	{
		if (TargetStrengthPercent > CurStrengthPercent)
		{
			CurStrengthPercent += delta * RecoverPercentAnimSpeed;
			CurStrengthPercent = Math.Min(CurStrengthPercent, TargetStrengthPercent);
			GetTexture(3).SetFillAmount(CurStrengthPercent);
		}
		if (RecoverAnimState == 1)
		{
			float fillAmount = CurStrengthPercent - RecoverBottomLimitPercent;
			GetTexture(6).SetFillAmount(fillAmount);
			GetTexture(2).SetFillAmount(fillAmount);
			if (CurStrengthPercent == TargetStrengthPercent)
			{
				RecoverAnimState = 2;
				RecoverAnimStayTime = 1400f;
			}
		}
		else if (RecoverAnimState == 2)
		{
			RecoverAnimStayTime -= delta;
			if (RecoverAnimStayTime <= 0f)
			{
				RecoverAnimState = 3;
			}
		}
		else if (RecoverAnimState == 3)
		{
			RecoverBottomLimitPercent += delta * RecoverPercentAnimSpeed;
			if (RecoverBottomLimitPercent >= CurStrengthPercent)
			{
				RecoverBottomLimitPercent = CurStrengthPercent;
				RecoverAnimState = 0;
			}
			RotationCache.Yaw = 360f * RecoverBottomLimitPercent;
			float fillAmount2 = CurStrengthPercent - RecoverBottomLimitPercent;
			UUITexture texture = GetTexture(2);
			UUITexture? texture2 = GetTexture(6);
			((UUIItem)texture).SetUIRelativeRotation(ref RotationCache);
			((UUIItem)texture2).SetUIRelativeRotation(ref RotationCache);
			texture.SetFillAmount(fillAmount2);
			texture2.SetFillAmount(fillAmount2);
		}
	}

	public void RefreshTargetPosition(float delta)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		if (!GetActive() || ActorComponent == null)
		{
			return;
		}
		TsBaseCharacter actor = ActorComponent.Actor;
		if (actor == null || !((UnrealObject)actor).IsValid())
		{
			return;
		}
		FVectorDouble actorLocation = ActorComponent.ActorLocation;
		if (!HudUnitUtils.PositionUtil.ProjectWorldToScreen(actorLocation, ScreenPos))
		{
			return;
		}
		float num = (float)ScreenPos.X;
		float num2 = (float)ScreenPos.Y;
		if (OffsetX == 0f && OffsetY == 0f)
		{
			OffsetX = num;
			OffsetY = num2;
			SetAnchorOffset(OffsetX, OffsetY);
			return;
		}
		SpeedX = GetSpeed(delta, num, OffsetX, SpeedX);
		SpeedY = GetSpeed(delta, num2, OffsetY, SpeedY);
		float num3 = SpeedX * delta;
		float num4 = SpeedY * delta;
		if (!(num3 < 0.5f) || !(num3 > -0.5f) || !(num4 < 0.5f) || !(num4 > -0.5f))
		{
			OffsetX += num3;
			OffsetY += num4;
			SetAnchorOffset(OffsetX, OffsetY);
		}
	}

	private float GetSpeed(float delta, float target, float cur, float lastSpeed)
	{
		float num = target - cur;
		bool flag = false;
		if (num < 0f)
		{
			num = 0f - num;
			flag = true;
		}
		if (num < 1f)
		{
			return 0f;
		}
		float num2 = 0f;
		num2 = ((!(delta >= 200f)) ? (num / 200f) : (num / delta));
		if (flag)
		{
			num2 = 0f - num2;
		}
		return MathUtils.Instance.Lerp(lastSpeed, num2, 0.5f);
	}

	private void InitAllTweenAnim()
	{
		InitTweenAnim(7);
		InitTweenAnim(8);
		InitTweenAnim(9);
		InitTweenAnim(10);
	}

	private void PlayStartAnim()
	{
		PlayTweenAnim(7);
	}

	[AsyncStateMachine(typeof(_003CPlayCloseAnim_003Ed__49))]
	private UniTask PlayCloseAnim()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayCloseAnim_003Ed__49 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayCloseAnim_003Ed__49>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void DestroyCloseAnimTimer()
	{
		if (CloseAnimTimer != null)
		{
			TimerSystem.Instance.Remove(CloseAnimTimer);
			CloseAnimTimer = null;
		}
	}

	private void PlayRecoverInAnim()
	{
		StopTweenAnim(10);
		PlayTweenAnim(9);
	}

	private void PlayRecoverOutAnim()
	{
		StopTweenAnim(9);
		PlayTweenAnim(10);
	}

	public MigrationStrengthUnit()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
	}

	static MigrationStrengthUnit()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
	}
}
