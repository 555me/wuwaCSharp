using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class FloroRanchPopupRewardItem : UiPanelBase
{
	private class EComponentDefine
	{
		public const int MapIcon = 0;

		public const int Icon = 1;

		public const int Count = 2;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FloroRanchPopupRewardItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Expected Obj, but got Unknown
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Expected Obj, but got Unknown
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FloroRanchPopupRewardItem floroRanchPopupRewardItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					FloroRanchPopupRewardItem floroRanchPopupRewardItem2 = _003C_003E4__this;
					UUIArtText artText = floroRanchPopupRewardItem.GetArtText(2);
					floroRanchPopupRewardItem.NormalArtTextData = artText.GetArtTextData();
					UniTaskCompletionSource yellowSource = new UniTaskCompletionSource();
					string resourcePath = UiResourceConfig.Instance.GetResourcePath("TextData_NumH2");
					ResourceSystem.Instance.LoadAsync<ULGUIArtTextData>(resourcePath, (Action<ULGUIArtTextData, string>)((ULGUIArtTextData? artTextData, string path) =>
					{
						if (artTextData == null || !((UnrealObject)artTextData).IsValid())
						{
							Log.Instance.Error((ELogModule)206, (ELogAuthor)79, "FloroRanchPopupRewardItem 找不到artTextData：TextData_NumH2", default(ReadOnlySpan<(string, object)>));
						}
						floroRanchPopupRewardItem2.YellowArtTextData = artTextData;
						yellowSource.TrySetResult();
					}), 100, floroRanchPopupRewardItem.MemoryTag);
					UniTaskCompletionSource redSource = new UniTaskCompletionSource();
					string resourcePath2 = UiResourceConfig.Instance.GetResourcePath("TextData_NumH3");
					ResourceSystem.Instance.LoadAsync<ULGUIArtTextData>(resourcePath2, (Action<ULGUIArtTextData, string>)((ULGUIArtTextData? artTextData, string path) =>
					{
						if (artTextData == null || !((UnrealObject)artTextData).IsValid())
						{
							Log.Instance.Error((ELogModule)206, (ELogAuthor)79, "FloroRanchPopupRewardItem 找不到artTextData：TextData_NumH3", default(ReadOnlySpan<(string, object)>));
						}
						floroRanchPopupRewardItem2.RedArtTextData = artTextData;
						redSource.TrySetResult();
					}), 100, floroRanchPopupRewardItem.MemoryTag);
					UniTask val = UniTask.WhenAll(new UniTask[2] { yellowSource.Task, redSource.Task });
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__18>(ref val2, ref this);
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
	private struct _003CPlayCloseRewardAnim_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FloroRanchPopupRewardItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FloroRanchPopupRewardItem CS_0024_003C_003E8__locals5 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (CS_0024_003C_003E8__locals5.LevelSequencePlayer == null)
					{
						CS_0024_003C_003E8__locals5.LevelSequencePlayer = new LevelSequencePlayer(CS_0024_003C_003E8__locals5.GetRootItem());
					}
					UniTask val = UniTaskExtensions.ContinueWith(CS_0024_003C_003E8__locals5.LevelSequencePlayer.PlaySequenceAsync("Close", new CustomPromise<bool>()), (Action)(() =>
					{
						CS_0024_003C_003E8__locals5.GetRootItem().SetUIActive(false);
					}));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayCloseRewardAnim_003Ed__26>(ref val2, ref this);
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
	private struct _003CPlayHideRewardAnim_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FloroRanchPopupRewardItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FloroRanchPopupRewardItem CS_0024_003C_003E8__locals5 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (CS_0024_003C_003E8__locals5.LevelSequencePlayer == null)
					{
						CS_0024_003C_003E8__locals5.LevelSequencePlayer = new LevelSequencePlayer(CS_0024_003C_003E8__locals5.GetRootItem());
					}
					UniTask val = UniTaskExtensions.ContinueWith(CS_0024_003C_003E8__locals5.LevelSequencePlayer.PlaySequenceAsync("Hide", new CustomPromise<bool>()), (Action)(() =>
					{
						CS_0024_003C_003E8__locals5.GetRootItem().SetUIActive(false);
					}));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayHideRewardAnim_003Ed__25>(ref val2, ref this);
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

	public bool IsPlayingBezier;

	private bool IsPlayingPopup;

	private UCurveFloat LerpCurve;

	private Vector StartPoint = Vector.Create();

	private Vector EndPoint = Vector.Create();

	private readonly Vector TempVector = Vector.Create();

	private readonly BeizerQuadraticCurve BezierCurve = new BeizerQuadraticCurve();

	private float StartTime;

	private float Duration;

	private float StayTime;

	private Action? BezierFinishCallback;

	private Action? PopUpFinishCallback;

	private LevelSequencePlayer? LevelSequencePlayer;

	private ULGUIArtTextData? NormalArtTextData;

	private ULGUIArtTextData? YellowArtTextData;

	private ULGUIArtTextData? RedArtTextData;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIArtText));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__18))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void InitCurve(UCurveFloat lerpCurve)
	{
		LerpCurve = lerpCurve;
	}

	public void Tick(float delta)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		if (IsPlayingPopup)
		{
			StartTime += delta;
			float floatValue = LerpCurve.GetFloatValue(StartTime / Duration);
			Vector.Lerp(StartPoint, EndPoint, (double)floatValue, TempVector);
			UUIItem? rootItem = GetRootItem();
			FVector val = TempVector.ToUeVectorOld();
			rootItem.SetUIWorldLocation(ref val);
			if (StartTime >= Duration + StayTime || FloroRanchGamePlayModel.Instance.IsSkip)
			{
				UUIItem? rootItem2 = GetRootItem();
				val = EndPoint.ToUeVectorOld();
				rootItem2.SetUIWorldLocation(ref val);
				ClearPopupCurve();
				PopUpFinishCallback?.Invoke();
			}
		}
		else if (IsPlayingBezier)
		{
			float num = StartTime / Duration;
			num *= num;
			Vector pos = BezierCurve.GetPos((num > 1f) ? 1f : num);
			UUIItem? rootItem3 = GetRootItem();
			FVector val = pos.ToUeVectorOld();
			rootItem3.SetUIWorldLocation(ref val);
			StartTime += delta;
			if (StartTime >= Duration || FloroRanchGamePlayModel.Instance.IsSkip)
			{
				UUIItem? rootItem4 = GetRootItem();
				val = EndPoint.ToUeVectorOld();
				rootItem4.SetUIWorldLocation(ref val);
				BezierFinishCallback?.Invoke();
				ClearBezierCurve();
			}
		}
	}

	public void PopupReward(Vector pointA, Vector pointB, Action? finishCallback = null)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		if (FloroRanchGamePlayModel.Instance.IsSkip)
		{
			finishCallback?.Invoke();
			return;
		}
		StartPoint = pointA;
		EndPoint = pointB;
		StartTime = 0f;
		Duration = 500f;
		StayTime = FloroRanchGamePlayModel.Instance.GetPopupRewardStayTime();
		((UUIItem)GetArtText(2)).SetUIActive(true);
		IsPlayingPopup = true;
		UUIItem? rootItem = GetRootItem();
		FVector val = pointA.ToUeVectorOld();
		rootItem.SetUIWorldLocation(ref val);
		PopUpFinishCallback = finishCallback;
	}

	public void PlayBezierCurve(Vector pointA, Vector pointB, Action finishCallback)
	{
		if (FloroRanchGamePlayModel.Instance.IsSkip)
		{
			finishCallback?.Invoke();
			return;
		}
		StartPoint = pointA;
		EndPoint = pointB;
		StartTime = 0f;
		Duration = FloroRanchGamePlayModel.Instance.GetBezierCurveTime();
		((UUIItem)GetArtText(2)).SetUIActive(false);
		Vector upVetcor = ((EndPoint.X > StartPoint.X) ? FloroRanchDefine.FloroRanchRewardRightDirection : FloroRanchDefine.FloroRanchRewardLeftDirection);
		BezierCurve.InitByFactor(StartPoint, EndPoint, upVetcor, 0.5, 0.5);
		IsPlayingBezier = true;
		BezierFinishCallback = finishCallback;
	}

	public void Refresh(long count, string icon)
	{
		UUIArtText artText = GetArtText(2);
		((UUIItem)artText).SetUIActive(true);
		artText.SetText(count.ToString());
		if (count >= 1000)
		{
			artText.SetArtTextData(RedArtTextData);
		}
		else if (count >= 100)
		{
			artText.SetArtTextData(YellowArtTextData);
		}
		else
		{
			artText.SetArtTextData(NormalArtTextData);
		}
		((UUIItem)GetTexture(0)).SetUIActive(false);
		SetTextureByPath(icon, GetTexture(1));
	}

	public void PlayShowRewardAnim()
	{
		if (LevelSequencePlayer == null)
		{
			LevelSequencePlayer = new LevelSequencePlayer(GetRootItem());
		}
		GetRootItem().SetUIActive(true);
		LevelSequencePlayer.PlayLevelSequenceByName("Start");
	}

	[AsyncStateMachine(typeof(_003CPlayHideRewardAnim_003Ed__25))]
	public UniTask PlayHideRewardAnim()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayHideRewardAnim_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayHideRewardAnim_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayCloseRewardAnim_003Ed__26))]
	public UniTask PlayCloseRewardAnim()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayCloseRewardAnim_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayCloseRewardAnim_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void FollowPosition(Vector position)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? rootItem = GetRootItem();
		FVector val = position.ToUeVectorOld();
		rootItem.SetUIWorldLocation(ref val);
	}

	protected override void OnBeforeDestroy()
	{
		ClearBezierCurve();
		ClearPopupCurve();
	}

	private void ClearBezierCurve()
	{
		StartTime = 0f;
		Duration = 0f;
		BezierFinishCallback = null;
		IsPlayingBezier = false;
	}

	private void ClearPopupCurve()
	{
		StartTime = 0f;
		Duration = 0f;
		IsPlayingPopup = false;
	}
}
