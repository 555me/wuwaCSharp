using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class FishingLevelUpTips(UiViewInfo info) : UiTickViewBase(info)
{
	private class EComponentDefine
	{
		public const int LevelNum = 0;

		public const int AddText = 1;

		public const int SpriteBar = 2;

		public const int Title = 3;

		public const int Texture = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FishingLevelUpTips _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FishingLevelUpTips fishingLevelUpTips = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					string resourcePath = UiResourceConfig.Instance.GetResourcePath("T_TipsWorldNavigation");
					UniTask val = fishingLevelUpTips.SetTextureAsync(resourcePath, fishingLevelUpTips.GetTexture(4));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val2, ref this);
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

	private const int TICK_TIME = 2000;

	protected FishingLevelUpData ExpData;

	protected int Level;

	protected float CurrentExp;

	protected float DeltaAddExp;

	protected int CurrentMaxExp;

	protected bool IsTick = true;

	protected UUIText AddText;

	protected UUISprite SpriteBar;

	protected override void OnRegisterComponent()
	{
		ExpData = OpenParam as FishingLevelUpData;
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__12))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		AddText = GetText(1);
		SpriteBar = GetSprite(2);
		Level = ExpData.LastLevel;
		CurrentExp = ExpData.LastExp;
		CurrentMaxExp = ExpData.GetMaxExpByLevel(Level);
		LguiUtil.Instance.SetLocalTextNew(AddText, "Fishing_Experience", new _003C_003Ez__ReadOnlySingleElementList<object>(ExpData.AddExp));
		LguiUtil.Instance.SetLocalTextNew(GetText(3), "Fishing_Level");
		GetText(0).SetText(Level.ToString(), true);
	}

	protected override void OnTick(float delta)
	{
		if (IsTick)
		{
			if (DeltaAddExp >= (float)ExpData.AddExp)
			{
				CloseMe();
				IsTick = false;
			}
			else
			{
				RefreshExp((float)ExpData.AddExp * 1f / 2000f * delta);
			}
		}
	}

	private void RefreshExp(float addExp)
	{
		DeltaAddExp += addExp;
		CurrentExp = MathUtils.Instance.Clamp(CurrentExp + addExp, CurrentExp, (float)CurrentMaxExp);
		SpriteBar.SetFillAmount(CurrentExp / (float)CurrentMaxExp);
		if (CurrentExp >= (float)CurrentMaxExp && Level < ExpData.CurrentLevel)
		{
			Level++;
			CurrentExp = 0f;
			CurrentMaxExp = ExpData.GetMaxExpByLevel(Level);
			GetText(0).SetText(Level.ToString(), true);
		}
	}
}
