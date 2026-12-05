using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class DrinksRoleStateItem : UiPanelBase
{
	private static class ECurFavorState
	{
		public const int Dislike = 0;

		public const int Zero = 1;

		public const int Like = 2;

		public const int VeryLike = 3;
	}

	private static class EDefine
	{
		public const int TexHeadIcon = 0;

		public const int TxtTitle = 1;

		public const int Content = 2;

		public const int RequestItem = 3;

		public const int PanelLikeness = 4;

		public const int TxtLikeState = 5;

		public const int SpriteNotLike = 6;

		public const int SpriteLike = 7;

		public const int TexNotLike = 8;

		public const int TexLike = 9;

		public const int PanelFxLike = 10;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DrinksRoleStateItem _003C_003E4__this;

		private Awaiter<UCurveFloat> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DrinksRoleStateItem drinksRoleStateItem = _003C_003E4__this;
			try
			{
				Awaiter<UCurveFloat> val;
				if (num != 0)
				{
					val = new LoadAsyncPromise<UCurveFloat>(UiResourceConfig.Instance.GetResourcePath("DrinksCurve"), (EResourceLoadPriority)100).Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UCurveFloat>, _003COnBeforeStartAsync_003Ed__12>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				UCurveFloat result = val.GetResult();
				drinksRoleStateItem.Curve = result;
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

	protected ULTweener? Tweener;

	protected FLTweenFloatSetterDynamic? Delegate;

	protected GenericLayout<DrinksRoleRequireItem, IDrinksRequireInfo>? Layout;

	protected LevelSequencePlayer? LevelSequence;

	protected float CurLikeness;

	protected float EndLikeness;

	protected int CurLikenessState = 1;

	protected float MaxScore;

	protected UCurveFloat Curve;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIText)),
			(2, typeof(UUIVerticalLayout)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIText)),
			(6, typeof(UUISprite)),
			(7, typeof(UUISprite)),
			(8, typeof(UUITexture)),
			(9, typeof(UUITexture)),
			(10, typeof(UUIItem))
		};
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
		LevelSequence = new LevelSequencePlayer(GetItem(4));
		Layout = new GenericLayout<DrinksRoleRequireItem, IDrinksRequireInfo>((UUILayoutBase)(object)GetVerticalLayout(2), CreateRequestItem);
		UUISprite? sprite = GetSprite(6);
		if (sprite != null)
		{
			sprite.SetFillAmount(0f);
		}
		UUISprite? sprite2 = GetSprite(7);
		if (sprite2 != null)
		{
			sprite2.SetFillAmount(0f);
		}
		int roleId = DrinksModel.Instance.GetRoleId();
		SetRoleIcon("", GetTexture(0), roleId);
		MaxScore = DrinksModel.Instance.GetLikenessMax();
		InitCurState();
		Delegate = DelegateUtils.ToManualReleaseDelegate<FLTweenFloatSetterDynamic>((Delegate)new Action<float>(UpdateProgress));
	}

	protected override void OnBeforeDestroy()
	{
		if (Delegate != null)
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<float>(UpdateProgress));
			Delegate = null;
		}
	}

	public void RefreshCurState()
	{
		var (num, data) = DrinksModel.Instance.GetRoleState();
		Layout?.RefreshByData(data);
		if ((float)num != EndLikeness)
		{
			EndLikeness = num;
			if (Tweener != null)
			{
				Tweener.Kill(false);
				Tweener = null;
			}
			Tweener = ULTweenBPLibrary.FloatTo((UObject)(object)GlobalData.World, Delegate, CurLikeness, (float)num, 0.5f, 0f, (LTweenEase)5);
			if (Tweener != null)
			{
				Tweener.OnCompleteCallBack.Bind((Action)OnTweenerEnd);
				Tweener.SetCurveFloat(Curve);
			}
		}
	}

	protected void InitCurState()
	{
		List<IDrinksRequireInfo> item = DrinksModel.Instance.GetRoleState().Item2;
		Layout?.RefreshByData(item);
		EndLikeness = 0f;
		RefreshLikeTxt(0f, isInit: true);
		UUISprite? sprite = GetSprite(6);
		if (sprite != null)
		{
			sprite.SetFillAmount(0f);
		}
		UUISprite? sprite2 = GetSprite(7);
		if (sprite2 != null)
		{
			sprite2.SetFillAmount(0f);
		}
	}

	protected void RefreshLikeTxt(float value, bool isInit)
	{
		int num = 1;
		num = ((!(value < 0f)) ? ((value == 0f) ? 1 : ((value >= MaxScore) ? 3 : 2)) : 0);
		if (num == CurLikenessState && !isInit)
		{
			return;
		}
		CurLikenessState = num;
		float alpha = ((value < 0f) ? 1f : 0.5f);
		UUITexture? texture = GetTexture(8);
		if (texture != null)
		{
			((UUIItem)texture).SetAlpha(alpha);
		}
		float alpha2 = ((value > 0f) ? 1f : 0.5f);
		UUITexture? texture2 = GetTexture(9);
		if (texture2 != null)
		{
			((UUIItem)texture2).SetAlpha(alpha2);
		}
		UUIItem? item = GetItem(10);
		if (item != null)
		{
			item.SetUIActive(value >= MaxScore);
		}
		string resourceId = ((value >= MaxScore) ? "T_TiaoJiuIconLikeLevel03" : "T_TiaoJiuIconLikeLevel02");
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
		SetTextureByPath(resourcePath, GetTexture(9));
		string textStringId;
		if (value < 0f)
		{
			textStringId = "DRINKS_Drinklist_likeStr_Dislike";
		}
		else if (value == 0f)
		{
			textStringId = "DRINKS_Drinklist_likeStr_Justlike";
		}
		else
		{
			textStringId = ((!(value < MaxScore)) ? "DRINKS_Drinklist_likeStr_Perferlike" : "DRINKS_Drinklist_likeStr_like");
		}
		if (value >= MaxScore)
		{
			LevelSequence?.PlayLevelSequenceByName("Max");
		}
		else
		{
			LevelSequencePlayer? levelSequence = LevelSequence;
			if (levelSequence != null && levelSequence.IsPlayingSequence("Max"))
			{
				LevelSequence?.StopPlayingSequence();
			}
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(5), textStringId);
	}

	private DrinksRoleRequireItem CreateRequestItem()
	{
		return new DrinksRoleRequireItem();
	}

	private void UpdateProgress(float value)
	{
		RefreshLikeTxt(value, isInit: false);
		UUIItem? item = GetItem(10);
		if (item != null)
		{
			item.SetUIActive(value >= MaxScore);
		}
		if (value >= 0f)
		{
			UUISprite? sprite = GetSprite(6);
			if (sprite != null)
			{
				sprite.SetFillAmount(0f);
			}
			UUISprite? sprite2 = GetSprite(7);
			if (sprite2 != null)
			{
				sprite2.SetFillAmount(value / MaxScore);
			}
		}
		else
		{
			UUISprite? sprite3 = GetSprite(6);
			if (sprite3 != null)
			{
				sprite3.SetFillAmount((0f - value) / MaxScore);
			}
			UUISprite? sprite4 = GetSprite(7);
			if (sprite4 != null)
			{
				sprite4.SetFillAmount(0f);
			}
		}
		CurLikeness = value;
	}

	private void OnTweenerEnd()
	{
		CurLikeness = EndLikeness;
		if (Tweener != null)
		{
			Tweener = null;
		}
	}
}
